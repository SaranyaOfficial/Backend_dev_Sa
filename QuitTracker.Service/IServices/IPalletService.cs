using QuiltTracker.Data.Model;
using QuiltTracker.Shared.ViewModel.Inventory;

namespace QuitTracker.Service.IServices
{
    public interface IPalletService
    {
        Task<IQueryable<Pallet>> GetPalletsAsync(string searchBy, string quiltSerialNumber, int quiltTypeId = 0, int quiltStatusId = 0);
        Task<PalletListForCompanyViewModel> GetPalletsForCompanyAsync(InventoryFilterParametersForCompany parameters, int custGroupId, int userId = 0, string role = "");
        Task<PalletLookUpViewModel> GetPalletLookUpAsync(string serialNumber, string? role, int userId);
        Task<Pallet> GetPalletByIdAsync(int palletId);
        Task<Pallet> DeletePalletAsync(int palletId);
        Task<Pallet> CreatePalletAsync(AddPalletViewModel model, int userTypeId, int userId = 0, int customerGroupId = 0);
        Task<Pallet> CreatePalletForCompanyAsync(AddPalletForCompanyViewModel model);
        Task<Pallet> MergePalletAsync(MergePalletViewModel model, int userTypeId, int userId = 0);
        Task<Pallet> CreateMockPalletAsync(int quiltsQuantity, int companyId, int locationId);
        Task<bool> UpdatePalletStatusAsync(int[] palletIds, int palletStatusId, int RetiredStatusId, List<int> palletRepairTypes = null);
        Task<byte[]> CreateAutomatedPalletAsync(string partNumber, List<string> QuiltSerialNumbers);
        string GetNextPalletSerialNumber(int palletId);
    }
}