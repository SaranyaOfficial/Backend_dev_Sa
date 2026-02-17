using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QuiltTracker.Data.Enum;
using QuiltTracker.Data.Model.Customer;
using QuiltTracker.Shared.Utilities;
using QuiltTracker.Shared.ViewModel;
using QuiltTracker.Shared.ViewModel.Customer;
using QuitTracker.Service.IServices;
using System.Security.Claims;

namespace QuiltTracker.Api.Controllers
{
    [Route("api/[controller]")]
    [Authorize]
    public class LocationsController : ControllerBase
    {
        private readonly ILocationService _locationService;
        private readonly IGenericService _genericService;
        private readonly IMapper _mapper;
        private readonly BaseViewModel _baseViewModel;

        public LocationsController(ILocationService locationService, IGenericService genericService, IMapper mapper, BaseViewModel baseViewModel)
        {
            this._locationService = locationService;
            this._genericService = genericService;
            this._mapper = mapper;
            this._baseViewModel = baseViewModel;
        }

        [AuthorizeForExistingUser(UserRole.MasterAdmin, UserRole.CustomerAdmin, UserRole.CustomerManager, UserRole.ServiceCenterManager, UserRole.ConsignmentAdmin, UserRole.ConsignmentManager, UserRole.GlobalCompanyAdmin)]
        [HttpGet("GetLocationDetailsByCustomerGroupId/{customerGroupId:int}")]
        public async Task<IActionResult> GetLocationsByCustomerGroupId([FromQuery] LocationParameters parameters, int customerGroupId)
        {
            try
            {
                int custGroupId = 0;
                var role = User.FindFirst(ClaimTypes.Role)?.Value;
                if (!string.IsNullOrEmpty(role) && (role == UserRole.CustomerAdmin || role == UserRole.CustomerManager || role == UserRole.GlobalCompanyAdmin))
                {
                    int.TryParse(User.Claims.Where(c => c.Type == "CustGroupId").Select(x => x.Value).FirstOrDefault(), out custGroupId);
                }
                else
                {
                    custGroupId = customerGroupId;
                }
                var locations = await _locationService.GetLocationsByCustGroupIdAsync(custGroupId, parameters.SortByColumn, parameters.SortDescendingOrder, parameters.SearchBy.ToLower(), parameters.LocationTypeId);
                if (locations == null)
                    return StatusCode((int)_baseViewModel.statusCode, _baseViewModel);

                var pagedList = PagedList<Location>.ToPagedList(locations, parameters.PageNumber, parameters.PageSize);
                _baseViewModel.Data = new
                {
                    TotalCount = pagedList.TotalCount,
                    PageNumber = pagedList.PageNumber,
                    PageSize = pagedList.PageSize,
                    TotalPages = pagedList.TotalPages,
                    HasPrevious = pagedList.HasPrevious,
                    HasNext = pagedList.HasNext,
                    Locations = _mapper.Map<List<LocationViewModel>>(pagedList)
                };
                return Ok(_baseViewModel);
            }
            catch (Exception)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, _baseViewModel); ;
            }
        }

        [AuthorizeForExistingUser(UserRole.MasterAdmin, UserRole.CustomerAdmin, UserRole.CustomerManager, UserRole.ServiceCenterManager, UserRole.ConsignmentAdmin, UserRole.ConsignmentManager, UserRole.GlobalCompanyAdmin)]
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetLocation(int id)
        {
            try
            {
                var location = await _locationService.GetLocationByIdAsync(id);
                if (location == null)
                    return StatusCode((int)_baseViewModel.statusCode, _baseViewModel);

                _baseViewModel.Data = _mapper.Map<LocationViewModel>(location);
                return Ok(_baseViewModel);
            }
            catch (Exception)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, _baseViewModel); ;
            }
        }

        [AuthorizeForExistingUser(UserRole.MasterAdmin, UserRole.CustomerAdmin, UserRole.GlobalCompanyAdmin, UserRole.ConsignmentAdmin)]
        [HttpPost]
        public async Task<IActionResult> AddLocation([FromBody] AddLocationViewModel model)
        {
            try
            {
                int custGroupId = 0;
                var role = User.FindFirst(ClaimTypes.Role)?.Value;
                if (!string.IsNullOrEmpty(role) && (role == UserRole.CustomerAdmin))
                {
                    int.TryParse(User.Claims.Where(c => c.Type == "CustGroupId").Select(x => x.Value).FirstOrDefault(), out custGroupId);
                    model.CustomerGroupId = custGroupId;
                }
                if (model.Id > 0)
                {
                    if (!await _locationService.LocationExists(model.Id))
                        return NotFound();

                    var updatedLocation = await _locationService.AddLocationAsync(model);
                    if (updatedLocation == null)
                        return StatusCode((int)_baseViewModel.statusCode, _baseViewModel);

                    _baseViewModel.Data = model;
                    return Ok(_baseViewModel);

                }
                var newLocation = await _locationService.AddLocationAsync(model);

                if (newLocation == null)
                    return StatusCode((int)_baseViewModel.statusCode, _baseViewModel);
                model.Id = newLocation.Id;
                _baseViewModel.Data = model;
                return Ok(_baseViewModel);
            }
            catch (Exception)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, _baseViewModel); ;
            }
        }

        [AuthorizeForExistingUser(UserRole.MasterAdmin)]
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteLocation(int id)
        {
            try
            {
                var deletedLocation = await _locationService.DeleteLocationAsync(id);
                if (deletedLocation == null)
                    return StatusCode((int)_baseViewModel.statusCode, _baseViewModel);

                _baseViewModel.Data = _mapper.Map<LocationViewModel>(deletedLocation);
                return Ok(_baseViewModel);
            }
            catch (Exception)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, _baseViewModel); ;
            }
        }

        [AuthorizeForExistingUser(UserRole.MasterAdmin, UserRole.CustomerAdmin, UserRole.CustomerManager, UserRole.CustomerUser, UserRole.ServiceCenterManager, UserRole.ServiceCenterUser, UserRole.ConsignmentAdmin, UserRole.ConsignmentManager, UserRole.GlobalCompanyAdmin)]
        [HttpGet("GetAllLocations")]
        public async Task<IActionResult> GetAllLocations()
        {
            var locations = await _locationService.GetAllLocations();
            if (locations == null)
                return StatusCode((int)_baseViewModel.statusCode, _baseViewModel);


            _baseViewModel.Data = locations.Select(l => new GenericViewModel()
            {
                Id = l.Id,
                Name = QuitTracker.Service.Helpers.User.Role != UserRole.MasterAdmin && QuitTracker.Service.Helpers.User.Role != UserRole.ServiceCenterManager && QuitTracker.Service.Helpers.User.Role != UserRole.ServiceCenterUser && !string.IsNullOrEmpty(l.NickName) ? l.NickName : l.Name
            });
            return Ok(_baseViewModel);

        }


        [AuthorizeForExistingUser(UserRole.MasterAdmin, UserRole.CustomerAdmin, UserRole.CustomerManager, UserRole.CustomerUser, UserRole.ServiceCenterManager, UserRole.CustomerUser, UserRole.ConsignmentAdmin, UserRole.ConsignmentManager, UserRole.ConsignmentUser, UserRole.GlobalCompanyAdmin, UserRole.ServiceCenterUser)]
        [HttpGet("GetLocationsByCustomerId/{customerId:int}")]
        public async Task<IActionResult> GetLocationsByCustomerId(int customerId, int? locationTypeId = 0, bool allFFLocationsRequired = false)
        {

            var locations = await _locationService.GetLocationsByCustomerId(customerId, locationTypeId, allFFLocationsRequired);
            if (locations == null)
                return StatusCode((int)_baseViewModel.statusCode, _baseViewModel);


            _baseViewModel.Data = locations.Select(l => new GenericViewModel()
            {
                Id = l.Id,
                Name = QuitTracker.Service.Helpers.User.Role != UserRole.MasterAdmin && QuitTracker.Service.Helpers.User.Role != UserRole.ServiceCenterManager && QuitTracker.Service.Helpers.User.Role != UserRole.ServiceCenterUser && !string.IsNullOrEmpty(l.NickName) ? l.NickName : l.Name + (string.IsNullOrEmpty(l.City) ? "" : "," + l.City) + (l.State == null ? "" : "," + l.State?.Name)
            });
            return Ok(_baseViewModel);

        }

        [AuthorizeForExistingUser(UserRole.MasterAdmin, UserRole.CustomerAdmin, UserRole.CustomerManager, UserRole.CustomerUser, UserRole.ServiceCenterManager, UserRole.CustomerUser, UserRole.ConsignmentAdmin, UserRole.ConsignmentManager, UserRole.ConsignmentUser, UserRole.GlobalCompanyAdmin)]
        [HttpGet("GetLocationsByCustomerGroupId/{customerGroupId:int}")]
        public async Task<IActionResult> GetLocationsByCustomerGroupId(int customerGroupId, int? locationTypeId = 0)
        {

            var locations = await _locationService.GetLocationsByCustomerGroupId(customerGroupId, locationTypeId);
            if (locations == null)
                return StatusCode((int)_baseViewModel.statusCode, _baseViewModel);


            _baseViewModel.Data = locations.Select(l => new GenericViewModel()
            {
                Id = l.Id,
                Name = QuitTracker.Service.Helpers.User.Role != UserRole.MasterAdmin && QuitTracker.Service.Helpers.User.Role != UserRole.ServiceCenterManager && QuitTracker.Service.Helpers.User.Role != UserRole.ServiceCenterUser && !string.IsNullOrEmpty(l.NickName) ? l.NickName : l.Name + (string.IsNullOrEmpty(l.City) ? "" : "," + l.City) + (l.State == null ? "" : "," + l.State?.Name)
            });
            return Ok(_baseViewModel);

        }

        //[AuthorizeForExistingUser]
        //[HttpGet("GetLocationsByCustomerIdForCompanyUser/{customerId:int}")]
        //public async Task<IActionResult> GetLocationsByCustomerIdForCompanyUser(int customerId, bool isReturnToCustomer)
        //{
        //    var role = User.FindFirst(ClaimTypes.Role)?.Value;
        //    int custGroupId = 0;
        //    int userId = Int32.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value);
        //    if (!string.IsNullOrEmpty(role) && (role == UserRole.GlobalCompanyAdmin || role == UserRole.CustomerAdmin))
        //    {
        //        int.TryParse(User.Claims.Where(c => c.Type == "CustGroupId").Select(x => x.Value).FirstOrDefault(), out custGroupId);
        //    }
        //    var locations = await _locationService.GetLocationsByCustomerIdForCompanyUser(customerId, userId, isReturnToCustomer, custGroupId);
        //    if (locations == null)
        //        return StatusCode((int)_baseViewModel.statusCode, _baseViewModel);


        //    _baseViewModel.Data = locations.Select(l => new GenericViewModel()
        //    {
        //        Id = l.Id,
        //        Name = l.Name + (string.IsNullOrEmpty(l.City) ? "" : "," + l.City) + (l.State == null ? "" : "," + l.State?.Name)
        //    });
        //    return Ok(_baseViewModel);

        //}

        [AuthorizeForExistingUser]
        [HttpGet("GetLocationsByCustomerGroupIdForCompanyUser/{customerGroupId:int}")]
        public async Task<IActionResult> GetLocationsByCustomerGroupIdForCompanyUser(int customerGroupId, bool isReturnToCustomer, bool selfLocationRequired = false)
        {
            var role = User.FindFirst(ClaimTypes.Role)?.Value;
            int custGroupId = 0;
            int userId = Int32.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value);
            if (!string.IsNullOrEmpty(role) && (role == UserRole.GlobalCompanyAdmin || role == UserRole.CustomerAdmin || role == UserRole.CustomerManager || role == UserRole.CustomerUser))
            {
                int.TryParse(User.Claims.Where(c => c.Type == "CustGroupId").Select(x => x.Value).FirstOrDefault(), out custGroupId);
            }
            else
            {
                custGroupId = customerGroupId;
            }
            var locations = await _locationService.GetLocationsByCustomerIdForCompanyUser(userId, isReturnToCustomer, custGroupId, selfLocationRequired);
            if (locations == null)
                return StatusCode((int)_baseViewModel.statusCode, _baseViewModel);


            _baseViewModel.Data = locations.Select(l => new GenericViewModel()
            {
                Id = l.Id,
                Name = QuitTracker.Service.Helpers.User.Role != UserRole.MasterAdmin && QuitTracker.Service.Helpers.User.Role != UserRole.ServiceCenterManager && QuitTracker.Service.Helpers.User.Role != UserRole.ServiceCenterUser && !string.IsNullOrEmpty(l.NickName) ? l.NickName : l.Name + (string.IsNullOrEmpty(l.City) ? "" : "," + l.City) + (l.State == null ? "" : "," + l.State?.Name)
            });
            return Ok(_baseViewModel);

        }

        [AuthorizeForExistingUser(UserRole.MasterAdmin, UserRole.CustomerAdmin, UserRole.CustomerManager, UserRole.CustomerUser, UserRole.ServiceCenterManager, UserRole.ServiceCenterUser, UserRole.ConsignmentAdmin, UserRole.ConsignmentManager, UserRole.ConsignmentUser, UserRole.GlobalCompanyAdmin)]
        [HttpGet("GetLocationsByOrderId")]
        public async Task<IActionResult> GetLocationsByOrderId(int orderId)
        {
            var role = User.FindFirst(ClaimTypes.Role)?.Value;
            int custGroupId = 0;
            if (!string.IsNullOrEmpty(role) && (role == UserRole.GlobalCompanyAdmin || role == UserRole.CustomerAdmin))
            {
                int.TryParse(User.Claims.Where(c => c.Type == "CustGroupId").Select(x => x.Value).FirstOrDefault(), out custGroupId);
            }
            var locations = await _locationService.GetLocationsByOrderId(orderId);
            if (locations == null)
                return StatusCode((int)_baseViewModel.statusCode, _baseViewModel);


            _baseViewModel.Data = locations.Select(l => new GenericViewModel()
            {
                Id = l.Id,
                Name = QuitTracker.Service.Helpers.User.Role != UserRole.MasterAdmin && QuitTracker.Service.Helpers.User.Role != UserRole.ServiceCenterManager && QuitTracker.Service.Helpers.User.Role != UserRole.ServiceCenterUser && !string.IsNullOrEmpty(l.NickName) ? l.NickName : l.Name + (string.IsNullOrEmpty(l.City) ? "" : ("," + l.City)) + (l.State == null ? "" : ("," + l.State?.Name))
            });
            return Ok(_baseViewModel);

        }

        [AuthorizeForExistingUser(UserRole.MasterAdmin, UserRole.ConsignmentAdmin, UserRole.ConsignmentManager)]
        [HttpGet("GetConsignedLocations")]
        public async Task<IActionResult> GetConsignedLocations()
        {

            var locations = await _locationService.GetConsignedLocations();
            if (locations == null)
                return StatusCode((int)_baseViewModel.statusCode, _baseViewModel);


            _baseViewModel.Data = locations.Select(l => new GenericViewModel()
            {
                Id = l.Id,
                Name = l.Name
            });
            return Ok(_baseViewModel);

        }

        [AuthorizeForExistingUser(UserRole.MasterAdmin, UserRole.ServiceCenterManager, UserRole.ServiceCenterUser, UserRole.ConsignmentAdmin, UserRole.ConsignmentManager)]
        [HttpGet("GetLocationsByLocationType")]
        public async Task<IActionResult> GetLocationsByLocationType(int[] locationIds)
        {

            var locations = await _locationService.GetLocationsByLocationType(locationIds);
            if (locations == null)
                return StatusCode((int)_baseViewModel.statusCode, _baseViewModel);


            _baseViewModel.Data = locations.Select(l => new GenericViewModel()
            {
                Id = l.Id,
                Name = l.Name
            });
            return Ok(_baseViewModel);

        }

        [AuthorizeForExistingUser(
        UserRole.MasterAdmin,
        UserRole.CustomerAdmin,
        UserRole.CustomerManager,
        UserRole.GlobalCompanyAdmin)]
                [HttpGet("GetLocationsByCustomerGroup/{custGroupId:int}")]
                public async Task<IActionResult> GetLocationsByCustomerGroup(
        LocationByCustomerGroupParameters parameters,
        int custGroupId)
                {
                    try
                    {
                        var locations = await _locationService
                            .GetLocationsForCustomerGroupAsync(
                                custGroupId,
                                parameters.SearchBy?.ToLower() ?? string.Empty);

                        if (locations == null)
                            return StatusCode((int)_baseViewModel.statusCode, _baseViewModel);

                        _baseViewModel.Data = locations.Select(l => new
                        {
                            id = l.Id,
                            name = l.Name +
                                   (string.IsNullOrEmpty(l.City) ? "" : ("," + l.City)) +
                                   (l.State == null ? "" : ("," + l.State.Name))
                        });

                        return Ok(_baseViewModel);
                    }
                    catch (Exception)
                    {
                        return StatusCode(StatusCodes.Status500InternalServerError, _baseViewModel);
                    }
                }


        [AuthorizeForExistingUser(UserRole.MasterAdmin)]
        [HttpGet("GetLocationsByRegion")]
        public async Task<IActionResult> GetLocationsByRegion(int regionId)
        {

            var locations = await _locationService.GetLocationsByRegion(regionId);
            if (locations == null)
                return StatusCode((int)_baseViewModel.statusCode, _baseViewModel);


            _baseViewModel.Data = locations.Select(l => new GenericViewModel()
            {
                Id = l.Id,
                Name = l.Name
            });
            return Ok(_baseViewModel);

        }

        [AuthorizeForExistingUser(UserRole.MasterAdmin,UserRole.ServiceCenterManager,UserRole.ServiceCenterUser)]
        [HttpGet("GetServiceCenterLocations")]
        public async Task<IActionResult> GetServiceCenterLocations()
        {
            var locations = await _locationService.GetServiceCenterLocations();
            if (locations == null)
                return StatusCode((int)_baseViewModel.statusCode, _baseViewModel);


            _baseViewModel.Data = locations.Select(l => new GenericViewModel()
            {
                Id = l.Id,
                Name = l.Name
            });
            return Ok(_baseViewModel);

        }

        [AuthorizeForExistingUser(UserRole.MasterAdmin, UserRole.ServiceCenterManager, UserRole.ServiceCenterUser, UserRole.CustomerAdmin, UserRole.GlobalCompanyAdmin, UserRole.CustomerManager, UserRole.CustomerUser)]
        [HttpGet("GetLocationsByCustGroup")]
        public async Task<IActionResult> GetLocationsByCustGroup(int custGroupId)
        {

            var locations = await _locationService.GetLocationsByCustGroup(custGroupId);
            if (locations == null)
                return StatusCode((int)_baseViewModel.statusCode, _baseViewModel);


            _baseViewModel.Data = locations.Select(l => new GenericViewModel()
            {
                Id = l.Id,
                Name = QuitTracker.Service.Helpers.User.Role != UserRole.MasterAdmin && QuitTracker.Service.Helpers.User.Role != UserRole.ServiceCenterManager && QuitTracker.Service.Helpers.User.Role != UserRole.ServiceCenterUser && !string.IsNullOrEmpty(l.NickName) ? l.NickName : l.Name
            });
            return Ok(_baseViewModel);

        }

        [AuthorizeForExistingUser(UserRole.MasterAdmin, UserRole.CustomerAdmin, UserRole.CustomerManager, UserRole.ServiceCenterManager, UserRole.ConsignmentAdmin, UserRole.ConsignmentManager, UserRole.GlobalCompanyAdmin)]
        [HttpGet("GetCustomerLocations")]
        public async Task<IActionResult> GetUserLocations(bool onlyConsignedRequired = false, bool onlyCustomerRequired = false, bool addMoreInfo = false)
        {
            var role = User.FindFirst(ClaimTypes.Role)?.Value;
            int userId;
            int.TryParse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value, out userId);
            await _locationService.GetUserLocations(userId, role, onlyConsignedRequired, onlyCustomerRequired, addMoreInfo);
            return StatusCode((int)_baseViewModel.statusCode, _baseViewModel);
        }
    }
}
