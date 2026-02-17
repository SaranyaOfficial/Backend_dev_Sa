namespace QuiltTracker.Shared.ViewModel.Order
{
    public class QuiltTypeCountViewModel
    {
        public int? QuiltTypeId { get; set; }
        public string? QuiltType { get; set; }
        public int TotalQuiltsOrdered { get; set; }
        public int QuiltsRemaining { get; set; }
        public string PartNumber { get; set; }
    }
}
