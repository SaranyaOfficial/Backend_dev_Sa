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
    [AuthorizeForExistingUser]
    public class CustomersController : ControllerBase
    {
        private readonly ICustomerService _customerService;
        private readonly IGenericService _genericService;
        private readonly IMapper _mapper;
        private readonly BaseViewModel _baseViewModel;

        public CustomersController(ICustomerService customerService, IGenericService genericService, IMapper mapper, BaseViewModel baseViewModel)
        {
            this._customerService = customerService;
            this._genericService = genericService;
            this._mapper = mapper;
            this._baseViewModel = baseViewModel;
        }
        //[AuthorizeForExistingUser(UserRole.MasterAdmin, UserRole.ConsignmentAdmin, UserRole.ConsignmentManager, UserRole.ServiceCenterManager, UserRole.ServiceCenterUser, UserRole.GlobalCompanyAdmin, UserRole.CustomerAdmin)]
        //[HttpGet]
        //public async Task<IActionResult> GetCustomers(PagingParameters parameters)
        //{
        //    int companyId = 0;
        //    int custGroupId = 0;
        //    bool isConsigned = false;
        //    var role = User.FindFirst(ClaimTypes.Role)?.Value;
        //    if (!string.IsNullOrEmpty(role) && (role == UserRole.ServiceCenterManager || role == UserRole.ServiceCenterUser))
        //    {
        //        int.TryParse(User.Claims.Where(c => c.Type == "RegionId").Select(x => x.Value).FirstOrDefault(), out companyId);
        //    }
        //    if (!string.IsNullOrEmpty(role) && (role == UserRole.GlobalCompanyAdmin || role == UserRole.CustomerAdmin))
        //    {
        //        int.TryParse(User.Claims.Where(c => c.Type == "CustGroupId").Select(x => x.Value).FirstOrDefault(), out custGroupId);
        //    }
        //    if (!string.IsNullOrEmpty(role) && (role == UserRole.ConsignmentAdmin || role == UserRole.ConsignmentManager))
        //    {
        //        isConsigned = true;
        //    }
        //    var customers = await _customerService.GetCustomersAsync(parameters.SearchBy.ToLower(), custGroupId: custGroupId, isConsigned: isConsigned);
        //    if (customers == null)
        //        return StatusCode((int)_baseViewModel.statusCode, _baseViewModel);

        //    var pagedList = PagedList<Customer>.ToPagedQueryable(customers, parameters.PageNumber, parameters.PageSize);
        //    _baseViewModel.Data = new
        //    {
        //        TotalCount = pagedList.TotalCount,
        //        PageNumber = pagedList.PageNumber,
        //        PageSize = pagedList.PageSize,
        //        TotalPages = pagedList.TotalPages,
        //        HasPrevious = pagedList.HasPrevious,
        //        HasNext = pagedList.HasNext,
        //        Customers = _mapper.Map<List<CustomerViewModel>>(pagedList)
        //    };
        //    return Ok(_baseViewModel);
        //}

        [AuthorizeForExistingUser(UserRole.MasterAdmin)]
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetCustomer(int id)
        {
            var customer = await _customerService.GetCustomerByIdAsync(id);
            if (customer == null)
                return StatusCode((int)_baseViewModel.statusCode, _baseViewModel);

            // _baseViewModel.Data = MapCustomerViewModel(customer);
            _baseViewModel.Data = _mapper.Map<AddCustomerViewModel>(customer);
            return Ok(_baseViewModel);
        }

        [AuthorizeForExistingUser(UserRole.MasterAdmin, UserRole.CustomerAdmin, UserRole.CustomerManager, UserRole.CustomerUser, UserRole.ServiceCenterManager, UserRole.ServiceCenterUser, UserRole.ConsignmentAdmin, UserRole.ConsignmentManager, UserRole.ConsignmentUser, UserRole.GlobalCompanyAdmin)]
        [HttpGet("CustomersByCompanyId/{id:int}")]
        public async Task<IActionResult> GetCustomersByCompanyId(int id, bool? isConsignedOnly)
        {
            var role = User.FindFirst(ClaimTypes.Role)?.Value;
            int custGroupId = 0;
            if (!string.IsNullOrEmpty(role) && (role == UserRole.GlobalCompanyAdmin || role == UserRole.CustomerAdmin))
            {
                int.TryParse(User.Claims.Where(c => c.Type == "CustGroupId").Select(x => x.Value).FirstOrDefault(), out custGroupId);
            }
            var customer = await _customerService.GetCustomersByCompanyId(id, isConsignedOnly, custGroupId);
            if (customer == null)
                return StatusCode((int)_baseViewModel.statusCode, _baseViewModel);
            _baseViewModel.Data = customer;
            return Ok(_baseViewModel);
        }
        [HttpPost]
        public async Task<IActionResult> AddCustomer([FromBody] AddCustomerViewModel model)
        {
            //if (model.Id > 0)
            //{
            //    if (!await _customerService.CustomerExists(model.Id))
            //        return NotFound();
            //}

            var newCustomer = await _customerService.AddCustomerAsync(model);

            if (newCustomer == null)
                return StatusCode((int)_baseViewModel.statusCode, _baseViewModel);

            // _baseViewModel.Data = MapCustomerViewModel(newCustomer);
            _baseViewModel.Data = _mapper.Map<AddCustomerViewModel>(newCustomer);
            return Ok(_baseViewModel);
        }

        //[AuthorizeForExistingUser(UserRole.MasterAdmin)]
        //[HttpDelete("{id:int}")]
        //public async Task<IActionResult> DeleteCustomer(int id)
        //{
        //    var deletedCustomer = await _customerService.DeleteCustomerAsync(id);
        //    if (deletedCustomer == null)
        //        return StatusCode((int)_baseViewModel.statusCode, _baseViewModel);

        //    _baseViewModel.Data = _mapper.Map<CustomerViewModel>(deletedCustomer);
        //    return Ok(_baseViewModel);
        //}

        [AuthorizeForExistingUser(UserRole.MasterAdmin, UserRole.ServiceCenterManager, UserRole.ServiceCenterUser, UserRole.ConsignmentAdmin, UserRole.ConsignmentManager, UserRole.ConsignmentUser, UserRole.GlobalCompanyAdmin, UserRole.CustomerAdmin)]
        [HttpGet("GetAllCustomers")]
        public async Task<IActionResult> GetAllCustomers(bool onlyOpenOrdersRequired = false, bool includeArchievedCustomers = false, bool fetchAvailableCustomersForGroup = false)
        {
            var role = User.FindFirst(ClaimTypes.Role)?.Value;
            int custGroupId = 0;
            if (!string.IsNullOrEmpty(role) && (role == UserRole.GlobalCompanyAdmin || role == UserRole.CustomerAdmin))
            {
                int.TryParse(User.Claims.Where(c => c.Type == "CustGroupId").Select(x => x.Value).FirstOrDefault(), out custGroupId);
            }
            var customers = await _customerService.GetAllCustomers(onlyOpenOrdersRequired, includeArchievedCustomers, fetchAvailableCustomersForGroup, custGroupId);
            if (customers == null)
                return StatusCode((int)_baseViewModel.statusCode, _baseViewModel);

            // _baseViewModel.Data = MapCustomerViewModel(customer);
            var consignedCustomers = await _customerService.GetConsignedCustomer();
            _baseViewModel.Data = customers.Select(c => new CustomerListViewModel()
            {
                Id = c.Id,
                Name = c.Name,
                CustomerNumber = c.CustomerNumber,
                IsConsignedCustomer = consignedCustomers.Contains(c.Id),
                IsFreightForwarder = c.IsFreightForwarder
            });
            return Ok(_baseViewModel);
        }

        [AuthorizeForExistingUser(UserRole.GlobalCompanyAdmin, UserRole.CustomerAdmin)]
        [HttpGet("GetCustomersByCustGroupId")]
        public async Task<IActionResult> GetCustomersByCustGroupId(int custGroupId)
        {
            var customers = await _customerService.GetCustomersByCustGroupId(custGroupId);
            if (customers == null)
                return StatusCode((int)_baseViewModel.statusCode, _baseViewModel);
            _baseViewModel.Data = customers.Select(c => new CustomerListViewModel()
            {
                Id = c.Id,
                Name = c.Name,
                CustomerNumber = c.CustomerNumber
            });
            return Ok(_baseViewModel);
        }

        //[AuthorizeForExistingUser(UserRole.MasterAdmin)]
        //[HttpPost("{customerGroupId:int}/archive")]
        //public async Task<IActionResult> ArchiveCustomer(int customerGroupId)
        //{
        //    var archivedCustomer = await _customerService.ArchiveCustomerAsync(customerGroupId);
        //    if (archivedCustomer == null)
        //        return StatusCode((int)_baseViewModel.statusCode, _baseViewModel);

        //    _baseViewModel.Data = _mapper.Map<CustomerViewModel>(archivedCustomer);
        //    return Ok(_baseViewModel);
        //}

        [AuthorizeForExistingUser(UserRole.MasterAdmin, UserRole.ServiceCenterManager, UserRole.ServiceCenterUser, UserRole.ConsignmentAdmin, UserRole.ConsignmentManager, UserRole.GlobalCompanyAdmin, UserRole.CustomerAdmin)]
        [HttpGet("GetCustomersWithOrder")]
        public async Task<IActionResult> GetCutomerWithOrder()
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
            var customers = await _customerService.ListOfCustomerWithOrder(isConsigned, custGroupId);
            if (customers == null)
                return StatusCode((int)_baseViewModel.statusCode, _baseViewModel);

            // _baseViewModel.Data = MapCustomerViewModel(customer);
            _baseViewModel.Data = customers.Select(c => new GenericViewModel()
            {
                Id = c.Id,
                Name = c.Name
            });
            return Ok(_baseViewModel);
        }

        [AuthorizeForExistingUser(UserRole.MasterAdmin, UserRole.ServiceCenterManager, UserRole.ServiceCenterUser, UserRole.ConsignmentAdmin, UserRole.ConsignmentManager, UserRole.GlobalCompanyAdmin, UserRole.CustomerAdmin)]
        [HttpGet("GetCustomerHaveUsers")]
        public async Task<IActionResult> GetCustomerHaveUsers()
        {
            var role = User.FindFirst(ClaimTypes.Role)?.Value;
            int custGroupId = 0;
            if (!string.IsNullOrEmpty(role) && (role == UserRole.GlobalCompanyAdmin || role == UserRole.CustomerAdmin))
            {
                int.TryParse(User.Claims.Where(c => c.Type == "CustGroupId").Select(x => x.Value).FirstOrDefault(), out custGroupId);
            }
            var customers = await _customerService.ListOfCustomerHaveUsers();
            if (customers == null)
                return StatusCode((int)_baseViewModel.statusCode, _baseViewModel);
            _baseViewModel.Data = customers.Select(c => new GenericViewModel()
            {
                Id = c.Id,
                Name = c.Name
            });
            return Ok(_baseViewModel);
        }

        [AuthorizeForExistingUser(UserRole.MasterAdmin)]
        [HttpGet("GetCustomerTypes")]
        public async Task<IActionResult> GetCustomerTypes()
        {
            var customers = await _customerService.GetCustomerTypes();
            if (customers == null)
                return StatusCode((int)_baseViewModel.statusCode, _baseViewModel);
            _baseViewModel.Data = customers;
            _baseViewModel.statusCode = System.Net.HttpStatusCode.OK;
            return Ok(_baseViewModel);
        }

        [AuthorizeForExistingUser(UserRole.MasterAdmin)]
        [HttpGet("GetCustGroups")]
        public async Task<IActionResult> GetCustGroups(PagingParameters parameters)
        {
            var custGroups = await _customerService.GetCustGroups(parameters);
            if (custGroups == null)
            {
                return StatusCode((int)_baseViewModel.statusCode, _baseViewModel);
            }
            return Ok(_baseViewModel);
        }

        [AuthorizeForExistingUser(UserRole.MasterAdmin)]
        [HttpGet("GetCustGroup")]
        public async Task<IActionResult> GetCustGroup(int custGroupId)
        {
            var custGroup = await _customerService.GetCustGroup(custGroupId);
            if (custGroup == null)
            {
                return StatusCode((int)_baseViewModel.statusCode, _baseViewModel);
            }
            return Ok(_baseViewModel);
        }

        [AuthorizeForExistingUser(UserRole.MasterAdmin)]
        [HttpPost("CustGroup")]
        public async Task<IActionResult> AddCustGroup([FromBody] AddCustGroupViewModel model)
        {
            var newCustGroup = await _customerService.AddCustGroupAsync(model);

            if (newCustGroup == null)
                return StatusCode((int)_baseViewModel.statusCode, _baseViewModel);
            _baseViewModel.Data = newCustGroup;
            return Ok(_baseViewModel);
        }

        [HttpPost("GetCustomerForOrder")]
        public async Task<IActionResult> GetCustomerForOrder([FromBody]string[] serialNumbers)
        {
            bool customerDetail = await _customerService.GetCustomerForOrder(serialNumbers);
            if (customerDetail)
                return Ok(_baseViewModel);
            else
            {
                return StatusCode((int)_baseViewModel.statusCode, _baseViewModel);
            }
        }
    }
}
