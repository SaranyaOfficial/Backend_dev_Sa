namespace QuiltTracker.Data.Model
{
    public class QuiltStatus
    {
        public const string Received = "Received";
        public const string Shipped = "Shipped";
        public const string ReadyToShip = "Ready to Ship";
        public const string OnHand = "On Hand";
        public const string Inspect = "Inspection";
        public const string Cleaning = "Cleaning";
        public const string Retired = "Retired";
        public const string Damaged = "Damaged";
        public const string Repairing = "Repairing";
        public const string Lost = "Lost";
        public const string Active = "Active";
        public const string Inactive = "Inactive";
        public const string Repurposed = "Repurposed";

        public int Id { get; set; }
        public string Status { get; set; }
    }
}
