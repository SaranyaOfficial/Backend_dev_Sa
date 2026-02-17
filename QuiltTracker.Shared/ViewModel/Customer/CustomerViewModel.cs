using QuiltTracker.Shared.ViewModel.Order;

namespace QuiltTracker.Shared.ViewModel.Customer
{
    public class CustomerViewModel
    {
        public int Id { get; set; }
        public string CustomerNumber { get; set; }
        public string? Name { get; set; }
        public string? PhoneNumber { get; set; }
        public CityViewModel? City { get; set; }
        public string? Address
        {
            get
            {
                if (City != null && City.State != null && City.State.Country != null)
                    return $"{City.Name}, {City.State.Name}, {City.State.Country.Name}";
                else
                    return null;
            }
        }
        public bool IsEpicoreIntegrated { get; set; }
        public string Region { get; set; }
        public string CustomerType { get; set; }
        public bool IsFreightForwarder { get; set; }
        public bool IsProtectedShipment { get; set; } = false;
    }

    public class CustomerDetailsViewModel : CustomerViewModel
    {
        public List<OrderViewModel>? Orders { get; set; }
        public List<CarrierViewModel>? Carriers { get; set; }
    }
}