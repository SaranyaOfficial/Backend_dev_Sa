namespace QuiltTracker.Shared.ViewModel.Customer
{
    public class LocationViewModel
    {
        public int Id { get; set; }
        public int CustomerId { get; set; }
        public string Name { get; set; }
        public string? NickName { get; set; }
        public int LocationTypeId { get; set; }
        public string LocationType { get; set; }
        public string Address { get; set; }
        public string City { get; set; }
        public int StateId { get; set; }
        public string State { get; set; }
        public int CountryId { get; set; }
        public string Country { get; set; }
        public string Zip { get; set; }
        public string PhoneNumber { get; set; }
        public LocationPartyModel? LocationPartyModel { get; set; }
        public decimal? Latitude { get; set; }
        public decimal? Longitude { get; set; }
        public bool IsEpicoreIntegrated { get; set; }
        public string Region { get; set; }
        public int RegionId { get; set; }
        public bool IsConsigned { get; set; }
        public int? CustomerGroupId { get; set; }
    }

    public class LocationForDashboardViewModel : LocationViewModel
    {
        public int Onhand { get; set; }
        public int Inbound { get; set; }
        public int Outbound { get; set; }
    }
}
