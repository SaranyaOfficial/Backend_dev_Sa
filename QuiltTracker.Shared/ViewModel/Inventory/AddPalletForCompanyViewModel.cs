namespace QuiltTracker.Shared.ViewModel.Inventory
{
    public class AddPalletForCompanyViewModel
    {
        public int Id { get; set; }
        public int PalletStatusId { get; set; }
        public int MasterQuiltTypeId { get; set; }
        public string? Description { get; set; }
        public List<string>? QuiltSerialNumbers { get; set; }
        public int CompanyId { get; set; }
        public int LocationId { get; set; }
        public int TotalQuilts { get; set; }
    }
}
