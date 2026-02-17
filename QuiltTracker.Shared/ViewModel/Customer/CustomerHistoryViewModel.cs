namespace QuiltTracker.Shared.ViewModel.Customer
{
    public class CustomerHistoryViewModel
    {
        public int? CustomerGroupId { get; set; }
        public string CustomerGroupName { get; set; }
        public string OrderNumber { get; set; }
        public int QuiltsOrderd { get; set; }
        public DateTime OrderStartDate { get; set; }
        public DateTime? OrderEndDate { get; set; }
    }
    public class QuiltDetailsByCustomerViewModel
    {
        public string QuiltSerialNumber { get; set; }
        public string QuiltType { get; set; }
        public string QuiltStatus { get; set; }
    }
}
