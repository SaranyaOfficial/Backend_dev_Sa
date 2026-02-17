using QuiltTracker.Shared.ViewModel.Order;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuiltTracker.Shared.ViewModel.Customer
{
    public class AddCustomerViewModel
    {
        public int Id { get; set; }
        
        [Required]
        public string CustomerNumber { get; set; }
        
        [Required]
        public string Name { get; set; }
        
        [Required]
        public string PhoneNumber { get; set; }
        
        [Required]
        public string CityName { get; set; }

        [Required]
        public int StateId { get; set; }
        public string? StateName { get; set; }
        public int CountryId { get; set; }
        public string? CountryName { get; set; }
        public bool SpecialCustomer { get; set; }
        public int EOL { get; set; }
        public bool AllowReverse { get; set; }
        public string Message { get; set; }
        public bool IsEpicoreIntegrated { get; set; }
        public int CustomerTypeId { get; set; }
        public bool IsFreightForwarder { get; set; }
        public bool IsProtectedShipment { get; set; } = false;
    }
}
