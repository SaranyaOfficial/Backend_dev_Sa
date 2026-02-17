using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QuiltTracker.Shared.Utilities;
using QuiltTracker.Shared.ViewModel;
using QuiltTracker.Shared.ViewModel.Customer;
using QuitTracker.Service.IServices;
using System.Security.Claims;

namespace QuiltTracker.Api.Controllers
{
    [Route("api/[controller]")]
    [Authorize]
    [AuthorizeForExistingUser]
    public class CustGroupController : ControllerBase
    {
        private readonly ICustGroupService _custGroupService;
        private readonly IMapper _mapper;
        private readonly BaseViewModel _baseViewModel;

        public CustGroupController(ICustGroupService custGroupService, IMapper mapper, BaseViewModel baseViewModel)
        {
            
            this._custGroupService = custGroupService;
            this._mapper = mapper;
            this._baseViewModel = baseViewModel;
        }

        [AuthorizeForExistingUser(UserRole.MasterAdmin, UserRole.ConsignmentAdmin, UserRole.ConsignmentManager, UserRole.ServiceCenterManager, UserRole.GlobalCompanyAdmin)]
        [HttpGet]
        public async Task<IActionResult> GetCustGroups(PagingParameters parameters)
        {
            int custGroupId = 0;
            bool isConsigned = false;
            var role = User.FindFirst(ClaimTypes.Role)?.Value;
            if (!string.IsNullOrEmpty(role) && (role == UserRole.GlobalCompanyAdmin))
            {
                int.TryParse(User.Claims.Where(c => c.Type == "CustGroupId").Select(x => x.Value).FirstOrDefault(), out custGroupId);
            }
            if (!string.IsNullOrEmpty(role) && (role == UserRole.ConsignmentAdmin || role == UserRole.ConsignmentManager))
            {
                isConsigned = true;
            }
            var custGroups = await _custGroupService.GetCustGroupsAsync(parameters, custGroupId: custGroupId, isConsigned: isConsigned);
            if (custGroups == null)
                return StatusCode((int)_baseViewModel.statusCode, _baseViewModel);

            return Ok(custGroups);
        }

        [AuthorizeForExistingUser(UserRole.MasterAdmin)]
        [HttpGet("GetCustGroup")]
        public async Task<IActionResult> GetCustGroup(int id)
        {
            var custGroup = await _custGroupService.GetCustGroup(id);
            if (custGroup == null)
            {
                return StatusCode((int)_baseViewModel.statusCode, _baseViewModel);
            }
            return Ok(_baseViewModel);
        }

        [AuthorizeForExistingUser(UserRole.MasterAdmin, UserRole.ServiceCenterManager, UserRole.ServiceCenterUser, UserRole.ConsignmentAdmin, UserRole.ConsignmentManager, UserRole.ConsignmentUser, UserRole.GlobalCompanyAdmin, UserRole.CustomerAdmin)]
        [HttpGet("GetAllCustGroups")]
        public async Task<IActionResult> GetAllCustGroups(bool onlyOpenOrdersRequired = false, bool includeArchievedCustomers = false, bool fetchAvailableCustomersForGroup = false)
        {
            var role = User.FindFirst(ClaimTypes.Role)?.Value;
            int custGroupId = 0;
            if (!string.IsNullOrEmpty(role) && (role == UserRole.GlobalCompanyAdmin || role == UserRole.CustomerAdmin))
            {
                int.TryParse(User.Claims.Where(c => c.Type == "CustGroupId").Select(x => x.Value).FirstOrDefault(), out custGroupId);
            }
            var custGroups = await _custGroupService.GetAllCustGroups(onlyOpenOrdersRequired, includeArchievedCustomers, fetchAvailableCustomersForGroup, custGroupId);
            if (custGroups == null)
                return StatusCode((int)_baseViewModel.statusCode, _baseViewModel);

            // _baseViewModel.Data = MapCustomerViewModel(customer);
            var consignedCustGroups = await _custGroupService.GetConsignedCustGroups();
            _baseViewModel.Data = custGroups.Select(c => new CustomerListViewModel()
            {
                Id = c.Id,
                Name = c.Name,
                CustomerNumber = c.CustomerNumber,
                IsConsignedCustomer = consignedCustGroups.Contains(c.Id),
                IsFreightForwarder = c.IsFreightForwarder
            });
            return Ok(_baseViewModel);
        }

        [AuthorizeForExistingUser(UserRole.MasterAdmin, UserRole.ServiceCenterManager, UserRole.ServiceCenterUser, UserRole.ConsignmentAdmin, UserRole.ConsignmentManager, UserRole.GlobalCompanyAdmin, UserRole.CustomerAdmin)]
        [HttpGet("GetCustGroupsWithOrder")]
        public async Task<IActionResult> GetCustGroupsWithOrder()
        {
            bool isConsigned = false;
            var role = User.FindFirst(ClaimTypes.Role)?.Value;
            int custGroupId = 0;
            if (!string.IsNullOrEmpty(role) && (role == UserRole.GlobalCompanyAdmin || role == UserRole.CustomerAdmin))
            {
                int.TryParse(User.Claims.Where(c => c.Type == "CustGroupId").Select(x => x.Value).FirstOrDefault(), out custGroupId);
            }
            if (!string.IsNullOrEmpty(role) && (role == UserRole.ConsignmentAdmin || role == UserRole.ConsignmentManager))
            {
                isConsigned = true;
            }
            var custGroups = await _custGroupService.ListOfCustGroupsWithOrder(isConsigned, custGroupId);
            if (custGroups == null)
                return StatusCode((int)_baseViewModel.statusCode, _baseViewModel);

            // _baseViewModel.Data = MapCustomerViewModel(customer);
            _baseViewModel.Data = custGroups.Select(c => new GenericViewModel()
            {
                Id = c.Id,
                Name = c.Name
            });
            return Ok(_baseViewModel);
        }

        [AuthorizeForExistingUser(UserRole.MasterAdmin, UserRole.ServiceCenterManager, UserRole.ServiceCenterUser, UserRole.ConsignmentAdmin, UserRole.ConsignmentManager, UserRole.GlobalCompanyAdmin, UserRole.CustomerAdmin)]
        [HttpGet("GetCustGroupsHaveUsers")]
        public async Task<IActionResult> GetCustGroupsHaveUsers()
        {
            var role = User.FindFirst(ClaimTypes.Role)?.Value;
            int custGroupId = 0;
            if (!string.IsNullOrEmpty(role) && (role == UserRole.GlobalCompanyAdmin || role == UserRole.CustomerAdmin))
            {
                int.TryParse(User.Claims.Where(c => c.Type == "CustGroupId").Select(x => x.Value).FirstOrDefault(), out custGroupId);
            }
            var custGroups = await _custGroupService.ListOfCustGroupHaveUsers();
            if (custGroups == null)
                return StatusCode((int)_baseViewModel.statusCode, _baseViewModel);
            _baseViewModel.Data = custGroups.Select(c => new GenericViewModel()
            {
                Id = c.Id,
                Name = c.Name
            });
            return Ok(_baseViewModel);
        }

        [AuthorizeForExistingUser(UserRole.MasterAdmin)]
        [HttpPost("{customerGroupId:int}/archive")]
        public async Task<IActionResult> ArchiveCustomerGroup(int customerGroupId)
        {
            var archivedCustGroup = await _custGroupService.ArchiveCustomerGroupAsync(customerGroupId);
            if (archivedCustGroup == null)
                return StatusCode((int)_baseViewModel.statusCode, _baseViewModel);

            //_baseViewModel.Data = _mapper.Map<CustomerViewModel>(archivedCustomer);
            return Ok(_baseViewModel);
        }

        //[AuthorizeForExistingUser(UserRole.MasterAdmin)]
        //[HttpPost]
        //public async Task<IActionResult> AddCustGroup([FromBody] AddCustGroupViewModel model)
        //{
        //    var newCustGroup = await _custGroupService.AddCustGroupAsync(model);

        //    if (newCustGroup == null)
        //        return StatusCode((int)_baseViewModel.statusCode, _baseViewModel);
        //    _baseViewModel.Data = newCustGroup;
        //    return Ok(_baseViewModel);
        //}

        [HttpPost("EditCustGroup")]
        public async Task<IActionResult> EditCustGroup([FromBody] AddCustomerViewModel model)
        {
            if (model.Id > 0 && !await _custGroupService.CustGroupExists(model.Id))
                return NotFound();

            var newCustGroup = await _custGroupService.EditCustomCustGroupAsync(model);

            if (newCustGroup == null)
                return StatusCode((int)_baseViewModel.statusCode, _baseViewModel);

            _baseViewModel.Data = _mapper.Map<AddCustomerViewModel>(newCustGroup);
            return Ok(_baseViewModel);
        }
    }
}
