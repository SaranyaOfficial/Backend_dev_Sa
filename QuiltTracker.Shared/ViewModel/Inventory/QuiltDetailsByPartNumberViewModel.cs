namespace QuiltTracker.Shared.ViewModel.Inventory
{
    public class QuiltDetailsByPartNumberViewModel
    {
        public int InventoryId { get; set; }
        public string PartNumber { get; set; }
        public string CustomerFacingDescription { get; set; }
        public string Description { get; set; }
        public long TotalQuilts { get; set; }
        public List<QuiltLocationDetail> LocationDetails { get; set; } = new List<QuiltLocationDetail>();
    }
    public class QuiltLocationDetail
    {
        public int? LocationId { get; set; }
        public string LocationName { get; set; }
        public int QuiltsCount { get; set; }
    }

    public class QuiltDataViewModel
    {
        public int TotalQuiltsAtLocation { get; set; }
        public List<QuiltsDetailsAtLocation> QuiltsData { get; set; }
        public List<QuiltCountAtLocation> QuiltCountAtLocation { get; set; }

    }

    public class QuiltsDetailsAtLocation
    {
        public string SerialNumber { get; set; }
        public string PartNumber { get; set; }
        public string Status { get; set; }
        public string? PrivateToCustomer { get; set; }
    }

    public class QuiltCountAtLocation
    {
        public string PartNumber { get; set; }
        public string Description { get; set; }
        public string TotalQuiltInPartnumber { get; set; }
    }
}
