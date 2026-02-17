namespace QuiltTracker.Data.Model.Inventory
{
    public class PalletStatus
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
        public const string InActive = "Inactive";

        public int Id { get; set; }
        public string Status { get; set; }
    }
}
