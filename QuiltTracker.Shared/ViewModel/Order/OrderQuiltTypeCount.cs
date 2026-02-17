using QuiltTracker.Shared.ViewModel.Customer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuiltTracker.Shared.ViewModel.Order
{
    public class OrderQuiltTypeCount
    {
        public IEnumerable<QuiltTypeCountViewModel> QuiltTypeCount {get;set;}
        public LocationViewModel ShipTo { get; set; }
    }
}
