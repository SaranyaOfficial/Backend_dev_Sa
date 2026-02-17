using System.ComponentModel.DataAnnotations.Schema;

namespace QuiltTracker.Data.Model.Inventory
{
    public class QuiltSeries : BaseEntity
    {
        public int Id { get; set; }
        [ForeignKey("InventoryMappingsId")]
        public virtual InventoryMappings InventoryMappings { get; set; }
        public string QuiltSeriesStart { get; set; }
        public string QuiltSeriesEnd { get; set; }
    }
}
