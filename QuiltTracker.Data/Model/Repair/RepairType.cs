using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuiltTracker.Data.Model.Repair
{
    [Table("RepairTypes")]
    public class RepairType
    {
        [Key]
        public int RepairTypeId { get; set; }

        [Required, MaxLength(100)]
        public string RepairTypeName { get; set; }

        // Maps to InventoryStatus targets in your system (e.g. 9 = Repairing, 7 = Retired, 6 = Cleaning)
        public int DefaultStatusId { get; set; }

        public bool IsActive { get; set; }
    }
}
