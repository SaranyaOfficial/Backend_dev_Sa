namespace QuiltTracker.Data.Model.Customer
{
    public class ConsignedCustomer : BaseEntity
    {
        public int CustomerId { get; set; }
        public int? ConsignedLocationId { get; set; }

    }
}
