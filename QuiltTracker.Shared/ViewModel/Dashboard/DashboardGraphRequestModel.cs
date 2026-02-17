namespace QuiltTracker.Shared.ViewModel.Dashboard
{
    public class DashboardGraphRequestModel
    {
        //public int[] RegionId { get; set; }
        public int[] ContinentId { get; set; }
        public int[] CustomerGroupId { get; set; }
        // public int[] CustomerId { get; set; }
        public int[] LocationId { get; set; }
        public bool? Consigned { get; set; }
        public int OrderTypeId { get; set; }
        public int QuiltLoationId { get; set; }
        public string? OrderNickName { get; set; }
    }
}
