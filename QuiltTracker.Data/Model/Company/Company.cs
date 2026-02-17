namespace QuiltTracker.Data.Model
{
    public class Company
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Region { get; set; }
        public bool IsActive { get; set; }
        public string MfgCountry { get; set; }
        //public string Continent { get; set; }
    }
}
