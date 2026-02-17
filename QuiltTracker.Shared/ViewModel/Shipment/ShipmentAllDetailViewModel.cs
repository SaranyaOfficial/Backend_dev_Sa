namespace QuiltTracker.Shared.ViewModel.Shipment
{
    public class ShipmentAllDetailViewModel
    {
        public IEnumerable<ShipmentsViewModel> Shipments { get; set; }
        public PagingParameterValues PagingParameters { get; set; }
    }
}
