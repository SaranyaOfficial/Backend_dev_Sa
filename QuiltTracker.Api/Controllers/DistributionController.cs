using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QuiltTracker.Shared.Utilities;
using QuiltTracker.Shared.ViewModel;
using QuiltTracker.Shared.ViewModel.DistributionList;
using QuitTracker.Service.IServices;
using System.Security.Claims;

namespace QuiltTracker.Api.Controllers
{
    [Route("api/[controller]")]
    [Authorize]
    public class DistributionController : ControllerBase
    {
        private readonly IDistributionService _distributionService;
        private readonly IMapper _mapper;
        private readonly BaseViewModel _baseViewModel;

        public DistributionController(IDistributionService distributionService, IMapper mapper, BaseViewModel baseViewModel)
        {
            _distributionService = distributionService;
            _mapper = mapper;
            _baseViewModel = baseViewModel;
        }

        [AuthorizeForExistingUser(UserRole.MasterAdmin, UserRole.GlobalCompanyAdmin, UserRole.CustomerAdmin, UserRole.ConsignmentAdmin)]
        [HttpGet]
        public async Task<IActionResult> GetDistributionLists([FromQuery] PagingParameters parameters)
        {
            var role = User.FindFirst(ClaimTypes.Role)?.Value;
            int.TryParse(User.Claims.Where(c => c.Type == "CustGroupId").Select(x => x.Value).FirstOrDefault(), out int custGroupId);
            var distributionLists = await _distributionService.GetDistributionListsAsync(role, custGroupId, parameters);
            if (distributionLists == null)
                return StatusCode((int)_baseViewModel.statusCode, _baseViewModel);

            return Ok(_baseViewModel);
        }

        [AuthorizeForExistingUser(UserRole.MasterAdmin, UserRole.GlobalCompanyAdmin, UserRole.CustomerAdmin, UserRole.ConsignmentAdmin)]
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetDistributionList(int id)
        {
            var userId = Int32.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value);
            var distributionList = await _distributionService.GetDistributionListByIdAsync(id, userId);
            if (distributionList == null)
                return StatusCode((int)_baseViewModel.statusCode, _baseViewModel);

            _baseViewModel.Data = _mapper.Map<DistributionListViewModel>(distributionList);
            return Ok(_baseViewModel);
        }

        [AuthorizeForExistingUser(UserRole.MasterAdmin, UserRole.GlobalCompanyAdmin, UserRole.CustomerAdmin, UserRole.ConsignmentAdmin)]
        [HttpPost]
        public async Task<IActionResult> AddDistributionList([FromBody] AddDistributionListViewModel model)
        {
            var userId = Int32.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value);
            var newList = await _distributionService.AddDistributionListAsync(model, userId);
            if (newList == null)
                return StatusCode((int)_baseViewModel.statusCode, _baseViewModel);

            _baseViewModel.Data = _mapper.Map<DistributionListViewModel>(newList);
            return Ok(_baseViewModel);
        }

        [AuthorizeForExistingUser(UserRole.MasterAdmin, UserRole.GlobalCompanyAdmin, UserRole.CustomerAdmin, UserRole.ConsignmentAdmin)]
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteDistributionList(int id)
        {
            var userId = Int32.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value);
            var deletedList = await _distributionService.DeleteDistributionListAsync(id, userId);
            if (deletedList == null)
                return StatusCode((int)_baseViewModel.statusCode, _baseViewModel);

            _baseViewModel.Data = _mapper.Map<DistributionListViewModel>(deletedList);
            return Ok(_baseViewModel);
        }

        [AuthorizeForExistingUser(UserRole.MasterAdmin, UserRole.GlobalCompanyAdmin, UserRole.CustomerAdmin, UserRole.ConsignmentAdmin)]
        [HttpGet("scenarios")]
        public async Task<IActionResult> GetEmailScenarios()
        {
            var emailScenarios = await _distributionService.GetEmailScenariosAsync();
            if (emailScenarios == null)
                return StatusCode((int)_baseViewModel.statusCode, _baseViewModel);

            _baseViewModel.Data = _mapper.Map<List<GenericViewModel>>(emailScenarios);
            return Ok(_baseViewModel);
        }

        [AuthorizeForExistingUser(UserRole.MasterAdmin, UserRole.GlobalCompanyAdmin, UserRole.CustomerAdmin, UserRole.ConsignmentAdmin)]
        [HttpGet("scenarios/{id:int}")]
        public async Task<IActionResult> GetEmailScenario(int id)
        {
            var emailScenario = await _distributionService.GetEmailScenarioByIdAsync(id);
            if (emailScenario == null)
                return StatusCode((int)_baseViewModel.statusCode, _baseViewModel);

            _baseViewModel.Data = _mapper.Map<GenericViewModel>(emailScenario);
            return Ok(_baseViewModel);
        }

        [AuthorizeForExistingUser(UserRole.CustomerAdmin)]
        [HttpPost("MailReplenishedOrder")]
        public async Task<IActionResult> MailReplenishedOrder([FromBody] ReplenishedModel model)
        {
            int userId = Int32.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value);
            ReplenishedOrderModel replenishModel = new()
            {
                ThresholdId = model.ThresholdId,
                IsAccepted = model.Accepted,
                UserId = userId
            };
            bool newReplenishedMail = await _distributionService.AddMailReplenishedOrder(replenishModel);

            if (!newReplenishedMail)
                return StatusCode((int)_baseViewModel.statusCode, _baseViewModel);

            return Ok(_baseViewModel);
        }
    }
}
