using AutoMapper;
using Microsoft.EntityFrameworkCore;
using QuiltTracker.Data;
using QuiltTracker.Data.Migrations;
using QuiltTracker.Data.Model;
using QuiltTracker.Data.Model.Customer;
using QuiltTracker.Shared.Utilities;
using QuiltTracker.Shared.ViewModel;
using QuiltTracker.Shared.ViewModel.Customer;
using QuitTracker.Service.Helpers;
using QuitTracker.Service.IServices;
using System.Net;

namespace QuitTracker.Service.Services
{
    public class CustGroupService : ICustGroupService
    {
        private readonly QTDBContext _dbContext;
        private readonly IMapper _mapper;
        private readonly BaseViewModel _baseViewModel;
        private readonly IParameterValidatorService _parameterValidator;

        public CustGroupService(QTDBContext dbContext, IMapper mapper, BaseViewModel baseViewModel, IParameterValidatorService parameterValidator)
        {
            this._dbContext = dbContext;
            this._mapper = mapper;
            this._baseViewModel = baseViewModel;
            _parameterValidator = parameterValidator;
        }

        //public async Task<PagedResponseModel<List<CustGroupViewModel>>> GetCustGroupsAsync(PagingParameters parameters, int? custGroupId = 0, bool isConsigned = false)
        // {
        //     var consignedCustomers = _dbContext.ConsignedCustomer.Where(c => c.Active && !c.isDeleted).Select(c => c.CustomerId).Distinct().ToList();
        //     var custGroupIds = _dbContext.CustomerGroupMappings.Where(c => consignedCustomers.Contains(c.CustomerId)).Select(c => c.CustGroupId).Distinct().ToList();
        //     List<CustGroup> custGroups = new List<CustGroup>();
        //     if (User.Role == UserRole.GlobalCompanyAdmin)
        //     {
        //         var customers = _dbContext.CustomerGroupMappings.Where(c => c.CustGroupId == custGroupId).Select(c => c.CustomerId).Distinct().ToList();
        //         custGroups = _dbContext.CustomerGroupMappings.Where(c => customers.Contains(c.CustomerId) && c.CustGroup != null && c.CustGroup.IsCustom).Select(c => c.CustGroup).Distinct().ToList();
        //     }
        //     else
        //     {
        //         custGroups = _dbContext.CustGroups.Where(c => c.Active
        //                                                               && !c.isDeleted
        //                                                               && (isConsigned ? custGroupIds.Contains(c.Id) : true)
        //                                                               && (custGroupId == 0 || c.Id == custGroupId)
        //                                                               && c.IsCustom
        //                                                               && (c.CustomerNumber.ToLower().Contains(parameters.SearchBy) || c.Name.ToLower().Contains(parameters.SearchBy))
        //                                                                   ).ToList();
        //     }
        //     //Sorting
        //     switch (parameters.SortByColumn?.ToLower())
        //     {
        //         case "name":
        //             custGroups = parameters.SortDescendingOrder
        //                 ? custGroups.OrderByDescending(c => c.Name)
        //                 : custGroups.OrderBy(c => c.Name)
        //             break;
        //     }

        //     var pagedList = PagedList<CustGroup>.ToPagedList(custGroups, parameters.PageNumber, parameters.PageSize);
        //     var responseModel = new PagedResponseModel<List<CustGroupViewModel>>()
        //     {
        //         HasError = false,
        //         Id = 0,
        //         Message = "Success",
        //         statusCode = HttpStatusCode.OK,
        //         HasNext = pagedList.HasNext,
        //         HasPrevious = pagedList.HasPrevious,
        //         PageNumber = pagedList.PageNumber,
        //         PageSize = pagedList.PageSize,
        //         TotalCount = pagedList.TotalCount,
        //         TotalPages = pagedList.TotalPages,
        //         Data = _mapper.Map<List<CustGroupViewModel>>(pagedList)
        //     };
        //     return responseModel;
        // }

        public async Task<PagedResponseModel<List<CustGroupViewModel>>> GetCustGroupsAsync(PagingParameters parameters, int? custGroupId = 0, bool isConsigned = false)
        {
            IQueryable<CustGroup> query;

            // STEP 1: Global Company Admin
            if (User.Role == UserRole.GlobalCompanyAdmin)
            {
                var customers = await _dbContext.CustomerGroupMappings
                    .Where(c => c.CustGroupId == custGroupId)
                    .Select(c => c.CustomerId)
                    .Distinct()
                    .ToListAsync();

                query = _dbContext.CustomerGroupMappings
                    .Where(c =>
                        customers.Contains(c.CustomerId) &&
                        c.CustGroup != null &&
                        c.CustGroup.IsCustom)
                    .Select(c => c.CustGroup!)
                    .Where(g => g.Active && !g.isDeleted && g.IsCustom)
                    .Distinct();
            }
            else
            {
                // STEP 2: Non-Global Users
                var consignedCustomers = await _dbContext.ConsignedCustomer
                    .Where(c => c.Active && !c.isDeleted)
                    .Select(c => c.CustomerId)
                    .Distinct()
                    .ToListAsync();

                var custGroupIds = await _dbContext.CustomerGroupMappings
                    .Where(c => consignedCustomers.Contains(c.CustomerId))
                    .Select(c => c.CustGroupId)
                    .Distinct()
                    .ToListAsync();

                query = _dbContext.CustGroups
                    .Where(c =>
                        c.Active &&
                        !c.isDeleted &&
                        (isConsigned ? custGroupIds.Contains(c.Id) : true) &&
                        (custGroupId == 0 || c.Id == custGroupId) &&
                        c.IsCustom &&
                        (c.CustomerNumber.ToLower().Contains(parameters.SearchBy.ToLower())
                         || c.Name.ToLower().Contains(parameters.SearchBy.ToLower()))
                    );
            }

            // STEP 3: Sorting
            switch (parameters.SortByColumn?.ToLower())
            {
                case "name":
                    query = parameters.SortDescendingOrder
                        ? query.OrderByDescending(c => c.Name)
                        : query.OrderBy(c => c.Name);
                    break;

                case "customernumber":
                    query = parameters.SortDescendingOrder
                        ? query.OrderByDescending(c => c.CustomerNumber)
                        : query.OrderBy(c => c.CustomerNumber);
                    break;

                default:
                    query = query.OrderBy(c => c.Name);
                    break;
            }

            // STEP 4: Pagination
            var pagedList = PagedList<CustGroup>.ToPagedList(query, parameters.PageNumber,parameters.PageSize
                             );

            // STEP 5: Response model
            var response = new PagedResponseModel<List<CustGroupViewModel>>
            {
                HasError = false,
                Id = 0,
                Message = "Success",
                statusCode = HttpStatusCode.OK,
                HasNext = pagedList.HasNext,
                HasPrevious = pagedList.HasPrevious,
                PageNumber = pagedList.PageNumber,
                PageSize = pagedList.PageSize,
                TotalCount = pagedList.TotalCount,
                TotalPages = pagedList.TotalPages,
                Data = _mapper.Map<List<CustGroupViewModel>>(pagedList)
            };

            return response;
        }

        public async Task<CustGroupViewModel> GetCustGroup(int custGroupId)
        {
            if (custGroupId > 0)
            {
                List<int> custGroupIds = new() { custGroupId };
                //if (!_parameterValidator.ValidateParameters(custGroupIds: custGroupIds))
                //{
                //    return null;
                //}
            }
            var custGroup = _dbContext.CustGroups.FirstOrDefault(c => c.Id == custGroupId);
            if (custGroup == null)
            {
                _baseViewModel.ChangeState("Customer Group not found.", HttpStatusCode.BadRequest);
                return new CustGroupViewModel();
            }
            CustGroupViewModel custGroupViewModel = new()
            {
                Id = custGroup.Id,
                Name = custGroup.Name,
                CustomerNumber = custGroup.CustomerNumber,
                PhoneNumber = custGroup.PhoneNumber,
                SpecialCustomer = custGroup.SpecialCustomer,
                CustNum = custGroup.CustNum,
                IsFreightForwarder = custGroup.IsFreightForwarder,
                IsCustom = custGroup.IsCustom,
                CityName = (custGroup.City != null) ? custGroup.City.Name : "",
                StateId = (custGroup.City != null) ? custGroup.City.StateId ?? 0 : 0,
                StateName = (custGroup.City != null && custGroup.City.State != null) ? custGroup.City.State.Name : "",
                CountryId = (custGroup.City != null && custGroup.City.State != null && custGroup.City.State.Country != null) ? custGroup.City.State.Country.Id : 0,
                CountryName = (custGroup.City != null && custGroup.City.State != null && custGroup.City.State.Country != null) ? custGroup.City.State.Country.Name : "",
                CustomerTypeId = custGroup.CustomerTypeId ?? 0,
                EOL = custGroup.EOL,
                Message = custGroup.Message,
                IsProtectedShipment = custGroup.IsProtectedShipment
            };

            var customers = _dbContext.CustomerGroupMappings.Where(c => c.CustGroupId == custGroup.Id).Select(c => c.Customer).Distinct().ToList();
            var customCustGroups = _dbContext.CustomerGroupMappings.Where(c => customers.Contains(c.Customer) && c.CustGroup != null && c.CustGroup.IsCustom).Select(c => c.CustGroup).Distinct().ToList();
            List<GenericViewModel> genericViewModels = new();
            foreach (var customCustGroup in customCustGroups)
            {
                GenericViewModel genericViewModel = new()
                {
                    Id = customCustGroup.Id,
                    Name = customCustGroup.Name
                };
                genericViewModels.Add(genericViewModel);
            }
            custGroupViewModel.CustomerList = genericViewModels;
            _baseViewModel.ChangeState(BaseViewModel.SuccessMessage, HttpStatusCode.OK);
            _baseViewModel.Data = custGroupViewModel;
            return custGroupViewModel;
        }

        public async Task<List<CustomerListViewModel>> GetAllCustGroups(bool onlyOpenOrdersRequired = false, bool includeArchievedCustomers = false, bool fetchAvailableCustomersForGroup = false, int? custGroupId = 0)
        {
            try
            {
                IQueryable<CustGroup> custGroupsQuery = _dbContext.CustGroups
                    .Where(c => !c.isDeleted && c.IsCustom);

                if (custGroupId > 0)
                    custGroupsQuery = custGroupsQuery.Where(c => c.Id == custGroupId);

                if (onlyOpenOrdersRequired)
                {
                    var custGroupIds = await _dbContext.CustomerGroupMappings.Include(m=>m.Customer).ThenInclude(m=>m.Orders)
                        .Where(c => c.Customer != null &&
                                    c.Customer.Orders.Any(o => o.OrderStatusId == 1 || o.OrderStatusId == 2))
                        .Select(c => c.CustGroupId)
                        .Distinct()
                        .ToListAsync();

                    custGroupsQuery = custGroupsQuery.Where(c => c.Active && custGroupIds.Contains(c.Id));
                }

                //var userMapping = await _dbContext.UserMappings
                //    .FirstOrDefaultAsync(m => m.UserId == User.UserId);

                switch (User.Role)
                {
                    case UserRole.ConsignmentAdmin:
                        var customerIds = await _dbContext.ConsignedCustomer
                            .Where(m => m.Active)
                            .Select(m => m.CustomerId)
                            .ToListAsync();

                        var custGroupsForConsigned = await _dbContext.CustomerGroupMappings
                            .Where(c => customerIds.Contains(c.CustomerId))
                            .Select(c => c.CustGroupId)
                            .Distinct()
                            .ToListAsync();

                        custGroupsQuery = custGroupsQuery.Where(m => custGroupsForConsigned.Contains(m.Id));
                        break;

                    case UserRole.CustomerAdmin:
                    case UserRole.GlobalCompanyAdmin:
                        if (User.CustGroupId.HasValue)
                            custGroupsQuery = custGroupsQuery.Where(m => m.Id == User.CustGroupId.Value);
                        else
                            return new List<CustomerListViewModel>();
                        break;

                    case UserRole.MasterAdmin:
                    case UserRole.ServiceCenterManager:
                    case UserRole.ServiceCenterUser:
                        break;

                    default:
                        return new List<CustomerListViewModel>();
                }

                if (!includeArchievedCustomers)
                    custGroupsQuery = custGroupsQuery.Where(c => c.Active);
                var consignedIds = await _dbContext.ConsignedCustomer.Select(s => s.CustomerId).ToListAsync();
                var custGroups = custGroupsQuery.Select(c => new CustomerListViewModel()
                {
                    Id = c.Id,
                    Name = c.Name,
                    CustomerNumber = c.CustomerNumber,
                    IsConsignedCustomer = consignedIds.Contains(c.Id),
                    IsFreightForwarder = c.IsFreightForwarder
                }).ToList();

                _baseViewModel.ChangeState(BaseViewModel.SuccessMessage, HttpStatusCode.OK);
                return custGroups;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Message: {ex.Message}\nSource: {ex.Source}");
                _baseViewModel.ChangeState(BaseViewModel.ErrorMessage, HttpStatusCode.InternalServerError);
                _baseViewModel.Exception = BaseViewModel.MapException(ex);
                return null;
            }
        }


        public async Task<List<int>> GetConsignedCustGroups()
        {
            try
            {
                var consignedIds = await _dbContext.ConsignedCustomer.Select(s => s.CustomerId).ToListAsync();
                var custGroupsForConsigned = _dbContext.CustomerGroupMappings.Where(c => consignedIds.Contains(c.CustomerId) && c.CustGroup != null && c.CustGroup.IsCustom).Select(c => c.CustGroupId).Distinct().ToList();

                _baseViewModel.ChangeState(BaseViewModel.SuccessMessage, HttpStatusCode.OK);
                return custGroupsForConsigned;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Message: {ex.Message}\nSource: {ex.Source}");
                _baseViewModel.ChangeState(BaseViewModel.ErrorMessage, HttpStatusCode.InternalServerError);
                return null;
            }
        }

        public async Task<IEnumerable<CustGroup>> ListOfCustGroupsWithOrder(bool isConsigned = false, int? custGroupId = 0)
        {
            try
            {
                var consignedCustomers = _dbContext.ConsignedCustomer.Where(c => c.Active && !c.isDeleted).Select(c => c.CustomerId).ToList();
                var custGroupIds = _dbContext.CustomerGroupMappings.Where(c => consignedCustomers.Contains(c.CustomerId)).Select(c => c.CustGroupId).Distinct().ToList();
                var custGroupWithOrders = _dbContext.CustomerGroupMappings.Where(c => c.Customer != null && c.Customer.Orders != null && c.Customer.Orders.Count != 0).Select(c => c.CustGroupId).Distinct().ToList();
                var custGroups = await _dbContext.CustGroups.Where(c => c.Active && !c.isDeleted && c.IsCustom && (custGroupId == 0 || c.Id == custGroupId) && (isConsigned ? custGroupIds.Contains(c.Id) : true) && custGroupWithOrders.Contains(c.Id)).ToListAsync();
                _baseViewModel.ChangeState(BaseViewModel.SuccessMessage, HttpStatusCode.OK);
                return custGroups;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Message: {ex.Message}\nSource: {ex.Source}");
                _baseViewModel.ChangeState(BaseViewModel.ErrorMessage, HttpStatusCode.InternalServerError);
                _baseViewModel.Exception = BaseViewModel.MapException(ex);
                return null;
            }
        }

        public async Task<IEnumerable<CustGroup>> ListOfCustGroupHaveUsers(int? custGroupId = 0)
        {
            try
            {
                var custGroupsWithUsers = _dbContext.CustomerGroupMappings.Where(c => c.Customer != null && c.Customer.UserMappings != null && c.Customer.UserMappings.Count != 0).Select(c => c.CustGroupId).Distinct().ToList();
                var custGroups = await _dbContext.CustGroups.Where(c => c.Active && !c.isDeleted && c.IsCustom && (custGroupId == 0 || c.Id == custGroupId) && custGroupsWithUsers.Contains(c.Id)).OrderBy(m => m.Name).ToListAsync();
                _baseViewModel.ChangeState(BaseViewModel.SuccessMessage, HttpStatusCode.OK);
                return custGroups;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Message: {ex.Message}\nSource: {ex.Source}");
                _baseViewModel.ChangeState(BaseViewModel.ErrorMessage, HttpStatusCode.InternalServerError);
                _baseViewModel.Exception = BaseViewModel.MapException(ex);
                return null;
            }
        }

        public async Task<bool> ArchiveCustomerGroupAsync(int customerGroupId)
        {
            try
            {
                //if (customerGroupId > 0)
                //{
                //    List<int> custGroupIds = new() { customerGroupId };
                //    if (!_parameterValidator.ValidateParameters(custGroupIds: custGroupIds))
                //    {
                //        return false;
                //    }
                //}

                List<int> custIds = new() { };
                if (customerGroupId > 0)
                {
                    custIds = _dbContext.CustomerGroupMappings.Where(c => c.CustGroupId == customerGroupId && c.CustGroup != null && c.CustGroup.IsCustom).Select(c => c.CustomerId).Distinct().ToList();
                    //if (!_parameterValidator.ValidateParameters(cusIds: custIds))
                    //{
                    //    return false;
                    //}
                }
                var activeOrders = _dbContext.Orders.Where(o => custIds.Contains(o.CustomerId) && o.OrderStatus.Id != 4 && !o.isDeleted && o.Active).ToList();
                if (activeOrders.Count() > 0)
                {
                    _baseViewModel.ChangeState("You cannot archive a customer as its some of the orders are still active.", HttpStatusCode.InternalServerError);
                    return false;
                }
                foreach (var customerId in custIds)
                {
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
                    }
                    else
                    {
                        _baseViewModel.ChangeState("Invalid Customer.", HttpStatusCode.InternalServerError);
                        return false;
                    }
                }
                var saved = await _dbContext.SaveChangesAsync();
                if (saved > 0)
                    _baseViewModel.ChangeState("Customer archived successfully.", HttpStatusCode.OK);
                else
                    _baseViewModel.ChangeState("Could not archive customer.", HttpStatusCode.InternalServerError);
                return true;
            }
            catch (Exception ex)
            {
                _baseViewModel.ChangeState(BaseViewModel.ErrorMessage, HttpStatusCode.InternalServerError);
                _baseViewModel.Exception = BaseViewModel.MapException(ex);
                return false;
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

        //public async Task<CustGroup> AddCustGroupAsync(AddCustGroupViewModel model)
        //{
        //    try
        //    {
        //        if (model.Id <= 0)
        //        {
        //            CustGroup custGroup = new CustGroup()
        //            {
        //                Name = model.CustGroupName,
        //                IsCustom = false
        //            };
        //            _dbContext.CustGroups.Add(custGroup);
        //            foreach (int id in model.CustomerIds)
        //            {
        //                var customer = _dbContext.Customers.FirstOrDefault(c => c.Id == id);
        //                if (customer != null)
        //                {
        //                    CustomerGroupMappings customerGroupMappings = new CustomerGroupMappings()
        //                    {
        //                        CustomerId = customer.Id,
        //                        Customer = customer,
        //                        CustGroupId = custGroup.Id,
        //                        CustGroup = custGroup
        //                    };
        //                    _dbContext.CustomerGroupMappings.Add(customerGroupMappings);
        //                }
        //            }
        //            var saved = await _dbContext.SaveChangesAsync();
        //            if (saved > 0)
        //                _baseViewModel.ChangeState("Cust Group added successfully.", HttpStatusCode.Created, id: custGroup.Id);
        //            return custGroup;
        //        }
        //        else
        //        {
        //            var custGroup = _dbContext.CustGroups.FirstOrDefault(c => c.Id == model.Id);
        //            custGroup.Name = model.CustGroupName;
        //            var customerIds = _dbContext.CustomerGroupMappings.Where(c => c.CustGroupId == custGroup.Id).Select(c => c.CustomerId).ToList();
        //            var customerGroupMappings = _dbContext.CustomerGroupMappings.Where(c => customerIds.Contains(c.CustomerId));
        //            _dbContext.CustomerGroupMappings.RemoveRange(customerGroupMappings);

        //            foreach (int id in model.CustomerIds)
        //            {
        //                var customer = _dbContext.Customers.FirstOrDefault(c => c.Id == id);
        //                if (customer != null)
        //                {
        //                    CustomerGroupMappings customerGroupMapping = new CustomerGroupMappings()
        //                    {
        //                        CustomerId = customer.Id,
        //                        Customer = customer,
        //                        CustGroupId = custGroup.Id,
        //                        CustGroup = custGroup
        //                    };
        //                    _dbContext.CustomerGroupMappings.Add(customerGroupMapping);
        //                }
        //            }
        //            await _dbContext.SaveChangesAsync();
        //            _baseViewModel.ChangeState("Cust Group updated successfully.", HttpStatusCode.OK, id: custGroup.Id);
        //            return custGroup;
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        Console.WriteLine($"Message: {ex.Message}\nSource: {ex.Source}");
        //        _baseViewModel.ChangeState(BaseViewModel.ErrorMessage, HttpStatusCode.InternalServerError);
        //        _baseViewModel.Exception = BaseViewModel.MapException(ex);
        //        return null;
        //    }
        //}

        public async Task<bool> CustGroupExists(int id)
        {
            try
            {
                return await _dbContext.CustGroups.AnyAsync(c => c.Id == id && !c.isDeleted);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Message: {ex.Message}\nSource: {ex.Source}");
                _baseViewModel.ChangeState(BaseViewModel.ErrorMessage, HttpStatusCode.InternalServerError);
                _baseViewModel.Exception = BaseViewModel.MapException(ex);
                return false;
            }
        }

        public async Task<CustGroup> EditCustomCustGroupAsync(AddCustomerViewModel model)
        {
            try
            {
                var updatedCustGroup = await GetCustGroupByIdAsync(model.Id);
                if (updatedCustGroup != null)
                {
                    updatedCustGroup.CustomerNumber = model.CustomerNumber;
                    updatedCustGroup.Name = model.Name;
                    updatedCustGroup.PhoneNumber = model.PhoneNumber;
                    updatedCustGroup.SpecialCustomer = model.SpecialCustomer;
                    //updatedCustGroup.EOL = model.EOL;
                    //updatedCustGroup.Message = model.Message;
                    updatedCustGroup.CustomerTypeId = model.CustomerTypeId;
                    updatedCustGroup.EOL = model.EOL;
                    updatedCustGroup.Message = model.Message;
                    updatedCustGroup.IsProtectedShipment = model.IsProtectedShipment;
                    var country = _dbContext.Country.FirstOrDefault(c => c.Id == model.CountryId);
                    if (country != null)
                    {
                        updatedCustGroup.Country = country;
                        updatedCustGroup.CountryId = country.Id;
                    }
                    var customers = _dbContext.CustomerGroupMappings.Where(c => c.CustGroupId == model.Id && c.Customer != null && c.CustGroup != null && c.CustGroup.IsCustom).Select(c => c.Customer).Distinct().ToList();
                    if (await _dbContext.Cities.AnyAsync(c => c.Name.ToLower() == model.CityName.ToLower() && c.StateId == model.StateId))
                        updatedCustGroup.City = await _dbContext.Cities.FirstOrDefaultAsync(c => c.Name.ToLower() == model.CityName.ToLower() && c.StateId == model.StateId);
                    else
                    {
                        if (await _dbContext.States.FirstOrDefaultAsync(s => s.Id == model.StateId) == null)
                        {
                            updatedCustGroup.City = new City() { Name = model.CityName, StateId = null };
                        }
                        else
                        {
                            updatedCustGroup.City = new City() { Name = model.CityName, StateId = model.StateId };
                        }
                    }
                    foreach (var customer in customers)
                    {
                        if (customer != null)
                        {
                            customer.IsProtectedShipment = updatedCustGroup.IsProtectedShipment;
                            customer.CustomerNumber = updatedCustGroup.CustomerNumber;
                            customer.Name = updatedCustGroup.Name;
                            customer.PhoneNumber = updatedCustGroup.PhoneNumber;
                            customer.SpecialCustomer = updatedCustGroup.SpecialCustomer;
                            customer.EOL = updatedCustGroup.EOL;
                            customer.Message = updatedCustGroup.Message;
                            customer.CustomerTypeId = updatedCustGroup.CustomerTypeId;
                            customer.EOL = updatedCustGroup.EOL;
                            customer.Message = updatedCustGroup.Message;
                            customer.City = updatedCustGroup.City;
                        }
                    }
                    var saved = await _dbContext.SaveChangesAsync();
                    if (saved > 0)
                        _baseViewModel.ChangeState("Customer details updated successfully.", HttpStatusCode.OK, id: updatedCustGroup.Id);
                    else
                        _baseViewModel.ChangeState("No changes made to customer details.", HttpStatusCode.NotModified, id: updatedCustGroup.Id);
                }
                return updatedCustGroup;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Message: {ex.Message}\nSource: {ex.Source}");
                _baseViewModel.ChangeState(BaseViewModel.ErrorMessage, HttpStatusCode.InternalServerError);
                _baseViewModel.Exception = BaseViewModel.MapException(ex);
                return null;
            }
        }

        private async Task<CustGroup> GetCustGroupByIdAsync(int id)
        {
            try
            {
                //if (id > 0)
                //{
                //    List<int> custGroupIds = new() { id };
                //    if (!_parameterValidator.ValidateParameters(custGroupIds: custGroupIds))
                //    {
                //        return null;
                //    }
                //}
                var custGroup = await _dbContext.CustGroups.FirstOrDefaultAsync(c => c.Id == id && c.Active && !c.isDeleted);
                if (custGroup == null)
                    _baseViewModel.ChangeState("Custgroup not found.", HttpStatusCode.BadRequest, id: id);
                else
                    _baseViewModel.ChangeState(BaseViewModel.SuccessMessage, HttpStatusCode.OK, id: id);
                List<int> custIds = new List<int>() { };
                custIds = _dbContext.CustomerGroupMappings.Where(c => c.CustGroupId == id).Select(c => c.CustomerId).Distinct().ToList();
                if (!_parameterValidator.ValidateParameters(cusIds: custIds))
                {
                    return null;
                }
                return custGroup;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Message: {ex.Message}\nSource: {ex.Source}");
                _baseViewModel.ChangeState(BaseViewModel.ErrorMessage, HttpStatusCode.InternalServerError);
                _baseViewModel.Exception = BaseViewModel.MapException(ex);
                return null;
            }
        }
    }
}
