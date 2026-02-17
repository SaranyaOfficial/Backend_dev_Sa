using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuiltTracker.Data.Model.Repair
{
    [Table("PalletRepairType")]
    public class PalletRepairType
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int PalletId { get; set; } // Changed from QuiltId to PalletId to match ForeignKey

        [Required]
        public int RepairTypeId { get; set; }

        [Required]
        public DateTime CreatedDate { get; set; }

        public DateTime? UpdatedDate { get; set; }

        [ForeignKey("PalletId")]
        public virtual Pallet Pallet { get; set; }

        [ForeignKey("RepairTypeId")]
        public virtual RepairType RepairType { get; set; }
    }
}