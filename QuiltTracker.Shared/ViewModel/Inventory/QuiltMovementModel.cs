using QuiltTracker.Shared.ViewModel.Customer;

namespace QuiltTracker.Shared.ViewModel.Inventory
{
    public class QuiltMovementModel
    {
        public IEnumerable<QuiltsMovementReportModel> QuiltMovements { get; set; }
        //public List<LocationForDashboardViewModel> Locations { get; set; }
    }
}
