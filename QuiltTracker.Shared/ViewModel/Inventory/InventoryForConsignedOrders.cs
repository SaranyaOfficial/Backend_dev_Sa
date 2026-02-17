namespace QuiltTracker.Shared.ViewModel.Inventory
{
    public class InventoryForConsignedOrders
    {
        public string OrderNumber { get; set; }
        public string QuiltSerialNumber { get; set; }
        public int QuiltStatusId { get; set; }
        public string QuiltStatus { get; set; }
        public int CustomerId { get; set; }
        public string CustomerName { get; set; }
        public int? LocationId { get; set; }
        public string? Location { get; set; }
        public string? PalletNumber { get; set; }
        public DateTime? ShipDate { get; set; }
        public DateTime? ReceiveDate { get; set; }
        public int TotalRecords { get; set; }
        public string PartNumber { get; set; }
    }

    public class InventoryForInStockOrders
    {
        public int? LocationId { get; set; }
        public string? Location { get; set; }
        public string? PartNumber { get; set; }
        public string Size { get; set; }
        public int Quantity { get; set; }
    }
}
