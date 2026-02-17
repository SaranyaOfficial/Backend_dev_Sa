using QuiltTracker.Data.Model.Inventory;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuiltTracker.Data.Model.Customer
{
    public class LocationThreshold : BaseEntity
    {
        public int? InventoryId { get; set; }
        [ForeignKey("InventoryId")]
        public virtual InventoryMappings? InventoryMappings { get; set; }
        public int? LocationId { get; set; }
        [ForeignKey("LocationId")]
        public virtual Location? Location { get; set; }
        public int ThresholdValue { get; set; }
        public int Quantity { get; set; }
        //public virtual ICollection<ReplenishedOrder> ReplenishedOrders { get; set; }
    }
}
