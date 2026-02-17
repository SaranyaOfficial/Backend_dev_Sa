using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using QuiltTracker.Data.Model.Common;  // 👈 QuiltHistory is here

namespace QuiltTracker.Data.Model.Repair
{
    [Table("QuiltRepairTypeHistory")]
    public class QuiltRepairTypeHistory
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int QuiltHistoryId { get; set; }

        [Required]
        public int RepairTypeId { get; set; }

        [Required]
        public DateTime CreatedDate { get; set; }

        public DateTime? UpdatedDate { get; set; }

        // Navigation
        [ForeignKey(nameof(QuiltHistoryId))]
        public virtual QuiltHistory QuiltHistory { get; set; }

        [ForeignKey(nameof(RepairTypeId))]
        public virtual RepairType RepairType { get; set; }
    }
}
