using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QuiltTracker.Data.Model;
using QuiltTracker.Shared.Utilities;
using QuiltTracker.Shared.ViewModel;
using QuiltTracker.Shared.ViewModel.Inventory;
using QuitTracker.Service.IServices;
using System.Security.Claims;

namespace QuiltTracker.Api.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    public class PalletsController : ControllerBase
    {
        private readonly IPalletService _palletService;
        private readonly IMapper _mapper;
        private readonly BaseViewModel _baseViewModel;

        public PalletsController(IPalletService palletService, IMapper mapper, BaseViewModel baseViewModel)
        {
            _palletService = palletService;
            _mapper = mapper;
            _baseViewModel = baseViewModel;
        }

        [AuthorizeForExistingUser(UserRole.MasterAdmin, UserRole.CustomerAdmin, UserRole.CustomerUser, UserRole.ServiceCenterUser, UserRole.ServiceCenterManager, UserRole.CustomerManager, UserRole.GlobalCompanyAdmin)]
        [HttpGet]
        public async Task<IActionResult> GetPallets(InventoryFilterParameters parameters, bool fetchAll = false)
        {
            var role = User.FindFirst(ClaimTypes.Role)?.Value;
            if (!string.IsNullOrEmpty(role) && (role == UserRole.CustomerAdmin || role == UserRole.CustomerManager || role == UserRole.CustomerUser))
            {
                return StatusCode(StatusCodes.Status200OK, _baseViewModel);
            }
            var pallets = await _palletService.GetPalletsAsync(parameters.SearchBy.ToLower(), (parameters.QuiltSerialNumber != null) ? parameters.QuiltSerialNumber.ToLower() : "", parameters.QuiltTypeId, parameters.InventoryStatusId);
            if (pallets == null)
                return StatusCode((int)_baseViewModel.statusCode, _baseViewModel);
            if (fetchAll)
            {
                _baseViewModel.Data = _mapper.Map<List<PalletViewModel>>(pallets.ToList());
            }
            else
            {
                var pagedList = PagedList<Pallet>.ToPagedQueryable(pallets, parameters.PageNumber, parameters.PageSize);
                _baseViewModel.Data = new
                {
                    TotalCount = pagedList.TotalCount,
                    PageNumber = pagedList.PageNumber,
                    PageSize = pagedList.PageSize,
                    TotalPages = pagedList.TotalPages,
                    HasPrevious = pagedList.HasPrevious,
                    HasNext = pagedList.HasNext,
                    Pallets = _mapper.Map<List<PalletViewModel>>(pagedList)
                };
            }
            return Ok(_baseViewModel);
        }

        [AuthorizeForExistingUser(UserRole.MasterAdmin, UserRole.CustomerAdmin, UserRole.CustomerManager, UserRole.ServiceCenterManager, UserRole.ConsignmentAdmin, UserRole.ConsignmentManager, UserRole.GlobalCompanyAdmin, UserRole.ServiceCenterUser, UserRole.CustomerUser, UserRole.ConsignmentUser)]
        [HttpGet("GetPalletsForCompany")]
        public async Task<IActionResult> GetPalletsForCompany(InventoryFilterParametersForCompany parameters)
        {
            var role = User.FindFirst(ClaimTypes.Role)?.Value;
            int userId = Int32.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value);
            PalletListForCompanyViewModel pallets = null;
            int custGroupId = 0;
            int.TryParse(User.Claims.Where(c => c.Type == "CustGroupId").Select(x => x.Value).FirstOrDefault(), out custGroupId);
            if (!string.IsNullOrEmpty(role) && (role == UserRole.CustomerManager || role == UserRole.CustomerUser
                //|| role == UserRole.ServiceCenterManager || role == UserRole.ServiceCenterUser
                ))
            {
                int locationId = 0;
                int.TryParse(User.Claims.Where(c => c.Type == "LocationId").Select(x => x.Value).FirstOrDefault(), out locationId);
                parameters.LocationId = locationId;
            }
            if (parameters.SearchBy == "undefined") parameters.SearchBy = null;
            if (parameters.PalletNumber == "undefined") parameters.PalletNumber = null;
            pallets = await _palletService.GetPalletsForCompanyAsync(parameters, custGroupId, userId, role);

            if (pallets == null)
                return StatusCode((int)_baseViewModel.statusCode, _baseViewModel);
            var pagedList = pallets.Pallets;
            _baseViewModel.Data = new
            {
                pagedList.TotalCount,
                pagedList.PageNumber,
                pagedList.TotalPages,
                pagedList.HasPrevious,
                pagedList.HasNext,
                PalletList = pallets
            };
            return Ok(_baseViewModel);
        }

        //Add new for PalletLookup

        [AuthorizeForExistingUser]
        [HttpGet("GetPalletLookUp")]
        public async Task<IActionResult> GetPalletLookUp(string serialNumber)
        {
            var role = User.FindFirst(ClaimTypes.Role)?.Value;
            int userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value);

            var pallets = await _palletService.GetPalletLookUpAsync(
                serialNumber, role, userId);

            if (pallets == null)
                return StatusCode((int)_baseViewModel.statusCode, _baseViewModel);

            _baseViewModel.Data = _mapper.Map<PalletLookUpViewModel>(pallets);
            return Ok(_baseViewModel);
        }

        [AuthorizeForExistingUser(UserRole.MasterAdmin, UserRole.CustomerAdmin, UserRole.CustomerManager, UserRole.CustomerUser, UserRole.ServiceCenterManager, UserRole.ServiceCenterUser, UserRole.ConsignmentAdmin, UserRole.ConsignmentManager, UserRole.GlobalCompanyAdmin)]
        [HttpGet("{palletId:int}")]
        public async Task<IActionResult> GetPallet(int palletId)
        {
            var pallet = await _palletService.GetPalletByIdAsync(palletId);
            if (pallet == null)
                return StatusCode((int)_baseViewModel.statusCode, _baseViewModel);

            _baseViewModel.Data = _mapper.Map<PalletViewModel>(pallet);
            return Ok(_baseViewModel);
        }

        [AuthorizeForExistingUser(UserRole.MasterAdmin, UserRole.CustomerAdmin, UserRole.CustomerManager, UserRole.ServiceCenterManager, UserRole.ConsignmentAdmin, UserRole.ConsignmentManager, UserRole.GlobalCompanyAdmin)]
        [HttpDelete("{palletId:int}")]
        public async Task<IActionResult> DeletePallet(int palletId)
        {
            var deletedPallet = await _palletService.DeletePalletAsync(palletId);
            if (deletedPallet == null)
                return StatusCode((int)_baseViewModel.statusCode, _baseViewModel);

            _baseViewModel.Data = _mapper.Map<PalletViewModel>(deletedPallet);
            return Ok(_baseViewModel);
        }

        [AuthorizeForExistingUser(UserRole.MasterAdmin, UserRole.CustomerAdmin, UserRole.CustomerManager, UserRole.ServiceCenterManager, UserRole.GlobalCompanyAdmin)]
        [HttpPost("UpdatePalletStatus")]
        public async Task<IActionResult> UpdatePalletStatus([FromBody] UpdatePalletStatusModel model)
        {
            try
            {
                int locationId = 0;
                int.TryParse(User.Claims.Where(c => c.Type == "LocationId").Select(x => x.Value).FirstOrDefault(), out locationId);
                bool updatedPalletStatus = await _palletService.UpdatePalletStatusAsync(model.PalletIds, model.PalletStatusId, model.RetiredStatusId, model.QuiltRepairTypes); //Add

                if (updatedPalletStatus)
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

        [AuthorizeForExistingUser(UserRole.MasterAdmin, UserRole.CustomerAdmin, UserRole.CustomerManager, UserRole.CustomerUser, UserRole.ServiceCenterManager, UserRole.ServiceCenterUser, UserRole.ConsignmentAdmin, UserRole.ConsignmentManager, UserRole.ConsignmentUser, UserRole.GlobalCompanyAdmin)]
        [HttpPost]
        public async Task<IActionResult> CreatePallet([FromBody] AddPalletViewModel model)
        {
            Pallet createdPallet = null;
            var role = User.FindFirst(ClaimTypes.Role)?.Value;
            int userTypeId = 0;
            int userId = 0;
            int locationId = 0;
            int.TryParse(User.Claims.Where(c => c.Type == "LocationId").Select(x => x.Value).FirstOrDefault(), out locationId);
            if (!string.IsNullOrEmpty(role) && (role == UserRole.MasterAdmin || role == UserRole.WarehouseUser))
            {
                userTypeId = 1;
                createdPallet = await _palletService.CreatePalletAsync(model, userTypeId, locationId);
            }
            else if (!string.IsNullOrEmpty(role) && (role == UserRole.CustomerManager || role == UserRole.CustomerUser))
            {
                userTypeId = 3;
                userId = Int32.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value);
                createdPallet = await _palletService.CreatePalletAsync(model, userTypeId, userId);
            }
            else if (!string.IsNullOrEmpty(role) && (role == UserRole.ConsignmentAdmin || role == UserRole.ConsignmentManager || role == UserRole.ConsignmentUser))
            {
                userTypeId = 5;
                createdPallet = await _palletService.CreatePalletAsync(model, userTypeId);
            }
            else if (!string.IsNullOrEmpty(role) && (role == UserRole.ServiceCenterManager || role == UserRole.ServiceCenterUser))
            {
                userTypeId = 7;
                userId = Int32.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value);
                createdPallet = await _palletService.CreatePalletAsync(model, userTypeId, userId);
            }
            else if (!string.IsNullOrEmpty(role) && (role == UserRole.GlobalCompanyAdmin || role == UserRole.CustomerAdmin))
            {
                userTypeId = 11;
                int custGroupId = 0;
                int.TryParse(User.Claims.Where(c => c.Type == "CustGroupId").Select(x => x.Value).FirstOrDefault(), out custGroupId);
                createdPallet = await _palletService.CreatePalletAsync(model, userTypeId, customerGroupId: custGroupId);
            }
            if (createdPallet == null)
                return StatusCode((int)_baseViewModel.statusCode, _baseViewModel);

            _baseViewModel.Data = _mapper.Map<PalletViewModel>(createdPallet);
            return Ok(_baseViewModel);
        }

        [AuthorizeForExistingUser(UserRole.MasterAdmin, UserRole.CustomerAdmin, UserRole.ServiceCenterManager, UserRole.CustomerManager, UserRole.GlobalCompanyAdmin)]
        [HttpPost("CreateAutomatedPallet")]
        public async Task<IActionResult> CreatePalletForCompany([FromBody] AddPalletViewModel model)
        {
            var palletBytes = await _palletService.CreateAutomatedPalletAsync(model.PartNumber, model.QuiltSerialNumbers);
            if (palletBytes == null)
                return StatusCode((int)_baseViewModel.statusCode, _baseViewModel);
            _baseViewModel.Data = palletBytes;
            return Ok(_baseViewModel);
        }

        [AuthorizeForExistingUser]
        [HttpPost("MergePallet")]
        public async Task<IActionResult> MergePallet([FromBody] MergePalletViewModel model)
        {
            Pallet mergedPallet = null;
            var role = User.FindFirst(ClaimTypes.Role)?.Value;
            int userTypeId = 0;
            int userId = 0;
            int locationId = 0;
            int.TryParse(User.Claims.Where(c => c.Type == "LocationId").Select(x => x.Value).FirstOrDefault(), out locationId);
            if (!string.IsNullOrEmpty(role) && (role == UserRole.MasterAdmin || role == UserRole.WarehouseUser || role == UserRole.ServiceCenterManager || role == UserRole.ServiceCenterUser))
            {
                userTypeId = 1;
                mergedPallet = await _palletService.MergePalletAsync(model, userTypeId, locationId);
            }
            else if (!string.IsNullOrEmpty(role) && (role == UserRole.CustomerAdmin))
            {
                userTypeId = 3;
                userId = Int32.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value);
                mergedPallet = await _palletService.MergePalletAsync(model, userTypeId, userId);
            }
            if (mergedPallet == null)
                return StatusCode((int)_baseViewModel.statusCode, _baseViewModel);

            _baseViewModel.Data = _mapper.Map<PalletViewModel>(mergedPallet);
            return Ok(_baseViewModel);
        }

        [AuthorizeForExistingUser(UserRole.CustomerAdmin, UserRole.CustomerManager, UserRole.CustomerUser, UserRole.GlobalCompanyAdmin)]
        [HttpPost("MockPallet")]
        public async Task<IActionResult> CreateMockPallet(int quiltsQuantity)
        {
            var role = User.FindFirst(ClaimTypes.Role)?.Value;
            if (!string.IsNullOrEmpty(role) && (role == UserRole.MasterAdmin || role == UserRole.WarehouseUser))
            {
                return StatusCode(StatusCodes.Status500InternalServerError, _baseViewModel);
            }
            int companyId = 0;
            int locationId = 0;
            int.TryParse(User.Claims.Where(c => c.Type == "CompanyId").Select(x => x.Value).FirstOrDefault(), out companyId);
            int.TryParse(User.Claims.Where(c => c.Type == "LocationId").Select(x => x.Value).FirstOrDefault(), out locationId);
            var createdPallet = await _palletService.CreateMockPalletAsync(quiltsQuantity, companyId, locationId);
            if (createdPallet == null)
                return StatusCode((int)_baseViewModel.statusCode, _baseViewModel);

            _baseViewModel.Data = _mapper.Map<PalletViewModel>(createdPallet);
            return Ok(_baseViewModel);
        }

    }
}