using QuiltTracker.Shared.ViewModel.Inventory;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuiltTracker.Data.Model.Inventory
{
    public class QuiltLocation : BaseEntity
    {
        [Key]
        public int Id { get; set; }
        public virtual int OrderId { get; set; }
        [ForeignKey("OrderId")]
        public virtual Order.Order Order { get; set; }
        public virtual int? TransferOrderId { get; set; }
        [ForeignKey("TransferOrderId")]
        public virtual Order.Order? TransferOrder { get; set; }
        public virtual int QuiltId { get; set; }
        [ForeignKey("QuiltId")]
        public virtual Quilt Quilt { get; set; }
        //[ForeignKey("QuiltStatusId")]
        public virtual int QuiltStatusId { get; set; }
        public virtual QuiltStatus? QuiltStatus { get; set; }
        public virtual int? LocationId { get; set; }
        [ForeignKey("LocationId")]
        public virtual Customer.Location? CurrentLocation { get; set; }
        //[ForeignKey("ShipmentId")]
        public virtual int? ShipmentId { get; set; }
        public virtual Shipment.Shipment? Shipment { get; set; }
        public bool? IsTransfer { get; set; }
    }
}
