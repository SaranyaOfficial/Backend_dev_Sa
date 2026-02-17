namespace QuiltTracker.Shared.ViewModel.Shipment
{
    public class ShipmentByCustomerViewModel
    {
        public int ShipmentId { get; set; }
        public string OrderNumber { get; set; }
        public int ShipmentTypeId { get; set; }
        public string ShipmentTypeName { get; set; }
        public int OriginId { get; set; }
        public string OriginName { get; set; }
        public int OriginLocationTypeId { get; set; }
        public int DestinationId { get; set; }
        public string DestinationName { get; set; }
        public int DestinationLocationTypeId { get; set; }
        public string? ShipmentNumber { get; set; }
        public int QuiltsShipped { get; set; }
        public int QuiltsReceived { get; set; }
        public DateTime? ShipDate { get; set; }
        public DateTime? ReceiveDate { get; set; }
        public DateTime? ShippingDate { get; set; }
        public bool AllowDelete { get; set; }
    }
}
