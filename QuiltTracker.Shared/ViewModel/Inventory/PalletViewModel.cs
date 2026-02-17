namespace QuiltTracker.Shared.ViewModel.Inventory
{
    public class PalletViewModel
    {
        public int Id { get; set; }
        public string? SerialNumber { get; set; }
        public string? Description { get; set; }
        public int PalletStatusId { get; set; }
        public string? PalletStatus { get; set; }
        public int TotalQuilts { get; set; }
        public bool? IsMockPallet { get; set; }
        public List<QuiltViewModel>? Quilts { get; set; }
    }
}
