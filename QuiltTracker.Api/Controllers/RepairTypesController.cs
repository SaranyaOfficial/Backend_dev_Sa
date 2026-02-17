using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QuiltTracker.Service.Services;
using QuiltTracker.Shared.Utilities;
using QuiltTracker.Shared.ViewModel;
using QuitTracker.Service.IServices;

namespace QuiltTracker.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class RepairTypesController : ControllerBase
    {
        private readonly IRepairTypeService _repairTypeService;
        private readonly IMapper _mapper;
        private readonly BaseViewModel _baseViewModel;

        public RepairTypesController(IRepairTypeService repairTypeService, IMapper mapper, BaseViewModel baseViewModel)
        {
            _repairTypeService = repairTypeService;
            _mapper = mapper;
            _baseViewModel = baseViewModel;
        }

        [AuthorizeForExistingUser(UserRole.MasterAdmin, UserRole.ServiceCenterManager, UserRole.CustomerAdmin, UserRole.GlobalCompanyAdmin)]
        [HttpGet]
        public async Task<IActionResult> GetAllRepairTypes()
        {
            try
            {
                var repairTypes = await _repairTypeService.GetAllRepairTypesAsync();
                _baseViewModel.Data = _mapper.Map<List<RepairTypeVM>>(repairTypes);
                return Ok(_baseViewModel);
            }
            catch (Exception)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, _baseViewModel);
            }
        }
    }
}