using QuiltTracker.Data.Model.Customer;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuiltTracker.Data.Model.Inventory
{
    public class PalletMappings : BaseEntity
    {
        [Key]
        public int Id { get; set; }

        // ✅ ADD THIS for PalletLookup relation to quilt 
        public int? OrderId { get; set; }

        [ForeignKey("OrderId")]
        public virtual Order.Order? Order { get; set; }
        [ForeignKey("PalletId")]
        public virtual Pallet Pallet { get; set; }
        [ForeignKey("PalletStatusId")]
        public virtual int PalletStatusId { get; set; }
        [ForeignKey("ShipmentId")]
        public virtual int? ShipmentId { get; set; }
        public virtual Shipment.Shipment? Shipment {  get; set; }
        public int? CompanyId { get; set; }
        public int? CustomerGroupId { get; set; }
        [ForeignKey("LocationId")]
        public int? LocationId { get; set; }
        public virtual Location? Location { get; set; }

        //Add new for DrillDown 
        public int PalletId { get; set; }
    }
}
