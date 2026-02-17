namespace QuiltTracker.Shared.ViewModel.Customer
{
    public class CarrierViewModel
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public string? PhoneNumber { get; set; }
        public string? AdditionalNotes { get; set; }
        public bool IsPreferred { get; set; }
        public int CustomerId { get; set; }
    }
}