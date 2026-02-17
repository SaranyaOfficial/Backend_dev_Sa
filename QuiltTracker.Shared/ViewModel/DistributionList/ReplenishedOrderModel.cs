namespace QuiltTracker.Shared.ViewModel.DistributionList
{
    public class ReplenishedOrderModel
    {
        public int ThresholdId { get; set; }
        public int UserId { get; set; }
        public DateTime CreatedDate { get; set; } = DateTime.Now;
        public bool IsAccepted { get; set; }
    }

    public class ReplenishedModel
    {
        public int ThresholdId { get; set; }
        public bool Accepted { get; set; }
    }
}
