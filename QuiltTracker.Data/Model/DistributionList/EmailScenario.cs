namespace QuiltTracker.Data.Model
{
    public class EmailScenario
    {
        public const string ReconciledUpdate = "Reconciled Quilts Update";
        public const string IncompleteShipment = "Incomplete Shipment";
        public const string WrongCustomer = "Wrong Quilt Delivery - Customer";
        public const string StatusUpdate = "Quilt Status Update";
        public const string UserFeedback = "User Feedback";
        public const string Replenishment = "Replenishment";
        //public const string WrongLocation = "Wrong Quilt Delivery - Location";
        public int Id { get; set; }
        public string Name { get; set; }
    }
}