namespace QuiltTracker.Shared.ViewModel.Inventory
{
    public class ReconciledQuiltsListViewModel
    {
        public int QuiltId { get; set; }
        public string QuiltSerialNumber { get; set; }
        public int QuiltStatusId { get; set; }
        public string QuiltStatus { get; set; }
        public string? Notes { get; set; }

    }
}
