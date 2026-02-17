namespace QuiltTracker.Shared.ViewModel.Inventory
{
    public class AddPalletViewModel
    {
        public int Id { get; set; }
        public int PalletStatusId { get; set; }
        public int MasterQuiltTypeId { get; set; }
        public string? Description { get; set; }
        public int TotalQuilts { get; set; }
        public List<string>? QuiltSerialNumbers { get; set; }
        public string PartNumber { get; set; }

        public int? ConsignedLocationId { get; set; }
    }

}