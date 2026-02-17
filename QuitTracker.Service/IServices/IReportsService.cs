using QuiltTracker.Data.Model.Customer;
using QuiltTracker.Shared.Utilities;
using QuiltTracker.Shared.ViewModel;
using QuiltTracker.Shared.ViewModel.Customer;
using QuiltTracker.Shared.ViewModel.Inventory;
using QuiltTracker.Shared.ViewModel.Order;
using QuiltTracker.Shared.ViewModel.User;
namespace QuitTracker.Service.IServices
{
    public interface IReportsService
    {
        Task<IEnumerable<Customer>> GetArchivedCustomerReportsAsync(DateTime? startDate, DateTime? endDate, string searchBy = "");
        Task<bool> RestoreCustomerAsync(int[] customerGroupIds);
        Task<PagedList<CustomerHistoryViewModel>> GetCustomerHistoryReportsAsync(ReportDetailsFilterParameters parameters);
        Task<PagedList<QuiltHistoryViewModel>> GetQuiltsHistoryAsync(ReportDetailsFilterParameters parameters);
        Task<PagedList<LastLocationQuiltsDetialsViewModel>> GetLastLocationQuiltDetailsAsync(ReportDetailsFilterParameters parameters);
        Task<PagedList<QuiltsUtilizationViewModel>> GetQuiltUtilizationAsync(ReportDetailsFilterParameters parameters, int locationId);
        //Task<(string customerName, string orderNumber, int quiltOrdered, PagedList<QuiltDetailsByCustomerViewModel> quiltDetails)> GetQuiltDetailsByCustomerAsync(int customerId, string orderNumber, PagingParameters parameters);
        Task<(string customerName, string orderNumber, int quiltOrdered, PagedList<QuiltDetailsByCustomerViewModel> quiltDetails)> GetQuiltDetailsByCustomerGroupAsync(int customerGroupId, string orderNumber, PagingParameters parameters);
        //Task<(string CustomerName, int totalCount, PagedList<QuiltsUtilizationByCustomerViewModel> quiltUtilization)> GetQuiltUtilizationByCustomerAsync(int customerGroupId, DateTime? startDate, DateTime? endDate, PagingParameters parameters, int locationId);
        Task<(string CustomerName, int totalCount, PagedList<QuiltsUtilizationByCustomerViewModel> quiltUtilization)> GetQuiltUtilizationByCustomerGroupAsync(int customerGroupId, DateTime? startDate, DateTime? endDate, PagingParameters parameters, int locationId);
        ResponseModel<List<QuiltsReportModel>> GetQuiltReportAsync(QuiltParameters parameters, bool isConsignedUser = false);
        // Task AddQuiltReportHistory();
        Task<QuiltUsageModel> GetQuiltUsageReportAsync(QuiltUsageParameters parameters);
        Task<PagedList<QuiltShippingModel>> GetOrdersReportAsync(OrdersParameters parameters);
        Task<UserLoginReportResponse> GetLogInHistoryReportAsync(LogInHistoryParameters parameters, string? role);
        Task<RepairSummaryReportResponseModel?> GetRepairSummaryReportAsync(RepairSummaryReportParameters parameters);
        Task<PfizerReportResponseModel?> GetPfizerReportAsync(PfizerReportParameters parameters);

        //Task<RepairSummaryWithQuiltsResponseModel?> GetRepairSummaryWithQuiltsAsync(RepairSummaryWithQuiltsParameters parameters);
        // SERVICE CENTER ICR REPORT
        Task<ServiceCenterSummaryResponse?> GetServiceCenterSummaryAsync(
            ServiceCenterSummaryParameters parameters);
    }
}
