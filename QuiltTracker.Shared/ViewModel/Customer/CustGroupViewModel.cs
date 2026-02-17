namespace QuiltTracker.Shared.ViewModel.Customer
{
    public class CustGroupViewModel
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string CustomerNumber { get; set; }
        public string PhoneNumber { get; set; }
        public string? Address { get; set; }
        public bool SpecialCustomer { get; set; }
        public int? CustNum { get; set; }
        public bool IsFreightForwarder { get; set; }
        public bool IsCustom { get; set; } = false;
        public bool isDeleted { get; set; }
        public bool Active { get; set; }
        public string CityName { get; set; }
        public int StateId { get; set; }
        public string? StateName { get; set; }
        public int CountryId { get; set; }
        public string? CountryName { get; set; }
        public int CustomerTypeId { get; set; }
        public int EOL { get; set; }
        public string Message { get; set; }
        public bool IsProtectedShipment { get; set; } = false;
        public List<GenericViewModel> CustomerList { get; set; }
    }
}
