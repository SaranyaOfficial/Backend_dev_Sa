namespace QuiltTracker.Shared.ViewModel.Inventory
{
    public class QuiltsMovementReportForLocationUserModel
    {
        public int CustomerGroupId { get; set; }
        public int LocationId { get; set; }
        public decimal? Longitude { get; set; }
        public decimal? Latitude { get; set; }
        //public LocationViewModel Location { get; set; }
        public string CustomerAndLocationName { get; set; }
        public int QuiltsOnHand { get; set; }
        public IList<QuiltsDistributionForLocationUserModel> QuiltsDistributions { get; set; }
        public PagingParameterValues PagingParameters { get; set; }
    }
}
