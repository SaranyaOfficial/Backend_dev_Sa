namespace QuiltTracker.Data.Model.Shipment
{
    public class ShipmentETA
    {
        public const string Unknown = "Unknown";
        public const string OneToTwoDays = "1-2 days";
        public const string ThreeToFiveDays = "3-5 days";
        public const string SixToTenDays = "6-10 days";
        public const string MoreThan10Days = "More than 10 days";
        
        public int Id { get; set; }
        public string ETA { get; set; }

        public int? MaxDay { get; set; }
    }
}