namespace QuiltTracker.Shared.ViewModel.Shipment
{
    public class ReceiveShipmentViewModel
    {
        public int? OrderId { get; set; }
        public int? CustomerId { get; set; }
        public int? MockPalletId { get; set; }
        public bool SendEmail { get; set; } = false;
        public bool IgnoreInvalidQuilts { get; set; } = false;
        public bool ReceiveAndCreatePallet { get; set; }
        public int ProtectedCount { get; set; }
        public int AutoshipSourceLocationId { get; set; }
        public bool IgnoreProtectedShipmentConfirmation { get; set; }
        public IEnumerable<string> Inventories { get; set; }
    }
}
