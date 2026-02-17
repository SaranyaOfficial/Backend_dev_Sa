namespace QuiltTracker.Shared.ViewModel.Inventory
{
    public class QuiltsDashboardModel
    {
        public int TotalQuilts { get; set; }
        public string[] Labels { get; set; }
        public int[] Series { get; set; }
    }

    public class QuiltsActivityDashBoardModel
    {
        public string[] Categories { get; set; }
        public int[] Series { get; set; }
    }
}
