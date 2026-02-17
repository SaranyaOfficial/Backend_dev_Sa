namespace QuiltTracker.Shared.ViewModel.Inventory
{
    public class InventoryByPackNum
    {
        public int? PackNum { get; set; }
        public Dictionary<string, int> InventoriesByPartNumber { get; set; }
    }
}
