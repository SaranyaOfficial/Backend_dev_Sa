namespace QuiltTracker.Shared.ViewModel
{
    public class GenericViewModel
    {
        public int Id { get; set; }
        public string? Name { get; set; }

    }

    public class MasterQuiltTypeViewModel : GenericViewModel
    {
        public int? MasterQuiltTypeId { get; set; }
    }

    public class CustomerListViewModel : GenericViewModel
    {
        public string CustomerNumber { get; set; }
        public bool IsConsignedCustomer { get; set; }
        public bool IsFreightForwarder { get; set; }
    }
    public class PartNumberViewModel : GenericViewModel
    {
        public int? MaxQuilts { get; set; }
    }

    public class CountryViewModel : GenericViewModel
    {
        public string? Region { get; set; }
        public string? Continent { get; set; }

    }
    public class CustomerFacingViewModel : GenericViewModel
    {
        public string CustomerFacing { get; set; }
    }

}

