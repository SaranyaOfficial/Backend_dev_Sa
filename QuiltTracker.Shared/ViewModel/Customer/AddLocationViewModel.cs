namespace QuiltTracker.Shared.ViewModel.Customer
{
    public class AddLocationViewModel
    {
        public int Id { get; set; }
        public int? CustomerGroupId { get; set; }
        public string Name { get; set; }
        public string? NickName { get; set; }
        public int LocationTypeId { get; set; }
        public string Address { get; set; }
        public string City { get; set; }
        public int StateId { get; set; }
        public int CountryId { get; set; }
        public string Zip { get; set; }
        public string PhoneNumber { get; set; }
        public decimal? Longitude { get; set; }
        public decimal? Latitude { get; set; }
        public LocationPartyModel? LocationPartyModel { get; set; }
        public int? RegionId { get; set; }
    }
}
