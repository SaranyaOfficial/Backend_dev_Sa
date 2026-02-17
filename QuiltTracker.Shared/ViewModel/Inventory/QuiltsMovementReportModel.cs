namespace QuiltTracker.Shared.ViewModel.Inventory
{
    public class QuiltsMovementReportModel
    {
        public int CustomerId { get; set; }
        public string CustomerName { get; set; }
        public int QuiltsOrdered { get; set; }
        public int QuiltsAssigned { get; set; }
        public int QuiltsRemaining { get; set; }
        public int ActiveQuilts { get; set; }
        public string OrderNumber { get; set; }
        public List<QuiltsDistributionModel> QuiltsDistributions { get; set; }
    }
}
