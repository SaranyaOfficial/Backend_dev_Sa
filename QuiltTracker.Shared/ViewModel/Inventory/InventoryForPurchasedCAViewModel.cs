namespace QuiltTracker.Shared.ViewModel.Inventory
{
    public class InventoryForPurchasedCAViewModel
    {
        public string OrderNumber { get; set; }
        public string QuiltSerialNumber { get; set; }
        public int QuiltStatusId { get; set; }
        public string QuiltStatus { get; set; }
        public int RetiredStatusId { get; set; }
        public string RetiredStatus { get; set; }
        public int? LocationId { get; set; }
        public string? Location { get; set; }
        public string? PalletNumber { get; set; }
        public DateTime? ShipDate { get; set; }
        public DateTime? ReceiveDate { get; set; }
        public int TotalRecords { get; set; }
        public int QuiltId { get; set; }
    }
}
