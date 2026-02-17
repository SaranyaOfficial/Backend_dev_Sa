namespace QuiltTracker.Shared.ViewModel.Inventory
{
    public class AssignInventoryViewModel
    {
        public string OrderNumber { get; set; }
        public int[] QuiltIds { get; set; }
        public int[] PalletIds { get; set; }
    }
}
