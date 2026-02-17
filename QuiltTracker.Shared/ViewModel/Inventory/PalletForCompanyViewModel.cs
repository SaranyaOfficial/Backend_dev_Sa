using QuiltTracker.Shared.Utilities;

namespace QuiltTracker.Shared.ViewModel.Inventory
{
    public class PalletForCompanyViewModel
    {
        public int Id { get; set; }
        public string? SerialNumber { get; set; }
        public string? Description { get; set; }
        public int PalletStatusId { get; set; }
        public string? PalletStatus { get; set; }
        public int? LocationId { get; set; }
        public string? Location { get; set; }
        public int TotalQuilts { get; set; }
        public DateTime? CreatedDate { get; set; }
        public List<QuiltViewModel>? Quilts { get; set; }
    }
}
