namespace QuiltTracker.Shared.ViewModel.Inventory
{
    public class InventoryViewModel
    {
        public string QuiltSerialNumber { get; set; }
        public int QuiltStatusId { get; set; }
        public string QuiltStatus { get; set; }
        public int? LocationId { get; set; }
        public string? Location { get; set; }
        public string? TransferOrderNumber { get; set; }
        public string? PalletNumber { get; set; }
        public DateTime? ShipDate { get; set; }
        public DateTime? ReceiveDate { get; set; }
        public int TotalRecords { get; set; }
    }
}
