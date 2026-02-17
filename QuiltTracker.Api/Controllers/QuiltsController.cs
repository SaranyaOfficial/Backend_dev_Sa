using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QuiltTracker.Shared.Utilities;
using QuiltTracker.Shared.ViewModel;
using QuiltTracker.Shared.ViewModel.Inventory;
using QuitTracker.Service.IServices;
using System.Security.Claims;

namespace QuiltTracker.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class QuiltsController : ControllerBase
    {
        private readonly IQuiltService _quiltService;
        private readonly IMapper _mapper;
        private readonly BaseViewModel _baseViewModel;

        public QuiltsController(IQuiltService quiltService, IMapper mapper, BaseViewModel baseViewModel)
        {
            _quiltService = quiltService;
            _baseViewModel = baseViewModel;
            _mapper = mapper;
        }

        [AuthorizeForExistingUser(UserRole.MasterAdmin, UserRole.ServiceCenterManager, UserRole.CustomerAdmin, UserRole.GlobalCompanyAdmin)]
        [HttpGet]
        public async Task<IActionResult> GetQuilts([FromQuery] InventoryFilterParameters parameters)
        {
            var role = User.FindFirst(ClaimTypes.Role)?.Value;
            int userId = Int32.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value);
            var model = await _quiltService.GetQuiltsAsync(parameters.QuiltTypeId, parameters.InventoryStatusId, role, userId, parameters.SortByColumn, parameters.SearchBy.ToLower(), parameters.PageNumber, parameters.PageSize, parameters.SortDescendingOrder);

            return Ok(model);
        }

        [AuthorizeForExistingUser(UserRole.MasterAdmin, UserRole.CustomerAdmin, UserRole.ServiceCenterManager, UserRole.ConsignmentAdmin, UserRole.ConsignmentManager)]
        [HttpGet("GetInActiveQuilts")]
        public async Task<IActionResult> GetInActiveQuilts([FromQuery] InventoryFilterParameters parameters)
        {
            var model = await _quiltService.GetInActiveQuiltsAsync(parameters.QuiltTypeId, parameters.InventoryStatusId, parameters.RetiredStatusId, parameters.SortByColumn, parameters.SearchBy.ToLower(), parameters.PageNumber, parameters.PageSize, parameters.SortDescendingOrder);
            return Ok(model);
        }

        [AuthorizeForExistingUser(UserRole.MasterAdmin, UserRole.GlobalCompanyAdmin, UserRole.CustomerAdmin, UserRole.ServiceCenterManager)]
        [HttpPost("UpdateQuiltsStatus")]
        public async Task<IActionResult> UpdateQuiltStatus([FromBody] UpdateQuiltStatusModel model)
        {
            try
            {
                var role = User.FindFirst(ClaimTypes.Role)?.Value;
                int userType = 0;
                if (!string.IsNullOrEmpty(role) && (role == UserRole.MasterAdmin || role == UserRole.WarehouseUser || role == UserRole.ServiceCenterManager || role == UserRole.ServiceCenterUser))
                {
                    userType = 1;
                }
                else
                {
                    userType = 3;
                }
                bool updatedQuiltStatus = await _quiltService.UpdateQuiltStatusAsync(model.QuiltIds, model.QuiltStatusId, userType, model.RetiredStatusId, model.QuiltRepairTypes); // Add

                if (updatedQuiltStatus)
                    return Ok(_baseViewModel);
                else
                {
                    return StatusCode(StatusCodes.Status500InternalServerError, _baseViewModel);
                }
            }
            catch (Exception)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, _baseViewModel);
            }
        }

        [AuthorizeForExistingUser]
        [HttpPost("GetQuiltPalletDetailsBySerialNumber")]
        public async Task<IActionResult> GetQuiltPalletDetailsAsync([FromBody] QuiltPalletFilterParameters parameters)
        {
            try
            {
                var role = User.FindFirst(ClaimTypes.Role)?.Value;
                int userType = 0;
                if (!string.IsNullOrEmpty(role) && (role == UserRole.MasterAdmin || role == UserRole.WarehouseUser || role == UserRole.ServiceCenterManager || role == UserRole.ServiceCenterManager))
                {
                    userType = 1;
                }
                else
                {
                    userType = 3;
                }
                bool updatedQuiltStatus = await _quiltService.GetQuiltPalletDetailsAsync(parameters, userType);

                if (updatedQuiltStatus)
                    return Ok(_baseViewModel);
                else
                {
                    return StatusCode((int)_baseViewModel.statusCode, _baseViewModel);
                }
            }
            catch (Exception)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, _baseViewModel);
            }
        }

        [AuthorizeForExistingUser]
        [HttpGet("GetPalletandQuiltdetailsByOrderNumber")]
        public async Task<IActionResult> GetDetailsByOrderNumber(string orderNumber, bool showAll)
        {

            // IEnumerable<QuiltPalletViewModel> quilts = new List<QuiltPalletViewModel>();
            var quilts = await _quiltService.GetDetailsByOrderNumberAsync(orderNumber, showAll);
            if (quilts == null)
                return StatusCode((int)_baseViewModel.statusCode, _baseViewModel);

            _baseViewModel.Data = quilts;
            return Ok(_baseViewModel);
        }

        [AuthorizeForExistingUser(UserRole.MasterAdmin)]
        [HttpGet("GetQuiltsForReconcile")]
        public async Task<IActionResult> GetQuiltsForReconcile(int orderId)
        {

            var item = await _quiltService.GetReconciledQuiltsList(orderId);
            if (item == null)
                return StatusCode((int)_baseViewModel.statusCode, _baseViewModel);

            _baseViewModel.Data = item;
            return Ok(_baseViewModel);
        }

        [AuthorizeForExistingUser(UserRole.MasterAdmin)]
        [HttpPost("ReconcileQuilts")]
        public async Task<IActionResult> ReconcileQuilts([FromBody] List<ReconciledQuiltsListViewModel> quiltsList)
        {

            var reconciled = await _quiltService.ReconcileQuilts(quiltsList);
            if (reconciled == false)
                return StatusCode(StatusCodes.Status500InternalServerError, _baseViewModel);

            return Ok(_baseViewModel);
        }

        [AuthorizeForExistingUser]
        [HttpGet("GetQuiltLookUp")]
        public async Task<IActionResult> GetQuiltLookUp(string serialNumber)
        {
            var role = User.FindFirst(ClaimTypes.Role)?.Value;
            int userId = Int32.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value);
            var quilts = await _quiltService.GetQuiltLookUpAsync(serialNumber, role, userId);
            if (quilts == null)
                return StatusCode((int)_baseViewModel.statusCode, _baseViewModel);

            _baseViewModel.Data = _mapper.Map<QuiltLookUpViewModel>(quilts);
            return Ok(_baseViewModel);
        }
        //[HttpPost("ScanShipmentSerialNumber")]
        //public async Task<IActionResult> ScanQuiltPalletNumber(string[] serialNumber, string? orderNumber)
        //{
        //    var role = User.FindFirst(ClaimTypes.Role)?.Value;
        //    if (string.IsNullOrEmpty(role))
        //        return StatusCode(StatusCodes.Status500InternalServerError, _baseViewModel);
        //    int locationId = 0;
        //    if (!string.IsNullOrEmpty(role) && (role == UserRole.CustomerAdmin || role == UserRole.CustomerManager || role == UserRole.CustomerUser))
        //    {
        //        int.TryParse(User.Claims.Where(c => c.Type == "LocationId").Select(x => x.Value).FirstOrDefault(), out locationId);
        //    }
        //    var quilts = await _quiltService.ScanQuiltPalletNumberAsync(serialNumber, orderNumber, role, locationId);
        //    if (quilts == null)
        //        return StatusCode((int)_baseViewModel.statusCode, _baseViewModel);

        //    _baseViewModel.Data = quilts;
        //    return Ok(_baseViewModel);

        //}

        [AuthorizeForExistingUser(UserRole.MasterAdmin, UserRole.CustomerAdmin, UserRole.CustomerManager, UserRole.ServiceCenterManager, UserRole.ConsignmentAdmin, UserRole.ConsignmentManager, UserRole.GlobalCompanyAdmin)]
        [HttpGet("ValidateQuiltbyPartnumber")]
        public async Task<IActionResult> ValidateQuiltbyPartnumber(string partNumber, string quiltSerialNumber)
        {
            var quilt = await _quiltService.ValidateQuiltbyPartnumber(partNumber, quiltSerialNumber);
            if (quilt == null)
            {
                return StatusCode((int)_baseViewModel.statusCode, _baseViewModel);
            }
            _baseViewModel.Data = quilt;
            return Ok(_baseViewModel);
        }


        //[HttpGet("GetQuiltsByPartNumber")]
        //public async Task<IActionResult> GetQuiltsByPartNumber([FromQuery] InventoryFilter parameters)
        //{
        //    var role = User.FindFirst(ClaimTypes.Role)?.Value;
        //    int userId = Int32.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value);
        //    var model = await _quiltService.GetPartQuiltsAsync(role, userId, parameters.SortByColumn, parameters.SearchBy.ToLower(), parameters.PageNumber, parameters.PageSize, parameters.SortDescendingOrder);

        //    return Ok(model);
        //}

        //[HttpGet("ByLocation")]
        //public async Task<IActionResult> GetQuiltsByPartNumber([FromQuery] LocationFilter parameters)
        //{
        //    var role = User.FindFirst(ClaimTypes.Role)?.Value;
        //    int userId = Int32.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value);
        //    var result = await _quiltService.GetQuiltDetailsByLocationAsync(parameters.LocationId, role, userId, parameters.SearchBy.ToLower(), parameters.PageNumber, parameters.PageSize);
        //    return Ok(result);
        //}

    }
}
