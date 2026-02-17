using QuiltTracker.Data.Model;
using QuiltTracker.Shared.Utilities;
using QuiltTracker.Shared.ViewModel;
using QuiltTracker.Shared.ViewModel.Inventory;

namespace QuitTracker.Service.IServices
{
    public interface IQuiltService
    {
        Task<BaseViewModel> GetQuiltsAsync(int quiltTypeId, int quiltStatusId, string role, int userId, string? sortBy, string searchBy = "", int pageNumber = 1, int pageSize = 10, bool SortDescendingOrder = false);
        Task<BaseViewModel> GetInActiveQuiltsAsync(int quiltTypeId, int quiltStatusId, int retiredStatusId, string? sortBy, string searchBy = "", int pageNumber = 1, int pageSize = 10, bool SortDescendingOrder = false);
        Task<bool> UpdateQuiltStatusAsync(int[] quiltIds, int quiltStatusId, int userType, int retiredStatusId = 0, List<int> quiltRepairTypes = null);
        Task<bool> GetQuiltPalletDetailsAsync(QuiltPalletFilterParameters parameters, int userType);
        Task<IEnumerable<QuiltPalletViewModel>> GetDetailsByOrderNumberAsync(string orderNumber, bool showAll);
        Task<ReconciledQuiltsViewModel> GetReconciledQuiltsList(int orderId);
        Task<bool> ReconcileQuilts(List<ReconciledQuiltsListViewModel> quiltsList);
        Task<QuiltLookUpViewModel> GetQuiltLookUpAsync(string serialNumber, string? role, int userId);
        Task<string?> GetQuiltStatusAsync(int quiltId);
        Task<IList<QuiltPalletViewModel>> ScanQuiltPalletNumberAsync(string[] serialNumbers, string? orderNumber, string role, int? LocationId);
        Task<QuiltViewModel> ValidateQuiltbyPartnumber(string partNumber, string quiltSerialNumber);

        Task<bool> UpdateQuiltStatus(int quiltStatusId, int userType, int quiltId, QuiltStatus quiltStatus, int retiredStatusId = 0);
        Task<BaseViewModel> GetPartQuiltsAsync(string role, int userId, string? sortBy, string searchBy = "", int pageNumber = 1, int pageSize = 10, bool SortDescendingOrder = false);
        Task<BaseViewModel> GetQuiltDetailsByLocationAsync(int locationId, string role, int userId, string searchBy = "", int pageNumber = 1, int pageSize = 10);
    }
}