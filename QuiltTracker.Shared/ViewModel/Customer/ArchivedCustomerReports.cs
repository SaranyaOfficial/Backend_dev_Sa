namespace QuiltTracker.Shared.ViewModel.Customer
{
    public class ArchivedCustomerReports
    {
        public int Id { get; set; }
        public int CustomerId { get; set; }
        public string CustomerNumber { get; set; }
        public string CustomerName { get; set; }
        //public string Address { get; set; }
        public string City { get; set; }
        public string State { get; set; }
        public string Country { get; set; }
        //public int zip { get; set; }
        public string PhoneNo { get; set; }
        public DateTime ArchivedDate { get; set; }
        public int NumberOfOrders { get; set; }


    }

    public class RestoreCustomer
    {
        public int[] CustomerGroupIds { get; set; }

    }
}
