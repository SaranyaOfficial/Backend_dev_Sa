namespace QuiltTracker.Shared.ViewModel.Inventory
{
    public class QuiltsDistributionModel
    {
        public int LocationId { get; set; }
        public string LocationName { get; set; }
        public string QuiltType { get; set; }
        public string PartNumber { get; set; }
        public int Onhand { get; set; }
        public List<string> OnhandSerialNumber { get; set; }
        public int Consigned { get; set; }
        public List<string> ConsignedSerialNumber { get; set; }
        public int SupplierInbound { get; set; }
        public List<string> SupplierInboundSerialNumber { get; set; }
        public int Inbound { get; set; }
        public List<string> InboundSerialNumber { get; set; }
        public int Outbound { get; set; }
        public List<string> OutboundSerialNumber { get; set; }
        public int RMAOutbound { get; set; }
        public List<string> RMAOutboundSerialNumber { get; set; }
        public int UsedCount { get; set; }
        public List<string> UsedSerialNumber { get; set; }
        public int TotalUsedCount { get; set; }
        public decimal? Longitude { get; set; }
        public decimal? Latitude { get; set; }
        public List<QuiltDistributionBreakdownModel> QuiltsBreakdown { get; set; }
    }

    public class QuiltsReportModel
    {
        public string SerialNumber { get; set; }
        public string QuiltType { get; set; }
        public string Location { get; set; }
        public string Location2 { get; set; }
    }

    public class QuiltUsageModel
    {
        public int Cleaning { get; set; }
        public int Inspection { get; set; }
        public int Damaged { get; set; }
        public int Repairing { get; set; }
        public int Retired { get; set; }
        public int Lost { get; set; }
        public List<QuiltsUsageQuiltModel> quiltsUsageQuiltModel { get; set; } = new List<QuiltsUsageQuiltModel>();
        public PagingParameterValues PagingParameters { get; set; }
    }

    public class QuiltsUsageQuiltModel
    {
        public int QuiltId { get; set; }
        public string SerialNumber { get; set; }
        public string? CurrentStatus { get; set; }
        public int CleaningCount { get; set; }
        public int InspectionCount { get; set; }
        public int RepairingCount { get; set; }
        public bool Lost { get; set; }
        public int PartNumberId { get; set; }
        public string PartNumber { get; set; }

        public List<QuiltUsageCustomer> QuiltsUsageCustomer { get; set; } = new List<QuiltUsageCustomer>();
    }

    public class QuiltUsageCustomer
    {
        public int CustomerId { get; set; }
        public string Customer { get; set; }
        public DateTime? ReceiveDate { get; set; }
        public string? WarehouseLocation { get; set; }
        public int? ProtectedShipments { get; set; }
        public int? ReverseShipments { get; set; }
        public int? TransferShipments { get; set; }
    }
}
