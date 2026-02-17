namespace QuiltTracker.Data.Model.Shipment
{
    public class ShipmentType
    {
        public const string Protected = "Protected";
        public const string Reverse = "Reverse";
        public const string Transfer = "Transfer";
        public const string InternalTransfer = "Internal Transfer";

        public int Id { get; set; }
        public string Type { get; set; }
    }
}
