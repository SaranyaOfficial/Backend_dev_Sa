using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QuiltTracker.Data.Model.Order;
using QuiltTracker.Shared.Utilities;
using QuiltTracker.Shared.ViewModel;
using QuiltTracker.Shared.ViewModel.Order;
using QuitTracker.Service.IServices;
using System.Security.Claims;

namespace QuiltTracker.Api.Controllers
{
    [Route("api/customers/{customerGroupId:int}/[controller]")]
    [Authorize]
    public class OrdersController : ControllerBase
    {
        private readonly IOrderService _orderService;
        private readonly ICustomerService _customerService;
        private readonly IMapper _mapper;
        private readonly BaseViewModel _baseViewModel;

        public OrdersController(IOrderService orderService, ICustomerService customerService, IMapper mapper, BaseViewModel baseViewModel)
        {
            _orderService = orderService;
            _customerService = customerService;
            _mapper = mapper;
            _baseViewModel = baseViewModel;
        }

        [AuthorizeForExistingUser(UserRole.MasterAdmin, UserRole.ServiceCenterManager, UserRole.ServiceCenterUser, UserRole.ConsignmentAdmin, UserRole.ConsignmentManager, UserRole.CustomerAdmin, UserRole.GlobalCompanyAdmin)]
        [HttpGet]
        public async Task<IActionResult> GetCustomerGroupOrders(int customerGroupId, OrdersPagingParameters parameters)
        {
            int custGroupId = 0;
            var role = User.FindFirst(ClaimTypes.Role)?.Value;
            if (!string.IsNullOrEmpty(role) && (role == UserRole.CustomerAdmin || role == UserRole.CustomerManager))
            {
                int.TryParse(User.Claims.Where(c => c.Type == "CustGroupId").Select(x => x.Value).FirstOrDefault(), out custGroupId);
            }
            else
            {
                custGroupId = customerGroupId;
            }
            var orders = await _orderService.GetCustomerGroupOrdersAsync(custGroupId,parameters);
            if (orders == null)
                return StatusCode((int)_baseViewModel.statusCode, _baseViewModel);
            //  var customer = await _customerService.GetCustomerByIdAsync(customerId);
            //var custGroup = await _customerService.GetCustGroup(custGroupId);
            //var pagedList = PagedList<Order>.ToPagedList(orders, parameters.PageNumber, parameters.PageSize);
            //var orderModels = _orderService.MapOrderQuiltTypeBreakDown(pagedList).Result;
            //_baseViewModel.Data = new
            //{
            //    TotalCount = pagedList.TotalCount,
            //    PageNumber = pagedList.PageNumber,
            //    PageSize = pagedList.PageSize,
            //    TotalPages = pagedList.TotalPages,
            //    HasPrevious = pagedList.HasPrevious,
            //    HasNext = pagedList.HasNext,
            //    CustomerGroupId = (custGroup != null) ? custGroup.Id : 0,
            //    CustomerName = (custGroup != null) ? custGroup.Name : "",
            //    CustomerNumber = (custGroup != null) ? custGroup.CustomerNumber : "",
            //    Orders = orderModels
            //};
            return Ok(_baseViewModel);
        }

        //[AuthorizeForExistingUser(UserRole.MasterAdmin, UserRole.ServiceCenterManager, UserRole.ServiceCenterUser, UserRole.ConsignmentAdmin, UserRole.ConsignmentManager, UserRole.CustomerAdmin, UserRole.GlobalCompanyAdmin)]
        //[HttpGet("ordersByCustGroup")]
        //public async Task<IActionResult> GetCustomerGroupOrders(int custGroupId, OrdersPagingParameters parameters)
        //{
        //    var orders = await _orderService.GetCustomerGroupOrdersAsync(custGroupId);
        //    if (orders == null)
        //        return StatusCode((int)_baseViewModel.statusCode, _baseViewModel);
        //    var customer = await _customerService.GetCustomerByIdAsync(custGroupId);
        //    var pagedList = PagedList<Order>.ToPagedList(orders, parameters.PageNumber, parameters.PageSize);
        //    var orderModels = _orderService.MapOrderQuiltTypeBreakDown(pagedList).Result;
        //    _baseViewModel.Data = new
        //    {
        //        TotalCount = pagedList.TotalCount,
        //        PageNumber = pagedList.PageNumber,
        //        PageSize = pagedList.PageSize,
        //        TotalPages = pagedList.TotalPages,
        //        HasPrevious = pagedList.HasPrevious,
        //        HasNext = pagedList.HasNext,
        //        CustomerId = (customer != null) ? customer.Id : 0,
        //        CustomerName = (customer != null) ? customer.Name : "",
        //        CustomerNumber = (customer != null) ? customer.CustomerNumber : "",
        //        Orders = orderModels
        //    };
        //    return Ok(_baseViewModel);
        //}

        [AuthorizeForExistingUser(UserRole.MasterAdmin, UserRole.CustomerAdmin, UserRole.CustomerManager, UserRole.ServiceCenterManager, UserRole.ConsignmentAdmin, UserRole.ConsignmentManager, UserRole.GlobalCompanyAdmin)]
        [HttpGet("{orderId:int}")]
        public async Task<IActionResult> GetOrder(int orderId)
        {
            var order = await _orderService.GetOrderByIdAsync(orderId);
            if (order == null)
                return StatusCode((int)_baseViewModel.statusCode, _baseViewModel);
            IList<Order> orders = new List<Order>();
            orders.Add(order);
            var orderModels = _orderService.MapOrderQuiltTypeBreakDown(orders).Result;
            _baseViewModel.Data = orderModels.FirstOrDefault();
            return Ok(_baseViewModel);
        }

        [AuthorizeForExistingUser(UserRole.MasterAdmin)]
        [HttpPost]
        public async Task<IActionResult> AddOrder(int customerGroupId, [FromBody] AddOrderViewModel model)
        {
            var order = await _orderService.AddOrderAsync(customerGroupId, model);
            if (order == null)
                return StatusCode((int)_baseViewModel.statusCode, _baseViewModel);

            _baseViewModel.Data = _mapper.Map<AddOrderViewModel>(order);
            return Ok(_baseViewModel);
        }

        [AuthorizeForExistingUser(UserRole.MasterAdmin, UserRole.CustomerAdmin, UserRole.CustomerManager, UserRole.CustomerUser, UserRole.ServiceCenterManager, UserRole.ServiceCenterUser, UserRole.ConsignmentAdmin, UserRole.ConsignmentManager, UserRole.ConsignmentUser, UserRole.GlobalCompanyAdmin)]
        [HttpGet("open")]
        public async Task<IActionResult> GetOpenOrdersByCustomerId(int customerGroupId)
        {

            var orders = await _orderService.GetOpenOrdersByCustomerIdAsync(customerGroupId);
            if (orders == null)
                return StatusCode((int)_baseViewModel.statusCode, _baseViewModel);

            _baseViewModel.Data = _mapper.Map<List<QuiltTracker.Shared.ViewModel.Order.OrderViewModel>>(orders);

            return Ok(_baseViewModel);
        }

        [AuthorizeForExistingUser(UserRole.MasterAdmin)]
        [HttpGet("QuiltTypeCountsByOrderId/{orderId:int}")]
        public async Task<IActionResult> GetQuiltTypeCountsByOrderId(int orderId)
        {

            var quiltTypeCounts = await _orderService.GetOpenOrdersQuiltCountByOrderId(orderId);
            if (quiltTypeCounts == null)
                return StatusCode((int)_baseViewModel.statusCode, _baseViewModel);

            _baseViewModel.Data = quiltTypeCounts;
            return Ok(_baseViewModel);

        }

        [AuthorizeForExistingUser(UserRole.MasterAdmin)]
        [HttpGet("CloseOrder/{orderId:int}")]
        public async Task<IActionResult> CloseOrder(int orderId)
        {
            var order = await _orderService.CloseOrder(orderId);
            if (order == null)
                return StatusCode((int)_baseViewModel.statusCode, _baseViewModel);
            IList<Order> orders = new List<Order>();
            orders.Add(order);
            var orderModels = _orderService.MapOrderQuiltTypeBreakDown(orders).Result;
            _baseViewModel.Data = orderModels.FirstOrDefault();
            return Ok(_baseViewModel);
        }

    }
}
