namespace QuiltTracker.Shared.ViewModel.Shipment
{
    public class ShipmentsViewModel
    {
        public int CustomerId { get; set; }
        public string CustomerName { get; set; }
        public IEnumerable<ShipmentByCustomerViewModel> ShipmentsByCustomer { get; set; }
    }
}
