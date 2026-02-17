namespace QuiltTracker.Shared.ViewModel.Shipment
{
    public class ShipmentDetailByCustomerViewModel
    {
      public IEnumerable<ShipmentByCustomerViewModel> ShipmentModels { get; set; }
      public PagingParameterValues PagingParameters { get; set; }
    }
}
