using QuiltTracker.Shared.Utilities;

namespace QuiltTracker.Shared.ViewModel.Inventory
{
    public class PalletListForCompanyViewModel
    {
        public int InventoryScanned { get; set; }
        public int Onhand { get; set; }
        public PagedList<PalletForCompanyViewModel> Pallets { get; set; }
    }
}
