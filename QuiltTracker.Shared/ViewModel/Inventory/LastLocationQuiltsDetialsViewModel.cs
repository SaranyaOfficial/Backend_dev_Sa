namespace QuiltTracker.Shared.ViewModel.Inventory
{
    public class LastLocationQuiltsDetialsViewModel
    {
        public string QuiltSerialNumber { get; set; }
        public string ShipmentNumber { get; set; }
        public string Origin { get; set; }
        public string Destination { get; set; }
        public DateTime? ShipDate { get; set; }
        public DateTime? RecieveDate { get; set; }

    }

    public class QuiltHistoryViewModel
    {
        public string QuiltSerialNumber { get; set; }
        public string CustomerName { get; set; }
        public String OrderNumber { get; set; }
        public DateTime? OrderStartDate { get; set; }
        public DateTime? OrderEndDate { get; set; }



    }
    public class QuiltsUtilizationViewModel
    {
        public int? CustomerGroupId { get; set; }
        public string CustomerGroupName { get; set; }
        public int ProtectedShipmentCount { get; set; }
        public int ReverseShipmentCount { get; set; }
    }
    public class QuiltsUtilizationByCustomerViewModel
    {
        public string Location { get; set; }
        public int ProtectedShipments { get; set; }
        public int ReverseShipments { get; set; }
        public DateTime ShipDate { get; set; }
    }

}
