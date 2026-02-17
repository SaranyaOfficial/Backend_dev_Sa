using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuiltTracker.Data.Model.Inventory
{
    public class QuiltMappings : BaseEntity
    {
        [Key]
        public int Id { get; set; }
        public virtual int OrderId { get; set; }
        public virtual int QuiltId { get; set; }
        [ForeignKey("OrderId")]
        public virtual Order.Order Order { get; set; }
        [ForeignKey("QuiltId")]
        public virtual Quilt Quilt { get; set; }
        [ForeignKey("QuiltStatusId")]
        public virtual int QuiltStatusId { get; set; }
        [ForeignKey("ShipmentId")]
        public virtual int? ShipmentId { get; set; }
        public bool? IsTransfer { get; set; }
        public virtual int? OrderInfoDetailId { get; set; }
        [ForeignKey("OrderInfoDetailId")]
        public virtual Order.OrderInfoDetail? OrderInfoDetail { get; set; }
    }
}
