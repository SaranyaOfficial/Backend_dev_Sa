namespace QuiltTracker.Shared.ViewModel.Inventory
{
    public class QuiltsMovementLineChartParameters
    {
        public int OrderTypeId { get; set; }
        public int ResultType { get; set; }
        public int[] CompanyIds { get; set; }
        public int[] LocationIds { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
    }
}
