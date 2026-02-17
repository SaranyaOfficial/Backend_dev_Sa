namespace QuiltTracker.Shared.ViewModel.Inventory
{
    public class ReconciledQuiltsViewModel
    {
        public string CustomerNumber { get; set; }
        public string OrderNumber { get; set; }
        public List<ReconciledQuiltsListViewModel> ReconciledQuilts { get; set; }
        
    }
}
