namespace QuiltTracker.Data.Model.Customer
{
    public class Carrier : BaseEntity
    {
        public string Name { get; set; }
        public string? PhoneNumber { get; set; }
        public string? AdditionalNotes { get; set; }
        public bool IsPreferred { get; set; }
        public int? CustomerId { get; set; }
        public virtual Customer? Customer { get; set; }
    }
}