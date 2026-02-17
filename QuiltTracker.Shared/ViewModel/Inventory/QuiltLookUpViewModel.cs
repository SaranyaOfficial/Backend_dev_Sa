namespace QuiltTracker.Shared.ViewModel.Inventory
{
    public class QuiltLookUpViewModel
    {
        //public int Id { get; set; }
        public string QuiltSerialNumber { get; set; }
        public string QuiltType { get; set; }
        public string PalletSerialNumber { get; set; }
        public string QuiltStatus { get; set; }
        public string RetiredStatus { get; set; }
        public string CurrentLocation { get; set; }
        public string Origin { get; set; }
        public string Destination { get; set; }
        public string LastKnownLocation { get; set; }
        public int Counter { get; set; }
        public bool IsConsigned { get; set; }
        public bool IsUsed { get; set; }
        public string TransferOrderNumber { get; set; }
        public string OrderNickName { get; set; }
    }

    public class QuiltDetailsViewModel
    {
        public string OrderNumber { get; set; }
        public string Origin { get; set; }
        public string Destination { get; set; }
        public string SerialNumber { get; set; }
        public string Status { get; set; }
        public DateTime? Date { get; set; }
    }
}
