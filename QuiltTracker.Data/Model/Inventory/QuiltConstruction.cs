using QuiltTracker.Data.Model.Inventory;

namespace QuiltTracker.Data.Model
{
    public class QuiltConstruction : BaseEntity
    {
        public string Construction { get; set; }
        public string Type { get; set; }
    }

    public class AssignQuiltModel
    {
        public bool Result { get; set; } = false;
        public int OrderInfoId { get; set; }
        public QuiltMappings QuiltMappings { get; set; }
    }
}
