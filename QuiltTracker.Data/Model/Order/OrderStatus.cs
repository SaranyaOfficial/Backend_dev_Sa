using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuiltTracker.Data.Model.Order
{
    public class OrderStatus
    {
        public const string Open = "Open";
        public const string PartiallyShipped = "Partially Shipped";
        public const string Active = "Active";
        public const string Closed = "Closed";

        public int Id { get; set; }
        public string Status { get; set; }
    }
}
