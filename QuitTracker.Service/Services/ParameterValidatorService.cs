using QuiltTracker.Data;
using QuiltTracker.Data.Enum;
using QuiltTracker.Shared.Utilities;
using QuiltTracker.Shared.ViewModel;
using QuitTracker.Service.Helpers;
using QuitTracker.Service.IServices;
using System.Linq;
using System.Net;

namespace QuitTracker.Service.Services
{
    public class ParameterValidatorService : IParameterValidatorService
    {
        private readonly QTDBContext _dbContext;
        private readonly BaseViewModel _baseViewModel;

        public ParameterValidatorService(BaseViewModel baseViewModel, QTDBContext dbContext)
        {
            _baseViewModel = baseViewModel;
            _dbContext = dbContext;
        }
        public bool ValidateRolePermissions(int roleId)
        {
            switch (User.Role)
            {
                case UserRole.ServiceCenterManager:
                    if (roleId != (int)UserRoleEnum.ServiceCenterUser)
                    {
                        _baseViewModel.ChangeState("You are not authorized to perform operations for this role.", HttpStatusCode.BadRequest);
                        return false;
                    }
                    break;
                //case UserRole.CustomerAdmin:
                //    if (roleId != (int)UserRoleEnum.CustomerManager && roleId != (int)UserRoleEnum.CustomerUser)
                //    {
                //        _baseViewModel.ChangeState("You are not authorized to perform operations for this role.", HttpStatusCode.BadRequest);
                //        return false;
                //    }
                //    break;
                case UserRole.CustomerManager:
                    if (roleId != (int)UserRoleEnum.CustomerUser)
                    {
                        _baseViewModel.ChangeState("You are not authorized to perform operations for this role.", HttpStatusCode.BadRequest);
                        return false;
                    }
                    break;
                case UserRole.ConsignmentAdmin:
                    if (roleId != (int)UserRoleEnum.ConsignmentManager && roleId != (int)UserRoleEnum.ConsignmentUser)
                    {
                        _baseViewModel.ChangeState("You are not authorized to perform operations for this role.", HttpStatusCode.BadRequest);
                        return false;
                    }
                    break;
                case UserRole.ConsignmentManager:
                    if (roleId != (int)UserRoleEnum.ConsignmentUser)
                    {
                        _baseViewModel.ChangeState("You are not authorized to perform operations for this role.", HttpStatusCode.BadRequest);
                        return false;
                    }
                    break;
                case UserRole.CustomerAdmin:
                case UserRole.GlobalCompanyAdmin:
                    if (roleId != (int)UserRoleEnum.CustomerAdmin && roleId != (int)UserRoleEnum.CustomerManager && roleId != (int)UserRoleEnum.CustomerUser)
                    {
                        _baseViewModel.ChangeState("You are not authorized to perform operations for this role.", HttpStatusCode.BadRequest);
                        return false;
                    }
                    break;
            }
            return true;
        }
        public bool ValidateParameters(List<int>? cusIds = null, List<int>? locatIds = null, List<int>? regIds = null, List<int>? custGroupIds = null)
        {
            //var currentUserMapping = _dbContext.UserMappings.FirstOrDefault(u => u.UserId == User.UserId);
            var currentUserLocationId = User.LocationId;
            var currentUserCustomerId = User.CustomerId;
            //var currentUserRegionId = currentUserMapping?.RegionId;
            var currentUserCustGroupId = User.CustGroupId;
            
            
            switch (User.Role)
            {
                //case UserRole.MasterAdmin:
                //    if (cusIds != null && cusIds.Count() > 0)
                //    {
                //        var locationIDs = _dbContext.Locations.Where(l => cusIds.Contains(l.CustomerId ?? 0) && !l.isDeleted && l.Active).Select(l => l.Id).ToList();
                //        if (locatIds != null && locatIds.Count() > 0 && !ValidateLocationsForRole(locatIds, locationIDs))
                //        {
                //            return false;
                //        }
                //    }
                //    break;
                //case UserRole.ServiceCenterManager:
                //    if (cusIds != null && cusIds.Count() > 0)
                //    {
                //        var locationIDs = _dbContext.Locations.Where(l => cusIds.Contains(l.CustomerId ?? 0) && !l.isDeleted && l.Active).Select(l => l.Id).ToList();
                //        if (locatIds != null && locatIds.Count() > 0 && !ValidateLocationsForRole(locatIds, locationIDs))
                //        {
                //            return false;
                //        }
                //    }
                //    break;
                //case UserRole.ServiceCenterUser:
                //    if (cusIds != null && cusIds.Count() > 0)
                //    {
                //        var locationIDs = _dbContext.Locations.Where(l => cusIds.Contains(l.CustomerId ?? 0) && !l.isDeleted && l.Active).Select(l => l.Id).ToList();
                //        if (locatIds != null && locatIds.Count() > 0 && !ValidateLocationsForRole(locatIds, locationIDs))
                //        {
                //            return false;
                //        }
                //    }
                //    break;
                //case UserRole.CustomerAdmin:
                //    if (cusIds != null && cusIds.Count() > 0 && currentUserCustomerId != null && !ValidateCustomerForRole(cusIds, currentUserCustomerId ?? 0))
                //    {
                //        return false;
                //    }
                //    var locationIds = _dbContext.Locations.Where(l => l.CustomerId == currentUserCustomerId && !l.isDeleted && l.Active).Select(l => l.Id).ToList();
                //    if (locatIds != null && locatIds.Count() > 0 && !ValidateLocationsForRole(locatIds, locationIds))
                //    {
                //        return false;
                //    }
                //    if (regIds != null && regIds.Count() > 0 && currentUserRegionId != null && !ValidateRegionForRole(regIds, currentUserRegionId ?? 0))
                //    {
                //        return false;
                //    }
                //    break;
                case UserRole.CustomerManager:
                    if (cusIds != null && cusIds.Count() > 0 && currentUserCustomerId != null && !ValidateCustomerForRole(cusIds, currentUserCustomerId ?? 0))
                    {
                        bool retValue = false;
                        var customerForFFOrderForCustomerUsers = _dbContext.QuiltLocations.Where(q => q.Active && !q.isDeleted 
                        //&& q.Order.OrderStatusId != (int)OrderStatusEnum.Closed 
                        && q.QuiltStatusId == 1 && q.CurrentLocation != null && q.CurrentLocation.CustomerId.Value == currentUserCustomerId).Select(q => q.Order.CustomerId).Distinct().ToList();
                        //if (customerForFFOrderForCustomerUsers != null && customerForFFOrderForCustomerUsers.Count > 0)
                        //{
                        //    retValue = ValidateCustomersForRole(cusIds, customerForFFOrderForCustomerUsers);
                        //}
                        //else
                        //{
                        //    retValue = false;
                        //}
                        //return retValue;
                    }
                    if (locatIds != null && locatIds.Count() > 0 && currentUserLocationId != null && !ValidateLocationForRole(locatIds, currentUserLocationId ?? 0))
                    {
                        return false;
                    }
                    //if (regIds != null && regIds.Count() > 0 && currentUserRegionId != null && !ValidateRegionForRole(regIds, currentUserRegionId ?? 0))
                    //{
                    //    return false;
                    //}
                    break;
                case UserRole.CustomerUser:
                    if (cusIds != null && cusIds.Count() > 0 && currentUserCustomerId != null && !ValidateCustomerForRole(cusIds, currentUserCustomerId ?? 0))
                    {
                        var customerForFFOrderForCustomerUsers = _dbContext.QuiltLocations.Where(q => q.Active && !q.isDeleted 
                        //&& q.Order.OrderStatusId != (int)OrderStatusEnum.Closed 
                        && q.QuiltStatusId == 1 && q.CurrentLocation != null && q.CurrentLocation.CustomerId.Value == currentUserCustomerId).Select(q => q.Order.CustomerId).ToList();
                        bool retValue = false;

                        //if (customerForFFOrderForCustomerUsers != null && customerForFFOrderForCustomerUsers.Count > 0)
                        //{
                        //    retValue = ValidateCustomersForRole(cusIds, customerForFFOrderForCustomerUsers);
                        //}
                        //else
                        //{
                        //    retValue = false;
                        //}
                        //return retValue;
                    }
                    if (locatIds != null && locatIds.Count() > 0 && currentUserLocationId != null && !ValidateLocationForRole(locatIds, currentUserLocationId ?? 0))
                    {
                        return false;
                    }
                    //if (regIds != null && regIds.Count() > 0 && currentUserRegionId != null && !ValidateRegionForRole(regIds, currentUserRegionId ?? 0))
                    //{
                    //    return false;
                    //}
                    break;
                case UserRole.ConsignmentAdmin:
                    var custIds = _dbContext.ConsignedCustomer.Where(c => c.Active && !c.isDeleted).Select(c => c.CustomerId).ToList();
                    if (cusIds != null && cusIds.Count() > 0 && !ValidateCustomersForRole(cusIds, custIds))
                    {
                        return false;
                    }
                    var locIds = _dbContext.Locations.Where(l => ((cusIds != null && cusIds.Count() > 0) ? (cusIds.Contains(l.CustomerId ?? 0)) : ((custIds != null && custIds.Count() > 0) ? custIds.Contains(l.CustomerId ?? 0) : false)) && l.IsConsigned && !l.isDeleted && l.Active).Select(l => l.Id).ToList();
                    if (locatIds != null && locatIds.Count() > 0 && !ValidateLocationsForRole(locatIds, locIds))
                    {
                        return false;
                    }
                    break;
                case UserRole.ConsignmentManager:
                    if (cusIds != null && cusIds.Count() > 0 && currentUserCustomerId != null && !ValidateCustomerForRole(cusIds, currentUserCustomerId ?? 0))
                    {
                        return false;
                    }
                    if (locatIds != null && locatIds.Count() > 0 && currentUserLocationId != null && !ValidateLocationForRole(locatIds, currentUserLocationId ?? 0))
                    {
                        return false;
                    }
                    //if (regIds != null && regIds.Count() > 0 && currentUserRegionId != null && !ValidateRegionForRole(regIds, currentUserRegionId ?? 0))
                    //{
                    //    return false;
                    //}
                    break;
                case UserRole.ConsignmentUser:
                    if (cusIds != null && cusIds.Count() > 0 && currentUserCustomerId != null && !ValidateCustomerForRole(cusIds, currentUserCustomerId ?? 0))
                    {
                        return false;
                    }
                    if (locatIds != null && locatIds.Count() > 0 && currentUserLocationId != null && !ValidateLocationForRole(locatIds, currentUserLocationId ?? 0))
                    {
                        return false;
                    }
                    //if (regIds != null && regIds.Count() > 0 && currentUserRegionId != null && !ValidateRegionForRole(regIds, currentUserRegionId ?? 0))
                    //{
                    //    return false;
                    //}
                    break;
                case UserRole.CustomerAdmin:
                case UserRole.GlobalCompanyAdmin:
                    if ((cusIds != null && cusIds.Count() > 0) || (locatIds != null && locatIds.Count() > 0))
                    {
                        var customerIDs = _dbContext.CustomerGroupMappings.Where(c => ((custGroupIds != null && custGroupIds.Count() > 0) ? custGroupIds.Contains(c.CustGroupId) : c.CustGroupId == currentUserCustGroupId)).Select(c => c.CustomerId).ToList();
                        var customerForFFOrder = _dbContext.QuiltLocations.Where(q => q.Active && !q.isDeleted 
                        //&& q.Order.OrderStatusId != (int)OrderStatusEnum.Closed 
                        && q.QuiltStatusId == 1 && q.CurrentLocation != null && customerIDs
                        .Contains(q.CurrentLocation.CustomerId.Value)).Select(q => q.Order.CustomerId).ToList();

                        if (cusIds != null && cusIds.Count() > 0)
                        {

                            if (!ValidateCustomersForRole(cusIds, customerIDs))
                            {
                                bool retValue = false;

                                if (customerForFFOrder != null && customerForFFOrder.Count > 0)
                                {
                                    retValue = ValidateCustomersForRole(cusIds, customerForFFOrder);
                                }
                                else
                                {
                                    retValue = false;
                                }
                                return retValue;
                            }
                        }
                        //var locationsForCustomerOrder = _dbContext.QuiltLocations.Where(q => customerIDs.Contains(q.Order.CustomerId) && q.QuiltStatusId == 1 && q.CurrentLocation != null).Select(q => q.LocationId).ToList();
                        if (locatIds != null && locatIds.Count() > 0)
                        {
                            var ffCustomerIds = _dbContext.Customers.Where(c => c.IsFreightForwarder && !c.isDeleted && c.Active).Select(c => c.Id).ToList();
                            var locations = _dbContext.QuiltLocations.Where(q => q.Order.Customer.SpecialCustomer && customerIDs.Contains(q.Order.CustomerId) && q.LocationId != 0).Select(q => q.LocationId).ToList();
                            var locIDs = _dbContext.Locations.Where(l => customerIDs != null && (customerIDs.Contains(l.CustomerId ?? 0) || ffCustomerIds.Contains(l.CustomerId ?? 0) || locations.Contains(l.Id) || customerForFFOrder.Contains(l.CustomerId ?? 0) ||l.LocationTypeId==(int)LocationTypeEnum.ServiceCenterLocation) && !l.isDeleted && l.Active).Select(l => l.Id).ToList();
                            if (!ValidateLocationsForRole(locatIds, locIDs))
                            {
                                return false;
                            }
                        }
                    }
                    break;
            }
            return true;
        }

        private bool ValidateCustomerForRole(List<int> currentCustomerIds, int customerId)
        {
            if (currentCustomerIds.Exists(c => c != customerId))
            {
                _baseViewModel.ChangeState("You are not authorized to perform operations for this customer.", HttpStatusCode.BadRequest);
                return false;
            }
            return true;
        }

        private bool ValidateCustomersForRole(List<int> currentCustomerIds, List<int> customerIds)
        {
            if (currentCustomerIds.Exists(c => !customerIds.Contains(c)))
            {
                _baseViewModel.ChangeState("You are not authorized to perform operations for this customer.", HttpStatusCode.BadRequest);
                return false;
            }
            return true;
        }
        private bool ValidateLocationForRole(List<int> currentLocationIds, int locationId)
        {
            if (currentLocationIds.Exists(l => l != locationId))
            {
                _baseViewModel.ChangeState("You are not authorized to perform operations for this location.", HttpStatusCode.BadRequest);
                return false;
            }
            return true;
        }

        private bool ValidateLocationsForRole(List<int> currentLocationIds, List<int> locationIds)
        {
            if (currentLocationIds.Exists(l => !locationIds.Contains(l)))
            {
                _baseViewModel.ChangeState("You are not authorized to perform operations for this location.", HttpStatusCode.BadRequest);
                return false;
            }
            return true;
        }

        private bool ValidateRegionForRole(List<int> currentRegionIds, int regionId)
        {
            if (currentRegionIds.Exists(r => r != regionId))
            {
                _baseViewModel.ChangeState("You are not authorized to perform operations for this region.", HttpStatusCode.BadRequest);
                return false;
            }
            return true;
        }

        private bool ValidateRegionsForRole(List<int> currentRegionIds, List<int> regionIds)
        {
            if (currentRegionIds.Exists(r => !regionIds.Contains(r)))
            {
                _baseViewModel.ChangeState("You are not authorized to perform operations for this region.", HttpStatusCode.BadRequest);
                return false;
            }
            return true;
        }

        public bool ValidateUsers(int userId)
        {
            var currentCustGroup = _dbContext.UserMappings.FirstOrDefault(u => u.UserId == User.UserId);
            var custGroup = _dbContext.UserMappings.FirstOrDefault(u => u.UserId == userId);
            switch (User.Role)
            {
                case UserRole.CustomerAdmin:
                    if (custGroup != null && currentCustGroup != null && currentCustGroup.CustGroupId != custGroup.CustGroupId && custGroup.CustGroup != null && !custGroup.CustGroup.IsCustom)
                    {
                        _baseViewModel.ChangeState("You are not authorized to perform operations for this user.", HttpStatusCode.BadRequest);
                        return false;
                    }
                    break;
                case UserRole.GlobalCompanyAdmin:
                    if (custGroup != null && currentCustGroup != null && custGroup.CustGroup != null && custGroup.CustGroup.IsCustom)
                    {
                        var customers = _dbContext.CustomerGroupMappings.Where(m => m.CustGroupId == currentCustGroup.CustGroupId).Select(m => m.Customer.CustGroupId).ToList();
                        if ((currentCustGroup.CustGroupId != custGroup.CustGroupId && !customers.Contains(custGroup.CustGroupId.Value)))
                        {
                            _baseViewModel.ChangeState("You are not authorized to perform operations for this user.", HttpStatusCode.BadRequest);
                            return false;
                        }
                    }
                    else
                    {
                        _baseViewModel.ChangeState("You are not authorized to perform operations for this user.", HttpStatusCode.BadRequest);
                        return false;
                    }
                    break;
                case UserRole.CustomerManager:
                case UserRole.CustomerUser:
                case UserRole.ConsignmentManager:
                case UserRole.ConsignmentUser:
                    if (custGroup != null && currentCustGroup != null && currentCustGroup.CustGroupId != custGroup.CustGroupId && currentCustGroup.LocationId != custGroup.LocationId)
                    {
                        _baseViewModel.ChangeState("You are not authorized to perform operations for this user.", HttpStatusCode.BadRequest);
                        return false;
                    }
                    break;
                case UserRole.ServiceCenterManager:
                case UserRole.ServiceCenterUser:
                    if (custGroup != null && currentCustGroup != null && currentCustGroup.LocationId != custGroup.LocationId)
                    {
                        _baseViewModel.ChangeState("You are not authorized to perform operations for this user.", HttpStatusCode.BadRequest);
                        return false;
                    }
                    break;
                case UserRole.MasterAdmin:
                    return true;
            }

            return true;
        }

        public bool ValidateLocationTypeUsers(int locationTypeId)
        {
            switch (User.Role)
            {
                case UserRole.CustomerAdmin:
                case UserRole.GlobalCompanyAdmin:
                case UserRole.CustomerManager:
                case UserRole.CustomerUser:
                    if (locationTypeId != (int)LocationTypeEnum.CustomerLocation)
                    {
                        _baseViewModel.ChangeState("You are not authorized to perform operations for this location type.", HttpStatusCode.BadRequest);
                        return false;
                    }
                    break;
                case UserRole.ConsignmentAdmin:
                case UserRole.ConsignmentManager:
                case UserRole.ConsignmentUser:
                    if (_dbContext.Locations.FirstOrDefault(c => !c.isDeleted && c.IsConsigned && c.Active) == null)
                    {
                        _baseViewModel.ChangeState("You are not authorized to perform operations for this location type.", HttpStatusCode.BadRequest);
                        return false;
                    }
                    break;
                case UserRole.ServiceCenterManager:
                case UserRole.ServiceCenterUser:
                    if (locationTypeId != (int)LocationTypeEnum.ServiceCenterLocation)
                    {
                        _baseViewModel.ChangeState("You are not authorized to perform operations for this location type.", HttpStatusCode.BadRequest);
                        return false;
                    }
                    break;
                case UserRole.MasterAdmin:
                    return true;
            }

            return true;
        }

        public bool ValidateLocationIds(int locationId)
        {
            int? customerId = _dbContext.Locations.FirstOrDefault(c => c.Id == locationId && !c.isDeleted && c.Active)?.CustomerId;
            List<int> customerIdsForCustGroup = new();
            if (customerId > 0)
            {
                customerIdsForCustGroup = _dbContext.CustomerGroupMappings.Where(c => c.CustomerId == customerId).Select(c => c.CustGroupId).ToList();
            }
            if (!ValidateParameters(custGroupIds: customerIdsForCustGroup))
            {
                return false;
            }
            return true;
        }

        public bool ValidateLocationForRole(List<int?> locationIds)
        {
            var currentCustGroup = _dbContext.UserMappings.FirstOrDefault(u => u.UserId == User.UserId);
            switch (User.Role)
            {
                case UserRole.CustomerAdmin:
                case UserRole.GlobalCompanyAdmin:
                    if (currentCustGroup != null && currentCustGroup.CustGroupId > 0)
                    {
                        List<int> customerIdsForCustGroup = _dbContext.CustomerGroupMappings.Where(c => c.CustGroupId == currentCustGroup.CustGroupId).Select(c => c.CustomerId).ToList();

                        List<int> locations = _dbContext.Locations.Where(c => customerIdsForCustGroup.Contains(c.CustomerId ?? 0) && !c.isDeleted).Select(c => c.Id).ToList();
                        if (!locations.Any(l => locationIds.Contains(l)))
                        {
                            _baseViewModel.ChangeState("You are not authorized to perform operations for this user.", HttpStatusCode.BadRequest);
                            return false;
                        }
                    }
                    break;
                case UserRole.ServiceCenterManager:
                case UserRole.ServiceCenterUser:
                case UserRole.CustomerManager:
                case UserRole.CustomerUser:
                case UserRole.ConsignmentManager:
                case UserRole.ConsignmentUser:
                    if (!locationIds.Contains(currentCustGroup?.LocationId))
                    {
                        _baseViewModel.ChangeState("You are not authorized to perform operations for this user.", HttpStatusCode.BadRequest);
                        return false;
                    }
                    break;
                case UserRole.ConsignmentAdmin:
                    var customerIds = _dbContext.ConsignedCustomer.Select(c => c.CustomerId).ToList();
                    List<int> userLocations = _dbContext.Locations.Where(c => customerIds.Contains(c.CustomerId ?? 0) && !c.isDeleted).Select(c => c.Id).ToList();
                    if (!userLocations.Any(l => locationIds.Contains(l)))
                    {
                        _baseViewModel.ChangeState("You are not authorized to perform operations for this user.", HttpStatusCode.BadRequest);
                        return false;
                    }
                    break;
                case UserRole.MasterAdmin:
                    return true;
            }
            return true;
        }

    }
}
