using QuiltTracker.Data;
using QuiltTracker.Data.Model;
using QuiltTracker.Data.Model.Customer;
using QuiltTracker.Data.Model.Inventory;
using QuiltTracker.Data.Model.Order;
using QuiltTracker.Shared.Utilities;
using QuiltTracker.Shared.ViewModel;
using QuiltTracker.Shared.ViewModel.Inventory;

namespace QuitTracker.Service.IServices
{
    public interface IInventoryService
    {
        Task<IEnumerable<QuiltDefinition>> GetQuiltDefinitionsAsync();
        Task<QuiltDefinition> GetQuiltDefinitionByIdAsync(int quiltDefinitionId);
        Task<QuiltDefinition> AddQuiltDefinitionAsync(QuiltDefinition quiltDefinitionModel);
        Task<QuiltDefinition> DeleteQuiltDefinitionAsync(int quiltDefinitionId);
        Task<IEnumerable<QuiltSize>> GetQuiltSizesAsync();
        Task<QuiltSize> GetQuiltSizeByIdAsync(int quiltSizeId);
        Task<QuiltSize> AddQuiltSizeAsync(QuiltSize quiltSizeModel);
        Task<QuiltSize> DeleteQuiltSizeAsync(int quiltSizeId);
        Task<IEnumerable<QuiltConstruction>> GetQuiltConstructionsAsync();
        Task<QuiltConstruction> GetQuiltConstructionByIdAsync(int quilConstructionId);
        Task<QuiltConstruction> AddQuiltConstructionAsync(QuiltConstruction quiltConstructionModel);
        Task<QuiltConstruction> DeleteQuiltConstructionAsync(int quilConstructionId);
        Task<bool> AssignInventory(AssignInventoryViewModel model, int userType);
        Task<BaseViewModel> GetAllInventories(InventoryListFilterParameters parameters, int orderTypeId, int userTypeId, int userId = 0, string role = "", int? custGroupId = 0);
        Task<BaseViewModel> GetAllInventoriesForConsignmentAdmin(InventoryListFilterParameters parameters, int orderTypeId, int userId, string role);
        Task<InventoryListForPurchasedCAViewModel> GetInventoryDetailsForCompanyAdminPurchased(InventoryDetailsFilterParameters parameters, int userId, int custGroupId, int locationId, int orderTypeId, bool allQuiltsRequired = true);
        Task<InventoryListForPurchasedCAViewModel> GetInventoryDetailsForLocationUserPurchased(InventoryDetailsFilterParameters parameters, int companyId, int userId, int orderTypeId, bool allQuiltsRequired = true);
        Task<IEnumerable<InventoryViewModel>> GetInventoryDetailsByOrderNumberForCompanyAdmin(InventoryDetailsFilterParameters parameters, string orderNumber, bool allQuiltsRequired = true);
        Task<PagedList<InventoryViewModel>> GetInventoryDetailsByOrderNumberForConsignmentAdmin(InventoryDetailsFilterParameters parameters, int orderId, int userId, string role, bool allQuiltsRequired = true);
        Task<IEnumerable<InventoryViewModel>> GetInventoryDetailsByOrderNumberForLocationUser(InventoryDetailsFilterParameters parameters, string orderNumber, int userId, bool allQuiltsRequired = true);
        Task<PagedList<InventoryViewModel>> GetInventoryDetailsByOrderNumberForMasterAdmin(InventoryDetailsFilterParameters parameters, int orderId, string role, int userId, bool allQuiltsRequired = true);
        Task<CompanyAdminLeasedModel> GetLeasedOrderDetailsForCompanyAdmin(InventoryListFilterParameters parameters, int custGroupId, int locationId);
        Task<List<InventoryForConsignedOrders>> GetOrderDetailsForConsignmentAdmin(InventoryListFilterParameters parameters, int userId, string role, int? custGroupId = 0);
        Task<bool> UpdateInventoryStatusAsync(string[] serialNumbers, int statusId, int userType);
        Task<IEnumerable<QuiltSeries>> GetQuiltSeriesAsync();
        Task<bool> GenerateQuiltSeriesAsync(GenerateQuiltSeriesViewModel model);
        Task<GenerateQuiltSeriesViewModel> GetInventoryMappingsByPartNumberAsync(int partNumberId);
        //Task<QuiltsDashboardModel> GetQuiltsDashboardDetails(int orderTypeId, int[] companyIds, DateTime? startDate, DateTime? endDate, int userTypeId = 0);
        //Task<QuiltTotalDataViewModel> GetQuiltsTotalAsync(int companyId = 0, int userId = 0);


        Task<List<CustomerQuiltDistributionModel>> GetCustomerQuiltDistribution(PagingParameters parameters, int userId);
        Task<List<InventoryForInStockOrders>> GetOrderDetailsForInStock(InStockFilterParameters parameters, int userId, string role);

        //Task<QuiltsMovementLineChartViewModel> GetQuiltActivityDashboardAsync(int orderTypeId, int[] companyIds, int[] locationIds, DateTime startDate, DateTime endDate, int resultType = 1);

        Task<PagedList<InventoryViewModel>> GetInventoryDetailsByOrderNumber(InventoryDetailsFilterParameters parameters, int orderId, int userId, int userType, bool allQuiltsRequired = true);

        Task<PagedList<InventoryViewModel>> GetInventoryDetailsByOrderNumberNew(InventoryDetailsFilterParameters parameters, string orderNumber, int userId, int userType, bool allQuiltsRequired = true);
        Task<bool> UpdatePartNumber(string partNumber, int maxQuilts, string customerFacingDescription);
        //Task<AssignQuiltModel> AssignQuilt(int quiltId, Order order, List<int?> permissibleQuiltTypes, QuiltStatus quiltStatus, Location warehouseLocation, QTDBContext _context, int userType);
        //Task<AssignQuiltModel> AssignPallet(int palletId, Order order, List<int?> permissibleQuiltTypes, PalletStatus palletStatus, Location warehouseLocation, QTDBContext _context, int userType);
        Task<List<LocationThresholdValueModel>> GetLocationThresholds(PagingParameters parameters, int customerGroupId);

        Task<LocationThresholdValueModel> GetLocationThreshold(LocationThresholdParameters parameters);
        Task<LocationThreshold?> AddLocationThresholdAsync(LocationThresholdModel model);

        Task<BaseViewModel> GetCustomerInventoryOverviewAsync(string role, int userId, int orderTypeId, string? orderNumber, string? partNumber, int locationId, string orderNickName = "");
        Task<List<ThresholdValueModel>> GetCustomerLocationThreshold(CustomerLocationThresholdParameters parameters);
    }
}
