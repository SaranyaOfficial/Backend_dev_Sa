using System.ComponentModel.DataAnnotations.Schema;

namespace QuiltTracker.Data.Model.Inventory
{
    public class InventoryMappings : BaseEntity
    {
        public int Id { get; set; }
        public string PartNumber { get; set; }
        [ForeignKey("QuiltDefinitionId")]
        public virtual QuiltDefinition QuiltDefinition { get; set; }
        [ForeignKey("QuiltConstructionId")]
        public virtual QuiltConstruction QuiltConstruction { get; set; }
        [ForeignKey("QuiltSizeId")]
        public virtual QuiltSize QuiltSize { get; set; }
        public float Weight { get; set; }
        [ForeignKey("QuiltTypeId")]
        public virtual QuiltType QuiltType { get; set; }
        public int? MaxQuilts { get; set; }

        public string Description { get; set; }
        public string CustomerFacingDescription { get; set; }
    }
}
