using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using QuiltTracker.Data.Model.Common;

namespace QuiltTracker.Data.Model.Repair
{
    [Table("QuiltRepairType")]
    public class QuiltRepairType
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int QuiltId { get; set; }

        [Required]
        public int RepairTypeId { get; set; }

        [Required]
        public DateTime CreatedDate { get; set; }

        public DateTime? UpdatedDate { get; set; }

        // Navigation
        [ForeignKey("QuiltId")]
        public virtual Quilt Quilt { get; set; }  // 👈 now matches your model

        [ForeignKey("RepairTypeId")]
        public virtual RepairType RepairType { get; set; }
    }
}
