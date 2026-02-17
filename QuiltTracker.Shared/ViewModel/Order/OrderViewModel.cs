namespace QuiltTracker.Shared.ViewModel.Order
{
    public class OrderViewModel
    {
        public int Id { get; set; }
        public string OrderNumber { get; set; }
        public int OrderTypeId { get; set; }
        public string CompanyName { get; set; }
        public int? CustNum { get; set; }
        public string PONumber { get; set; }
        public string ShipViaCode { get; set; }
        public string ShipToNum { get; set; }
        public DateTime? CreatedDate { get; set; }
        public OrderTypeViewModel? OrderType { get; set; }
        public DateTime OrderDate { get; set; }
        public int OrderStatusId { get; set; }
        public OrderStatusViewModel? OrderStatus { get; set; }
        public string? QuiltTypes { get; set; }
        public string? QuiltTypesBreakDown { get; set; }
        // public int QuiltsOrdered { get; set; }
        public int TotalQuilts { get; set; }
        public int ActiveQuilts { get; set; }
        public bool? IsSaleOrder { get; set; }
        public int? SaleOrderCount { get; set; }
        public List<OrderInfoViewModel> OrderInfo { get; set; } = new List<OrderInfoViewModel>();
        public ThirdPartyBillingViewModel? ThirdPartyBillingDetails { get; set; }
        public int? NickNameId { get; set; }
        public string? NickName { get; set; }
        //public bool IsPrivate { get; set; }
    }

    public class AddOrderViewModel : OrderViewModel
    {
        public List<OrderInfoViewModel> OrderInfo { get; set; } = new List<OrderInfoViewModel>();
        public ThirdPartyBillingViewModel? ThirdPartyBillingDetails { get; set; }
    }

    public class OrderNickNameViewModel
    {
        public int? NickNameId { get; set; }
        public string? NickName { get; set; }
    }
}
