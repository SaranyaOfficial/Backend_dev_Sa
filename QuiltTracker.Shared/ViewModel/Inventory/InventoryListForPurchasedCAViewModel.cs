using QuiltTracker.Shared.Utilities;

namespace QuiltTracker.Shared.ViewModel.Inventory
{
    public class InventoryListForPurchasedCAViewModel
    {
        public string CompanyName { get; set; }
        public string CompanyNumber { get; set; }
        public int? InventoryScanned { get; set; }
        public int? OnHand { get; set; }
        public PagedList<InventoryForPurchasedCAViewModel> Inventories { get; set; }
    }
}
