using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Customer = QuiltTracker.Data.Model.Customer;

namespace QuiltTracker.Data.Model.Order
{
    public class ThirdPartyBilling
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Address { get; set; }
        public virtual City? City { get; set; }
        public string Zip { get; set; }
        public int OrderId { get; set; }
       // public virtual Order? Order { get; set; }
    }
}
