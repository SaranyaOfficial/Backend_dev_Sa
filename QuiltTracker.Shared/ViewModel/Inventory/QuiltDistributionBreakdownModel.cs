namespace QuiltTracker.Shared.ViewModel.Inventory
{
    public class QuiltDistributionBreakdownModel
    {
        public string QuiltType { get; set; }
        public int Onhand { get; set; }
        public int Inbound { get; set; }
        public int Outbound { get; set; }
        public int SupplierInbound { get; set; }
        public int RMAOutbound { get; set; }
    }
}
