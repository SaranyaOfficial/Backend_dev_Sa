using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QuiltTracker.Shared.Utilities;
using QuiltTracker.Shared.ViewModel;
using QuiltTracker.Shared.ViewModel.Order;
using QuitTracker.Service.IServices;
using System.Security.Claims;

namespace QuiltTracker.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class GenericController : ControllerBase
    {
        private readonly IGenericService _genericService;
        private readonly IMapper _mapper;
        private readonly BaseViewModel _baseViewModel;

        public GenericController(IGenericService genericService, IMapper mapper, BaseViewModel baseViewModel)
        {
            this._genericService = genericService;
            this._mapper = mapper;
            this._baseViewModel = baseViewModel;
        }

        [AuthorizeForExistingUser(UserRole.MasterAdmin, UserRole.CustomerAdmin, UserRole.CustomerManager, UserRole.ServiceCenterManager, UserRole.ConsignmentAdmin, UserRole.ConsignmentManager, UserRole.GlobalCompanyAdmin)]
        [HttpGet("country")]
        public async Task<IActionResult> GetCountryData()
        {
            var country = await _genericService.GetCountriesAsync();
            if (country == null)
                return StatusCode((int)_baseViewModel.statusCode, _baseViewModel);

            _baseViewModel.Data = _mapper.Map<List<GenericViewModel>>(country);
            return Ok(_baseViewModel);
        }

        [AuthorizeForExistingUser(UserRole.MasterAdmin, UserRole.CustomerAdmin, UserRole.CustomerManager, UserRole.ServiceCenterManager, UserRole.ConsignmentAdmin, UserRole.ConsignmentManager, UserRole.GlobalCompanyAdmin)]
        [HttpGet("state/{countryId:int}")]
        public async Task<IActionResult> GetStateData(int countryId)
        {
            var statesList = await _genericService.GetStateByCountryId(countryId);
            if (statesList == null)
                return StatusCode((int)_baseViewModel.statusCode, _baseViewModel);

            _baseViewModel.Data = _mapper.Map<List<GenericViewModel>>(statesList);
            return Ok(_baseViewModel);
        }

        [AuthorizeForExistingUser(UserRole.MasterAdmin, UserRole.CustomerAdmin, UserRole.CustomerManager, UserRole.ServiceCenterManager, UserRole.ConsignmentAdmin, UserRole.ConsignmentManager, UserRole.GlobalCompanyAdmin)]
        [HttpGet("locationTypes")]
        public async Task<IActionResult> GetLocationsType()
        {

            var locationtypelist = await _genericService.GetLocationTypesAsync();
            if (locationtypelist == null)
                return StatusCode((int)_baseViewModel.statusCode, _baseViewModel);

            _baseViewModel.Data = _mapper.Map<List<GenericViewModel>>(locationtypelist);
            return Ok(_baseViewModel);
        }

        [AuthorizeForExistingUser(UserRole.MasterAdmin, UserRole.CustomerAdmin, UserRole.CustomerManager, UserRole.ServiceCenterManager, UserRole.ConsignmentAdmin, UserRole.ConsignmentManager, UserRole.GlobalCompanyAdmin)]
        [HttpGet("ordertypes")]
        public async Task<IActionResult> GetOrderTypes()
        {
            var orderTypes = await _genericService.GetOrderTypesAsync();
            if (orderTypes == null)
                return StatusCode((int)_baseViewModel.statusCode, _baseViewModel);

            _baseViewModel.Data = orderTypes.Select(t => new GenericViewModel()
            {
                Id = t.Id,
                Name = t.Type
            });
            return Ok(_baseViewModel);
        }

        [AuthorizeForExistingUser(UserRole.MasterAdmin, UserRole.CustomerAdmin, UserRole.CustomerManager, UserRole.ServiceCenterManager, UserRole.ConsignmentAdmin, UserRole.ConsignmentManager, UserRole.GlobalCompanyAdmin)]
        [HttpGet("orderstatuses")]
        public async Task<IActionResult> GetOrderStatuses()
        {
            var orderStatuses = await _genericService.GetOrderStatusesAsync();
            if (orderStatuses == null)
                return StatusCode((int)_baseViewModel.statusCode, _baseViewModel);

            _baseViewModel.Data = orderStatuses.Select(s => new GenericViewModel()
            {
                Id = s.Id,
                Name = s.Status
            });
            return Ok(_baseViewModel);
        }

        [AuthorizeForExistingUser(UserRole.MasterAdmin, UserRole.CustomerAdmin, UserRole.CustomerManager, UserRole.ServiceCenterManager, UserRole.ConsignmentAdmin, UserRole.ConsignmentManager, UserRole.GlobalCompanyAdmin)]
        [HttpGet("quilttypes")]
        public async Task<IActionResult> GetQuiltTypes()
        {
            var role = User.FindFirst(ClaimTypes.Role)?.Value;
            int userId = Int32.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value);
            var quiltTypes = await _genericService.GetQuiltTypesAsync();
            if (quiltTypes == null)
                return StatusCode((int)_baseViewModel.statusCode, _baseViewModel);

            return Ok(_baseViewModel);
        }

        [AuthorizeForExistingUser(UserRole.MasterAdmin, UserRole.CustomerAdmin, UserRole.CustomerManager, UserRole.ServiceCenterManager, UserRole.ConsignmentAdmin, UserRole.ConsignmentManager, UserRole.GlobalCompanyAdmin)]
        [HttpGet("GetQuiltTypesAndCustFacingDesc")]
        public async Task<IActionResult> GetQuiltTypesAndCustFacingDesc(int OrderTypeId)
        {
            var role = User.FindFirst(ClaimTypes.Role)?.Value;
            int userId = Int32.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value);
            var quiltTypes = await _genericService.GetQuiltTypesAndCustFacingDescAsync(role, userId, OrderTypeId);
            if (quiltTypes == null)
                return StatusCode((int)_baseViewModel.statusCode, _baseViewModel);

            return Ok(_baseViewModel);
        }

        [AuthorizeForExistingUser(UserRole.MasterAdmin, UserRole.CustomerAdmin, UserRole.CustomerManager, UserRole.ServiceCenterManager, UserRole.ConsignmentAdmin, UserRole.ConsignmentManager, UserRole.GlobalCompanyAdmin, UserRole.ServiceCenterUser)]
        [HttpGet("quiltstatuses")]
        public async Task<IActionResult> GetQuiltStatuses()
        {
            var quiltStatuses = await _genericService.GetQuiltStatusesAsync();
            if (quiltStatuses == null)
                return StatusCode((int)_baseViewModel.statusCode, _baseViewModel);

            _baseViewModel.Data = quiltStatuses.Select(s => new GenericViewModel()
            {
                Id = s.Id,
                Name = s.Status
            });
            return Ok(_baseViewModel);
        }

        [AuthorizeForExistingUser(UserRole.MasterAdmin, UserRole.CustomerAdmin, UserRole.CustomerManager, UserRole.ServiceCenterManager, UserRole.ConsignmentAdmin, UserRole.ConsignmentManager, UserRole.GlobalCompanyAdmin, UserRole.ServiceCenterUser)]
        [HttpGet("inactivequiltstatuses")]
        public async Task<IActionResult> GetInactiveQuiltStatuses()
        {
            var quiltStatuses = await _genericService.GetInActiveQuiltStatusesAsync();
            if (quiltStatuses == null)
                return StatusCode((int)_baseViewModel.statusCode, _baseViewModel);

            _baseViewModel.Data = quiltStatuses.Select(s => new GenericViewModel()
            {
                Id = s.Id,
                Name = s.Status
            });
            return Ok(_baseViewModel);
        }

        [AuthorizeForExistingUser(UserRole.MasterAdmin, UserRole.CustomerAdmin, UserRole.CustomerManager, UserRole.ServiceCenterManager, UserRole.ConsignmentAdmin, UserRole.ConsignmentManager, UserRole.GlobalCompanyAdmin, UserRole.ServiceCenterUser)]
        [HttpGet("palletstatuses")]
        public async Task<IActionResult> GetPalletStatuses()
        {
            var palletStatuses = await _genericService.GetPalletStatusesAsync();
            if (palletStatuses == null)
                return StatusCode((int)_baseViewModel.statusCode, _baseViewModel);

            _baseViewModel.Data = palletStatuses.Select(s => new GenericViewModel()
            {
                Id = s.Id,
                Name = s.Status
            });
            return Ok(_baseViewModel);
        }

        [AuthorizeForExistingUser(UserRole.MasterAdmin, UserRole.CustomerAdmin, UserRole.CustomerManager, UserRole.ServiceCenterManager, UserRole.ConsignmentAdmin, UserRole.ConsignmentManager, UserRole.GlobalCompanyAdmin, UserRole.ServiceCenterUser)]
        [HttpGet("companies")]
        public async Task<IActionResult> GetCompanies()
        {
            var companies = await _genericService.GetCompaniesAsync();
            if (companies == null)
                return StatusCode((int)_baseViewModel.statusCode, _baseViewModel);

            _baseViewModel.Data = companies;
            return Ok(_baseViewModel);
        }

        [AuthorizeForExistingUser(UserRole.MasterAdmin, UserRole.CustomerAdmin, UserRole.CustomerManager, UserRole.ServiceCenterManager, UserRole.ConsignmentAdmin, UserRole.ConsignmentManager, UserRole.GlobalCompanyAdmin)]
        [HttpGet("quiltstatusesForReconcile")]
        public async Task<IActionResult> GetQuiltStatusesForReconcile()
        {
            var quiltStatuses = await _genericService.GetQuiltStatusesForReconcileAsync();
            if (quiltStatuses == null)
                return StatusCode((int)_baseViewModel.statusCode, _baseViewModel);

            _baseViewModel.Data = quiltStatuses.Select(s => new GenericViewModel()
            {
                Id = s.Id,
                Name = s.Status
            });
            return Ok(_baseViewModel);
        }

        [AuthorizeForExistingUser]
        [HttpGet("shipmentETAs")]
        public async Task<IActionResult> GetShipmentETAs()
        {
            var shipmentETAs = await _genericService.GetShipmentETAsAsync();
            if (shipmentETAs == null)
                return StatusCode((int)_baseViewModel.statusCode, _baseViewModel);

            _baseViewModel.Data = shipmentETAs.Select(s => new GenericViewModel()
            {
                Id = s.Id,
                Name = s.ETA
            });
            return Ok(_baseViewModel);
        }

        [AuthorizeForExistingUser(UserRole.MasterAdmin, UserRole.CustomerAdmin, UserRole.CustomerManager, UserRole.ServiceCenterManager, UserRole.ConsignmentAdmin, UserRole.ConsignmentManager, UserRole.GlobalCompanyAdmin)]
        [HttpGet("shipmentTypes")]
        public async Task<IActionResult> GetShipmentTypes()
        {
            var shipmentTypes = await _genericService.GetShipmentTypesAsync();
            if (shipmentTypes == null)
                return StatusCode((int)_baseViewModel.statusCode, _baseViewModel);

            _baseViewModel.Data = shipmentTypes.Select(s => new GenericViewModel()
            {
                Id = s.Id,
                Name = s.Type
            });
            return Ok(_baseViewModel);
        }

        [AuthorizeForExistingUser(UserRole.MasterAdmin, UserRole.CustomerAdmin, UserRole.CustomerManager, UserRole.ServiceCenterManager, UserRole.ConsignmentAdmin, UserRole.ConsignmentManager, UserRole.GlobalCompanyAdmin)]
        [HttpGet("ReportType")]
        public async Task<IActionResult> GetReportType()
        {
            var role = User.FindFirst(ClaimTypes.Role)?.Value;
            if (string.IsNullOrEmpty(role))
                return StatusCode(StatusCodes.Status500InternalServerError, _baseViewModel);

            var ReportTypes = await _genericService.GetReportTypesAsync(role);
            if (ReportTypes == null)
                return StatusCode((int)_baseViewModel.statusCode, _baseViewModel);

            _baseViewModel.Data = ReportTypes.Select(r => new GenericViewModel()
            {
                Id = r.Id,
                Name = r.Name
            });
            return Ok(_baseViewModel);
        }
        //[AuthorizeForExistingUser(UserRole.MasterAdmin,UserRole.CustomerAdmin,UserRole.CustomerManager,UserRole.ServiceCenterManager,UserRole.ConsignmentAdmin,UserRole.ConsignmentManager,UserRole.GlobalCompanyAdmin)]
        //[HttpGet("RepairReportType")]
        //public async Task<IActionResult> GetRepairReportType()
        //{
        //    var role = User.FindFirst(ClaimTypes.Role)?.Value;
        //    if (string.IsNullOrEmpty(role))
        //        return StatusCode(StatusCodes.Status500InternalServerError, _baseViewModel);

        //    var repairReportTypes = await _genericService.GetRepairReportTypesAsync(role);

        //    if (repairReportTypes == null)
        //        return StatusCode((int)_baseViewModel.statusCode, _baseViewModel);

        //    _baseViewModel.Data = repairReportTypes.Select(r => new GenericViewModel()
        //    {
        //        Id = r.Id,
        //        Name = r.Name
        //    });

        //    return Ok(_baseViewModel);
        //}

        [AuthorizeForExistingUser(UserRole.MasterAdmin, UserRole.CustomerAdmin, UserRole.CustomerManager, UserRole.ServiceCenterManager, UserRole.ConsignmentAdmin, UserRole.ConsignmentManager, UserRole.GlobalCompanyAdmin)]
        [HttpGet("PartNumbers")]
        public async Task<IActionResult> GetPartNumbers()
        {
            var partNumbers = await _genericService.GetPartNumbersAsync();
            if (partNumbers == null)
                return StatusCode((int)_baseViewModel.statusCode, _baseViewModel);

            _baseViewModel.Data = partNumbers.Select(r => new PartNumberViewModel()
            {
                Id = r.Id,
                Name = r.PartNumber,
            });
            return Ok(_baseViewModel);
        }

        [AuthorizeForExistingUser(UserRole.MasterAdmin, UserRole.CustomerAdmin, UserRole.CustomerManager, UserRole.ServiceCenterManager, UserRole.ConsignmentAdmin, UserRole.ConsignmentManager, UserRole.GlobalCompanyAdmin)]
        [HttpGet("GetPartNumbersForAutomatedPallet")]
        public async Task<IActionResult> PartNumbersForAutomatedPallet()
        {
            var partNumbers = await _genericService.GetPartNumbersForAutomatedPalletAsync();
            if (partNumbers == null)
                return StatusCode((int)_baseViewModel.statusCode, _baseViewModel);

            _baseViewModel.Data = partNumbers.Select(r => new PartNumberViewModel()
            {
                Id = r.Id,
                Name = r.PartNumber,
                MaxQuilts = r.MaxQuilts
            });

            return Ok(_baseViewModel);
        }

        [AuthorizeForExistingUser(UserRole.MasterAdmin, UserRole.CustomerAdmin, UserRole.CustomerManager, UserRole.ConsignmentAdmin, UserRole.ConsignmentManager, UserRole.GlobalCompanyAdmin)]
        [HttpGet("CustGroups")]
        public async Task<IActionResult> GetCustGroups(bool? customGroupRequired)
        {
            var custGroups = await _genericService.GetCustGroupsAsync(customGroupRequired);
            if (custGroups == null)
                return StatusCode((int)_baseViewModel.statusCode, _baseViewModel);

            _baseViewModel.Data = custGroups.Select(r => new GenericViewModel()
            {
                Id = r.Id,
                Name = r.Name,
            });
            return Ok(_baseViewModel);
        }

        [AuthorizeForExistingUser(UserRole.GlobalCompanyAdmin)]
        [HttpGet("CustGroupsForGlobalAdmin")]
        public async Task<IActionResult> GetCustGroupsForGlobalAdmin()
        {
            var role = User.FindFirst(ClaimTypes.Role)?.Value;
            int custGroupId = 0;
            if (!string.IsNullOrEmpty(role) && (role == UserRole.GlobalCompanyAdmin))
            {
                int.TryParse(User.Claims.Where(c => c.Type == "CustGroupId").Select(x => x.Value).FirstOrDefault(), out custGroupId);
            }
            var custGroups = await _genericService.GetCustGroupsForGlobalAdminAsync(custGroupId);
            if (custGroups == null)
                return StatusCode((int)_baseViewModel.statusCode, _baseViewModel);
            _baseViewModel.Data = custGroups.Select(r => new GenericViewModel()
            {
                Id = r.Id,
                Name = r.Name,
            });
            return Ok(_baseViewModel);
        }

        [AuthorizeForExistingUser(UserRole.MasterAdmin, UserRole.CustomerAdmin, UserRole.CustomerManager, UserRole.ServiceCenterManager, UserRole.ConsignmentAdmin, UserRole.ConsignmentManager, UserRole.GlobalCompanyAdmin)]
        [HttpGet("Continents")]
        public async Task<IActionResult> GetContinents()
        {
            var continents = await _genericService.GetContinentsAsync();
            if (continents == null)
                return StatusCode((int)_baseViewModel.statusCode, _baseViewModel);

            _baseViewModel.Data = continents.Select(r => new GenericViewModel()
            {
                Id = r.Id,
                Name = r.Name,
            });
            return Ok(_baseViewModel);
        }

        [AuthorizeForExistingUser(UserRole.MasterAdmin, UserRole.CustomerAdmin, UserRole.CustomerManager, UserRole.ServiceCenterManager, UserRole.ConsignmentAdmin, UserRole.ConsignmentManager, UserRole.GlobalCompanyAdmin, UserRole.CustomerUser)]
        [HttpGet("CustomerFacing")]
        public async Task<IActionResult> GetCustFacingDescription()
        {
            int customerGroupId = 0;
            var role = User.FindFirst(ClaimTypes.Role)?.Value;
            if (role == UserRole.CustomerAdmin || role== UserRole.CustomerManager || role== UserRole.GlobalCompanyAdmin || role== UserRole.CustomerUser)
            {
                int.TryParse(User.Claims.Where(c => c.Type == "CustGroupId").Select(x => x.Value).FirstOrDefault(), out customerGroupId);
            }
            var partNumbers = await _genericService.GetCustomerFacingAsync(customerGroupId);
            if (partNumbers == null)
                return StatusCode((int)_baseViewModel.statusCode, _baseViewModel);

            _baseViewModel.Data = partNumbers.Select(r => new CustomerFacingViewModel()
            {
                Id = r.Id,
                Name = r.PartNumber,
                CustomerFacing = r.CustomerFacingDescription
            });
            return Ok(_baseViewModel);
        }

        [HttpGet("OrderNickName")]
        public async Task<IActionResult> GetOrderNickName()
        {
            int customerGroupId = 0;
            var role = User.FindFirst(ClaimTypes.Role)?.Value;
            if (role == UserRole.CustomerAdmin || role == UserRole.CustomerManager)
            {
                int.TryParse(User.Claims.Where(c => c.Type == "CustGroupId").Select(x => x.Value).FirstOrDefault(), out customerGroupId);
            }
            var nickNameList = await _genericService.GetOrderNickName(customerGroupId);
            if (nickNameList == null)
                return StatusCode((int)_baseViewModel.statusCode, _baseViewModel);
            _baseViewModel.Data = nickNameList;
            return Ok(_baseViewModel);
        }

        [HttpGet("FilterOrderNickName")]
        public async Task<IActionResult> GetOrderNickNameFilter()
        {
            int custGroupId = 0;
            var role = User.FindFirst(ClaimTypes.Role)?.Value;
            if (role == UserRole.CustomerAdmin || role == UserRole.CustomerManager)
            {
                int.TryParse(User.Claims.Where(c => c.Type == "CustGroupId").Select(x => x.Value).FirstOrDefault(), out custGroupId);
            }
            var nickNameList = await _genericService.GetOrderNickNameFilter(custGroupId);
            if (nickNameList == null)
                return StatusCode((int)_baseViewModel.statusCode, _baseViewModel);
            _baseViewModel.Data = nickNameList;
            return Ok(_baseViewModel);
        }

        [HttpPost("AddOrderNickName")]
        public async Task<IActionResult> AddOrderNickName([FromBody] OrderNickNameModel orderNickNameModel)
        {
            int customerId = 0;
            var role = User.FindFirst(ClaimTypes.Role)?.Value;
            if (role == UserRole.CustomerAdmin || role == UserRole.CustomerManager)
            {
                int.TryParse(User.Claims.Where(c => c.Type == "CompanyId").Select(x => x.Value).FirstOrDefault(), out customerId);
            }
            var nickNameList = await _genericService.AddOrderNickName(orderNickNameModel, customerId);
            if (nickNameList == null)
                return StatusCode((int)_baseViewModel.statusCode, _baseViewModel);

            return Ok(_baseViewModel);
        }
    }
}