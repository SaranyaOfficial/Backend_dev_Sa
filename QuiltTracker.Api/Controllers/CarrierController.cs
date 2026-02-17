using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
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
    public class CarrierController : ControllerBase
    {
        private readonly ICarrierService _carrierService;
        private readonly IMapper _mapper;
        private readonly BaseViewModel _baseViewModel;

        public CarrierController(ICarrierService carrierService, IMapper mapper, BaseViewModel baseViewModel)
        {
            _carrierService = carrierService;
            _mapper = mapper;
            _baseViewModel = baseViewModel;
        }

        //[AuthorizeForExistingUser(UserRole.MasterAdmin, UserRole.CustomerAdmin, UserRole.CustomerManager, UserRole.ServiceCenterManager, UserRole.ConsignmentAdmin, UserRole.ConsignmentManager, UserRole.GlobalCompanyAdmin)]
        //[HttpGet("GetCarrierDetailsByCustomerId/{customerId:int}")]
        //public async Task<IActionResult> GetCarriers(PagingParameters parameters, int customerId)
        //{
        //    try
        //    {
        //        var carriers = await _carrierService.GetCarriersAsync(customerId, parameters.SearchBy.ToLower());
        //        if (carriers == null)
        //            return StatusCode((int)_baseViewModel.statusCode, _baseViewModel);

        //        var pagedList = PagedList<Carrier>.ToPagedQueryable(carriers, parameters.PageNumber, parameters.PageSize);
        //        _baseViewModel.Data = new
        //        {
        //            TotalCount = pagedList.TotalCount,
        //            PageNumber = pagedList.PageNumber,
        //            PageSize = pagedList.PageSize,
        //            TotalPages = pagedList.TotalPages,
        //            HasPrevious = pagedList.HasPrevious,
        //            HasNext = pagedList.HasNext,
        //            Carriers = _mapper.Map<List<CarrierViewModel>>(pagedList)
        //        };
        //        return Ok(_baseViewModel);
        //    }
        //    catch (Exception)
        //    {
        //        return StatusCode(StatusCodes.Status500InternalServerError, _baseViewModel);
        //    }
        //}

        [AuthorizeForExistingUser(UserRole.MasterAdmin, UserRole.CustomerAdmin, UserRole.CustomerManager, UserRole.ServiceCenterManager, UserRole.ConsignmentAdmin, UserRole.ConsignmentManager, UserRole.GlobalCompanyAdmin)]
        [HttpGet("GetCarrierDetailsByCustomerGroupId/{customerGroupId:int}")]
        public async Task<IActionResult> GetCarriers(PagingParameters parameters, int customerGroupId)
        {
            try
            {
                var carriers = await _carrierService.GetCarriersAsync(customerGroupId, parameters.SortByColumn, parameters.SortDescendingOrder, parameters.SearchBy.ToLower());
                if (carriers == null)
                    return StatusCode((int)_baseViewModel.statusCode, _baseViewModel);

                var pagedList = PagedList<Carrier>.ToPagedQueryable(carriers, parameters.PageNumber, parameters.PageSize);
                _baseViewModel.Data = new
                {
                    TotalCount = pagedList.TotalCount,
                    PageNumber = pagedList.PageNumber,
                    PageSize = pagedList.PageSize,
                    TotalPages = pagedList.TotalPages,
                    HasPrevious = pagedList.HasPrevious,
                    HasNext = pagedList.HasNext,
                    Carriers = _mapper.Map<List<CarrierViewModel>>(pagedList)
                };
                return Ok(_baseViewModel);
            }
            catch (Exception)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, _baseViewModel);
            }
        }

        [AuthorizeForExistingUser(UserRole.MasterAdmin)]
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetCarrier(int id)
        {
            var carrier = await _carrierService.GetCarrierByIdAsync(id);
            if (carrier == null)
                return StatusCode((int)_baseViewModel.statusCode, _baseViewModel);

            _baseViewModel.Data = _mapper.Map<CarrierViewModel>(carrier);
            return Ok(_baseViewModel);
        }

        [AuthorizeForExistingUser(UserRole.MasterAdmin)]
        [HttpPost]
        public async Task<IActionResult> AddCarrier([FromBody] AddCarrierViewModel model)
        {
            bool allowDefaultUpdate = false;
            if (model.Id > 0)
            {
                var role = User.FindFirst(ClaimTypes.Role)?.Value;
                if (!string.IsNullOrEmpty(role) && role == UserRole.MasterAdmin)
                {
                    allowDefaultUpdate = true;
                }
            }
            var carrier = await _carrierService.AddCarrier(model, allowDefaultUpdate);
            if (carrier == null)
                return StatusCode((int)_baseViewModel.statusCode, _baseViewModel);

            _baseViewModel.Data = _mapper.Map<CarrierViewModel>(carrier);
            return Ok(_baseViewModel);
        }

        [AuthorizeForExistingUser(UserRole.MasterAdmin)]
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteCarrier(int id)
        {
            var deletedCarrier = await _carrierService.DeleteCarrierAsync(id);
            if (deletedCarrier == null)
                return StatusCode((int)_baseViewModel.statusCode, _baseViewModel);

            _baseViewModel.Data = _mapper.Map<CarrierViewModel>(deletedCarrier);
            return Ok(_baseViewModel);
        }

        [AuthorizeForExistingUser]
        [HttpGet("GetPreferredCarriersByCustomerId/{customerId:int}")]
        public async Task<IActionResult> GetPreferredCarriersByCustomerId(int customerId)
        {
            int? cusId = customerId == 0 ? null : customerId;
            var carriers = await _carrierService.GetPreferredCarriersByCustomerId(cusId);
            if (carriers == null)
                return StatusCode((int)_baseViewModel.statusCode, _baseViewModel);

            _baseViewModel.Data = _mapper.Map<List<CarrierViewModel>>(carriers);
            return Ok(_baseViewModel);
        }

        [AuthorizeForExistingUser]
        [HttpGet("GetPreferredCarriers/{customerGroupId:int}")]
        public async Task<IActionResult> GetPreferredCarriers(int customerGroupId)
        {
            var carriers = await _carrierService.GetPreferredCarriersByCustomerGroupId(customerGroupId);
            if (carriers == null)
                return StatusCode((int)_baseViewModel.statusCode, _baseViewModel);

            _baseViewModel.Data = _mapper.Map<List<CarrierViewModel>>(carriers);
            return Ok(_baseViewModel);
        }

        //[HttpGet("preferred")]
        //public async Task<IActionResult> GetPreferredCarriersByOrderNumber(string orderNumber)
        //{

        //    var carriers = await _carrierService.GetPreferredCarriersByOrderNumber(orderNumber);
        //    if (carriers == null)
        //        return StatusCode((int)_baseViewModel.statusCode, _baseViewModel);

        //    _baseViewModel.Data = _mapper.Map<List<CarrierViewModel>>(carriers);
        //    return Ok(_baseViewModel);

        //}
    }
}
