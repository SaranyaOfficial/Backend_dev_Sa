namespace QuiltTracker.Data.Model.Order
{
    public class SaleOrderMappings
    {
        public int Id { get; set; }
        public int TransferOrderId { get; set; }
        public string PONumber { get; set; }
        public string SellOrderNumber { get; set; }
        public bool IsReadyToCalc { get; set; }
    }
}
