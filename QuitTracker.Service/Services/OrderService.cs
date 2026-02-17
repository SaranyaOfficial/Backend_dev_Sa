using AutoMapper;
using Microsoft.EntityFrameworkCore;
using QuiltTracker.Data;
using QuiltTracker.Data.Enum;
using QuiltTracker.Data.Model;
using QuiltTracker.Data.Model.Common;
using QuiltTracker.Data.Model.Customer;
using QuiltTracker.Data.Model.Order;
using QuiltTracker.Shared.Utilities;
using QuiltTracker.Shared.ViewModel;
using QuiltTracker.Shared.ViewModel.Customer;
using QuiltTracker.Shared.ViewModel.Order;
using QuitTracker.Service.IServices;
using System.Net;

namespace QuitTracker.Service.Services
{
    public class OrderService : IOrderService
    {
        private readonly QTDBContext _dbContext;
        private readonly IMapper _mapper;
        private readonly BaseViewModel _baseViewModel;
        private readonly IParameterValidatorService _parameterValidator;

        public OrderService(QTDBContext dbContext, IMapper mapper, BaseViewModel baseViewModel, IParameterValidatorService parameterValidator)
        {
            _dbContext = dbContext;
            _mapper = mapper;
            _baseViewModel = baseViewModel;
            _parameterValidator = parameterValidator;
        }

        public async Task<IEnumerable<Order>> GetCustomerOrdersAsync(int customerId)
        {
            try
            {
                if (customerId > 0)
                {
                    List<int> custIds = new List<int>() { customerId };
                    if (!_parameterValidator.ValidateParameters(cusIds: custIds))
                    {
                        return null;
                    }
                }
                var orders = await _dbContext.Orders.Where(o => o.CustomerId == customerId && !o.isDeleted).OrderBy(o => o.OrderStatusId).ThenByDescending(o => o.OrderDate).ThenByDescending(o => o.CreatedDate).ToListAsync();
                _baseViewModel.ChangeState(BaseViewModel.SuccessMessage, HttpStatusCode.OK);
                return orders;
            }
            catch (Exception ex)
            {
                _baseViewModel.ChangeState(BaseViewModel.ErrorMessage, HttpStatusCode.InternalServerError);
                _baseViewModel.Exception = BaseViewModel.MapException(ex);
                return null;
            }
        }

        public async Task<BaseViewModel> GetCustomerGroupOrdersAsync(int custGroupId, OrdersPagingParameters parameters)
        {
            try
            {
                List<int> customerIds = new();
                List<int> custGroupIds = new() { custGroupId };
                CustGroup custGroup=null;
                if (custGroupId > 0)
                {
                    if (!_parameterValidator.ValidateParameters(custGroupIds: custGroupIds))
                    {
                        return null;
                    }
                    custGroup = _dbContext.CustGroups.FirstOrDefault(c => c.Id == custGroupId);
                    customerIds = _dbContext.CustomerGroupMappings.Where(c => c.CustGroupId == custGroupId).Select(c => c.CustomerId).ToList();
                }
                var orders = _dbContext.Orders.Include(m=>m.OrderInfo).ThenInclude(m=>m.PartNumber).ThenInclude(m=>m.QuiltType).Where(o => customerIds.Contains(o.CustomerId) && !o.isDeleted).OrderBy(o => o.OrderStatusId).ThenByDescending(o => o.OrderDate).ThenByDescending(o => o.CreatedDate);

                //var custGroup = await _customerService.GetCustGroup(custGroupId);
                var pagedList = PagedList<Order>.ToPagedQueryable(orders, parameters.PageNumber, parameters.PageSize);
                var orderModels =await MapOrderQuiltTypeBreakDown(pagedList.ToList());
                var data = new
                {
                    TotalCount = pagedList.TotalCount,
                    PageNumber = pagedList.PageNumber,
                    PageSize = pagedList.PageSize,
                    TotalPages = pagedList.TotalPages,
                    HasPrevious = pagedList.HasPrevious,
                    HasNext = pagedList.HasNext,
                    CustomerGroupId = (custGroup != null) ? custGroup.Id : 0,
                    CustomerName = (custGroup != null) ? custGroup.Name : "",
                    CustomerNumber = (custGroup != null) ? custGroup.CustomerNumber : "",
                    Orders = orderModels
                };
                _baseViewModel.ChangeState(BaseViewModel.SuccessMessage, HttpStatusCode.OK,0, data);
                return _baseViewModel;
            }
            catch (Exception ex)
            {
                _baseViewModel.ChangeState(BaseViewModel.ErrorMessage, HttpStatusCode.InternalServerError);
                _baseViewModel.Exception = BaseViewModel.MapException(ex);
                return null;
            }
        }

        public async Task<Order> GetOrderByIdAsync(int orderId)
        {
            try
            {
                var order = await _dbContext.Orders.Include(m => m.OrderInfo).ThenInclude(m=>m.PartNumber).ThenInclude(m=>m.QuiltType).Include(m => m.ThirdPartyBillingDetails).
                    FirstOrDefaultAsync(o => o.Id == orderId && !o.isDeleted);
                if (order == null)
                {
                    _baseViewModel.ChangeState("Order not found.", HttpStatusCode.BadRequest, id: orderId);
                    return null;
                }

                if (order.CustomerId > 0)
                {
                    List<int> customerIdsForCustGroup = _dbContext.CustomerGroupMappings.Where(c => c.CustomerId == order.CustomerId).Select(c => c.CustGroupId).ToList();
                    if (!_parameterValidator.ValidateParameters(custGroupIds: customerIdsForCustGroup))
                    {
                        return null;
                    }
                }

                _baseViewModel.ChangeState(BaseViewModel.SuccessMessage, HttpStatusCode.OK, id: orderId);
                return order;
            }
            catch (Exception ex)
            {
                _baseViewModel.ChangeState(BaseViewModel.ErrorMessage, HttpStatusCode.InternalServerError);
                _baseViewModel.Exception = BaseViewModel.MapException(ex);
                return null;
            }
        }


        public async Task<Order> AddOrderAsync(int customerGroupId, AddOrderViewModel model)
        {
            try
            {
                int customerId = 0;
                if (customerGroupId > 0)
                {
                    List<int> custGroupIds = new List<int> { customerGroupId };
                    if (!_parameterValidator.ValidateParameters(custGroupIds: custGroupIds))
                    {
                        return null;
                    }
                    var customerForCustGroup = _dbContext.CustomerGroupMappings.FirstOrDefault(c => c.CustGroupId == customerGroupId && c.CustGroup != null && c.CustGroup.IsCustom);
                    if (customerForCustGroup != null)
                    {
                        customerId = customerForCustGroup.CustomerId;
                    }
                }
                var existingCustomer = await _dbContext.Customers.FirstOrDefaultAsync(c => c.Id == customerId && !c.isDeleted);
                if (existingCustomer != null)
                {
                    if (model.Id <= 0)
                    {

                        if (await _dbContext.Orders.AnyAsync(o => o.OrderNumber.ToLower() == model.OrderNumber.ToLower() && !(o.isDeleted)))
                        {
                            _baseViewModel.ChangeState("An order with that number already exists. Try again with a different order number.", HttpStatusCode.BadRequest, id: model.Id);
                            return null;
                        }
                        if (model.OrderStatusId != (int)OrderStatusEnum.Open)
                        {
                            _baseViewModel.ChangeState("You can create the order with Open Status only.", HttpStatusCode.BadRequest);
                            return null;
                        }
                        //if (model.OrderTypeId == (int)OrderTypeEnum.Leased && model.OrderStatusId != (int)OrderStatusEnum.Closed)
                        //{
                        //    var leasedOrder = await _dbContext.Orders.FirstOrDefaultAsync(o => o.CustomerId == customerId && !o.isDeleted && (o.OrderTypeId == 1 && o.OrderStatusId != 4));
                        //    if (leasedOrder != null)
                        //    {
                        //        _baseViewModel.ChangeState("You can't create another leased order because an active one already exists.", HttpStatusCode.BadRequest);
                        //        return null;
                        //    }
                        //}
                        foreach (var orderInfo in model.OrderInfo)
                        {
                            orderInfo.QuiltsRemaining = orderInfo.QuiltsAdded;
                        }
                        var addedOrder = _mapper.Map<Order>(model);
                        var addedThirdPartyDetails = addedOrder.ThirdPartyBillingDetails;
                        if (model.ThirdPartyBillingDetails != null)
                        {
                            if (await _dbContext.Cities.AnyAsync(c => c.Name.ToLower() == model.ThirdPartyBillingDetails.CityName.ToLower() && c.StateId == model.ThirdPartyBillingDetails.StateId))
                                addedThirdPartyDetails.City = await _dbContext.Cities.FirstOrDefaultAsync(c => c.Name.ToLower() == model.ThirdPartyBillingDetails.CityName.ToLower() && c.StateId == model.ThirdPartyBillingDetails.StateId);
                            else
                            {
                                if (await _dbContext.States.FirstOrDefaultAsync(s => s.Id == model.ThirdPartyBillingDetails.StateId) == null)
                                {
                                    addedThirdPartyDetails.City = new City() { Name = model.ThirdPartyBillingDetails.CityName, StateId = null };
                                }
                                else
                                {
                                    addedThirdPartyDetails.City = new City() { Name = model.ThirdPartyBillingDetails.CityName, StateId = model.ThirdPartyBillingDetails.StateId };
                                }
                            }
                        }

                        addedOrder.TotalQuilts = (addedOrder.OrderInfo != null) ? addedOrder.OrderInfo.Sum(i => i.QuiltsAdded) : 0;
                        existingCustomer.Orders.Add(addedOrder);

                        var added = await _dbContext.SaveChangesAsync();
                        if (added > 0)
                            _baseViewModel.ChangeState("Order added successfully.", HttpStatusCode.OK);

                        return addedOrder;
                    }

                    var existingOrder = await GetOrderByIdAsync(model.Id);
                    if (existingOrder != null)
                    {
                        if (await _dbContext.Orders.AnyAsync(o => o.OrderNumber.ToLower() == model.OrderNumber.ToLower() && (o.Id != existingOrder.Id) && !(o.isDeleted)))
                        {
                            _baseViewModel.ChangeState("An order with that number already exists. Try again with a different order number.", HttpStatusCode.BadRequest, id: model.Id);
                            return null;
                        }
                        existingOrder.OrderNumber = model.OrderNumber;
                        //if (model.OrderTypeId == 1 && model.OrderStatusId != 4)
                        //{
                        //    var leasedOrder = await _dbContext.Orders.FirstOrDefaultAsync(o => o.CustomerId == customerId && !o.isDeleted && (o.OrderTypeId == 1 && o.OrderStatusId != 4));
                        //    if (leasedOrder != null && (existingOrder.OrderTypeId != 1))
                        //    {
                        //        _baseViewModel.ChangeState("You can't create another leased order because an active one already exists.", HttpStatusCode.BadRequest);
                        //        return null;
                        //    }
                        //}
                        if (model.OrderStatusId == (int)OrderStatusEnum.Closed)
                        {
                            if (_dbContext.QuiltMappings.Where(q => q.Order.Id == existingOrder.Id && (q.QuiltStatusId == (int)InventoryStatusEnum.Shipped || q.QuiltStatusId == (int)InventoryStatusEnum.ReadyToShip) && !q.isDeleted && q.Active).Count() > 0)
                            {
                                _baseViewModel.ChangeState("You can't close this order as there are some active quilts.", HttpStatusCode.BadRequest);
                                return null;
                            }

                        }
                        if (existingOrder.OrderStatusId == (int)OrderStatusEnum.Closed)
                        {
                            _baseViewModel.ChangeState("You can't modify a closed order.", HttpStatusCode.BadRequest);
                            return null;
                        }
                        existingOrder.OrderTypeId = model.OrderTypeId;
                        //existingOrder.OrderStatusId = model.OrderStatusId;
                        existingOrder.OrderDate = model.OrderDate;

                        // update order info                    
                        foreach (var orderInfo in model.OrderInfo)
                        {
                            var partNumber = _dbContext.InventoryMappings.FirstOrDefault(i => i.Id == orderInfo.PartNumberId && !i.isDeleted);
                            if (orderInfo.Id <= 0)
                            {
                                existingOrder.OrderInfo.Add(new OrderInfo()
                                {
                                    QuiltsAdded = orderInfo.QuiltsAdded,
                                    QuiltsRemaining = orderInfo.QuiltsAdded,
                                    AddedOn = orderInfo.AddedOn,
                                    QuiltTypeId = orderInfo.QuiltTypeId,
                                    PartNumber = partNumber,
                                    PartNumberId = partNumber.Id
                                });
                            }
                        }

                        // update third party details
                        var existingThirdPartyDetails = existingOrder.ThirdPartyBillingDetails;

                        if (model.ThirdPartyBillingDetails != null)
                        {
                            if (existingThirdPartyDetails != null)
                            {
                                existingThirdPartyDetails.Name = model.ThirdPartyBillingDetails.Name;
                                existingThirdPartyDetails.Address = model.ThirdPartyBillingDetails.Address;
                                existingThirdPartyDetails.Zip = model.ThirdPartyBillingDetails.Zip;
                                if (await _dbContext.Cities.AnyAsync(c => c.Name.ToLower() == model.ThirdPartyBillingDetails.CityName.ToLower() && c.StateId == model.ThirdPartyBillingDetails.StateId))
                                    existingThirdPartyDetails.City = await _dbContext.Cities.FirstOrDefaultAsync(c => c.Name.ToLower() == model.ThirdPartyBillingDetails.CityName.ToLower() && c.StateId == model.ThirdPartyBillingDetails.StateId);
                                else
                                {
                                    if (await _dbContext.States.FirstOrDefaultAsync(s => s.Id == model.ThirdPartyBillingDetails.StateId) == null)
                                    {
                                        existingThirdPartyDetails.City = new City() { Name = model.ThirdPartyBillingDetails.CityName, StateId = null };
                                    }
                                    else
                                    {
                                        existingThirdPartyDetails.City = new City() { Name = model.ThirdPartyBillingDetails.CityName, StateId = model.ThirdPartyBillingDetails.StateId };
                                    }
                                }
                            }
                            else
                            {
                                var thirdPartyDetails = _mapper.Map<ThirdPartyBilling>(model.ThirdPartyBillingDetails);
                                if (await _dbContext.Cities.AnyAsync(c => c.Name.ToLower() == model.ThirdPartyBillingDetails.CityName.ToLower() && c.StateId == model.ThirdPartyBillingDetails.StateId))
                                    thirdPartyDetails.City = await _dbContext.Cities.FirstOrDefaultAsync(c => c.Name.ToLower() == model.ThirdPartyBillingDetails.CityName.ToLower() && c.StateId == model.ThirdPartyBillingDetails.StateId);
                                else
                                {
                                    if (await _dbContext.States.FirstOrDefaultAsync(s => s.Id == model.ThirdPartyBillingDetails.StateId) == null)
                                    {
                                        thirdPartyDetails.City = new City() { Name = model.ThirdPartyBillingDetails.CityName, StateId = null };
                                    }
                                    else
                                    {
                                        thirdPartyDetails.City = new City() { Name = model.ThirdPartyBillingDetails.CityName, StateId = model.ThirdPartyBillingDetails.StateId };
                                    }
                                }

                                existingOrder.ThirdPartyBillingDetails = thirdPartyDetails;
                            }
                        }

                        // update total quilts                                                                    
                        existingOrder.TotalQuilts = existingOrder.OrderInfo.Sum(i => i.QuiltsAdded);
                        var shippedQuilts = _dbContext.QuiltMappings.Where(q => q.Order.Id == existingOrder.Id && q.QuiltStatusId < (int)InventoryStatusEnum.ReadyToShip && !q.isDeleted && q.Active).Count();
                        if (shippedQuilts == existingOrder.TotalQuilts)
                        {
                            existingOrder.OrderStatusId = (int)OrderStatusEnum.Active;
                            existingOrder.OrderStatus = _dbContext.OrderStatus.FirstOrDefault(o => o.Id == (int)OrderStatusEnum.Active);
                        }
                        else if (shippedQuilts > 0)
                        {
                            existingOrder.OrderStatusId = (int)OrderStatusEnum.PartiallyShipped;
                            existingOrder.OrderStatus = _dbContext.OrderStatus.FirstOrDefault(o => o.Id == (int)OrderStatusEnum.PartiallyShipped);
                        }
                        var saved = await _dbContext.SaveChangesAsync();
                        if (saved > 0)
                            _baseViewModel.ChangeState("Order details updated successfully.", HttpStatusCode.OK);
                        else
                            _baseViewModel.ChangeState("No changes made to order details.", HttpStatusCode.NotModified);
                    }
                    return existingOrder;
                }

                _baseViewModel.ChangeState("Customer not found.", HttpStatusCode.BadRequest);
                return null;
            }
            catch (Exception ex)
            {
                _baseViewModel.ChangeState(BaseViewModel.ErrorMessage, HttpStatusCode.InternalServerError);
                _baseViewModel.Exception = BaseViewModel.MapException(ex);
                return null;
            }
        }

        public async Task<IEnumerable<Order>> GetOpenOrdersByCustomerIdAsync(int customerGroupId)
        {
            try
            {
                List<int> customerIdsForCustGroup = new();
                List<int> custGroupIds = new() { customerGroupId };
                if (customerGroupId > 0)
                {
                    if (!_parameterValidator.ValidateParameters(custGroupIds: custGroupIds))
                    {
                        return null;
                    }
                    customerIdsForCustGroup = _dbContext.CustomerGroupMappings.Where(c => c.CustGroupId == customerGroupId && c.CustGroup.IsCustom).Select(c => c.CustomerId).ToList();
                }
                var orders = await _dbContext.Orders.Include(m => m.OrderInfo).Where(o => customerIdsForCustGroup.Contains(o.CustomerId) 
                //&& o.OrderStatusId != 4 
                && !o.isDeleted && o.IsSaleOrder != true).OrderBy(m => m.OrderNumber).ToListAsync();

                _baseViewModel.ChangeState(BaseViewModel.SuccessMessage, HttpStatusCode.OK);

                return orders;
            }
            catch (Exception ex)
            {
                _baseViewModel.ChangeState(BaseViewModel.ErrorMessage, HttpStatusCode.InternalServerError);
                _baseViewModel.Exception = BaseViewModel.MapException(ex);
                return null;
            }
        }

        public async Task<OrderQuiltTypeCount> GetOpenOrdersQuiltCountByOrderId(int orderId)
        {
            try
            {
                OrderQuiltTypeCount model = new();
                var quiltTypeCounts = _dbContext.OrderInfo.Where(o => o.OrderId == orderId).GroupBy(o => o.PartNumber.PartNumber).Select(o => new { TotalQuiltsOrdered = o.Sum(o => o.QuiltsAdded), QuiltsRemaining = o.Sum(o => o.QuiltsRemaining), PartNumber = o.Key }).ToList();
                IList<QuiltTypeCountViewModel> quiltTypeCountViewModels = new List<QuiltTypeCountViewModel>();
                foreach (var typeCount in quiltTypeCounts)
                {
                    var quiltType = _dbContext.InventoryMappings.FirstOrDefault(q => q.PartNumber == typeCount.PartNumber).QuiltType;
                    var quiltTypeName = quiltType?.Type;
                    QuiltTypeCountViewModel quiltTypeCountViewModel = new QuiltTypeCountViewModel() { QuiltTypeId = quiltType.Id, QuiltType = quiltTypeName, TotalQuiltsOrdered = typeCount.TotalQuiltsOrdered, QuiltsRemaining = typeCount.QuiltsRemaining, PartNumber = typeCount.PartNumber };
                    quiltTypeCountViewModels.Add(quiltTypeCountViewModel);
                }
                model.QuiltTypeCount = quiltTypeCountViewModels;
                var order = _dbContext.Orders.FirstOrDefault(o => o.Id == orderId);
                if (order != null && order.ShipTo != null)
                {
                    model.ShipTo = _mapper.Map<LocationViewModel>(order.ShipTo);
                }
                List<int> custIds = new List<int> { order.CustomerId };
                if (!_parameterValidator.ValidateParameters(cusIds: custIds))
                {
                    return null;
                }
                _baseViewModel.ChangeState(BaseViewModel.SuccessMessage, HttpStatusCode.OK);

                return model;
            }
            catch (Exception ex)
            {
                _baseViewModel.ChangeState(BaseViewModel.ErrorMessage, HttpStatusCode.InternalServerError);
                _baseViewModel.Exception = BaseViewModel.MapException(ex);
                return null;
            }
        }

        public async Task<IEnumerable<OrderViewModel>> MapOrderQuiltTypeBreakDown(IEnumerable<Order> orders)
        {
            try
            {
                var quiltTypes= _dbContext.QuiltTypes.ToList();
                IList<OrderViewModel> orderModels = new List<OrderViewModel>();
                foreach (var order in orders)
                {
                    var orderModel = _mapper.Map<OrderViewModel>(order);
                    if (order.OrderInfo != null)
                    {
                        var quiltTypeCounts = order.OrderInfo.GroupBy(o => o.PartNumber.QuiltType).Select(o => new { QuiltType = o.Key, TotalQuiltsOrdered = o.Sum(o => o.QuiltsAdded), QuiltsRemaining = o.Sum(o => o.QuiltsRemaining) }).ToList();
                        foreach (var typeCount in quiltTypeCounts)
                        {
                            //var quiltType = _dbContext.QuiltTypes.FirstOrDefault(q => q.Id == typeCount.QuiltTypeId);
                            //var quiltTypeName = quiltType?.Type;
                            orderModel.QuiltTypesBreakDown += typeCount.QuiltType.Type + "(" + typeCount.TotalQuiltsOrdered + "), ";
                        }
                    }
                    if (orderModel.QuiltTypesBreakDown != null)
                        orderModel.QuiltTypesBreakDown = orderModel.QuiltTypesBreakDown.Remove(orderModel.QuiltTypesBreakDown.Length - 2);
                    orderModel.ActiveQuilts = _dbContext.QuiltLocations.Where(q => q.Order.Id == order.Id && (q.QuiltStatusId < 3) && !q.isDeleted && q.Active).Count();
                    orderModels.Add(orderModel);
                }
                return orderModels;
            }
            catch (Exception ex)
            {
                _baseViewModel.ChangeState(BaseViewModel.ErrorMessage, HttpStatusCode.InternalServerError);
                _baseViewModel.Exception = BaseViewModel.MapException(ex);
                return null;
            }
        }

        public async Task<Order> CloseOrder(int orderId)
        {
            try
            {
                var order = await _dbContext.Orders.Include(m=>m.OrderInfo).ThenInclude(m=>m.PartNumber).ThenInclude(m=>m.QuiltType).FirstOrDefaultAsync(o => o.Id == orderId && !o.isDeleted);
                if (order == null)
                {
                    _baseViewModel.ChangeState("Order not found.", HttpStatusCode.BadRequest, id: orderId);
                    return null;
                }
                List<int> custIds = new List<int> { order.CustomerId };
                if (!_parameterValidator.ValidateParameters(cusIds: custIds))
                {
                    return null;
                }
                int activeQuilts = _dbContext.QuiltMappings.Where(q => q.Order.Id == order.Id && (q.QuiltStatusId < 3) && !q.isDeleted && q.Active).Count();
                if (activeQuilts > 0)
                {
                    _baseViewModel.ChangeState("This order cannot be closed.", HttpStatusCode.BadRequest, id: orderId);
                    return null;
                }
                var quiltMappings = _dbContext.QuiltMappings.Where(q => q.Order.Id == order.Id).ToList();
                foreach (var mapping in quiltMappings)
                {
                    mapping.Active = false;
                    mapping.isDeleted = true;
                    if (mapping.Quilt.QuiltStatus.Id <= 3)
                    {
                        mapping.Quilt.QuiltStatusId = 4;
                        mapping.Quilt.QuiltStatus = await _dbContext.QuiltStatuses.FirstOrDefaultAsync(s => s.Id == 4);
                        _dbContext.QuiltHistory.Add(new QuiltHistory() { Quilt = mapping.Quilt, QuiltActionId = (int)QuiltActionEnum.StatusChangedTo, QuiltStatusId = 4, Reference = $"{(int)InventoryStatusEnum.OnHand}" });
                    }
                    mapping.Quilt.AssignedToCustomer = false;
                }
                var quiltLocations = _dbContext.QuiltLocations.Where(q => q.Order.Id == order.Id).ToList();
                foreach (var quiltLocation in quiltLocations)
                {
                    quiltLocation.Active = false;
                    quiltLocation.isDeleted = true;
                    if (quiltLocation.Quilt.QuiltStatus.Id <= 3)
                    {
                        quiltLocation.Quilt.QuiltStatusId = 4;
                        quiltLocation.Quilt.QuiltStatus = await _dbContext.QuiltStatuses.FirstOrDefaultAsync(s => s.Id == 4);
                        _dbContext.QuiltHistory.Add(new QuiltHistory() { Quilt = quiltLocation.Quilt, QuiltActionId = (int)QuiltActionEnum.StatusChangedTo, QuiltStatusId = 4, Reference = $"{(int)InventoryStatusEnum.OnHand}" });
                    }
                    quiltLocation.Quilt.AssignedToCustomer = false;
                }
                order.OrderStatus = _dbContext.OrderStatus.FirstOrDefault(o => o.Id == 4);
                order.OrderStatusId = 4;
                _dbContext.SaveChanges();
                _baseViewModel.ChangeState("Order Closed Successfully.", HttpStatusCode.OK, id: orderId);
                return order;
            }
            catch (Exception ex)
            {
                _baseViewModel.ChangeState(BaseViewModel.ErrorMessage, HttpStatusCode.InternalServerError);
                _baseViewModel.Exception = BaseViewModel.MapException(ex);
                return null;
            }
        }
    }
}