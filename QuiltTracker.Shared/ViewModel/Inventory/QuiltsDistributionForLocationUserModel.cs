namespace QuiltTracker.Shared.ViewModel.Inventory
{
    public class QuiltsDistributionForLocationUserModel
    {
        public string PartNumber { get; set; }
        public string QuiltType { get; set; }
        public int Onhand { get; set; }
        public List<string> OnhandSerialNumber { get; set; }
        public int SupplierInbound { get; set; }
        public List<string> SupplierInboundSerialNumber { get; set; }
        public int Inbound { get; set; }
        public List<string> InboundSerialNumber { get; set; }
        public int Outbound { get; set; }
        public List<string> OutboundSerialNumber { get; set; }
        public int RMAOutbound { get; set; }
        public List<string> RMAOutboundSerialNumber { get; set; }
        public int UsedCount { get; set; }
    }
}
