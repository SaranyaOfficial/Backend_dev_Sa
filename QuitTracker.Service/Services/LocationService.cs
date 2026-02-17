using AutoMapper;
using Microsoft.EntityFrameworkCore;
using QuiltTracker.Data;
using QuiltTracker.Data.Enum;
using QuiltTracker.Data.Model.Customer;
using QuiltTracker.Shared.Utilities;
using QuiltTracker.Shared.ViewModel;
using QuiltTracker.Shared.ViewModel.Customer;
using QuitTracker.Service.Helpers;
using QuitTracker.Service.IServices;
using System.Data;
using System.Net;

namespace QuitTracker.Service.Services
{
    public class LocationService : ILocationService
    {
        private readonly QTDBContext _dbContext;
        private readonly IMapper _mapper;
        private readonly BaseViewModel _baseViewModel;
        private readonly IParameterValidatorService _parameterValidator;

        public LocationService(QTDBContext dbContext, IMapper mapper, BaseViewModel baseViewModel, IParameterValidatorService parameterValidator)
        {
            this._dbContext = dbContext;
            this._mapper = mapper;
            this._baseViewModel = baseViewModel;
            this._parameterValidator = parameterValidator;
        }

        public async Task<IEnumerable<Location>> GetLocationsAsync(int customerId, string searchBy, int locationTypeId = 0)
        {
            try
            {
                List<Location> locations;
                if (customerId > 0)
                {
                    if (User.Role != UserRole.ConsignmentManager)
                    {
                        List<int> custIds = new List<int>() { customerId };
                        if (!_parameterValidator.ValidateParameters(cusIds: custIds))
                        {
                            return null;
                        }
                    }
                }
                if (locationTypeId == 4)
                {
                    locations = await _dbContext.Locations.Where(c => !c.isDeleted
                                                      && c.LocationTypeId == 4 && ((c.Name.ToLower().Contains(searchBy)) || (c.LocationType.Name.ToLower().Contains(searchBy)))).ToListAsync();
                }
                else
                {
                    locations = await _dbContext.Locations.Where(c => !c.isDeleted && (c.CustomerId == customerId)
                                                                           && ((c.Name.ToLower().Contains(searchBy)) || (c.LocationType.Name.ToLower().Contains(searchBy)))).ToListAsync();
                }
                _baseViewModel.ChangeState(BaseViewModel.SuccessMessage, HttpStatusCode.OK);
                return locations;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Message: {ex.Message}\nSource: {ex.Source}");
                _baseViewModel.ChangeState(BaseViewModel.ErrorMessage, HttpStatusCode.InternalServerError);
                _baseViewModel.Exception = BaseViewModel.MapException(ex);
                return null;
            }
        }
        
        public async Task<IEnumerable<Location>> GetLocationsForCustomerGroupAsync(
int custGroupId,
string searchBy = "")
        {
            try
            {
                // 1. Resolve customer IDs from CustGroupId
                var customerIds = await _dbContext.Customers
                    .Where(c =>
                        c.CustGroupId == custGroupId &&
                        !c.isDeleted &&
                        c.Active)
                    .Select(c => c.Id)
                    .Distinct()
                    .ToListAsync();

                if (!customerIds.Any())
                    return Enumerable.Empty<Location>();

                // 2. Fetch locations as usual
                var locations = await _dbContext.Locations
                    .Include(l => l.LocationType)
                    .Include(l => l.State)
                    .Where(l =>
                        !l.isDeleted &&
                        l.LocationTypeId == 2 &&
                        l.CustomerId.HasValue &&
                        customerIds.Contains(l.CustomerId.Value) &&
                        (string.IsNullOrEmpty(searchBy) ||
                            l.Name.ToLower().Contains(searchBy) ||
                            l.LocationType!.Name.ToLower().Contains(searchBy))
                    )
                    .ToListAsync();

                _baseViewModel.ChangeState(BaseViewModel.SuccessMessage, HttpStatusCode.OK);
                return locations;
            }
            catch (Exception ex)
            {
                _baseViewModel.ChangeState(
                    BaseViewModel.ErrorMessage,
                    HttpStatusCode.InternalServerError);

                _baseViewModel.Exception = BaseViewModel.MapException(ex);
                return null;
            }
        }
        

        public async Task<IEnumerable<Location>> GetLocationsByCustGroupIdAsync(int custGroupId, string sortByColumn, bool SortDescendingOrder = false, string searchBy ="", int locationTypeId = 0)
        {
            try
            {
                if (locationTypeId > 0 && !_parameterValidator.ValidateLocationTypeUsers(locationTypeId))
                {
                    return null;
                }

                List<Location> locations;
                List<int> customerIds = new();
                List<int> custGroupIds = new() { custGroupId };
                if (custGroupId > 0)
                {
                    if (User.Role != UserRole.ConsignmentManager && !_parameterValidator.ValidateParameters(custGroupIds: custGroupIds))
                    {
                        return null;
                    }
                    customerIds = _dbContext.CustomerGroupMappings.Where(c => c.CustGroupId == custGroupId).Select(c => c.CustomerId).ToList();

                }
                IQueryable<Location> query;
                if (locationTypeId == 4)
                {
                    query =  _dbContext.Locations.Where(c => !c.isDeleted
                                                      && c.LocationTypeId == 4 && ((c.Name.ToLower().Contains(searchBy)) || (c.LocationType.Name.ToLower().Contains(searchBy))));
                }
                else
                {
                    query = _dbContext.Locations.Where(c => !c.isDeleted && (customerIds.Contains(c.CustomerId ?? 0))
                                                                           && ((c.Name.ToLower().Contains(searchBy)) || (c.LocationType.Name.ToLower().Contains(searchBy))));
                }

                switch (sortByColumn?.ToLower())
                {
                    case "name":
                        query = SortDescendingOrder
                            ? query.OrderByDescending(l => l.Name ?? "")
                            : query.OrderBy(l => l.Name ?? "");
                        break;

                    case "city":
                        query = SortDescendingOrder
                            ? query.OrderByDescending(l => l.City ?? "")
                            : query.OrderBy(l => l.City ?? "");
                        break;

                    case "state":
                        query = SortDescendingOrder
                            ? query.OrderByDescending(l => l.State != null ? l.State.Name : "")
                            : query.OrderBy(l => l.State != null ? l.State.Name : "");
                        break;

                    default:
                        // DEFAULT SORT: Name
                        query = SortDescendingOrder
                            ? query.OrderByDescending(l => l.Name ?? "")
                            : query.OrderBy(l => l.Name ?? "");
                        break;
                }
                locations = await query.ToListAsync();
                _baseViewModel.ChangeState(BaseViewModel.SuccessMessage, HttpStatusCode.OK);
                return locations;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Message: {ex.Message}\nSource: {ex.Source}");
                _baseViewModel.ChangeState(BaseViewModel.ErrorMessage, HttpStatusCode.InternalServerError);
                _baseViewModel.Exception = BaseViewModel.MapException(ex);
                return null;
            }
        }

        public async Task<Location> GetLocationByIdAsync(int id)
        {
            try
            {
                if (!_parameterValidator.ValidateLocationIds(id))
                {
                    return null;
                }

                var location = await _dbContext.Locations.FirstOrDefaultAsync(c => c.Id == id && !c.isDeleted);
                if (location == null)
                {
                    _baseViewModel.ChangeState("Location not found.", HttpStatusCode.BadRequest, id: id);
                    return null;
                }
                _baseViewModel.ChangeState(BaseViewModel.SuccessMessage, HttpStatusCode.OK, id: id);
                return location;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Message: {ex.Message}\nSource: {ex.Source}");
                _baseViewModel.ChangeState(BaseViewModel.ErrorMessage, HttpStatusCode.InternalServerError);
                _baseViewModel.Exception = BaseViewModel.MapException(ex);
                return null;
            }
        }

        public async Task<IEnumerable<Location>> GetLocationsForCustomerGroupsAsync(
int customerId,
string searchBy = "")
        {
            try
            {
                // 1. Get all group IDs for the given customer
                var custGroupIds = await _dbContext.CustomerGroupMappings
                    .Where(cgm => cgm.CustomerId == customerId)
                    .Select(cgm => cgm.CustGroupId)
                    .Distinct()
                    .ToListAsync();
                if (!custGroupIds.Any())
                    return Enumerable.Empty<Location>();
                // 2. Get all customer IDs under those groups
                var customerIds = await _dbContext.CustomerGroupMappings
                    .Where(cgm => custGroupIds.Contains(cgm.CustGroupId))
                    .Select(cgm => cgm.CustomerId)
                    .Distinct()
                    .ToListAsync();
                // 3. Fetch locations
                var locations = await _dbContext.Locations
                    .Include(l => l.LocationType)
                    .Where(l =>
                        !l.isDeleted &&
                        l.LocationTypeId == 2 &&
                        l.CustomerId.HasValue &&
                        customerIds.Contains(l.CustomerId.Value) &&
                        (string.IsNullOrEmpty(searchBy) ||
                            l.Name.ToLower().Contains(searchBy.ToLower()) ||
                            l.LocationType!.Name.ToLower().Contains(searchBy.ToLower()))
                    )
                    .ToListAsync();
                _baseViewModel.ChangeState(BaseViewModel.SuccessMessage, HttpStatusCode.OK);
                return locations;
            }
            catch (Exception ex)
            {
                _baseViewModel.ChangeState(BaseViewModel.ErrorMessage, HttpStatusCode.InternalServerError);
                _baseViewModel.Exception = BaseViewModel.MapException(ex);
                return null;
            }
        }

        public async Task<Location> AddLocationAsync(AddLocationViewModel model)
        {
            try
            {
                if (model.LocationTypeId > 0 && !_parameterValidator.ValidateLocationTypeUsers(model.LocationTypeId))
                {
                    return null;
                }
                if (model.Id > 0 && !_parameterValidator.ValidateLocationIds(model.Id))
                {
                    return null;
                }
                List<int> custGroupIds = new();
                int customerId = 0;
                if (model.CustomerGroupId > 0)
                {
                    custGroupIds.Add(model.CustomerGroupId.Value);
                    if (!_parameterValidator.ValidateParameters(custGroupIds: custGroupIds))
                    {
                        return null;
                    }
                    var customer = _dbContext.Customers.FirstOrDefault(c => c.CustGroupId == model.CustomerGroupId && c.Active && !c.isDeleted);
                    if (customer != null)
                    {
                        customerId = customer.Id;
                    }
                }
                var existingNickName = _dbContext.Locations.FirstOrDefault(l => l.NickName != null && model.NickName != null && !string.IsNullOrEmpty(l.NickName) && l.NickName.ToLower() == model.NickName.ToLower());
                var existingCustomer = await _dbContext.Customers.FirstOrDefaultAsync(c => c.Id == customerId && !c.isDeleted);
                if (existingCustomer != null || model.LocationTypeId == (int)LocationTypeEnum.ServiceCenterLocation)
                {
                    if (model.Id <= 0)
                    {
                        if(existingNickName != null) 
                        {
                            _baseViewModel.ChangeState("This Nick Name is already taken.", HttpStatusCode.BadRequest, id: 0);
                            return null;
                        }
                        var locationModel = _mapper.Map<Location>(model);
                        if (model.LocationTypeId > 0)
                        {
                            var locationType = await _dbContext.LocationTypes.FirstOrDefaultAsync(l => l.Id == model.LocationTypeId);
                            if (locationType != null)
                            {
                                locationModel.LocationType = locationType;
                            }
                        }
                        if (model.StateId > 0)
                        {
                            var state = await _dbContext.States.FirstOrDefaultAsync(l => l.Id == model.StateId);
                            if (state != null)
                            {
                                locationModel.State = state;
                            }
                        }
                        if (model.LocationTypeId == (int)LocationTypeEnum.CustomerLocation)
                            if (customerId > 0)
                            {
                                locationModel.CustomerId = customerId;
                            }
                            else
                            {
                                _baseViewModel.ChangeState("Customer not found.", HttpStatusCode.BadRequest);
                                return null;
                            }
                        //if (!PhoneNumberUtils.IsValidPhoneNumber(model.PhoneNumber, model.CountryId))
                        //{
                        //    _baseViewModel.ChangeState("Invalid phone number format for Country selected.", HttpStatusCode.BadRequest, id: locationModel.Id);
                        //    return null;
                        //}
                        await _dbContext.Locations.AddAsync(locationModel);
                        var saved = await _dbContext.SaveChangesAsync();
                        if (saved > 0)
                            _baseViewModel.ChangeState(BaseViewModel.SuccessMessage, HttpStatusCode.Created, id: locationModel.Id);

                        return locationModel;
                    }

                    var updatedLocation = await _dbContext.Locations.FirstOrDefaultAsync(l => l.Id == model.Id && (l.CustomerId == customerId || l.LocationTypeId == (int)LocationTypeEnum.ServiceCenterLocation));
                    if (updatedLocation != null)
                    {
                        if (existingNickName != null && existingNickName.NickName != updatedLocation.NickName)
                        {
                            _baseViewModel.ChangeState("This Nick Name is already taken.", HttpStatusCode.BadRequest, id: 0);
                            return null;
                        }
                        updatedLocation.Name = model.Name;
                        updatedLocation.NickName = model.NickName;
                        updatedLocation.Address = model.Address;
                        updatedLocation.City = model.City;
                        updatedLocation.Zip = model.Zip;
                        updatedLocation.PhoneNumber = model.PhoneNumber;
                        updatedLocation.LocationPartyName = (model.LocationPartyModel != null) ? model.LocationPartyModel.Name : "";
                        updatedLocation.LocationPartyPhoneNumber = (model.LocationPartyModel != null) ? model.LocationPartyModel.PhoneNumber : "";
                        updatedLocation.Latitude = model.Latitude;
                        updatedLocation.Longitude = model.Longitude;
                        var country = _dbContext.Country.FirstOrDefault(c => c.Id == model.CountryId);
                        if (country != null)
                        {
                            updatedLocation.Country = country;
                            updatedLocation.CountryId = country.Id;
                        }
                        //updatedLocation.RegionId = model.RegionId;
                        if (model.LocationTypeId > 0)
                        {
                            var locationType = await _dbContext.LocationTypes.FirstOrDefaultAsync(c => c.Id == model.LocationTypeId);
                            if (locationType != null)
                            {
                                updatedLocation.LocationType = locationType;
                            }
                        }
                        if (model.StateId > 0)
                        {
                            var state = await _dbContext.States.FirstOrDefaultAsync(l => l.Id == model.StateId);
                            if (state != null)
                            {
                                updatedLocation.State = state;
                            }
                        }
                        //if (!PhoneNumberUtils.IsValidPhoneNumber(model.PhoneNumber, model.CountryId))
                        //{
                        //    _baseViewModel.ChangeState("Invalid phone number format for Country selected.", HttpStatusCode.BadRequest, id: updatedLocation.Id);
                        //    return null;
                        //}

                        var saved = await _dbContext.SaveChangesAsync();
                        if (saved > 0)
                            _baseViewModel.ChangeState("Location details updated successfully", HttpStatusCode.OK, id: updatedLocation.Id);
                        else
                            _baseViewModel.ChangeState("No changes made to location details", HttpStatusCode.NotModified, id: updatedLocation.Id);
                        return updatedLocation;
                    }
                    else
                    {
                        _baseViewModel.ChangeState("No Location found for the customer", HttpStatusCode.NotFound, id: 0);
                        return null;
                    }

                }
                _baseViewModel.ChangeState("Customer not found.", HttpStatusCode.BadRequest);
                return null;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Message: {ex.Message}\nSource: {ex.Source}");
                _baseViewModel.ChangeState(BaseViewModel.ErrorMessage, HttpStatusCode.InternalServerError);
                _baseViewModel.Exception = BaseViewModel.MapException(ex);
                return null;
            }
        }

        public async Task<Location> DeleteLocationAsync(int id)
        {
            try
            {
                if (id > 0 && !_parameterValidator.ValidateLocationIds(id))
                {
                    return null;
                }
                var deletedLocation = await GetLocationByIdAsync(id);
                if (deletedLocation == null)
                    return null;

                deletedLocation.isDeleted = true;
                var users = await _dbContext.User.Where(l => l.Id == deletedLocation.Id).ToListAsync();
                foreach (var user in users)
                {
                    var distributionLists = _dbContext.DistributionList.Where(x => x.OwnerId == user.Id).ToList();
                    foreach (var list in distributionLists)
                    {
                        list.OwnerId = null;
                    }
                    var distributionListMembers = _dbContext.DistributionListMember.Where(x => x.GroupMemberId == user.Id);
                    foreach (var listMember in distributionListMembers)
                    {
                        _dbContext.Remove(listMember);
                    }
                    _dbContext.Remove(user);
                }
                var deleted = await _dbContext.SaveChangesAsync();
                if (deleted > 0)
                    _baseViewModel.ChangeState("Location deleted successfully.", HttpStatusCode.OK, id: deletedLocation.Id);
                else
                    _baseViewModel.ChangeState("Could not delete location.", HttpStatusCode.OK, id: deletedLocation.Id);

                return deletedLocation;
            }
            catch (Exception ex)
            {
                _baseViewModel.ChangeState(BaseViewModel.ErrorMessage, HttpStatusCode.InternalServerError);
                _baseViewModel.Exception = BaseViewModel.MapException(ex);
                return null;
            }
        }

        public async Task<bool> LocationExists(int id)
        {
            try
            {
                return await _dbContext.Locations.AnyAsync(c => c.Id == id && !c.isDeleted);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Message: {ex.Message}\nSource: {ex.Source}");
                _baseViewModel.ChangeState(BaseViewModel.ErrorMessage, HttpStatusCode.InternalServerError);
                _baseViewModel.Exception = BaseViewModel.MapException(ex);
                return false;
            }
        }
        public async Task<IEnumerable<Location>> GetAllLocations()
        {
            try
            {
                var locations = await _dbContext.Locations.Where(l => !l.isDeleted).ToListAsync();
                _baseViewModel.ChangeState(BaseViewModel.SuccessMessage, HttpStatusCode.OK);
                return locations;
            }
            catch (Exception ex)
            {
                _baseViewModel.ChangeState(BaseViewModel.ErrorMessage, HttpStatusCode.InternalServerError);
                _baseViewModel.Exception = BaseViewModel.MapException(ex);
                return null;
            }
        }

        public async Task<IEnumerable<Location>> GetLocationsByCustomerId(int customerId, int? locationTypeId = 0, bool allFFLocationsRequired = false)
        {
            try
            {
                if (locationTypeId > 0 && !_parameterValidator.ValidateLocationTypeUsers(locationTypeId ?? 0))
                {
                    return null;
                }
                if (User.Role == UserRole.ConsignmentManager || User.Role == UserRole.ConsignmentUser)
                {
                    var customerIds = _dbContext.ConsignedCustomer.Select(c => c.CustomerId).ToList();
                    if (!customerIds.Contains(customerId))
                    {
                        _baseViewModel.ChangeStatePopup("You are not authorized to perform operations for this customer. ", HttpStatusCode.InternalServerError);
                        return null;
                    }
                }
                else
                {
                    if (customerId > 0)
                    {
                        List<int> custIds = new List<int>() { customerId };
                        if (!_parameterValidator.ValidateParameters(cusIds: custIds))
                        {
                            return null;
                        }
                    }
                }
                var locations = await _dbContext.Locations.Where(l => ((l.CustomerId == customerId) || (allFFLocationsRequired ? (l.Customer != null && l.Customer.IsFreightForwarder) : (false))) && !l.isDeleted && (locationTypeId == 0 || ((locationTypeId == (int)LocationTypeEnum.ConsignedLocation) ? l.IsConsigned == true : l.IsConsigned != true))).ToListAsync();
                _baseViewModel.ChangeState(BaseViewModel.SuccessMessage, HttpStatusCode.OK);
                return locations;
            }
            catch (Exception ex)
            {
                _baseViewModel.ChangeState(BaseViewModel.ErrorMessage, HttpStatusCode.InternalServerError);
                _baseViewModel.Exception = BaseViewModel.MapException(ex);
                return null;
            }
        }
        public async Task<IEnumerable<Location>> GetLocationsByCustomerGroupId(int customerGroupId, int? locationTypeId = 0)
        {
            try
            {
                if (locationTypeId > 0 && !_parameterValidator.ValidateLocationTypeUsers(locationTypeId ?? 0))
                {
                    return null;
                }

                List<int> customerIdsForCustGroup = new();
                List<int> custGroupIds = new() { customerGroupId };
                if (customerGroupId > 0)
                {
                    customerIdsForCustGroup = _dbContext.CustomerGroupMappings.Where(c => c.CustGroupId == customerGroupId && c.CustGroup.IsCustom).Select(c => c.CustomerId).ToList();
                }

                var currentUserMapping = _dbContext.UserMappings.FirstOrDefault(u => u.UserId == User.UserId);
                var currentUserCustomerId = currentUserMapping?.CustomerId;
                if (User.Role == UserRole.ConsignmentManager || User.Role == UserRole.ConsignmentUser)
                {
                    var customerIds = _dbContext.ConsignedCustomer.Select(c => c.CustomerId).ToList();
                    if (!customerIds.Intersect(customerIdsForCustGroup).Any())
                    {
                        _baseViewModel.ChangeStatePopup("You are not authorized to perform operations for this customer. ", HttpStatusCode.InternalServerError);
                        return null;
                    }
                }
                else
                {
                    if (customerIdsForCustGroup.Count > 0 && !_parameterValidator.ValidateParameters(custGroupIds: custGroupIds))
                    {
                        return null;
                    }
                }
                var locations = await _dbContext.Locations.Where(l => customerIdsForCustGroup.Contains(l.CustomerId ?? 0) && !l.isDeleted && (locationTypeId == 0 || ((locationTypeId == (int)LocationTypeEnum.ConsignedLocation) ? l.IsConsigned == true : l.IsConsigned != true))).ToListAsync();
                _baseViewModel.ChangeState(BaseViewModel.SuccessMessage, HttpStatusCode.OK);
                return locations;
            }
            catch (Exception ex)
            {
                _baseViewModel.ChangeState(BaseViewModel.ErrorMessage, HttpStatusCode.InternalServerError);
                _baseViewModel.Exception = BaseViewModel.MapException(ex);
                return null;
            }
        }

        public async Task<IEnumerable<Location>> GetLocationsByCustomerIdForCompanyUser(int userId, bool isReturnToCustomer, int custGroupId = 0, bool selfLocationRequired = false)
        {
            try
            {
                List<int> customerIdsForCustGroup = new();
                List<int> custGroupIds = new() { custGroupId };
                CustGroup custGroup = null;
                if (custGroupId > 0 && !_parameterValidator.ValidateParameters(custGroupIds: custGroupIds))
                {
                    return null;
                }
                if (custGroupId > 0)
                {
                    customerIdsForCustGroup = _dbContext.CustomerGroupMappings.Where(c => c.CustGroupId == custGroupId && c.CustGroup.IsCustom).Select(c => c.CustomerId).ToList();
                    custGroup = _dbContext.CustGroups.FirstOrDefault(c => c.Id == custGroupId);
                }

                var userMapping = await _dbContext.UserMappings.FirstOrDefaultAsync(u => u.User.Id == userId);
                var userLocation = (userMapping != null) ? userMapping.Location : null;
                var ffLocations = _dbContext.Locations.Where(l => !l.isDeleted && l.Active && l.Customer != null && l.Customer.IsFreightForwarder).Select(l => l.Id).ToList();
                var locations = await _dbContext.Locations.Where(l => (!l.IsConsigned && l.LocationTypeId == (int)LocationTypeEnum.ServiceCenterLocation) || ((custGroupId == 0 || customerIdsForCustGroup.Contains(l.CustomerId ?? 0) || (custGroup != null && custGroup.IsFreightForwarder && (ffLocations.Contains(l.Id)))) && !l.isDeleted && (selfLocationRequired || (l.Id != ((userLocation != null) ? userLocation.Id : 0))))).ToListAsync();

                //if (!isReturnToCustomer && custGroupId > 0)
                //{
                //    var custGroup = _dbContext.CustGroups.FirstOrDefault(c => c.Id == custGroupId);
                //    List<int> customerIdsForCustGroup = _dbContext.CustomerGroupMappings.Include(m => m.Customer).Where(c => c.CustGroupId == custGroupId || (custGroup != null && custGroup.IsFreightForwarder && c.Customer.IsFreightForwarder)).Select(x => x.Customer.Id).ToList();

                //    locations = await _dbContext.Locations.Where(l => (customerIdsForCustGroup.Contains(l.CustomerId ?? 0) || (!l.IsConsigned && l.LocationTypeId == (int)LocationTypeEnum.ServiceCenterLocation)) && !l.isDeleted).ToListAsync();
                //}
                //else if (customerId > 0)
                //{
                //    locations = await _dbContext.Locations.Where(l => (l.CustomerId == customerId)).ToListAsync();
                //}
                _baseViewModel.ChangeState(BaseViewModel.SuccessMessage, HttpStatusCode.OK);
                return locations;
            }
            catch (Exception ex)
            {
                _baseViewModel.ChangeState(BaseViewModel.ErrorMessage, HttpStatusCode.InternalServerError);
                _baseViewModel.Exception = BaseViewModel.MapException(ex);
                return null;
            }
        }
        public async Task<IEnumerable<Location>> GetLocationsByOrderId(int orderId)
        {
            try
            {
                var order = _dbContext.Orders.FirstOrDefault(o => o.Id == orderId && !o.isDeleted);
                if (order == null)
                {
                    _baseViewModel.ChangeState("Invalid Order Number", HttpStatusCode.BadRequest);
                    return null;
                }
                List<int> custIds = new() { order.CustomerId };
                var customerIds=_dbContext.Customers.Where(m=>m.CustGroupId == order.Customer.CustGroupId).Select(m=>m.Id).ToList();
                if (!_parameterValidator.ValidateParameters(cusIds: custIds))
                {
                    return null;
                }
                List<Location> locations = new();
                
                if (order != null && order.OrderType != null)// && order.OrderType.Type == OrderTypeEnum.Transfer.ToString()
                {
                    if (order != null && order.ShipTo != null)
                    {
                        if (order.OrderTypeId == (int)OrderTypeEnum.Transfer)
                        {
                            locations.Add(order.ShipTo);
                        }
                        else
                        {
                            if (order.ShipTo.NotUsedQT)
                            {
                                var ffCustomerIDs = _dbContext.Customers.Where(c => !c.isDeleted && c.Active && c.IsFreightForwarder).Select(c => c.Id).ToList();
                                if (!order.ShipTo.isDeleted && order.ShipTo.Active)
                                {
                                    locations.Add(order.ShipTo);
                                }
                                var ffLocations = await _dbContext.Locations.Where(l => ffCustomerIDs.Contains(l.CustomerId ?? 0) && l.Id != order.ShipTo.Id && !l.isDeleted && l.Active).ToListAsync();
                                locations.AddRange(ffLocations);
                            }
                            else
                            {
                                locations.Add(order.ShipTo);
                            }
                        }
                    }
                    else
                    {
                        locations = await _dbContext.Locations.Where(l => l.CustomerId.HasValue && customerIds.Contains(l.CustomerId.Value) && !l.isDeleted).ToListAsync();
                    }
                }
                _baseViewModel.ChangeState(BaseViewModel.SuccessMessage, HttpStatusCode.OK);
                return locations;
            }
            catch (Exception ex)
            {
                _baseViewModel.ChangeState(BaseViewModel.ErrorMessage, HttpStatusCode.InternalServerError);
                _baseViewModel.Exception = BaseViewModel.MapException(ex);
                return null;
            }
        }

        public async Task<IEnumerable<Location>> GetConsignedLocations()
        {
            try
            {
                var consignedCustomers = _dbContext.ConsignedCustomer.Where(c => !c.isDeleted && c.Active).Select(c => c.CustomerId).ToList();
                var locations = await _dbContext.Locations.Where(l => l.IsConsigned && consignedCustomers.Contains(l.CustomerId ?? 0) && l.Active && !l.isDeleted).ToListAsync();
                _baseViewModel.ChangeState(BaseViewModel.SuccessMessage, HttpStatusCode.OK);
                return locations;
            }
            catch (Exception ex)
            {
                _baseViewModel.ChangeState(BaseViewModel.ErrorMessage, HttpStatusCode.InternalServerError);
                _baseViewModel.Exception = BaseViewModel.MapException(ex);
                return null;
            }
        }

        public async Task<IEnumerable<Location>> GetLocationsByLocationType(int[] locationIds)
        {
            try
            {
                foreach (var locationType in locationIds)
                {
                    if (!_parameterValidator.ValidateLocationTypeUsers(locationType))
                    {
                        return null;
                    }
                }
                var locations = await _dbContext.Locations.Where(l => locationIds.Contains((int)l.LocationTypeId) && l.Active && !l.isDeleted).ToListAsync();
                _baseViewModel.ChangeState(BaseViewModel.SuccessMessage, HttpStatusCode.OK);
                return locations;
            }
            catch (Exception ex)
            {
                _baseViewModel.ChangeState(BaseViewModel.ErrorMessage, HttpStatusCode.InternalServerError);
                _baseViewModel.Exception = BaseViewModel.MapException(ex);
                return null;
            }
        }

        public async Task<IEnumerable<Location>> GetServiceCenterLocations()
        {
            try
            {
                var locations = await _dbContext.Locations.Where(l => l.LocationTypeId == 4 && l.Active && !l.isDeleted).ToListAsync();
                _baseViewModel.ChangeState(BaseViewModel.SuccessMessage, HttpStatusCode.OK);
                return locations;
            }
            catch (Exception ex)
            {
                _baseViewModel.ChangeState(BaseViewModel.ErrorMessage, HttpStatusCode.InternalServerError);
                _baseViewModel.Exception = BaseViewModel.MapException(ex);
                return null;
            }
        }

        public async Task<IEnumerable<Location>> GetLocationsByRegion(int regionId)
        {
            try
            {
                if (regionId > 0)
                {
                    List<int> regionIds = new List<int>() { regionId };
                    if (!_parameterValidator.ValidateParameters(regIds: regionIds))
                    {
                        return null;
                    }
                }
                var locations = await _dbContext.Locations.Where(l => l.RegionId == regionId && l.LocationTypeId == 4 && l.Active && !l.isDeleted).ToListAsync();
                _baseViewModel.ChangeState(BaseViewModel.SuccessMessage, HttpStatusCode.OK);
                return locations;
            }
            catch (Exception ex)
            {
                _baseViewModel.ChangeState(BaseViewModel.ErrorMessage, HttpStatusCode.InternalServerError);
                _baseViewModel.Exception = BaseViewModel.MapException(ex);
                return null;
            }
        }

        public async Task<IEnumerable<Location>> GetLocationsByCustGroup(int custGroupId)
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
                var customers = _dbContext.CustomerGroupMappings.Where(c => c.CustGroupId == custGroupId).Select(c => c.CustomerId).ToList();
                var locations = await _dbContext.Locations.Where(l => customers.Contains(l.CustomerId ?? 0) && l.Active && !l.isDeleted).ToListAsync();
                _baseViewModel.ChangeState(BaseViewModel.SuccessMessage, HttpStatusCode.OK);
                return locations;
            }
            catch (Exception ex)
            {
                _baseViewModel.ChangeState(BaseViewModel.ErrorMessage, HttpStatusCode.InternalServerError);
                _baseViewModel.Exception = BaseViewModel.MapException(ex);
                return null;
            }
        }

        public async Task<BaseViewModel> GetUserLocations(int userId, string userRole, bool onlyConsignedRequired = false, bool onlyCustomerRequired = false, bool addMoreInfo = false)
        {
            if (userId == 0 || string.IsNullOrEmpty(userRole))
            {
                _baseViewModel.ChangeState("Invalid User.", HttpStatusCode.BadRequest);
                return _baseViewModel;
            }
            else
            {
                List<Location> locations = new();
                var userMapping = _dbContext.UserMappings.FirstOrDefault(m => m.UserId == userId);
                if (userMapping == null)
                {
                    _baseViewModel.ChangeState("Invalid User.", HttpStatusCode.BadRequest);
                    return _baseViewModel;
                }
                else
                {
                    switch (userRole)
                    {
                        //case UserRole.CustomerAdmin:
                        //    if (onlyConsignedRequired)
                        //    {
                        //        locations = _dbContext.Locations.Where(m => m.Active && !m.isDeleted && userMapping.CustomerId.HasValue && m.IsConsigned && m.CustomerId == userMapping.CustomerId.Value).ToList();
                        //    }
                        //    else if (onlyCustomerRequired)
                        //    {
                        //        locations = _dbContext.Locations.Where(m => m.Active && !m.isDeleted && userMapping.CustomerId.HasValue && !m.IsConsigned && m.CustomerId == userMapping.CustomerId.Value).ToList();
                        //    }
                        //    else
                        //    {
                        //        locations = _dbContext.Locations.Where(m => m.Active && !m.isDeleted && userMapping.CustomerId.HasValue && m.CustomerId == userMapping.CustomerId.Value).ToList();
                        //    }
                        //    break;
                        case UserRole.CustomerManager:
                        case UserRole.CustomerUser:
                            if (onlyConsignedRequired)
                            {
                                locations = _dbContext.Locations.Where(m => m.Active && !m.isDeleted && userMapping.LocationId.HasValue && m.IsConsigned && m.Id == userMapping.LocationId.Value).ToList();
                            }
                            else if (onlyCustomerRequired)
                            {
                                locations = _dbContext.Locations.Where(m => m.Active && !m.isDeleted && userMapping.LocationId.HasValue && !m.IsConsigned && m.Id == userMapping.LocationId.Value).ToList();
                            }
                            else
                            {
                                locations = _dbContext.Locations.Where(m => m.Active && !m.isDeleted && userMapping.LocationId.HasValue && m.Id == userMapping.LocationId.Value).ToList();
                            }
                            break;
                        case UserRole.CustomerAdmin:
                        case UserRole.GlobalCompanyAdmin:
                            {
                                var custIds = _dbContext.CustomerGroupMappings.Where(c => c.CustGroupId == userMapping.CustGroupId.Value).Select(c => c.CustomerId).ToList();
                                var locationsAtDifferentLocations = _dbContext.QuiltLocations.Where(q => custIds.Contains(q.Order.CustomerId) && q.CurrentLocation != null).Select(q => q.LocationId);
                                if (onlyConsignedRequired)
                                {
                                    locations = _dbContext.Locations.Where(m => m.Active && !m.isDeleted && userMapping.CustGroupId.HasValue && m.IsConsigned && (custIds.Contains((m.Customer != null) ? m.Customer.Id : 0) || locationsAtDifferentLocations.Contains(m.Id))).ToList();
                                }
                                else if (onlyCustomerRequired)
                                {
                                    locations = _dbContext.Locations.Where(m => m.Active && !m.isDeleted && userMapping.CustGroupId.HasValue && !m.IsConsigned && (custIds.Contains((m.Customer != null) ? m.Customer.Id : 0) || locationsAtDifferentLocations.Contains(m.Id))).ToList();
                                }
                                else
                                {
                                    locations = _dbContext.Locations.Where(m => m.Active && !m.isDeleted && userMapping.CustGroupId.HasValue && (custIds.Contains((m.Customer != null) ? m.Customer.Id : 0) || locationsAtDifferentLocations.Contains(m.Id))).ToList();
                                }
                            }
                            break;
                        default: break;
                    }
                }
                var locationData = locations.Select(l => new GenericViewModel()
                {
                    Id = l.Id,
                    Name = addMoreInfo ? User.Role != UserRole.MasterAdmin && User.Role != UserRole.ServiceCenterManager && User.Role != UserRole.ServiceCenterUser && !string.IsNullOrEmpty(l.NickName) ? l.NickName : l.Name + (string.IsNullOrEmpty(l.City) ? "" : "," + l.City) + (l.State == null ? "" : "," + l.State?.Name) : User.Role != UserRole.MasterAdmin && User.Role != UserRole.ServiceCenterManager && User.Role != UserRole.ServiceCenterUser && !string.IsNullOrEmpty(l.NickName) ? l.NickName :l.Name
                });
                _baseViewModel.ChangeState("Success", HttpStatusCode.OK, 0, locationData);
                return _baseViewModel;
            }
        }

    }
}

