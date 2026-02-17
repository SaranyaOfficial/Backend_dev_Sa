using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QuiltTracker.Shared.Utilities;
using QuiltTracker.Shared.ViewModel;
using QuiltTracker.Shared.ViewModel.Shipment;
using QuitTracker.Service.IServices;
using System.Security.Claims;

namespace QuiltTracker.Api.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    public class ShipmentsController : ControllerBase
    {
        private readonly IShipmentService _shipmentService;
        private readonly IMapper _mapper;
        private readonly BaseViewModel _baseViewModel;

        public ShipmentsController(IShipmentService shipmentService, IMapper mapper, BaseViewModel baseViewModel)
        {
            this._shipmentService = shipmentService;
            this._mapper = mapper;
            this._baseViewModel = baseViewModel;
        }

        [AuthorizeForExistingUser(UserRole.MasterAdmin, UserRole.ServiceCenterManager, UserRole.ConsignmentAdmin, UserRole.ConsignmentManager, UserRole.GlobalCompanyAdmin)]
        [HttpGet]
        public async Task<IActionResult> GetAllShipments(ShipmentFilterParameters parameters)
        {
            ShipmentAllDetailViewModel shipments = null;
            int userType = 0, userId = 0;
            var role = User.FindFirst(ClaimTypes.Role)?.Value;
            if (!string.IsNullOrEmpty(role) && (role == UserRole.MasterAdmin || role == UserRole.WarehouseUser))
            {
                userType = 1;
                shipments = await _shipmentService.GetAllShipmentsAsync(parameters, userType);
            }
            //else if (!string.IsNullOrEmpty(role) && (role == UserRole.CustomerAdmin))
            //{
            //    userType = 3;
            //    shipments = await _shipmentService.GetAllShipmentsAsync(parameters, userType);
            //}
            else if (!string.IsNullOrEmpty(role) && (role == UserRole.GlobalCompanyAdmin))
            {
                userType = 3;
                int custGroupId = 0;
                userId = Int32.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value);
                int.TryParse(User.Claims.Where(c => c.Type == "CustGroupId").Select(x => x.Value).FirstOrDefault(), out custGroupId);
                shipments = await _shipmentService.GetAllShipmentsAsync(parameters, userType, userId: userId, custGroupId: custGroupId);
            }
            //else if (!string.IsNullOrEmpty(role) && (role == UserRole.CustomerManager || role == UserRole.CustomerUser))
            //{
            //    userType = 4;
            //    userId = Int32.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value);
            //    shipments = await _shipmentService.GetAllShipmentsAsync(parameters, userType, userId);
            //}
            else if (!string.IsNullOrEmpty(role) && (role == UserRole.ConsignmentAdmin || role == UserRole.ConsignmentManager || role == UserRole.ConsignmentUser))
            {
                userType = 5;
                userId = Int32.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value);
                shipments = await _shipmentService.GetAllShipmentsAsync(parameters, userType, userId);
            }
            else if (!string.IsNullOrEmpty(role) && (role == UserRole.ServiceCenterManager || role == UserRole.ServiceCenterUser))
            {
                userType = 9;
                userId = Int32.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value);
                shipments = await _shipmentService.GetAllShipmentsAsync(parameters, userType, userId);
            }
            if (shipments == null)
                return StatusCode((int)_baseViewModel.statusCode, _baseViewModel);

            //var pagedList = PagedList<ShipmentsViewModel>.ToPagedList(shipments, parameters.PageNumber, parameters.PageSize);
            _baseViewModel.Data = new
            {
                TotalCount = shipments.PagingParameters.TotalCount,
                PageNumber = shipments.PagingParameters.PageNumber,
                PageSize = shipments.PagingParameters.PageSize,
                TotalPages = shipments.PagingParameters.TotalPages,
                HasPrevious = shipments.PagingParameters.HasPrevious,
                HasNext = shipments.PagingParameters.HasNext,
                Shipments = shipments.Shipments
            };
            return Ok(_baseViewModel);
        }

        [AuthorizeForExistingUser(UserRole.MasterAdmin, UserRole.CustomerAdmin, UserRole.CustomerManager, UserRole.ServiceCenterManager, UserRole.ConsignmentAdmin, UserRole.ConsignmentManager, UserRole.GlobalCompanyAdmin)]
        [HttpGet("GetShipmentDetailsByCustomerGroupId/{customerGroupId:int}")]
        public async Task<IActionResult> GetShipments(ShipmentFilterParameters parameters, int customerGroupId)
        {
            ShipmentDetailByCustomerViewModel shipments = new ShipmentDetailByCustomerViewModel();
            int userType = 0, userId = 0; userId = Int32.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value);
            var role = User.FindFirst(ClaimTypes.Role)?.Value;
            if (!string.IsNullOrEmpty(role) && (role == UserRole.MasterAdmin || role == UserRole.WarehouseUser))
            {
                userType = 1;
                if (parameters.IsInternalTransfer)
                {
                    shipments = await _shipmentService.GetShipmentsAsync(parameters.PageNumber, parameters.PageSize, parameters, userType, isInternalShipment: true, custGroupId: customerGroupId);
                }
                else
                {
                    shipments = await _shipmentService.GetShipmentsAsync(parameters.PageNumber, parameters.PageSize, parameters, userType, custGroupId: customerGroupId);
                }
            }
            else if (!string.IsNullOrEmpty(role) && (role == UserRole.CustomerAdmin || role == UserRole.GlobalCompanyAdmin))
            {
                userType = 3;
                int custGroupId = 0;
                int.TryParse(User.Claims.Where(c => c.Type == "CustGroupId").Select(x => x.Value).FirstOrDefault(), out custGroupId);
                shipments = await _shipmentService.GetShipmentsAsync(parameters.PageNumber, parameters.PageSize, parameters, userType, allDetailsRequired : true, userId, custGroupId: custGroupId);
            }
            else if (!string.IsNullOrEmpty(role) && (role == UserRole.ConsignmentAdmin || role == UserRole.ConsignmentManager || role == UserRole.ConsignmentUser))
            {
                userType = 5;

                shipments = await _shipmentService.GetShipmentsAsync(parameters.PageNumber, parameters.PageSize, parameters, userType, true, userId, custGroupId: customerGroupId);
            }
            else if (!string.IsNullOrEmpty(role) && (role == UserRole.ServiceCenterManager || role == UserRole.ServiceCenterUser))
            {
                userType = 9;
                userId = Int32.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value);
                if (parameters.IsInternalTransfer)
                {
                    shipments = await _shipmentService.GetShipmentsAsync(parameters.PageNumber, parameters.PageSize, parameters, userType, true, userId, isInternalShipment: true, custGroupId: customerGroupId);
                }
                else
                {
                    shipments = await _shipmentService.GetShipmentsAsync(parameters.PageNumber, parameters.PageSize, parameters, userType, true, userId, custGroupId: customerGroupId);
                }
            }
            else
            {
                userType = 4;
                userId = Int32.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value);
                shipments = await _shipmentService.GetShipmentsAsync(parameters.PageNumber, parameters.PageSize, parameters, userType, true, userId, custGroupId: customerGroupId);
            }
            if (shipments == null)
                return StatusCode((int)_baseViewModel.statusCode, _baseViewModel);
            _baseViewModel.statusCode = System.Net.HttpStatusCode.OK;

            //var pagedList = PagedList<ShipmentByCustomerViewModel>.ToPagedList(shipments, parameters.PageNumber, parameters.PageSize);
            _baseViewModel.Data = new
            {
                TotalCount = shipments.PagingParameters.TotalCount,
                PageNumber = shipments.PagingParameters.PageNumber,
                PageSize = shipments.PagingParameters.PageSize,
                TotalPages = shipments.PagingParameters.TotalPages,
                HasPrevious = shipments.PagingParameters.HasPrevious,
                HasNext = shipments.PagingParameters.HasNext,
                Shipments = shipments.ShipmentModels
            };
            return Ok(_baseViewModel);
        }

        //[HttpGet("VerifyInventoryNumbers")]
        //public async Task<IActionResult> VerifyInventoryNumbers([FromBody] string[] inventoryNumbers, [FromBody] string? orderNumber, [FromBody] bool isPallet, [FromBody] int customerId = 0)
        //{
        //    try
        //    {
        //        IEnumerable<int> quiltIds = new List<int>();
        //        int userType = 0, userId = 0;
        //        var role = User.FindFirst(ClaimTypes.Role)?.Value;
        //        if (!string.IsNullOrEmpty(role) && (role == UserRole.MasterAdmin || role == UserRole.WarehouseUser))
        //        {
        //            userType = 1;
        //            quiltIds = await _shipmentService.VerifyInventoryNumbers(inventoryNumbers, customerId, orderNumber, isPallet, userType);
        //        }
        //        else
        //        {
        //            userType = 3;
        //            userId = Int32.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value);
        //            quiltIds = await _shipmentService.VerifyInventoryNumbers(inventoryNumbers, customerId, orderNumber, isPallet, userType, userId);
        //        }

        //        if (quiltIds.Count() == 0)
        //            return StatusCode((int)_baseViewModel.statusCode, _baseViewModel);
        //        _baseViewModel.Data = quiltIds;
        //        return Ok(_baseViewModel);
        //    }
        //    catch (Exception)
        //    {
        //        return StatusCode(StatusCodes.Status500InternalServerError, _baseViewModel);
        //    }
        //}

        [AuthorizeForExistingUser]
        [HttpPost]
        public async Task<IActionResult> AddShipment([FromBody] AddShipmentViewModel model)
        {
            try
            {
                bool newShipment = false;
                int userId = 0;
                int custGroupId = 0;
                var role = User.FindFirst(ClaimTypes.Role)?.Value;
                userId = Int32.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value);
                if (!string.IsNullOrEmpty(role) && (role == UserRole.GlobalCompanyAdmin || role == UserRole.CustomerAdmin))
                {
                    int.TryParse(User.Claims.Where(c => c.Type == "CustGroupId").Select(x => x.Value).FirstOrDefault(), out custGroupId);
                }
                // newShipment = await _shipmentService.AddShipmentAsync(model, role, userId, custGroupId);
                newShipment = await _shipmentService
                .AddShipmentWithOptionalCarrierAsync(model, role, userId, custGroupId);


                if (!newShipment)
                    return StatusCode((int)_baseViewModel.statusCode, _baseViewModel);
                return Ok(_baseViewModel);
            }
            catch (Exception)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, _baseViewModel);
            }
        }

        [AuthorizeForExistingUser]
        [HttpPost("ReceiveShipment")]
        public async Task<IActionResult> ReceiveShipment([FromBody] ReceiveShipmentViewModel model)
        {
            try
            {
                bool receiveShipment = false;
                int userType = 0, userId = 0;
                int custGroupId = 0;
                var role = User.FindFirst(ClaimTypes.Role)?.Value;
                if (!string.IsNullOrEmpty(role) && (role == UserRole.MasterAdmin || role == UserRole.WarehouseUser))
                {
                    userType = 1;
                    userId = Int32.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value);
                    receiveShipment = await _shipmentService.ReceiveShipmentAsync(model, userType, userId);
                }
                //else if (!string.IsNullOrEmpty(role) && (role == UserRole.CustomerAdmin))
                //{
                //    userType = 3;
                //    userId = Int32.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value);
                //    int companyId = 0;
                //    int.TryParse(User.Claims.Where(c => c.Type == "CompanyId").Select(x => x.Value).FirstOrDefault(), out companyId);
                //    model.CustomerId = companyId;
                //    receiveShipment = await _shipmentService.ReceiveShipmentAsync(model, userType, userId);
                //}
                else if (!string.IsNullOrEmpty(role) && (role == UserRole.CustomerManager || role == UserRole.CustomerUser))
                {
                    userType = 4;
                    userId = Int32.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value);
                    int companyId = 0;
                    int.TryParse(User.Claims.Where(c => c.Type == "CompanyId").Select(x => x.Value).FirstOrDefault(), out companyId);
                    model.CustomerId = companyId;
                    int.TryParse(User.Claims.Where(c => c.Type == "CustGroupId").Select(x => x.Value).FirstOrDefault(), out custGroupId);
                    receiveShipment = await _shipmentService.ReceiveShipmentAsync(model, userType, userId, custGroupId);
                }
                else if (!string.IsNullOrEmpty(role) && (role == UserRole.ConsignmentAdmin))
                {
                    userType = 5;
                    userId = Int32.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value);
                    receiveShipment = await _shipmentService.ReceiveShipmentAsync(model, userType, userId);
                }
                else if (!string.IsNullOrEmpty(role) && (role == UserRole.ConsignmentManager || role == UserRole.ConsignmentUser))
                {
                    userType = 6;
                    userId = Int32.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value);
                    receiveShipment = await _shipmentService.ReceiveShipmentAsync(model, userType, userId);
                }
                else if (!string.IsNullOrEmpty(role) && (role == UserRole.ServiceCenterManager))
                {
                    userType = 9;
                    userId = Int32.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value);
                    receiveShipment = await _shipmentService.ReceiveShipmentAsync(model, userType, userId);
                }
                else if (!string.IsNullOrEmpty(role) && (role == UserRole.ServiceCenterUser))
                {
                    userType = 10;
                    userId = Int32.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value);
                    receiveShipment = await _shipmentService.ReceiveShipmentAsync(model, userType, userId);
                }
                else if (!string.IsNullOrEmpty(role) && (role == UserRole.GlobalCompanyAdmin || role == UserRole.CustomerAdmin))
                {
                    userType = 11;
                    int.TryParse(User.Claims.Where(c => c.Type == "CustGroupId").Select(x => x.Value).FirstOrDefault(), out custGroupId);
                    userId = Int32.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value);
                    receiveShipment = await _shipmentService.ReceiveShipmentAsync(model, userType, userId, custGroupId);
                }
                if (receiveShipment == false)
                    return StatusCode((int)_baseViewModel.statusCode, _baseViewModel);
                return Ok(_baseViewModel);
            }
            catch (Exception)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, _baseViewModel);
            }
        }

        //[HttpGet("orderNumber")]
        //public async Task<IActionResult> GetQuiltListByOrderNumber(string orderNumber)
        //{

        //    var shipmentQuiltList = await _shipmentService.GetQuiltListByOrderNumberAsync(orderNumber);
        //    if (shipmentQuiltList == null)
        //        return StatusCode((int)_baseViewModel.statusCode, _baseViewModel);

        //    _baseViewModel.Data = _mapper.Map<List<ShipmentByCustomerViewModel>>(shipmentQuiltList);
        //    return Ok(_baseViewModel);

        //}

        [AuthorizeForExistingUser(UserRole.MasterAdmin, UserRole.CustomerAdmin, UserRole.CustomerManager, UserRole.ServiceCenterManager, UserRole.ConsignmentAdmin, UserRole.ConsignmentManager, UserRole.GlobalCompanyAdmin)]
        [HttpGet("ShipmentDetailsByShipmentId")]
        public async Task<IActionResult> GetShipmentDetailsByOrderNumber(int shipmentId)
        {
            var shipmentQuiltList = await _shipmentService.GetShipmentDetailsByOrderNumberAsync(shipmentId);
            if (shipmentQuiltList == null)
                return StatusCode((int)_baseViewModel.statusCode, _baseViewModel);

            _baseViewModel.Data = _mapper.Map<ShipmentDetailsViewModel>(shipmentQuiltList);
            return Ok(_baseViewModel);

        }

        [AuthorizeForExistingUser(UserRole.MasterAdmin, UserRole.CustomerAdmin, UserRole.CustomerManager)]
        [HttpDelete("DeleteShipment")]
        public async Task<IActionResult> DeleteShipment(int shipmentId)
        {
            var role = User.FindFirst(ClaimTypes.Role)?.Value;
            int locationId = 0;
            int companyId = 0;
            int userType = 0;
            int.TryParse(User.Claims.Where(c => c.Type == "LocationId").Select(x => x.Value).FirstOrDefault(), out locationId);
            if (!string.IsNullOrEmpty(role) && (role == UserRole.MasterAdmin))
            {
                userType = 1;
            }
            if (!string.IsNullOrEmpty(role) && (role == UserRole.CustomerAdmin || role == UserRole.GlobalCompanyAdmin))
            {
                userType = 3;
                int.TryParse(User.Claims.Where(c => c.Type == "CompanyId").Select(x => x.Value).FirstOrDefault(), out companyId);
            }
            var isDeleted = await _shipmentService.DeleteShipmentAsync(shipmentId, locationId, companyId, userType);
            if (isDeleted)
            {
                return Ok(_baseViewModel);
            }
            else
            {
                return StatusCode(StatusCodes.Status500InternalServerError, _baseViewModel);
            }
        }

        //[HttpGet("GetOrdersByCompanyCustomer")]
        //public async Task<IActionResult> GetOrdersByCompanyCustomer(OrdersByCompanyCustomerParameters parameters)
        //{

        //    var orderDetails = await _shipmentService.GetOrdersByCompanyCustomer(parameters);

        //    if (orderDetails == null)
        //        return StatusCode((int)_baseViewModel.statusCode, _baseViewModel);

        //    _baseViewModel.Data = orderDetails;
        //    return Ok(_baseViewModel);
        //}

        [AuthorizeForExistingUser(UserRole.ConsignmentAdmin, UserRole.ConsignmentManager, UserRole.ConsignmentUser)]
        [HttpGet("GetConsignedCustomer")]
        public async Task<IActionResult> GetConsignedCustomer()
        {

            var consignedCustomers = await _shipmentService.GetConsignedCustomer();

            if (consignedCustomers == null)
                return StatusCode((int)_baseViewModel.statusCode, _baseViewModel);

            _baseViewModel.Data = consignedCustomers;
            return Ok(_baseViewModel);
        }
    }
}
