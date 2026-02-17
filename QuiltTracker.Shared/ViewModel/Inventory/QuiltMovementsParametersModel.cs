namespace QuiltTracker.Shared.ViewModel.Inventory
{
    public class QuiltMovementsParametersModel
    {
        public int OrderTypeId { get; set; }
        public int RegionId { get; set; }
        public int[] CustomerGroupIds { get; set; }
        public int[] LocationIds { get; set; }
        public int LocationTypeId { get; set; }
        public bool? AllDetailsRequired { get; set; } = false;
        public string? SortBy { get; set; }
        public string? OrderNickName { get; set; }
    }

    public class QuiltMovementsParametersModelForLocation
    {
        public int OrderTypeId { get; set; }
        public int CustomerGroupId { get; set; }
        public int LocationId { get; set; }
        public string? SortBy { get; set; }
        public string? OrderNickName { get; set; }
    }

    public class QuiltDashboardDataModel
    {
        public int OrderTypeId { get; set; }
        public int[] CompanyIds { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
    }
}
