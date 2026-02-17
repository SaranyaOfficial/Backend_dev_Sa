using System.Diagnostics.Contracts;

namespace QuiltTracker.Shared.ViewModel.Order
{
    public class QuiltShippingModel
    {
        public string? Order { get; set; }
        public int? ShipmentTypeId { get; set; }
        public string? ShipmentType { get; set; }
        public string? ShippingNumber { get; set; }
        public DateTime? ShippingDate { get; set; }
        public string? Source { get; set; }
        public string? Destination { get; set; }
    }
}
