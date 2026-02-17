using QuiltTracker.Data.Model.Order;
using QuiltTracker.Shared.ViewModel;
using QuiltTracker.Shared.ViewModel.Order;

namespace QuitTracker.Service.IServices
{
    public interface IOrderService
    {
        Task<IEnumerable<Order>> GetCustomerOrdersAsync(int customerId);
        Task<BaseViewModel> GetCustomerGroupOrdersAsync(int custGroupId, OrdersPagingParameters parameters);
        Task<Order> GetOrderByIdAsync(int orderId);
        Task<Order> AddOrderAsync(int customerGroupId, AddOrderViewModel model);
        Task<IEnumerable<Order>> GetOpenOrdersByCustomerIdAsync(int customerGroupId);
        Task<OrderQuiltTypeCount> GetOpenOrdersQuiltCountByOrderId(int orderId);
        Task<IEnumerable<OrderViewModel>> MapOrderQuiltTypeBreakDown(IEnumerable<Order> orders);
        Task<Order> CloseOrder(int orderId);
    }
}
