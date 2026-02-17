using System.ComponentModel.DataAnnotations.Schema;

namespace QuiltTracker.Data.Model.Inventory
{
    public class CustomerInventoryHistory
    {
        public int Id { get; set; }
        public int CustomerId { get; set; }
        [ForeignKey("CustomerId")]
        public virtual Customer.Customer Customer { get; set; }
        public int LocationId { get; set; }
        [ForeignKey("LocationId")]
        public virtual Customer.Location Location { get; set; }
        public int? LocationId2 { get; set; }
        [ForeignKey("LocationId2")]
        public virtual Customer.Location Location2 { get; set; }
        public int QuiltId { get; set; }
        [ForeignKey("QuiltId")]
        public virtual Quilt Quilt { get; set; }
        public DateTime Date { get; set; }
        public int MovementTypeId { get; set; }
        [ForeignKey("MovementTypeId")]
        public virtual Common.MovementType MovementType { get; set; }

        public int OrderType { get; set; }

    }
}
