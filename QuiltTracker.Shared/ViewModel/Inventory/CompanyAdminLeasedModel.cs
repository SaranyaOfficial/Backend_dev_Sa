using QuiltTracker.Shared.Utilities;

namespace QuiltTracker.Shared.ViewModel.Inventory
{
    public class CompanyAdminLeasedModel
    {
        public string OrderNumber { get; set; }
        public string CompanyName { get; set; }
        public string CompanyNumber { get; set; }
        public int? InventoryScanned { get; set; }
        public int? OnHand { get; set; }
        public PagedList<InventoryForLeasedCAViewModel> LeasedDetails { get; set; }
    }
    public class InventoryForLeasedCAViewModel
    {
        public string OrderNumber { get; set; }
        public string QuiltSerialNumber { get; set; }
        public int QuiltStatusId { get; set; }
        public string QuiltStatus { get; set; }
        public int? LocationId { get; set; }
        public string? Location { get; set; }
        public string? PalletNumber { get; set; }
        public DateTime? ShipDate { get; set; }
        public DateTime? ReceiveDate { get; set; }
        public int TotalRecords { get; set; }
    }
}
