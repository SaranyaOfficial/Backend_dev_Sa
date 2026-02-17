namespace QuiltTracker.Shared.ViewModel.Inventory
{
    public class QuiltPalletViewModel
    {
        public int Id { get; set; }
        public string SerialNumber { get; set; }
        public int? TypeId { get; set; }
        public string? Type { get; set; }
        public int? StatusId { get; set; }
        public string? Status { get; set; }
        public int TotalQuilts { get; set; }
        public int? MasterQuiltTypeId { get; set; }
        public List<QuiltViewModel>? Quilts { get; set; }
        public int? CustomerId { get; set; }
        public int? CustGroupId { get; set; }
        public int? OrderId { get; set; }
        public string? CustomerName { get; set; }
        public string? OrderNumber { get; set; }
        public int? OrderStatusId { get; set; }
        public string? OrderStatus { get; set; }
        public bool? IsMockPallet { get; set; }
        public string PartNumber { get; set; }
        public int? LocationId { get; set; }
        public bool AssignedToCustomer { get; set; }
    }

    public class QuiltPalletDetailsViewModel
    {
        public int Id { get; set; }
        public string SerialNumber { get; set; }
        public int? TypeId { get; set; }
        public string? Type { get; set; }
        public int? StatusId { get; set; }
        public string? Status { get; set; }
        public int? MasterQuiltTypeId { get; set; }
        public string? OrderNumber { get; set; }
    }

}
