namespace QuiltTracker.Shared.ViewModel.Shipment
{
    public class AddShipmentViewModel
    {
        public int Id { get; set; }
        public int? OrderId { get; set; }
        public int CustomerId { get; set; }
        public int ShipmentTypeId { get; set; }
        public int LocationId { get; set; }
        public int? ShipmentETAId { get; set; }
        public int? CarrierId { get; set; }
        public string? CarrierName { get; set; }
        public IEnumerable<string> Inventories { get; set; }
        public string? AdditionalNotes { get; set; }
        public string? PRONumber { get; set; }
        public string? ShipmentNumber { get; set; }
        public string? AirWayBillNo { get; set; }
        public DateTime? ShippingDate { get; set; }
        public bool IgnoreInvalidQuilts { get; set; } = false;
        public bool ConfirmAssignShip { get; set; } = false;
        public bool ConfirmCustomerAssign { get; set; } = false;
        public bool IsReturnToCustomer { get; set; } = false;
        public int CustomerGroupId { get; set; }
    }
}
