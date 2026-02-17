using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QuiltTracker.Shared.Utilities;
using QuiltTracker.Shared.ViewModel;
using QuiltTracker.Shared.ViewModel.Dashboard;
using QuiltTracker.Shared.ViewModel.Inventory;
using QuitTracker.Service.IServices;
using System.Security.Claims;

namespace QuiltTracker.Api.Controllers
{
    [ApiController]
    [Route("api/dashboard")]
    [Authorize]
    public class DashboardController : ControllerBase
    {
        private readonly BaseViewModel _baseViewModel;
        private readonly IDashboardService _dashboardService;
        public DashboardController(BaseViewModel baseViewModel, IDashboardService dashboardService)
        {
            this._baseViewModel = baseViewModel;
            this._dashboardService = dashboardService;
        }

        [AuthorizeForExistingUser(UserRole.MasterAdmin, UserRole.CustomerAdmin, UserRole.CustomerManager, UserRole.ServiceCenterManager, UserRole.ConsignmentAdmin, UserRole.ConsignmentManager, UserRole.GlobalCompanyAdmin)]
        [HttpPost("GetInventoryOverviewChartData")]
        public async Task<IActionResult> GetInventoryOverviewChartData(InventoryGraphRequestModel model)
        {
            int userId = Int32.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value);
            var role = User.FindFirst(ClaimTypes.Role)?.Value;
            await _dashboardService.GetInventoryOverviewChartData(model, userId, role);
            return StatusCode((int)_baseViewModel.statusCode, _baseViewModel);
        }

        [AuthorizeForExistingUser(UserRole.MasterAdmin, UserRole.CustomerAdmin, UserRole.CustomerManager, UserRole.ServiceCenterManager, UserRole.ConsignmentAdmin, UserRole.ConsignmentManager, UserRole.GlobalCompanyAdmin)]
        [HttpPost("GetNewUsedChartData")]
        public async Task<IActionResult> GetNewUsedChartData(InventoryGraphRequestModel model)
        {
            int userId = Int32.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value);
            var role = User.FindFirst(ClaimTypes.Role)?.Value;
            await _dashboardService.GetNewUsedChartData(model, userId, role);
            return StatusCode((int)_baseViewModel.statusCode, _baseViewModel);
        }

        [AuthorizeForExistingUser(UserRole.MasterAdmin, UserRole.CustomerAdmin, UserRole.CustomerManager, UserRole.ServiceCenterManager, UserRole.ConsignmentAdmin, UserRole.ConsignmentManager, UserRole.GlobalCompanyAdmin)]
        [HttpPost("GetUsagesBySizeChartData")]
        public async Task<IActionResult> GetUsagesBySizeChartData(InventoryUsagesGraphRequestModel model)
        {
            int userId = Int32.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value);
            var role = User.FindFirst(ClaimTypes.Role)?.Value;
            await _dashboardService.GetUsageBySizeChartData(model, userId, role);
            return StatusCode((int)_baseViewModel.statusCode, _baseViewModel);
        }

        [AuthorizeForExistingUser(UserRole.MasterAdmin, UserRole.CustomerAdmin, UserRole.CustomerManager, UserRole.ServiceCenterManager, UserRole.ConsignmentAdmin, UserRole.ConsignmentManager, UserRole.GlobalCompanyAdmin)]
        [HttpPost("GetTotalUsageChartData")]
        public async Task<IActionResult> GetTotalUsageChartData(InventoryUsagesGraphRequestModel model)
        {
            int userId = Int32.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value);
            var role = User.FindFirst(ClaimTypes.Role)?.Value;
            await _dashboardService.GetTotalUsageChartData(model, userId, role);
            return StatusCode((int)_baseViewModel.statusCode, _baseViewModel);
        }
        [AuthorizeForExistingUser(UserRole.MasterAdmin, UserRole.ServiceCenterManager, UserRole.CustomerAdmin, UserRole.CustomerManager)]
        [HttpGet("GetRetiredQuiltsChartData")]
        public async Task<IActionResult> GetRetiredQuiltsChartData()
        {
            var role = User.FindFirst(ClaimTypes.Role)?.Value;
            await _dashboardService.GetRetiredQuiltsChartData(role);
            return StatusCode((int)_baseViewModel.statusCode, _baseViewModel);
        }

        //[AuthorizeForExistingUser(UserRole.MasterAdmin, UserRole.CustomerAdmin, UserRole.CustomerManager, UserRole.ServiceCenterManager, UserRole.ConsignmentAdmin, UserRole.ConsignmentManager, UserRole.GlobalCompanyAdmin)]
        //[HttpGet("GetLocationMapData")]
        //public async Task<IActionResult> GetLocationMapData(int orderTypeId, int customerId)
        //{
        //    int userId = Int32.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value);
        //    var role = User.FindFirst(ClaimTypes.Role)?.Value;
        //    await _dashboardService.GetLocationMapData(orderTypeId, userId, role, customerId);
        //    return StatusCode((int)_baseViewModel.statusCode, _baseViewModel);
        //}

        [AuthorizeForExistingUser(UserRole.MasterAdmin, UserRole.CustomerAdmin, UserRole.CustomerManager, UserRole.ServiceCenterManager, UserRole.ConsignmentAdmin, UserRole.ConsignmentManager, UserRole.GlobalCompanyAdmin)]
        [HttpGet("GetLocationMapData")]
        public async Task<IActionResult> GetLocationMapData(int orderTypeId, int customerGroupId)
        {
            int userId = Int32.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value);
            var role = User.FindFirst(ClaimTypes.Role)?.Value;
            await _dashboardService.GetLocationMapData(orderTypeId, userId, role, customerGroupId);
            return StatusCode((int)_baseViewModel.statusCode, _baseViewModel);
        }

        //[AuthorizeForExistingUser(UserRole.MasterAdmin, UserRole.CustomerAdmin, UserRole.CustomerManager, UserRole.ServiceCenterManager, UserRole.ConsignmentAdmin, UserRole.ConsignmentManager, UserRole.GlobalCompanyAdmin)]
        //[HttpGet("GetCustomerRegionLocation")]
        //public async Task<IActionResult> GetCustomerRegionLocation(int customerId)
        //{
        //    int userId = Int32.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value);
        //    var role = User.FindFirst(ClaimTypes.Role)?.Value;
        //    await _dashboardService.GetCustomerRegionLocation(userId, role, customerId);
        //    return StatusCode((int)_baseViewModel.statusCode, _baseViewModel);
        //}

        [AuthorizeForExistingUser(UserRole.MasterAdmin, UserRole.CustomerAdmin, UserRole.CustomerManager, UserRole.ServiceCenterManager, UserRole.ConsignmentAdmin, UserRole.ConsignmentManager, UserRole.GlobalCompanyAdmin)]
        [HttpGet("GetCustomerRegionLocation")]
        public async Task<IActionResult> GetCustomerRegionLocation(int customerGroupId)
        {
            int userId = Int32.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value);
            var role = User.FindFirst(ClaimTypes.Role)?.Value;
            await _dashboardService.GetCustomerRegionLocation(userId, role, customerGroupId);
            return StatusCode((int)_baseViewModel.statusCode, _baseViewModel);
        }

        //[AuthorizeForExistingUser(UserRole.MasterAdmin, UserRole.CustomerAdmin, UserRole.CustomerManager, UserRole.ServiceCenterManager, UserRole.ConsignmentAdmin, UserRole.ConsignmentManager, UserRole.GlobalCompanyAdmin)]
        //[HttpGet("GetCustomerContinentLocation")]
        //public async Task<IActionResult> GetCustomerContinentLocation(int customerId)
        //{
        //    int userId = Int32.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value);
        //    var role = User.FindFirst(ClaimTypes.Role)?.Value;
        //    await _dashboardService.GetCustomerContinentLocation(userId, role, customerId);
        //    return StatusCode((int)_baseViewModel.statusCode, _baseViewModel);
        //}

        [AuthorizeForExistingUser(UserRole.MasterAdmin, UserRole.CustomerAdmin, UserRole.CustomerManager, UserRole.ServiceCenterManager, UserRole.ConsignmentAdmin, UserRole.ConsignmentManager, UserRole.GlobalCompanyAdmin)]
        [HttpGet("GetCustomerContinentLocation")]
        public async Task<IActionResult> GetCustomerContinentLocation(int customerGroupId)
        {
            int userId = Int32.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value);
            var role = User.FindFirst(ClaimTypes.Role)?.Value;
            await _dashboardService.GetCustomerContinentLocation(userId, role, customerGroupId);
            return StatusCode((int)_baseViewModel.statusCode, _baseViewModel);
        }

        [AuthorizeForExistingUser(UserRole.MasterAdmin, UserRole.CustomerAdmin, UserRole.CustomerManager, UserRole.ServiceCenterManager, UserRole.ConsignmentAdmin, UserRole.ConsignmentManager, UserRole.GlobalCompanyAdmin)]
        [HttpPost("GetAllQuiltsMovement")]
        public async Task<IActionResult> GetAllQuiltsMovement([FromQuery] PagingParameters parameters, [FromBody] QuiltMovementsParametersModel requestParameters)
        {
            var role = User.FindFirst(ClaimTypes.Role)?.Value;
            QuiltMovementModel quiltMovements = new();
            if (!string.IsNullOrEmpty(role) && (role == UserRole.ConsignmentAdmin || role == UserRole.ConsignmentManager))
            {
                quiltMovements = await _dashboardService.GetAllQuiltsMovementForConsignmentAdmin(parameters, requestParameters.OrderTypeId, requestParameters.RegionId, requestParameters.CustomerGroupIds, requestParameters.LocationIds, requestParameters.SortBy, requestParameters.AllDetailsRequired);
            }
            else if (!string.IsNullOrEmpty(role) && (role == UserRole.MasterAdmin || role == UserRole.ServiceCenterManager) && requestParameters.OrderTypeId == 3) // OrderTypeId 3 is for Consigned tab 
            {
                quiltMovements = await _dashboardService.GetAllQuiltsMovementForConsignmentAdmin(parameters, 1, requestParameters.RegionId, requestParameters.CustomerGroupIds, requestParameters.LocationIds, requestParameters.SortBy, requestParameters.AllDetailsRequired);
            }
            else if (!string.IsNullOrEmpty(role) && (role == UserRole.GlobalCompanyAdmin || role == UserRole.CustomerAdmin))
            {
                int custGroupId = 0;
                int.TryParse(User.Claims.Where(c => c.Type == "CustGroupId").Select(x => x.Value).FirstOrDefault(), out custGroupId);
                quiltMovements = await _dashboardService.GetAllQuiltsMovement(parameters, requestParameters.LocationTypeId, requestParameters.OrderTypeId, requestParameters.RegionId, requestParameters.CustomerGroupIds, requestParameters.LocationIds, requestParameters.SortBy, requestParameters.AllDetailsRequired, custGroupId, requestParameters.OrderNickName ?? "");
            }
            else
            {
                quiltMovements = await _dashboardService.GetAllQuiltsMovement(parameters, requestParameters.LocationTypeId, requestParameters.OrderTypeId, requestParameters.RegionId, requestParameters.CustomerGroupIds, requestParameters.LocationIds, requestParameters.SortBy, requestParameters.AllDetailsRequired, 0, requestParameters.OrderNickName ?? "");
            }
            if (quiltMovements == null)
            {
                _baseViewModel.Data = new
                {
                    Result = quiltMovements
                };
                return StatusCode((int)_baseViewModel.statusCode, _baseViewModel);
            }
            if (requestParameters.AllDetailsRequired == true)
            {
                var companyData = quiltMovements.QuiltMovements.FirstOrDefault();
                var pagedList = PagedList<QuiltsDistributionModel>.ToPagedList(companyData != null ? companyData.QuiltsDistributions : new List<QuiltsDistributionModel>(), parameters.PageNumber, parameters.PageSize);
                if (companyData != null)
                {
                    companyData.QuiltsDistributions = pagedList;
                }
                _baseViewModel.Data = new
                {
                    TotalCount = pagedList.TotalCount,
                    PageNumber = pagedList.PageNumber,
                    PageSize = pagedList.PageSize,
                    TotalPages = pagedList.TotalPages,
                    HasPrevious = pagedList.HasPrevious,
                    HasNext = pagedList.HasNext,
                    Result = quiltMovements
                };
            }
            else
            {
                var pagedList = PagedList<QuiltsMovementReportModel>.ToPagedList(quiltMovements.QuiltMovements, parameters.PageNumber, parameters.PageSize);
                _baseViewModel.Data = new
                {
                    TotalCount = pagedList.TotalCount,
                    PageNumber = pagedList.PageNumber,
                    PageSize = pagedList.PageSize,
                    TotalPages = pagedList.TotalPages,
                    HasPrevious = pagedList.HasPrevious,
                    HasNext = pagedList.HasNext,
                    Result = quiltMovements
                };
            }
            return Ok(_baseViewModel);
        }

        //[AuthorizeForExistingUser(UserRole.CustomerManager)]
        //[HttpPost("GetAllQuiltsMovementByLocationId")]
        //public async Task<IActionResult> GetAllQuiltsMovementByLocationId([FromQuery] PagingParameters parameters, [FromBody] QuiltMovementsParametersModelForLocation requestParameters)
        //{
        //    var quiltMovements = await _dashboardService.GetQuiltsDistributionByLocationId(requestParameters.OrderTypeId, requestParameters.CompanyId, requestParameters.LocationId, parameters.PageNumber, parameters.PageSize, requestParameters.SortBy);
        //    if (quiltMovements == null)
        //        return StatusCode((int)_baseViewModel.statusCode, _baseViewModel);
        //    _baseViewModel.Data = new
        //    {
        //        TotalCount = quiltMovements.PagingParameters.TotalCount,
        //        PageNumber = quiltMovements.PagingParameters.PageNumber,
        //        PageSize = quiltMovements.PagingParameters.PageSize,
        //        TotalPages = quiltMovements.PagingParameters.TotalPages,
        //        HasPrevious = quiltMovements.PagingParameters.HasPrevious,
        //        HasNext = quiltMovements.PagingParameters.HasNext,
        //        Result = quiltMovements
        //    };
        //    return Ok(_baseViewModel);
        //}

        [AuthorizeForExistingUser(UserRole.CustomerManager)]
        [HttpPost("GetAllQuiltsMovementByLocationId")]
        public async Task<IActionResult> GetAllQuiltsMovementByLocationId([FromQuery] PagingParameters parameters, [FromBody] QuiltMovementsParametersModelForLocation requestParameters)
        {
            int custGroupId = 0;
            int locationId = 0;
            var role = User.FindFirst(ClaimTypes.Role)?.Value;
            if (!string.IsNullOrEmpty(role) && (role == UserRole.CustomerManager || role == UserRole.CustomerUser))
            {
                int.TryParse(User.Claims.Where(c => c.Type == "CustGroupId").Select(x => x.Value).FirstOrDefault(), out custGroupId);
                int.TryParse(User.Claims.Where(c => c.Type == "LocationId").Select(x => x.Value).FirstOrDefault(), out locationId);
            }
            else
            {
                custGroupId = requestParameters.CustomerGroupId;
                locationId = requestParameters.LocationId;
            }
            var quiltMovements = await _dashboardService.GetQuiltsDistributionByLocationId(requestParameters.OrderTypeId, custGroupId, locationId, parameters.PageNumber, parameters.PageSize, requestParameters.SortBy, requestParameters.OrderNickName);
            if (quiltMovements == null)
                return StatusCode((int)_baseViewModel.statusCode, _baseViewModel);
            _baseViewModel.Data = new
            {
                TotalCount = quiltMovements.PagingParameters.TotalCount,
                PageNumber = quiltMovements.PagingParameters.PageNumber,
                PageSize = quiltMovements.PagingParameters.PageSize,
                TotalPages = quiltMovements.PagingParameters.TotalPages,
                HasPrevious = quiltMovements.PagingParameters.HasPrevious,
                HasNext = quiltMovements.PagingParameters.HasNext,
                Result = quiltMovements
            };
            return Ok(_baseViewModel);
        }
    }
}
