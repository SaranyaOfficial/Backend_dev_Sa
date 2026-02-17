namespace QuiltTracker.Shared.ViewModel.Inventory
{
    public class QuiltViewModel
    {
        public int Id { get; set; }
        public string SerialNumber { get; set; }
        public int? QuiltTypeId { get; set; }
        public string? QuiltType { get; set; }
        public int? MasterQuiltTypeId { get; set; }
        public string? MasterQuiltType { get; set; }
        public int? QuiltStatusId { get; set; }
        public string? QuiltStatus { get; set; }
        public int? RetiredStatusId { get; set; }
        public string? RetiredStatus { get; set; }
        public int? PalletId { get; set; }
        public string? PrivateToCustomer { get; set; }
        public bool AssignedToCustomer { get; set; }
        public DateTime? AssignedDate { get; set; }
        public int ProtectedCount { get; set; } = 0;
        public string LocationName { get; set; }

    }

    public class QuiltTotalDataViewModel
    {
        public int TotalNumberOfQuilts { get; set; }
        public int NumberOfLeasedQuilts { get; set; }
        public int NumberOfPurchasedQuilts { get; set; }


    }
}
