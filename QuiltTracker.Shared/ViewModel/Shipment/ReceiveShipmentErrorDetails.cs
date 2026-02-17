namespace QuiltTracker.Shared.ViewModel.Shipment
{
    public class ReceiveShipmentErrorDetails
    {
        public List<ReceiveShipmentErrorModel> ReceiveShipmentErrorModels { get; set; }
        public string ReceiveShipmentErrorType { get; set; }
    }

    public class ReceiveShipmentErrorModel
    {
        public string SerialNumber { get; set; }
        public int InventoryStatusId { get; set; }
        public string InventoryStatus { get; set; }
        public string InventoryType { get; set; }
    }

}
