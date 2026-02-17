namespace QuiltTracker.Shared.ViewModel.Inventory
{
    public class GenerateQuiltSeriesViewModel
    {
        public int PartNumberId { get; set; }
        public string? PartNumber { get; set; }
        public int QuiltTypeId { get; set; }
        public int QuiltConstructionId { get; set; }
        public int QuiltSizeId { get; set; }
        public float Weight { get; set; }
        public string SeriesStartNumber { get; set; }
        public int Quantity { get; set; }
        public int? QuiltTypeIdForOrder { get; set; }
        public int? MaxQuilts { get; set; }
        public string Description { get; set; }
        public int? LocationId { get; set; }
        public  string CustomerFacingDescription { get; set; }
    }
}
