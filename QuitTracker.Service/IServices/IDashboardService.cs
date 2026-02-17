using QuiltTracker.Shared.ViewModel;
using QuiltTracker.Shared.ViewModel.Dashboard;
using QuiltTracker.Shared.ViewModel.Inventory;

namespace QuitTracker.Service.IServices
{
    public interface IDashboardService
    {
        Task<BaseViewModel> GetInventoryOverviewChartData(InventoryGraphRequestModel model, int userId, string userType);
        Task<BaseViewModel> GetUsageBySizeChartData(InventoryUsagesGraphRequestModel model, int userId, string userType);
        Task<BaseViewModel> GetNewUsedChartData(InventoryGraphRequestModel model, int userId, string userType);
        Task<BaseViewModel> GetTotalUsageChartData(InventoryUsagesGraphRequestModel model, int userId, string userType);
        Task<BaseViewModel> GetRetiredQuiltsChartData(string userType);
        Task<BaseViewModel> GetLocationMapData(int orderTypeId, int userId, string userType, int customerGroupId);
        Task<BaseViewModel> GetCustomerRegionLocation(int userId, string userType, int customerGroupId);
        Task<BaseViewModel> GetCustomerContinentLocation(int userId, string userType, int customerGroupId);

        Task<QuiltMovementModel> GetAllQuiltsMovement(PagingParameters parameters, int locationTypeId, int orderTypeId, int regionId, int[] companyIds, int[] locationIds, string? sortBy, bool? allDetailsRequired = false, int? custGroupId = 0,string orderNickName="");
        //Task<IEnumerable<QuiltsDistributionModel>> GetQuiltsDistributionByCompanyId(int locationTypeId, int orderTypeId, int companyId, int[] locationIds, string? sortBy, bool? allQuiltsRequired);
        Task<QuiltMovementModel> GetAllQuiltsMovementForConsignmentAdmin(PagingParameters parameters, int orderTypeId, int regionId, int[] customerGroupIds, int[] locationIds, string? sortBy, bool? allDetailsRequired);
        Task<IEnumerable<QuiltsDistributionModel>> GetQuiltsDistributionByCompanyIdForConsignmentAdmin(int orderTypeId, int companyId, int[] locationIds, string? sortBy, bool? allQuiltsRequired = false);
        Task<QuiltsMovementReportForLocationUserModel> GetQuiltsDistributionByLocationId(int orderTypeId, int customerGroupId, int locationId, int pageNumber, int pageSize, string? sortBy, string? orderNickName);
    }
}
