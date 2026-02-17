

using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QuiltTracker.Data.Model;
using QuiltTracker.Data.Model.Inventory;
using QuiltTracker.Shared.Utilities;
using QuiltTracker.Shared.ViewModel;
using QuiltTracker.Shared.ViewModel.Inventory;
using QuitTracker.Service.IServices;
using System.Security.Claims;

namespace QuiltTracker.Api.Controllers
{
    [ApiController]
    [Route("api/inventory")]
    [Authorize]
    public class InventoryController : ControllerBase
    {
        private readonly IInventoryService _inventoryService;
        private readonly IQuiltMovementHistoryService _quiltMovementHistoryService;
        private readonly IMapper _mapper;
        private readonly BaseViewModel _baseViewModel;

        public InventoryController(IInventoryService inventoryService, IQuiltMovementHistoryService quiltMovementHistoryService, IMapper mapper, BaseViewModel baseViewModel)
        {
            this._inventoryService = inventoryService;
            this._quiltMovementHistoryService = quiltMovementHistoryService;
            this._mapper = mapper;
            this._baseViewModel = baseViewModel;
        }


        #region QuiltDefinition
        [AuthorizeForExistingUser(UserRole.MasterAdmin)]
        [HttpGet("quilt-definition")]
        public async Task<IActionResult> GetQuiltDefinition()
        {
            var quiltDefinitions = await _inventoryService.GetQuiltDefinitionsAsync();
            if (quiltDefinitions == null)
                return StatusCode((int)_baseViewModel.statusCode, _baseViewModel);

            _baseViewModel.Data = _mapper.Map<List<QuiltDefinitionViewModel>>(quiltDefinitions);
            return Ok(_baseViewModel);
        }

        [AuthorizeForExistingUser(UserRole.MasterAdmin)]
        [HttpGet("quilt-definition/{quiltDefinitionId:int}")]
        public async Task<IActionResult> GetQuiltDefinition(int quiltDefinitionId)
        {
            var quiltDefinition = await _inventoryService.GetQuiltDefinitionByIdAsync(quiltDefinitionId);
            if (quiltDefinition == null)
                return StatusCode((int)_baseViewModel.statusCode, _baseViewModel);

            _baseViewModel.Data = _mapper.Map<QuiltDefinitionViewModel>(quiltDefinition);
            return Ok(_baseViewModel);
        }

        [AuthorizeForExistingUser(UserRole.MasterAdmin)]
        [HttpPost("quilt-definition")]
        public async Task<IActionResult> AddQuiltDefinition(AddQuiltDefinitionViewModel model)
        {
            var quiltDefinitionModel = _mapper.Map<QuiltDefinition>(model);
            if (model.Id > 0)
            {
                var updatedDefinition = await _inventoryService.AddQuiltDefinitionAsync(quiltDefinitionModel);
                if (updatedDefinition == null)
                    return BadRequest(_baseViewModel);

                _baseViewModel.Data = _mapper.Map<QuiltDefinitionViewModel>(updatedDefinition);
                return Ok(_baseViewModel);
            }

            var newDefinition = await _inventoryService.AddQuiltDefinitionAsync(quiltDefinitionModel);
            if (newDefinition == null)
                return StatusCode((int)_baseViewModel.statusCode, _baseViewModel);

            _baseViewModel.Data = _mapper.Map<QuiltDefinitionViewModel>(newDefinition);
            return Ok(_baseViewModel);
        }

        [AuthorizeForExistingUser(UserRole.MasterAdmin)]
        [HttpDelete("quilt-definition/{quiltDefinitionId:int}")]
        public async Task<IActionResult> DeleteQuiltDefinition(int quiltDefinitionId)
        {
            var deletedDefinition = await _inventoryService.DeleteQuiltDefinitionAsync(quiltDefinitionId);
            if (deletedDefinition == null)
                return StatusCode((int)_baseViewModel.statusCode, _baseViewModel);

            _baseViewModel.Data = _mapper.Map<QuiltDefinitionViewModel>(deletedDefinition);
            return Ok(_baseViewModel);
        }
        #endregion

        #region QuiltSize

        [AuthorizeForExistingUser(UserRole.MasterAdmin)]
        [HttpGet("quilt-size")]
        public async Task<IActionResult> GetQuiltSize()
        {
            var quiltSizes = await _inventoryService.GetQuiltSizesAsync();
            if (quiltSizes == null)
                return StatusCode((int)_baseViewModel.statusCode, _baseViewModel);

            _baseViewModel.Data = _mapper.Map<List<QuiltSizeViewModel>>(quiltSizes);
            return Ok(_baseViewModel);
        }

        [AuthorizeForExistingUser(UserRole.MasterAdmin)]
        [HttpGet("quilt-size/{quiltSizeId:int}")]
        public async Task<IActionResult> GetQuiltSize(int quiltSizeId)
        {
            var quiltSize = await _inventoryService.GetQuiltSizeByIdAsync(quiltSizeId);
            if (quiltSize == null)
                return StatusCode((int)_baseViewModel.statusCode, _baseViewModel);

            _baseViewModel.Data = _mapper.Map<QuiltSizeViewModel>(quiltSize);
            return Ok(_baseViewModel);
        }

        [AuthorizeForExistingUser(UserRole.MasterAdmin)]
        [HttpPost("quilt-size")]
        public async Task<IActionResult> AddQuiltSize(AddQuiltSizeViewModel model)
        {
            var quiltSizeModel = _mapper.Map<QuiltSize>(model);
            if (model.Id > 0)
            {
                var updatedSize = await _inventoryService.AddQuiltSizeAsync(quiltSizeModel);
                if (updatedSize == null)
                    return BadRequest(_baseViewModel);

                _baseViewModel.Data = _mapper.Map<QuiltSizeViewModel>(updatedSize);
                return Ok(_baseViewModel);
            }

            var newSize = await _inventoryService.AddQuiltSizeAsync(quiltSizeModel);
            if (newSize == null)
                return StatusCode((int)_baseViewModel.statusCode, _baseViewModel);

            _baseViewModel.Data = _mapper.Map<QuiltSizeViewModel>(newSize);
            return Ok(_baseViewModel);
        }

        [AuthorizeForExistingUser(UserRole.MasterAdmin)]
        [HttpDelete("quilt-size/{quiltSizeId:int}")]
        public async Task<IActionResult> DeleteQuiltSize(int quiltSizeId)
        {
            var deletedSize = await _inventoryService.DeleteQuiltSizeAsync(quiltSizeId);
            if (deletedSize == null)
                return StatusCode((int)_baseViewModel.statusCode, _baseViewModel);

            _baseViewModel.Data = _mapper.Map<QuiltSizeViewModel>(deletedSize);
            return Ok(_baseViewModel);
        }

        #endregion

        #region QuiltConstruction

        [AuthorizeForExistingUser(UserRole.MasterAdmin)]
        [HttpGet("quilt-construction")]
        public async Task<IActionResult> GetQuiltConstruction()
        {
            var quiltConstructions = await _inventoryService.GetQuiltConstructionsAsync();
            if (quiltConstructions == null)
                return StatusCode((int)_baseViewModel.statusCode, _baseViewModel);

            _baseViewModel.Data = _mapper.Map<List<QuiltConstructionViewModel>>(quiltConstructions);
            return Ok(_baseViewModel);
        }

        [AuthorizeForExistingUser(UserRole.MasterAdmin)]
        [HttpGet("quilt-construction/{quiltConstructionId:int}")]
        public async Task<IActionResult> GetQuiltConstruction(int quiltConstructionId)
        {
            var quiltConstruction = await _inventoryService.GetQuiltConstructionByIdAsync(quiltConstructionId);
            if (quiltConstruction == null)
                return StatusCode((int)_baseViewModel.statusCode, _baseViewModel);

            _baseViewModel.Data = _mapper.Map<QuiltConstructionViewModel>(quiltConstruction);
            return Ok(_baseViewModel);
        }

        [AuthorizeForExistingUser(UserRole.MasterAdmin)]
        [HttpPost("quilt-construction")]
        public async Task<IActionResult> AddQuiltConstruction(AddQuiltConstructionViewModel model)
        {
            var quiltConstructionModel = _mapper.Map<QuiltConstruction>(model);
            if (model.Id > 0)
            {
                var updatedConstruction = await _inventoryService.AddQuiltConstructionAsync(quiltConstructionModel);
                if (updatedConstruction == null)
                    return BadRequest(_baseViewModel);

                _baseViewModel.Data = _mapper.Map<QuiltConstructionViewModel>(updatedConstruction);
                return Ok(_baseViewModel);
            }

            var newConstruction = await _inventoryService.AddQuiltConstructionAsync(quiltConstructionModel);
            if (newConstruction == null)
                return StatusCode((int)_baseViewModel.statusCode, _baseViewModel);

            _baseViewModel.Data = _mapper.Map<QuiltConstructionViewModel>(newConstruction);
            return Ok(_baseViewModel);
        }

        [AuthorizeForExistingUser(UserRole.MasterAdmin)]
        [HttpDelete("quilt-construction/{quiltConstructionId:int}")]
        public async Task<IActionResult> DeleteQuiltConstruction(int quiltConstructionId)
        {
            var deletedConstruction = await _inventoryService.DeleteQuiltConstructionAsync(quiltConstructionId);
            if (deletedConstruction == null)
                return StatusCode((int)_baseViewModel.statusCode, _baseViewModel);

            _baseViewModel.Data = _mapper.Map<QuiltConstructionViewModel>(deletedConstruction);
            return Ok(_baseViewModel);
        }

        #endregion

        #region Inventory Operations
        [AuthorizeForExistingUser(UserRole.MasterAdmin, UserRole.ServiceCenterManager)]
        [HttpPost("AssignInventory")]
        public async Task<IActionResult> AssignInventory([FromBody] AssignInventoryViewModel model)
        {
            var role = User.FindFirst(ClaimTypes.Role)?.Value;
            int userTypeId = 0;
            if (!string.IsNullOrEmpty(role))
            {
                if (role == UserRole.MasterAdmin)
                    userTypeId = 1;
                else if (role == UserRole.WarehouseUser)
                    userTypeId = 2;
                else
                    return StatusCode(StatusCodes.Status400BadRequest, _baseViewModel);
            }
            else
            {
                return StatusCode(StatusCodes.Status400BadRequest, _baseViewModel);
            }
            var assignedInventory = await _inventoryService.AssignInventory(model, userTypeId);
            if (!assignedInventory)
                return StatusCode((int)_baseViewModel.statusCode, _baseViewModel);

            return Ok(_baseViewModel);
        }

        [AuthorizeForExistingUser(UserRole.MasterAdmin, UserRole.CustomerAdmin, UserRole.CustomerManager, UserRole.ServiceCenterManager, UserRole.ConsignmentAdmin, UserRole.ConsignmentManager, UserRole.GlobalCompanyAdmin)]
        [HttpGet("GetAllInventories/{orderTypeId:int}")]
        public async Task<IActionResult> GetInventoryDetails([FromQuery] InventoryListFilterParameters parameters, int orderTypeId, int customerGroupId = 0)
        {
            var role = User.FindFirst(ClaimTypes.Role)?.Value;
            int userTypeId = 0;
            if (!string.IsNullOrEmpty(role) && (role == UserRole.MasterAdmin || role == UserRole.WarehouseUser))
            {
                userTypeId = 1;
            }
            else if (!string.IsNullOrEmpty(role) && (role == UserRole.ConsignmentAdmin || role == UserRole.ConsignmentManager || role == UserRole.ConsignmentUser))
            {
                int userId = Int32.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value);
                var inventoriesForConsignment = await _inventoryService.GetAllInventoriesForConsignmentAdmin(parameters, orderTypeId, userId, role);
                return Ok(inventoriesForConsignment);
            }
            else if (!string.IsNullOrEmpty(role) && (role == UserRole.ServiceCenterManager || role == UserRole.ServiceCenterUser))
            {
                int userId = Int32.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value);
                var inventoriesForConsignment = await _inventoryService.GetAllInventories(parameters, orderTypeId, userId, userId, role, customerGroupId);
                return Ok(inventoriesForConsignment);
            }
            else if (!string.IsNullOrEmpty(role) && (role == UserRole.GlobalCompanyAdmin || role == UserRole.CustomerAdmin || role == UserRole.CustomerManager || role == UserRole.CustomerUser))
            {
                int custGroupId = 0;
                int userId = Int32.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value);
                int.TryParse(User.Claims.Where(c => c.Type == "CustGroupId").Select(x => x.Value).FirstOrDefault(), out custGroupId);
                var inventoriesForGlobalAdmin = await _inventoryService.GetAllInventories(parameters, orderTypeId, userId, userId, role, custGroupId);
                return Ok(inventoriesForGlobalAdmin);
            }
            else
            {
                return StatusCode(StatusCodes.Status200OK, _baseViewModel);
            }
            var inventories = await _inventoryService.GetAllInventories(parameters, orderTypeId, userTypeId, customerGroupId);
            return Ok(inventories);
        }

        [AuthorizeForExistingUser(UserRole.MasterAdmin, UserRole.CustomerAdmin, UserRole.GlobalCompanyAdmin)]
        [HttpGet("GetLeasedOrderDetailsForCompanyAdmin/{customerGroupId:int}")]
        public async Task<IActionResult> GetLeasedOrderDetailsForCompanyAdmin([FromQuery] InventoryListFilterParameters parameters, int customerGroupId)
        {
            var role = User.FindFirst(ClaimTypes.Role)?.Value;
            int custGroupId = 0;
            int locationId = 0;
            if (!string.IsNullOrEmpty(role) && (role == UserRole.CustomerAdmin || role == UserRole.CustomerManager || role == UserRole.CustomerUser))
            {
                int.TryParse(User.Claims.Where(c => c.Type == "CustGroupId").Select(x => x.Value).FirstOrDefault(), out custGroupId);
                int.TryParse(User.Claims.Where(c => c.Type == "LocationId").Select(x => x.Value).FirstOrDefault(), out locationId);
            }
            var leasedOrderDetails = _inventoryService.GetLeasedOrderDetailsForCompanyAdmin(parameters, custGroupId, locationId);
            if (leasedOrderDetails == null)
                return StatusCode((int)_baseViewModel.statusCode, _baseViewModel);
            _baseViewModel.Data = leasedOrderDetails;
            return Ok(_baseViewModel);
        }

        [AuthorizeForExistingUser(UserRole.CustomerAdmin, UserRole.CustomerManager, UserRole.ConsignmentAdmin, UserRole.ConsignmentManager, UserRole.GlobalCompanyAdmin)]
        [HttpGet("GetConsignedOrderDetails")]
        public async Task<IActionResult> GetConsignedOrderDetails([FromQuery] InventoryListFilterParameters parameters)
        {
            var role = User.FindFirst(ClaimTypes.Role)?.Value;
            if (!string.IsNullOrEmpty(role) && (role == UserRole.GlobalCompanyAdmin || role == UserRole.CustomerAdmin || role == UserRole.ConsignmentAdmin || role == UserRole.ConsignmentManager || role == UserRole.ConsignmentUser))
            {
                int custGroupId = 0;
                //int customerId = 0;
                int userId = Int32.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value);
                int.TryParse(User.Claims.Where(c => c.Type == "CustGroupId").Select(x => x.Value).FirstOrDefault(), out custGroupId);
                //if (role == UserRole.CustomerAdmin)
                //{
                //    int.TryParse(User.Claims.Where(c => c.Type == "CompanyId").Select(x => x.Value).FirstOrDefault(), out customerId);
                //}
                _inventoryService.GetOrderDetailsForConsignmentAdmin(parameters, userId, role, custGroupId);
                return Ok(_baseViewModel);
            }
            else
            {
                return StatusCode(StatusCodes.Status401Unauthorized, _baseViewModel);
            }
        }

        [AuthorizeForExistingUser(UserRole.MasterAdmin, UserRole.ServiceCenterManager, UserRole.ServiceCenterUser, UserRole.CustomerAdmin, UserRole.GlobalCompanyAdmin, UserRole.ConsignmentAdmin, UserRole.ConsignmentManager)]
        [HttpGet("GetInventoryDetailsByOrderNumber/{orderId}")]
        public async Task<IActionResult> GetInventoryDetailsByOrderNumber([FromQuery] InventoryDetailsFilterParameters parameters, [FromRoute] int orderId)
        {
            PagedList<InventoryViewModel> data = null;
            var role = User.FindFirst(ClaimTypes.Role)?.Value;
            var userId = Int32.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value);
            if (!string.IsNullOrEmpty(role) && (role == UserRole.MasterAdmin || role == UserRole.WarehouseUser || role == UserRole.ServiceCenterManager || role == UserRole.ServiceCenterUser))
            {
                data = await _inventoryService.GetInventoryDetailsByOrderNumberForMasterAdmin(parameters, orderId, role, userId);
            }
            else if (!string.IsNullOrEmpty(role) && (role == UserRole.CustomerAdmin))
            {
                data = await _inventoryService.GetInventoryDetailsByOrderNumber(parameters, orderId, userId, 3);
            }
            else if (!string.IsNullOrEmpty(role) && (role == UserRole.CustomerManager || role == UserRole.CustomerUser))
            {
                data = await _inventoryService.GetInventoryDetailsByOrderNumber(parameters, orderId, userId, 4);
            }
            else if (!string.IsNullOrEmpty(role) && (role == UserRole.ConsignmentAdmin || role == UserRole.ConsignmentManager || role == UserRole.ConsignmentUser))
            {
                data = await _inventoryService.GetInventoryDetailsByOrderNumberForConsignmentAdmin(parameters, orderId, userId, role);
            }
            if (data == null)
                return StatusCode((int)_baseViewModel.statusCode, _baseViewModel);
            _baseViewModel.Data = new
            {
                TotalCount = data.TotalCount,
                PageNumber = data.PageNumber,
                PageSize = data.PageSize,
                TotalPages = data.TotalPages,
                HasPrevious = data.HasPrevious,
                HasNext = data.HasNext,
                InventoryDetails = data.AsEnumerable()
            };
            return Ok(_baseViewModel);
        }

        [AuthorizeForExistingUser(UserRole.MasterAdmin, UserRole.CustomerAdmin, UserRole.CustomerManager, UserRole.GlobalCompanyAdmin, UserRole.ServiceCenterManager)]
        [HttpGet("GetInventoryDetails")]
        public async Task<IActionResult> GetInventoryDetailsByOrderType([FromQuery] InventoryDetailsFilterParameters parameters, int orderTypeId)
        {
            InventoryListForPurchasedCAViewModel inventoryDetails = new();
            var role = User.FindFirst(ClaimTypes.Role)?.Value;
            if (!string.IsNullOrEmpty(role) && (role == UserRole.CustomerAdmin || role == UserRole.GlobalCompanyAdmin))
            {
                var userId = Int32.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value);
                int custGroupId = 0;
                int.TryParse(User.Claims.Where(c => c.Type == "CustGroupId").Select(x => x.Value).FirstOrDefault(), out custGroupId);
                int locationId = 0;
                int.TryParse(User.Claims.Where(c => c.Type == "LocationId").Select(x => x.Value).FirstOrDefault(), out locationId);
                inventoryDetails = await _inventoryService.GetInventoryDetailsForCompanyAdminPurchased(parameters, userId, custGroupId, locationId, orderTypeId);
            }
            else if (!string.IsNullOrEmpty(role) && (role == UserRole.CustomerManager || role == UserRole.CustomerUser))
            {
                var userId = Int32.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value);
                int custGroupId = 0;
                int.TryParse(User.Claims.Where(c => c.Type == "CompanyId").Select(x => x.Value).FirstOrDefault(), out custGroupId);
                inventoryDetails = await _inventoryService.GetInventoryDetailsForLocationUserPurchased(parameters, custGroupId, userId, orderTypeId);
            }
            //else if(!string.IsNullOrEmpty(role) && role == UserRole.GlobalCompanyAdmin)
            //{
            //    var userId = Int32.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value);
            //    inventoryDetails = await _inventoryService.GetInventoryDetailsForLocationUserPurchased(parameters, 0, userId, orderTypeId);
            //}
            else if (!string.IsNullOrEmpty(role) && (role == UserRole.ServiceCenterManager || role == UserRole.ServiceCenterUser))
            {
                var userId = Int32.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value);
                inventoryDetails = await _inventoryService.GetInventoryDetailsForLocationUserPurchased(parameters, 0, userId, orderTypeId);
            }
            if (inventoryDetails == null)
                return StatusCode((int)_baseViewModel.statusCode, _baseViewModel);
            // var pagedList = PagedList<InventoryForPurchasedCAViewModel>.ToPagedList(inventoryDetails.Inventories, parameters.PageNumber, parameters.PageSize);
            // inventoryDetails.Inventories = pagedList;
            _baseViewModel.Data = new
            {
                TotalCount = inventoryDetails.Inventories.TotalCount,
                PageNumber = inventoryDetails.Inventories.PageNumber,
                PageSize = inventoryDetails.Inventories.PageSize,
                TotalPages = inventoryDetails.Inventories.TotalPages,
                HasPrevious = inventoryDetails.Inventories.HasPrevious,
                HasNext = inventoryDetails.Inventories.HasNext,
                InventoryDetails = inventoryDetails
            };
            return Ok(_baseViewModel);
        }
        #endregion
        [AuthorizeForExistingUser(UserRole.MasterAdmin, UserRole.GlobalCompanyAdmin, UserRole.CustomerAdmin, UserRole.ServiceCenterManager, UserRole.ServiceCenterUser)]
        [HttpPost("UpdateInventoryStatus")]
        public async Task<IActionResult> UpdateInventoryStatus([FromBody] UpdateInventoryStatusModel model)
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
                bool updatedInventoryStatus = await _inventoryService.UpdateInventoryStatusAsync(model.SerialNumbers, model.StatusId, userType);

                if (updatedInventoryStatus)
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

        [AuthorizeForExistingUser(UserRole.MasterAdmin)]
        [HttpGet("quilt-series")]
        public async Task<IActionResult> GetQuiltSeries([FromQuery] PagingParameters parameters)
        {
            var quiltSeries = await _inventoryService.GetQuiltSeriesAsync();
            if (quiltSeries == null)
                return StatusCode((int)_baseViewModel.statusCode, _baseViewModel);

            var pagedList = PagedList<QuiltSeries>.ToPagedList(quiltSeries, parameters.PageNumber, parameters.PageSize);
            _baseViewModel.Data = new
            {
                TotalCount = pagedList.TotalCount,
                PageNumber = pagedList.PageNumber,
                PageSize = pagedList.PageSize,
                TotalPages = pagedList.TotalPages,
                HasPrevious = pagedList.HasPrevious,
                HasNext = pagedList.HasNext,
                InventoryDetails = _mapper.Map<List<QuiltSeriesViewModel>>(pagedList)
            };
            return Ok(_baseViewModel);
        }

        [AuthorizeForExistingUser(UserRole.MasterAdmin)]
        [HttpPost("GenerateQuiltSeries")]
        public async Task<IActionResult> GenerateQuiltSeries([FromBody] GenerateQuiltSeriesViewModel model)
        {
            var generateSeries = await _inventoryService.GenerateQuiltSeriesAsync(model);
            if (!generateSeries)
                return StatusCode(StatusCodes.Status500InternalServerError, _baseViewModel);

            return Ok(_baseViewModel);
        }

        [AuthorizeForExistingUser(UserRole.MasterAdmin)]
        [HttpPost("UpdatePartNumber")]
        public async Task<IActionResult> UpdatePartNumber([FromBody] UpdatePartNumberModel model)
        {
            var generateSeries = await _inventoryService.UpdatePartNumber(model.PartNumber, model.MaxQuilt, model.CustomerFacingDescription);
            if (!generateSeries)
                return StatusCode((int)_baseViewModel.statusCode, _baseViewModel);
            return Ok(_baseViewModel);
        }

        [AuthorizeForExistingUser(UserRole.MasterAdmin)]
        [HttpGet("GetInventoryMappingByPartNumber")]
        public async Task<IActionResult> GetInventoryMappingByPartNumber(int partNumberId)
        {
            var inventoryMapping = await _inventoryService.GetInventoryMappingsByPartNumberAsync(partNumberId);
            if (inventoryMapping == null)
                return StatusCode((int)_baseViewModel.statusCode, _baseViewModel);

            _baseViewModel.Data = inventoryMapping;
            return Ok(_baseViewModel);
        }

        //[HttpPost("GetQuiltsCountForDashboard")]
        //public async Task<IActionResult> GetQuiltsCountForDashboard([FromBody] QuiltDashboardDataModel model)
        //{
        //    var role = User.FindFirst(ClaimTypes.Role)?.Value;
        //    int userTypeId = 0;
        //    if (!string.IsNullOrEmpty(role) && (role == UserRole.CustomerManager || role == UserRole.CustomerUser))
        //    {
        //        return StatusCode(StatusCodes.Status500InternalServerError, _baseViewModel);
        //    }
        //    if (!string.IsNullOrEmpty(role) && (role == UserRole.CustomerAdmin))
        //    {
        //        int companyId = 0;
        //        int.TryParse(User.Claims.Where(c => c.Type == "CompanyId").Select(x => x.Value).FirstOrDefault(), out companyId);
        //        model.CompanyIds = new int[] { companyId };
        //    }
        //    else if (!string.IsNullOrEmpty(role) && (role == UserRole.ConsignmentAdmin || role == UserRole.ConsignmentManager || role == UserRole.ConsignmentUser))
        //    {
        //        userTypeId = 5;
        //    }
        //    var quiltsCount = await _inventoryService.GetQuiltsDashboardDetails(model.OrderTypeId, model.CompanyIds, model.StartDate, model.EndDate, userTypeId);
        //    if (quiltsCount == null)
        //        return StatusCode((int)_baseViewModel.statusCode, _baseViewModel);

        //    _baseViewModel.Data = quiltsCount;
        //    return Ok(_baseViewModel);
        //}

        //[AuthorizeForExistingUser(UserRole.MasterAdmin)]
        //[HttpGet("TotalQuilts")]
        //public async Task<IActionResult> GetTotalQuilts()
        //{
        //    var role = User.FindFirst(ClaimTypes.Role)?.Value;
        //    int userId = Int32.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value);
        //    int companyId = 0;
        //    if (!string.IsNullOrEmpty(role) && (role == UserRole.CustomerUser))
        //    {
        //        return StatusCode(StatusCodes.Status500InternalServerError, _baseViewModel);
        //    }
        //    if (!string.IsNullOrEmpty(role) && (role == UserRole.CustomerAdmin || role == UserRole.CustomerManager))
        //    {
        //        int.TryParse(User.Claims.Where(c => c.Type == "CompanyId").Select(x => x.Value).FirstOrDefault(), out companyId);
        //    }
        //    else if (!string.IsNullOrEmpty(role) && (role == UserRole.ConsignmentAdmin || role == UserRole.ConsignmentManager || role == UserRole.ConsignmentUser))
        //    {
        //        companyId = -1;
        //    }
        //    var quilts = await _inventoryService.GetQuiltsTotalAsync(companyId, userId);
        //    if (quilts == null)
        //        return StatusCode((int)_baseViewModel.statusCode, _baseViewModel);
        //    _baseViewModel.Data = quilts;

        //    return Ok(_baseViewModel);
        //}


        [AuthorizeForExistingUser(UserRole.MasterAdmin,UserRole.ServiceCenterManager,UserRole.ServiceCenterUser)]
        [HttpGet("GetCustomerQuiltDistribution")]
        public async Task<IActionResult> GetCustomerQuiltDistribution([FromQuery] PagingParameters parameters)
        {
            var userId = Convert.ToInt32(User.FindFirst(ClaimTypes.NameIdentifier)?.Value);
            var quiltsDistribution = await _inventoryService.GetCustomerQuiltDistribution(parameters, userId);
            if (quiltsDistribution == null)
                return StatusCode((int)_baseViewModel.statusCode, _baseViewModel);
            return Ok(_baseViewModel);
        }

        //[HttpPost("GetQuiltsLineChartData")]
        //public async Task<IActionResult> GetQuiltsLineChartData(QuiltsMovementLineChartParameters model)
        //{
        //    var quiltsDistribution = await _inventoryService.GetQuiltActivityDashboardAsync(model.OrderTypeId, model.CompanyIds, model.LocationIds, model.StartDate, model.EndDate, model.ResultType);
        //    if (quiltsDistribution == null)
        //        return StatusCode((int)_baseViewModel.statusCode, _baseViewModel);
        //    _baseViewModel.Data = quiltsDistribution;
        //    return Ok(_baseViewModel);
        //}

        //[HttpGet("ExecuteHistoryService")]
        //public async Task<IActionResult> ExecuteHistoryService()
        //{
        //    await _quiltMovementHistoryService.AddQuiltMovementHistory();
        //    return Ok(_baseViewModel);
        //}

        [AuthorizeForExistingUser(UserRole.ConsignmentAdmin, UserRole.ConsignmentManager)]
        [HttpGet("GetOrderDetailsForInStock")]
        public async Task<IActionResult> GetOrderDetailsForInStock([FromQuery] InStockFilterParameters parameters)
        {

            var role = User.FindFirst(ClaimTypes.Role)?.Value;
            if (!string.IsNullOrEmpty(role) && (role == UserRole.ConsignmentAdmin || role == UserRole.ConsignmentManager || role == UserRole.ConsignmentUser))
            {
                int userId = Int32.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value);
                var quiltsDistribution = await _inventoryService.GetOrderDetailsForInStock(parameters, userId, role);
                if (quiltsDistribution == null)
                    return StatusCode((int)_baseViewModel.statusCode, _baseViewModel);
                return Ok(_baseViewModel);
            }
            else
            {
                return StatusCode(StatusCodes.Status401Unauthorized, _baseViewModel);
            }
        }

        [AuthorizeForExistingUser(UserRole.CustomerAdmin)]
        [HttpGet("GetLocationThresholds")]
        public async Task<IActionResult> GetLocationThresholds([FromQuery] PagingParameters parameters)
        {
            int customerGroupId = 0;
            var role = User.FindFirst(ClaimTypes.Role)?.Value;
            if (role == UserRole.CustomerAdmin)
            {
                int.TryParse(User.Claims.Where(c => c.Type == "CustGroupId").Select(x => x.Value).FirstOrDefault(), out customerGroupId);
            }
            var locationThresholds = await _inventoryService.GetLocationThresholds(parameters, customerGroupId);
            if (locationThresholds == null)
                return StatusCode((int)_baseViewModel.statusCode, _baseViewModel);

            return Ok(_baseViewModel);
        }

        [AuthorizeForExistingUser(UserRole.CustomerAdmin)]
        [HttpGet("GetLocationThreshold")]
        public async Task<IActionResult> GetLocationThreshold([FromQuery] LocationThresholdParameters parameters)
        {
            var locationThresholds = await _inventoryService.GetLocationThreshold(parameters);
            if (locationThresholds == null)
                return StatusCode((int)_baseViewModel.statusCode, _baseViewModel);

            return Ok(_baseViewModel);
        }

        [AuthorizeForExistingUser(UserRole.CustomerAdmin)]
        [HttpPost("AddLocationThreshold")]
        public async Task<IActionResult> AddLocationThreshold([FromBody] LocationThresholdModel model)
        {
            var locationths = await _inventoryService.AddLocationThresholdAsync(model);
            if (locationths == null)
                return StatusCode((int)_baseViewModel.statusCode, _baseViewModel);

            _baseViewModel.Data = _mapper.Map<LocationThresholdModel>(locationths);
            return Ok(_baseViewModel);
        }

        [AuthorizeForExistingUser(UserRole.CustomerAdmin, UserRole.MasterAdmin, UserRole.CustomerManager, UserRole.GlobalCompanyAdmin)]
        [HttpGet("GetCustomerInventoryOverview")]
        public async Task<IActionResult> GetCustomerInventoryOverview(int orderTypeId,string? orderNumber,int locationId, string? partNumber, string? orderNickName)
        {
            var role = User.FindFirst(ClaimTypes.Role)?.Value;
            int userId;
            int.TryParse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value, out userId);
            await _inventoryService.GetCustomerInventoryOverviewAsync(role, userId, orderTypeId, orderNumber,partNumber,locationId, orderNickName ?? "");
            return StatusCode((int)_baseViewModel.statusCode, _baseViewModel);
        }

        [AuthorizeForExistingUser(UserRole.CustomerAdmin)]
        [HttpGet("GetCustomerLocationThreshold")]
        public async Task<IActionResult> GetCustomerLocationThreshold([FromQuery] CustomerLocationThresholdParameters parameters)
        {
            int customerGroupId = 0;
            var role = User.FindFirst(ClaimTypes.Role)?.Value;
            if (role == UserRole.CustomerAdmin && parameters.CustomerGroupId == 0)
            {
                int.TryParse(User.Claims.Where(c => c.Type == "CustGroupId").Select(x => x.Value).FirstOrDefault(), out customerGroupId);
                parameters.CustomerGroupId = customerGroupId;
            }
            var locationThresholds = await _inventoryService.GetCustomerLocationThreshold(parameters);

            if (locationThresholds == null)
                return StatusCode((int)_baseViewModel.statusCode, _baseViewModel);

            _baseViewModel.Data = locationThresholds;
            return Ok(_baseViewModel);
        }
    }
}
