namespace QuiltTracker.Shared.ViewModel.Inventory
{
    public class InventoryListViewModel
    {
        public int CustomerId { get; set; }
        public string CustomerNumber { get; set; }
        public string CustomerName { get; set; }
        public int QuiltsAssigned { get; set; } 
        public int ActiveQuilts { get; set; }
        public int OrderId { get; set; }
        public string OrderNumber { get; set; }
        public int OrderTypeId { get; set; }
        public List<OrderDetailsModel> OrderDetailsModels { get; set; }
        public IEnumerable<InventoryViewModel> Inventories { get; set; }
    }

    public class OrderDetailsModel
    {
        public string PartNumber { get; set; }
        public int QuiltsShipped { get; set; }
    }
}
