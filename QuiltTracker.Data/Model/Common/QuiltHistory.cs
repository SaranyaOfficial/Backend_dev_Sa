using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using QuiltTracker.Data.Model.Order;

namespace QuiltTracker.Data.Model.Common
{
    public class QuiltHistory:BaseEntity
    {
        public int QuiltId { get; set; }
        [ForeignKey("QuiltId")]
        public virtual Quilt Quilt { get; set; }
        public int QuiltActionId { get; set; }
        [ForeignKey("QuiltActionId")]
        public virtual QuiltAction QuiltAction { get; set; }
        public int? OrderId { get; set; }
        [ForeignKey("OrderId")]
        public virtual Order.Order? Order { get; set; }
        public int? CustomerId { get; set; }
        [ForeignKey("CustomerId")]
        public virtual Customer.Customer? Customer { get; set; }
        public int? LocationId { get; set; }
        [ForeignKey("LocationId")]
        public virtual Customer.Location? Location { get; set; }
        public int? QuiltStatusId { get; set; }
        [ForeignKey("QuiltStatusId")]
        public virtual QuiltStatus? QuiltStatus { get; set; }
        public int? PalletId { get; set; }
        [ForeignKey("PalletId")]
        public virtual Pallet? Pallet { get; set; }
        public int? ShipmentId { get; set; }
        [ForeignKey("ShipmentId")]
        public virtual Shipment.Shipment? Shipment { get; set; }
        public string Reference { get; set; }
    }
}
