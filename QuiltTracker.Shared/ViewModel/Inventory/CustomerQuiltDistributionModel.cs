using QuiltTracker.Shared.ViewModel.Customer;

namespace QuiltTracker.Shared.ViewModel.Inventory
{
    public class CustomerQuiltDistributionModel
    {
        public int CustomerId { get; set; }
        public string CustomerName { get; set; }
        public string CustomerNumber { get; set; }
        public int CompanyId { get; set; }
        public string CompanyName { get; set; }
        public int OrderId { get; set; }
        public string OrderNumber { get; set; }
        public int OrderTypeId { get; set; }
        public int QuiltsAdded { get; set; }
        public int QuiltsAssigned { get; set; }
        public int QuiltsShipped { get; set; }
        public int QuiltsRemaining { get; set; }
        public LocationViewModel ShipTo { get; set; }
    }
}
