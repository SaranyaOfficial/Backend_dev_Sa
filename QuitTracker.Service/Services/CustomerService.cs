using AutoMapper;
using Microsoft.EntityFrameworkCore;
using QuiltTracker.Data;
using QuiltTracker.Data.Model;
using QuiltTracker.Data.Model.Customer;
using QuiltTracker.Shared.Utilities;
using QuiltTracker.Shared.ViewModel;
using QuiltTracker.Shared.ViewModel.Customer;
using QuiltTracker.Shared.ViewModel.Inventory;
using QuitTracker.Service.Helpers;
using QuitTracker.Service.IServices;
using System.Linq;
using System.Net;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace QuitTracker.Service.Services
{
    public class CustomerService : ICustomerService
    {
        private readonly QTDBContext _dbContext;
        private readonly IMapper _mapper;
        private readonly BaseViewModel _baseViewModel;
        private readonly IParameterValidatorService _parameterValidator;

        public CustomerService(QTDBContext dbContext, IMapper mapper, BaseViewModel baseViewModel, IParameterValidatorService parameterValidator)
        {
            this._dbContext = dbContext;
            this._mapper = mapper;
            this._baseViewModel = baseViewModel;
            _parameterValidator = parameterValidator;
        }

        public async Task<List<GenericViewModel>> GetCustomerTypes()
        {
            return _dbContext.CustomerType.Select(x => new GenericViewModel { Id = x.Id, Name = x.Name }).ToList();
        }

        public async Task<List<CustGroupViewModel>> GetCustGroups(PagingParameters parameters)
        {
            var custGroups = _dbContext.CustGroups.Where(c => !c.IsCustom && !c.isDeleted && c.Active).ToList();
            //  Sorting
            switch (parameters.SortByColumn?.ToLower())
            {
                case "name":
                    custGroups = parameters.SortDescendingOrder
                        ? custGroups.OrderByDescending(c => c.Name ?? "").ToList()
                        : custGroups.OrderBy(c => c.Name ?? "").ToList();
                    break;
            }
            var pagedList = PagedList<CustGroup>.ToPagedList(custGroups, parameters.PageNumber, parameters.PageSize);
            List<CustGroupViewModel> custGroupViewModels = new List<CustGroupViewModel>();
            foreach (var custGroup in pagedList)
            {
                CustGroupViewModel custGroupViewModel = new CustGroupViewModel()
                {
                    Id = custGroup.Id,
                    Name = custGroup.Name,
                    CustomerNumber = custGroup.CustomerNumber,
                    PhoneNumber = custGroup.PhoneNumber,
                    Address = (custGroup.City != null && custGroup.City.State != null && custGroup.City.State.Country != null) ?
                    $"{custGroup.City.Name}, {custGroup.City.State.Name}, {custGroup.City.State.Country.Name}" : null,
                    SpecialCustomer = custGroup.SpecialCustomer,
                    CustNum = custGroup.CustNum,
                    IsFreightForwarder = custGroup.IsFreightForwarder,
                    IsCustom = custGroup.IsCustom
                };
                var customers = _dbContext.CustomerGroupMappings.Where(c => c.CustGroupId == custGroup.Id).Select(c => c.Customer).Distinct().ToList();
                var customCustGroups = _dbContext.CustomerGroupMappings.Where(c => customers.Contains(c.Customer) && c.CustGroup != null && c.CustGroup.IsCustom).Select(c => c.CustGroup).Distinct().ToList();
                List<GenericViewModel> genericViewModels = new List<GenericViewModel>();
                foreach (var customCustGroup in customCustGroups)
                {
                    GenericViewModel genericViewModel = new GenericViewModel()
                    {
                        Id = customCustGroup.Id,
                        Name = customCustGroup.Name
                    };
                    genericViewModels.Add(genericViewModel);
                }
                custGroupViewModel.CustomerList = genericViewModels;
                custGroupViewModels.Add(custGroupViewModel);
            }
            
            var data = new
            {
                TotalCount = pagedList.TotalCount,
                PageNumber = pagedList.PageNumber,
                PageSize = pagedList.PageSize,
                TotalPages = pagedList.TotalPages,
                HasPrevious = pagedList.HasPrevious,
                HasNext = pagedList.HasNext,
                CustomerGroups = custGroupViewModels
            };
            _baseViewModel.ChangeState(BaseViewModel.SuccessMessage, HttpStatusCode.OK);
            _baseViewModel.Data = data;
            return custGroupViewModels;
        }

        public async Task<CustGroupViewModel> GetCustGroup(int custGroupId)
        {
            if (custGroupId > 0)
            {
                List<int> custGroupIds = new List<int>() { custGroupId };
                if (!_parameterValidator.ValidateParameters(custGroupIds: custGroupIds))
                {
                    return null;
                }
            }
            var custGroup = _dbContext.CustGroups.FirstOrDefault(c => c.Id == custGroupId);
            if (custGroup == null)
            {
                _baseViewModel.ChangeState("Customer Group not found.", HttpStatusCode.BadRequest);
                return new CustGroupViewModel();
            }
            CustGroupViewModel custGroupViewModel = new CustGroupViewModel()
            {
                Id = custGroup.Id,
                Name = custGroup.Name,
                CustomerNumber = custGroup.CustomerNumber,
                PhoneNumber = custGroup.PhoneNumber,
                SpecialCustomer = custGroup.SpecialCustomer,
                CustNum = custGroup.CustNum,
                IsFreightForwarder = custGroup.IsFreightForwarder,
                IsCustom = custGroup.IsCustom
            };
            var customers = _dbContext.CustomerGroupMappings.Where(c => c.CustGroupId == custGroupId).Select(c => c.Customer).ToList();
            List<GenericViewModel> genericViewModels = new List<GenericViewModel>();
            foreach (var customer in customers)
            {
                GenericViewModel genericViewModel = new GenericViewModel()
                {
                    Id = customer.Id,
                    Name = customer.Name
                };
                genericViewModels.Add(genericViewModel);
            }
            custGroupViewModel.CustomerList = genericViewModels;
            _baseViewModel.ChangeState(BaseViewModel.SuccessMessage, HttpStatusCode.OK);
            _baseViewModel.Data = custGroupViewModel;
            return custGroupViewModel;
        }

        public async Task<IQueryable<Customer>> GetCustomersAsync(string searchBy, int companyId = 0, int? custGroupId = 0, bool isConsigned = false)
        {
            try
            {
                List<int> customerIdsForCustGroup = new List<int>();
                if (custGroupId > 0)
                {
                    customerIdsForCustGroup = _dbContext.CustomerGroupMappings.Where(c => c.CustGroupId == custGroupId).Select(c => c.CustomerId).ToList();
                }
                var consignedCustomers = _dbContext.ConsignedCustomer.Where(c => c.Active && !c.isDeleted).Select(c => c.CustomerId).ToList();
                var customers = _dbContext.Customers.Where(c => c.Active
                                                                      && !c.isDeleted
                                                                      && c.Active
                                                                      && (isConsigned ? consignedCustomers.Contains(c.Id) : true)
                                                                      && (companyId == 0 || c.Company.Id == companyId)
                                                                      && (custGroupId == 0 || customerIdsForCustGroup.Contains(c.Id))
                                      && (c.CustomerNumber.ToLower().Contains(searchBy) || c.Name.ToLower().Contains(searchBy)
                                                                          )
                                                                          ).AsQueryable();
                _baseViewModel.ChangeState(BaseViewModel.SuccessMessage, HttpStatusCode.OK);
                return customers;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Message: {ex.Message}\nSource: {ex.Source}");
                _baseViewModel.ChangeState(BaseViewModel.ErrorMessage, HttpStatusCode.InternalServerError);
                _baseViewModel.Exception = BaseViewModel.MapException(ex);
                return null;
            }
        }

        public async Task<Customer> GetCustomerByIdAsync(int id)
        {
            try
            {
                List<int> custIds = new List<int>() { id };
                if (!_parameterValidator.ValidateParameters(cusIds: custIds))
                {
                    return null;
                }
                var customer = await _dbContext.Customers.FirstOrDefaultAsync(c => c.Id == id && c.Active && !c.isDeleted);
                if (customer == null)
                    _baseViewModel.ChangeState("Customer not found.", HttpStatusCode.BadRequest, id: id);
                else
                    _baseViewModel.ChangeState(BaseViewModel.SuccessMessage, HttpStatusCode.OK, id: id);

                return customer;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Message: {ex.Message}\nSource: {ex.Source}");
                _baseViewModel.ChangeState(BaseViewModel.ErrorMessage, HttpStatusCode.InternalServerError);
                _baseViewModel.Exception = BaseViewModel.MapException(ex);
                return null;
            }
        }
        public async Task<IEnumerable<GenericViewModel>> GetCustomersByCompanyId(int companyId, bool? isConsignedOnly, int? custGroupId = 0)
        {
            List<Customer> cust = new();
            List<int> customerIdsForCustGroup = new List<int>();
            if (custGroupId > 0)
            {
                customerIdsForCustGroup = _dbContext.CustomerGroupMappings.Where(c => c.CustGroupId == custGroupId).Select(c => c.CustomerId).ToList();
            }
            if (companyId > 0)
            {
                List<int> regionIds = new List<int>() { companyId };
                if (!_parameterValidator.ValidateParameters(regIds: regionIds))
                {
                    return null;
                }
            }
            var customers = await _dbContext.Customers.Where(m => m.Company.Id == companyId && (custGroupId == 0 || customerIdsForCustGroup.Contains(m.Id)) && m.Active && !m.isDeleted).OrderBy(m => m.Name).ToListAsync();
            if (isConsignedOnly == null)
            {
                cust = customers;
            }
            else
            {
                foreach (var customer in customers)
                {
                    bool result = IsConsignedCustomers(customer.Id, isConsignedOnly);// (int)LocationTypeEnum.ConsignedLocation);//(int)LocationTypeEnum.ConsignedLocation//(int)LocationTypeEnum.CustomerLocation);//(int)LocationTypeEnum.CustomerLocation
                    if (result)
                    {
                        cust.Add(customer);
                    }
                }
            }
            var customerData = cust.Select(s => new GenericViewModel()
            {
                Id = s.Id,
                Name = s.Name
            });
            _baseViewModel.ChangeState(BaseViewModel.SuccessMessage, HttpStatusCode.OK);
            return customerData;
        }

        private bool IsConsignedCustomers(int customerId, bool? isConsignedOnly)
        {
            var location = _dbContext.Locations.Where(m => m.CustomerId == customerId && (isConsignedOnly == true ? m.IsConsigned : !m.IsConsigned) && m.Active && !m.isDeleted).ToList();
            if (location.Any())
            {
                return true;
            }
            return false;
        }

        public async Task<Customer> AddCustomerAsync(AddCustomerViewModel model)
        {
            try
            {
                if (model.Id <= 0)
                {
                    var customerModel = _mapper.Map<Customer>(model);

                    if (await _dbContext.Customers.AnyAsync(c => c.CustomerNumber.ToLower() == model.CustomerNumber.ToLower() && !(c.isDeleted)))
                    {
                        _baseViewModel.ChangeState("A customer with that number already exists.Try again with a different customer number.", HttpStatusCode.BadRequest, id: customerModel.Id);
                        return null;
                    }

                    if (await _dbContext.Cities.AnyAsync(c => c.Name.ToLower() == model.CityName.ToLower() && c.StateId == model.StateId))
                        customerModel.City = await _dbContext.Cities.FirstOrDefaultAsync(c => c.Name.ToLower() == model.CityName.ToLower() && c.StateId == model.StateId);
                    else
                    {
                        if (await _dbContext.States.FirstOrDefaultAsync(s => s.Id == model.StateId) == null)
                        {
                            customerModel.City = new City() { Name = model.CityName, StateId = null };
                        }
                        else
                        {
                            customerModel.City = new City() { Name = model.CityName, StateId = model.StateId };
                        }
                    }
                    CustGroup newCustGroup = new CustGroup()
                    {
                        Name = customerModel.Name,
                        CustomerNumber = customerModel.CustomerNumber,
                        PhoneNumber = customerModel.PhoneNumber,
                        SpecialCustomer = customerModel.SpecialCustomer,
                        CustNum = customerModel.CustNum,
                        City = customerModel.City,
                        Country = customerModel.Country,
                        CustomerType = customerModel.CustomerType,
                        CustomerTypeId = customerModel.CustomerTypeId,
                        IsFreightForwarder = customerModel.IsFreightForwarder,
                        IsCustom = true,
                        isDeleted = false,
                        Active = true,
                        Message = "",
                        IsProtectedShipment = customerModel.IsProtectedShipment
                    };
                    _dbContext.CustGroups.Add(newCustGroup);


                    //if (!PhoneNumberUtils.IsValidPhoneNumber(model.PhoneNumber, model.CountryId))
                    //{
                    //    _baseViewModel.ChangeState("Invalid phone number format for Country selected", HttpStatusCode.BadRequest, id: customerModel.Id);
                    //    return null;
                    //}

                    // var customerOrder = _mapper.Map<Order>(model.OrderDetails);
                    // customerOrder.OrderType = await _dbContext.OrderType.FindAsync(model.OrderDetails.OrderTypeId);
                    // customerOrder.OrderStatus = await _dbContext.OrderStatus.FindAsync(model.OrderDetails.OrderStatusId);
                    // customerOrder.OrderInfo = _mapper.Map<List<OrderInfo>>(model.QuiltsAddedDetails);
                    // customerModel.Orders = new List<Order>() { customerOrder };

                    // var thirdPartyBilling = _mapper.Map<ThirdPartyBilling>(model.ThirdPartyBillingDetails);
                    // if (await _dbContext.Cities.AnyAsync(c => c.Name.ToLower() == model.ThirdPartyBillingDetails.City.ToLower()))
                    //     thirdPartyBilling.City = await _dbContext.Cities.FirstOrDefaultAsync(c => c.Name.ToLower() == model.ThirdPartyBillingDetails.City.ToLower());
                    // else
                    //     thirdPartyBilling.City = new City() { Name = model.ThirdPartyBillingDetails.City
                    //         ,
                    //         StateId = model.ThirdPartyBillingDetails.StateId
                    //     };

                    // customerModel.ThirdPartyBillingDetails = thirdPartyBilling;
                    customerModel.CustomerId = "";//getting exception because of null
                    customerModel.GroupCode = "";//getting exception because of null
                    customerModel.Company = _dbContext.Company.FirstOrDefault(c => c.Name.ToLower() == "qsales");
                    await _dbContext.Customers.AddAsync(customerModel);
                    await _dbContext.SaveChangesAsync();
                    customerModel.CustGroupId = newCustGroup.Id;
                    CustomerGroupMappings newCustomerGroupMappings = new CustomerGroupMappings()
                    {
                        Customer = customerModel,
                        CustomerId = customerModel.Id,
                        CustGroup = newCustGroup,
                        CustGroupId = newCustGroup.Id
                    };
                    _dbContext.CustomerGroupMappings.Add(newCustomerGroupMappings);
                    var saved = await _dbContext.SaveChangesAsync();
                    if (saved > 0)
                        _baseViewModel.ChangeState("Customer added successfully.", HttpStatusCode.Created, id: customerModel.Id);

                    return customerModel;
                }

                Customer updatedCustomer = null;
                var custGroup = _dbContext.CustGroups.FirstOrDefault(m => m.Id == model.Id);
                if (custGroup == null)
                {
                    _baseViewModel.ChangeState("Customer not found.", HttpStatusCode.BadRequest);
                }
                else
                {
                    custGroup.PhoneNumber = model.PhoneNumber;
                    custGroup.SpecialCustomer = model.SpecialCustomer;
                    custGroup.EOL = model.EOL;
                    custGroup.Message = model.Message;
                    //custGroup.AllowReverse = model.AllowReverse;
                    custGroup.CustomerTypeId = model.CustomerTypeId;
                    custGroup.IsProtectedShipment = model.IsProtectedShipment;
                    updatedCustomer = _dbContext.Customers.FirstOrDefault(m => m.CustGroupId == model.Id);
                    if (updatedCustomer != null)
                    {
                        //updatedCustomer.CustomerNumber = model.CustomerNumber;
                        //updatedCustomer.Name = model.Name;
                        updatedCustomer.PhoneNumber = model.PhoneNumber;
                        updatedCustomer.SpecialCustomer = model.SpecialCustomer;
                        updatedCustomer.EOL = model.EOL;
                        updatedCustomer.Message = model.Message;
                        updatedCustomer.AllowReverse = model.AllowReverse;
                        updatedCustomer.CustomerTypeId = model.CustomerTypeId;
                        updatedCustomer.IsProtectedShipment = model.IsProtectedShipment;
                        if (await _dbContext.Cities.AnyAsync(c => c.Name.ToLower() == model.CityName.ToLower() && c.StateId == model.StateId))
                            updatedCustomer.City = await _dbContext.Cities.FirstOrDefaultAsync(c => c.Name.ToLower() == model.CityName.ToLower() && c.StateId == model.StateId);
                        else
                        {
                            if (await _dbContext.States.FirstOrDefaultAsync(s => s.Id == model.StateId) == null)
                            {
                                updatedCustomer.City = new City() { Name = model.CityName, StateId = null };
                            }
                            else
                            {
                                updatedCustomer.City = new City() { Name = model.CityName, StateId = model.StateId };
                            }
                        }
                        //if (!PhoneNumberUtils.IsValidPhoneNumber(model.PhoneNumber, model.CountryId))
                        //{
                        //    _baseViewModel.ChangeState("Invalid phone number format for Country selected.", HttpStatusCode.BadRequest, id: updatedCustomer.Id);
                        //    return null;
                        //}
                        var saved = await _dbContext.SaveChangesAsync();
                        if (saved > 0)
                            _baseViewModel.ChangeState("Customer details updated successfully.", HttpStatusCode.OK, id: updatedCustomer.Id);
                        else
                            _baseViewModel.ChangeState("No changes made to customer details.", HttpStatusCode.NotModified, id: updatedCustomer.Id);
                    }
                    else
                    {
                        _baseViewModel.ChangeState("Customer not found.", HttpStatusCode.BadRequest);
                    }
                }
                return updatedCustomer;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Message: {ex.Message}\nSource: {ex.Source}");
                _baseViewModel.ChangeState(BaseViewModel.ErrorMessage, HttpStatusCode.InternalServerError);
                _baseViewModel.Exception = BaseViewModel.MapException(ex);
                return null;
            }
        }

        public async Task<Customer> DeleteCustomerAsync(int id)
        {
            try
            {
                List<int> custIds = new List<int>() { id };
                if (!_parameterValidator.ValidateParameters(cusIds: custIds))
                {
                    return null;
                }
                var deletedCustomer = await GetCustomerByIdAsync(id);
                if (deletedCustomer == null)
                {
                    _baseViewModel.ChangeState("Customer not found.", HttpStatusCode.BadRequest, id: id);
                    return null;
                }
                deletedCustomer.isDeleted = true;
                if (deletedCustomer.UserMappings != null)
                {
                    var users = deletedCustomer.UserMappings.Select(m => m.User);
                    for (int i = 0; i < users.Count(); i++)
                    {
                        var user = users.ElementAt(i);
                        var distributionLists = _dbContext.DistributionList.Where(x => x.OwnerId == user.Id && !x.isDeleted).ToList();
                        foreach (var list in distributionLists)
                        {
                            list.OwnerId = null;
                        }
                        var distributionListMembers = _dbContext.DistributionListMember.Where(x => x.GroupMemberId == user.Id && !x.isDeleted);
                        foreach (var listMember in distributionListMembers)
                        {
                            listMember.isDeleted = true;
                        }
                        user.isDeleted = true;
                    }
                }
                var locations = await _dbContext.Locations.Where(l => l.CustomerId == deletedCustomer.Id && !l.isDeleted).ToListAsync();
                foreach (var location in locations)
                {
                    location.isDeleted = true;
                    var users = await _dbContext.UserMappings.Where(l => l.LocationId == location.Id).Select(l => l.User).ToListAsync();
                    foreach (var user in users)
                    {
                        var distributionLists = _dbContext.DistributionList.Where(x => x.OwnerId == user.Id && !x.isDeleted).ToList();
                        foreach (var list in distributionLists)
                        {
                            list.OwnerId = null;
                        }
                        var distributionListMembers = _dbContext.DistributionListMember.Where(x => x.GroupMemberId == user.Id && !x.isDeleted);
                        foreach (var listMember in distributionListMembers)
                        {
                            listMember.isDeleted = true;
                        }
                        user.isDeleted = true;
                    }
                }
                var carriers = await _dbContext.Carriers.Where(l => l.CustomerId == deletedCustomer.Id && !l.isDeleted).ToListAsync();
                foreach (var carrier in carriers)
                {
                    carrier.isDeleted = true;
                }
                var deleted = await _dbContext.SaveChangesAsync();
                if (deleted > 0)
                    _baseViewModel.ChangeState("Customer deleted successfully.", HttpStatusCode.OK, id: id);
                else
                    _baseViewModel.ChangeState("Could not delete customer.", HttpStatusCode.InternalServerError, id: id);

                return deletedCustomer;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Message: {ex.Message}\nSource: {ex.Source}");
                _baseViewModel.ChangeState(BaseViewModel.ErrorMessage, HttpStatusCode.InternalServerError);
                _baseViewModel.Exception = BaseViewModel.MapException(ex);
                return null;
            }
        }

        public async Task<CustGroup> AddCustGroupAsync(AddCustGroupViewModel model)
        {
            try
            {
                var customers = _dbContext.CustomerGroupMappings.Where(c => model.CustGroupIds.Contains(c.CustGroupId) && c.Customer != null).Select(c => c.Customer).Distinct().ToList();
                if (model.Id <= 0)
                {
                    CustGroup custGroup = new()
                    {
                        Name = model.CustGroupName,
                        IsCustom = false,
                        CustomerNumber = "",
                        PhoneNumber = "",
                        Message = ""
                    };
                    _dbContext.CustGroups.Add(custGroup);
                    foreach (var customer in customers)
                    {
                        if (customer != null)
                        {
                            CustomerGroupMappings customerGroupMappings = new CustomerGroupMappings()
                            {
                                CustomerId = customer.Id,
                                Customer = customer,
                                CustGroupId = custGroup.Id,
                                CustGroup = custGroup
                            };
                            _dbContext.CustomerGroupMappings.Add(customerGroupMappings);
                        }
                    }
                    var saved = await _dbContext.SaveChangesAsync();
                    if (saved > 0)
                        _baseViewModel.ChangeState("Cust Group added successfully.", HttpStatusCode.Created, id: custGroup.Id);
                    return custGroup;
                }
                else
                {
                    var custGroup = _dbContext.CustGroups.FirstOrDefault(c => c.Id == model.Id);
                    custGroup.Name = model.CustGroupName;
                    var customerGroupMappings = _dbContext.CustomerGroupMappings.Where(c => c.CustGroupId == custGroup.Id && c.CustGroup != null && !c.CustGroup.IsCustom);
                    if (model.CustGroupIds.Count() > 0)
                    {
                        _dbContext.CustomerGroupMappings.RemoveRange(customerGroupMappings);
                    }

                    foreach (var customer in customers)
                    {
                        if (customer != null)
                        {
                            CustomerGroupMappings customerGroupMapping = new CustomerGroupMappings()
                            {
                                CustomerId = customer.Id,
                                Customer = customer,
                                CustGroupId = custGroup.Id,
                                CustGroup = custGroup
                            };
                            _dbContext.CustomerGroupMappings.Add(customerGroupMapping);
                        }
                    }
                    await _dbContext.SaveChangesAsync();
                    _baseViewModel.ChangeState("Cust Group updated successfully.", HttpStatusCode.OK, id: custGroup.Id);
                    return custGroup;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Message: {ex.Message}\nSource: {ex.Source}");
                _baseViewModel.ChangeState(BaseViewModel.ErrorMessage, HttpStatusCode.InternalServerError);
                _baseViewModel.Exception = BaseViewModel.MapException(ex);
                return null;
            }
        }

        public async Task<bool> CustomerExists(int id)
        {
            try
            {
                return await _dbContext.Customers.AnyAsync(c => c.Id == id && !c.isDeleted);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Message: {ex.Message}\nSource: {ex.Source}");
                _baseViewModel.ChangeState(BaseViewModel.ErrorMessage, HttpStatusCode.InternalServerError);
                _baseViewModel.Exception = BaseViewModel.MapException(ex);
                return false;
            }
        }
        public async Task<IEnumerable<Customer>> GetAllCustomers(bool onlyOpenOrdersRequired = false, bool includeArchievedCustomers = false, bool fetchAvailableCustomersForGroup = false, int? custGroupId = 0)
        {
            try
            {
                IQueryable<Customer> customers = null;
                List<int> customerIdsForCustGroup = new();
                if (custGroupId > 0)
                {
                    customerIdsForCustGroup = _dbContext.CustomerGroupMappings.Where(c => c.CustGroupId == custGroupId).Select(c => c.CustomerId).ToList();
                }
                if (onlyOpenOrdersRequired)
                {
                    customers = _dbContext.Customers.Where(c => c.Active && !c.isDeleted && (custGroupId == 0 || customerIdsForCustGroup.Contains(c.Id)) && c.Orders.Any(o => o.OrderStatusId == 1 || o.OrderStatusId == 2)).AsQueryable();
                    //_baseViewModel.ChangeState(BaseViewModel.SuccessMessage, HttpStatusCode.OK);
                    //return customers;
                }
                else
                    customers = _dbContext.Customers.Where(c => !c.isDeleted && (custGroupId == 0 || customerIdsForCustGroup.Contains(c.Id)) && (custGroupId == 0 || customerIdsForCustGroup.Contains(c.Id))).AsQueryable();
                var userMapping = _dbContext.UserMappings.FirstOrDefault(m => m.UserId == User.UserId);
                switch (User.Role)
                {
                    case UserRole.MasterAdmin:
                        break;
                    case UserRole.ConsignmentAdmin:
                        var customerIds = _dbContext.ConsignedCustomer.Where(m => m.Active).Select(m => m.CustomerId).ToArray();
                        customers = customers.Where(m => customerIds.Contains(m.Id));
                        break;
                    case UserRole.ServiceCenterManager:
                        if (userMapping != null)
                            customers = customers.Where(m => m.Company.Id == userMapping.RegionId);
                        break;
                    case UserRole.CustomerAdmin:
                    case UserRole.GlobalCompanyAdmin:
                        if (userMapping != null)
                        {
                            var custIds = _dbContext.CustomerGroupMappings.Where(c => c.CustGroupId == userMapping.CustGroupId).Select(c => c.CustomerId).ToList();
                            customers = customers.Where(m => custIds.Contains(m.Id));
                        }
                        break;
                    default:
                        customers = new List<Customer>().AsQueryable();
                        break;
                }



                if (!includeArchievedCustomers)
                    customers = customers.Where(c => c.Active);
                //if (fetchAvailableCustomersForGroup)
                //    customers = customers.Where(c => c.CustGroupId == null || c.CustGroupId <= 0);

                _baseViewModel.ChangeState(BaseViewModel.SuccessMessage, HttpStatusCode.OK);
                return customers.ToList();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Message: {ex.Message}\nSource: {ex.Source}");
                _baseViewModel.ChangeState(BaseViewModel.ErrorMessage, HttpStatusCode.InternalServerError);
                _baseViewModel.Exception = BaseViewModel.MapException(ex);
                return null;
            }
        }

        public async Task<IEnumerable<Customer>> GetCustomersByCustGroupId(int custGroupId)
        {
            try
            {
                if (custGroupId > 0)
                {
                    List<int> custGroupIds = new List<int>() { custGroupId };
                    if (!_parameterValidator.ValidateParameters(custGroupIds: custGroupIds))
                    {
                        return null;
                    }
                }
                IEnumerable<Customer> customers = await _dbContext.CustomerGroupMappings.Where(c => c.CustGroupId == custGroupId).Select(c => c.Customer).ToListAsync();
                _baseViewModel.ChangeState(BaseViewModel.SuccessMessage, HttpStatusCode.OK);
                return customers;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Message: {ex.Message}\nSource: {ex.Source}");
                _baseViewModel.ChangeState(BaseViewModel.ErrorMessage, HttpStatusCode.InternalServerError);
                _baseViewModel.Exception = BaseViewModel.MapException(ex);
                return null;
            }
        }

        public async Task<List<int>> GetConsignedCustomer()
        {
            try
            {
                var consignedIds = await _dbContext.ConsignedCustomer.Select(s => s.CustomerId).ToListAsync();

                _baseViewModel.ChangeState(BaseViewModel.SuccessMessage, HttpStatusCode.OK);
                return consignedIds;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Message: {ex.Message}\nSource: {ex.Source}");
                _baseViewModel.ChangeState(BaseViewModel.ErrorMessage, HttpStatusCode.InternalServerError);
                return null;
            }
        }
        public async Task<Customer> ArchiveCustomerAsync(int customerGroupId)
        {
            try
            {
                int customerId = 0;
                if (customerGroupId > 0)
                {
                    customerId = _dbContext.CustomerGroupMappings.FirstOrDefault(c => c.CustGroupId == customerGroupId && c.CustGroup.IsCustom).CustomerId;
                }
                if (customerId > 0)
                {
                    List<int> custIds = new List<int>() { customerId };
                    if (!_parameterValidator.ValidateParameters(cusIds: custIds))
                    {
                        return null;
                    }
                }
                var activeOrders = _dbContext.Orders.Where(o => o.CustomerId == customerId && o.OrderStatus.Id != 4 && !o.isDeleted && o.Active).ToList();
                if (activeOrders.Count() > 0)
                {
                    _baseViewModel.ChangeState("You cannot archive a customer as its some of the orders are still active.", HttpStatusCode.InternalServerError);
                    return null;
                }
                var archivedCustomer = await GetCustomerByIdAsync(customerId);
                if (archivedCustomer != null)
                {
                    archivedCustomer.Active = false;
                    if (archivedCustomer.UserMappings != null)
                    {
                        var users = archivedCustomer.UserMappings.Select(m => m.User);
                        for (int i = 0; i < users.Count(); i++)
                        {
                            var user = users.ElementAt(i);
                            var distributionLists = _dbContext.DistributionList.Where(x => x.OwnerId == user.Id && !x.isDeleted).ToList();
                            foreach (var list in distributionLists)
                            {
                                list.OwnerId = null;
                            }
                            var distributionListMembers = _dbContext.DistributionListMember.Where(x => x.GroupMemberId == user.Id && !x.isDeleted);
                            foreach (var listMember in distributionListMembers)
                            {
                                listMember.isDeleted = true;
                            }
                            user.isDeleted = true;
                        }
                    }
                    var locations = await _dbContext.Locations.Where(l => l.CustomerId == archivedCustomer.Id && !l.isDeleted).ToListAsync();
                    foreach (var location in locations)
                    {
                        location.isDeleted = true;
                        var users = await _dbContext.UserMappings.Where(l => l.LocationId == location.Id).Select(l => l.User).ToListAsync();
                        foreach (var user in users)
                        {
                            var distributionLists = _dbContext.DistributionList.Where(x => x.OwnerId == user.Id && !x.isDeleted).ToList();
                            foreach (var list in distributionLists)
                            {
                                list.OwnerId = null;
                            }
                            var distributionListMembers = _dbContext.DistributionListMember.Where(x => x.GroupMemberId == user.Id && !x.isDeleted);
                            foreach (var listMember in distributionListMembers)
                            {
                                listMember.isDeleted = true;
                            }
                            user.isDeleted = true;
                        }
                    }
                    var carriers = await _dbContext.Carriers.Where(l => l.CustomerId == archivedCustomer.Id && !l.isDeleted).ToListAsync();
                    foreach (var carrier in carriers)
                    {
                        carrier.isDeleted = true;
                    }
                    var saved = await _dbContext.SaveChangesAsync();
                    if (saved > 0)
                        _baseViewModel.ChangeState("Customer archived successfully.", HttpStatusCode.OK, id: customerId);
                    else
                        _baseViewModel.ChangeState("Could not archive customer.", HttpStatusCode.InternalServerError, id: customerId);
                }
                else
                {
                    _baseViewModel.ChangeState("Invalid Customer.", HttpStatusCode.InternalServerError);
                    return null;
                }
                return archivedCustomer;
            }
            catch (Exception ex)
            {
                _baseViewModel.ChangeState(BaseViewModel.ErrorMessage, HttpStatusCode.InternalServerError);
                _baseViewModel.Exception = BaseViewModel.MapException(ex);
                return null;
            }
        }
        public async Task<IEnumerable<Customer>> ListOfCustomerWithOrder(bool isConsigned = false, int? custGroupId = 0)
        {
            try
            {
                List<int> customerIdsForCustGroup = new List<int>();
                if (custGroupId > 0)
                {
                    customerIdsForCustGroup = _dbContext.CustomerGroupMappings.Where(c => c.CustGroupId == custGroupId).Select(c => c.CustomerId).ToList();
                }
                var consignedCustomers = _dbContext.ConsignedCustomer.Where(c => c.Active && !c.isDeleted).Select(c => c.CustomerId).ToList();
                var customers = await _dbContext.Customers.Where(c => c.Active && !c.isDeleted && (custGroupId == 0 || customerIdsForCustGroup.Contains(c.Id)) && (isConsigned ? consignedCustomers.Contains(c.Id) : true) && c.Orders.Count != 0).ToListAsync();
                _baseViewModel.ChangeState(BaseViewModel.SuccessMessage, HttpStatusCode.OK);
                return customers;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Message: {ex.Message}\nSource: {ex.Source}");
                _baseViewModel.ChangeState(BaseViewModel.ErrorMessage, HttpStatusCode.InternalServerError);
                _baseViewModel.Exception = BaseViewModel.MapException(ex);
                return null;
            }
        }

        public async Task<IEnumerable<Customer>> ListOfCustomerHaveUsers(int? custGroupId = 0)
        {
            try
            {
                List<int> customerIdsForCustGroup = new List<int>();
                if (custGroupId > 0)
                {
                    customerIdsForCustGroup = _dbContext.CustomerGroupMappings.Where(c => c.CustGroupId == custGroupId).Select(c => c.CustomerId).ToList();
                }
                var customers = await _dbContext.Customers.Where(c => c.Active && !c.isDeleted && (custGroupId == 0 || customerIdsForCustGroup.Contains(c.Id)) && c.UserMappings != null && c.UserMappings.Count != 0).OrderBy(m => m.Name).ToListAsync();
                _baseViewModel.ChangeState(BaseViewModel.SuccessMessage, HttpStatusCode.OK);
                return customers;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Message: {ex.Message}\nSource: {ex.Source}");
                _baseViewModel.ChangeState(BaseViewModel.ErrorMessage, HttpStatusCode.InternalServerError);
                _baseViewModel.Exception = BaseViewModel.MapException(ex);
                return null;
            }
        }

        public async Task<bool> GetCustomerForOrder(string[] serialNumbers)
        {
            int custmerId = 0;
            List<QuiltPalletViewModel> quiltPalletDetails = new();
            if (serialNumbers == null || serialNumbers.Length == 0)
            {
                _baseViewModel.ChangeState("Invalid serialNumber", HttpStatusCode.BadRequest);
                return false;
            }
            else
            {
                foreach (var serialNumber in serialNumbers)
                {
                    var quilt = await _dbContext.Quilts.FirstOrDefaultAsync(q => q.SerialNumber == serialNumber.Trim());
                    if (quilt == null)
                    {
                        var pallet = await _dbContext.Pallets.FirstOrDefaultAsync(q => q.SerialNumber.Equals(serialNumber.Trim()));
                        if (pallet == null)
                        {
                            _baseViewModel.ChangeState($"Serial Number '{serialNumber}' is invalid.", HttpStatusCode.BadRequest);
                            return false;
                        }
                        else
                        {
                            var palletMapping = _dbContext.PalletMappings.FirstOrDefault(p => p.Pallet.Id == pallet.Id && p.Active && !p.isDeleted);
                            if (palletMapping != null)
                            {
                                var data = new QuiltPalletViewModel
                                {
                                    Id = pallet.Id,
                                    SerialNumber = pallet.SerialNumber,
                                    StatusId = pallet.PalletStatus?.Id,
                                    Status = pallet.PalletStatus?.Status,
                                    //AssignedToCustomer = !pallet.Quilts.Any(m=>m.AssignedToCustomer ?? false),
                                    Quilts = new List<QuiltViewModel>(),
                                    TotalQuilts = pallet.Quilts.Count()
                                };
                                foreach (var item in pallet.Quilts)
                                {
                                    var quiltLocation = _dbContext.QuiltLocations.FirstOrDefault(q => q.QuiltId == item.Id && q.Active && !q.isDeleted);
                                    if (quiltLocation != null && quiltLocation.Order != null)
                                    {
                                        if (custmerId > 0 && quiltLocation.Order.CustomerId != custmerId)
                                        {
                                            _baseViewModel.ChangeState($"'{serialNumber} belong to a different Customer'", HttpStatusCode.BadRequest);
                                            return false;
                                        }
                                        else
                                        {
                                            custmerId = quiltLocation.Order.CustomerId;
                                        }
                                        //custmerId.Add(quiltLocation.Order.CustomerId);
                                        data.Quilts.Add(_mapper.Map<QuiltViewModel>(item));
                                    }
                                    else
                                    {
                                        _baseViewModel.ChangeState($"No Order Available for '{serialNumber}'", HttpStatusCode.BadRequest);
                                        return false;
                                    }
                                }
                                data.CustomerId = custmerId;
                                quiltPalletDetails.Add(data);
                            }
                            else
                            {
                                _baseViewModel.ChangeState($"No Order Available for '{serialNumber}'", HttpStatusCode.BadRequest);
                                return false;
                            }
                        }
                    }
                    else
                    {
                        var quiltLocation = _dbContext.QuiltLocations.FirstOrDefault(q => q.QuiltId == quilt.Id && q.Active && !q.isDeleted);
                        if (quiltLocation != null && quiltLocation.Order != null)
                        {
                            if (custmerId > 0 && quiltLocation.Order.CustomerId != custmerId)
                            {
                                _baseViewModel.ChangeState($"'{serialNumber} belong to a different Customer'", HttpStatusCode.BadRequest);
                                return false;
                            }
                            else
                            {
                                custmerId = quiltLocation.Order.CustomerId;
                            }
                            //custmerId.Add(quiltLocation.Order.CustomerId);
                            var data = new QuiltPalletViewModel
                            {
                                Id = quilt.Id,
                                CustomerId = quiltLocation.Order.CustomerId,
                                SerialNumber = quilt.SerialNumber,
                                StatusId = 0
                            };
                            quiltPalletDetails.Add(data);
                        }
                        else
                        {
                            _baseViewModel.ChangeState($"No Order Available for '{serialNumber}'", HttpStatusCode.BadRequest);
                            return false;
                        }
                    }
                }
            }
            _baseViewModel.ChangeState("Success", HttpStatusCode.OK, 0, quiltPalletDetails);
            return true;
        }
    }
}