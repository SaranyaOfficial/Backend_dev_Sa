namespace QuiltTracker.Shared.ViewModel.Shipment
{
    public class OrderCustCompDetailViewModel
    {
        public List<CompanyModel> CompanyModels { get; set; } = new();
        public List<CustomerModel>? CustomerModels { get; set; } = new();
        public List<OrderModel>? OrdersModels { get; set; } = new();
    }

    public class CompanyModel
    {
        public int Id { get; set; }
        public string? CompanyName { get; set; }
    }

    public class CustomerModel
    {
        public int Id { get; set; }
        public string? CustomerName { get; set; }
    }

    public class OrderModel
    {
        public int Id { get; set; }
        public string? Order { get; set; }
    }
}
