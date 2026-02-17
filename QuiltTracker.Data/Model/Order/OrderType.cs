using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuiltTracker.Data.Model.Order
{
    public class OrderType
    {
        public const string Purchased = "Purchased";
        public const string Leased = "Leased";
        public const string Transfer = "Transfer";
        public const string Sale = "Sale";
        public int Id { get; set; }
        public string Type { get; set; }
    }
}
