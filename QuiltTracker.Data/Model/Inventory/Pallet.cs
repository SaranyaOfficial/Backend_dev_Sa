using Microsoft.EntityFrameworkCore;
using QuiltTracker.Data.Model.Inventory;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuiltTracker.Data.Model
{
    [Index(nameof(SerialNumber))]
    public class Pallet : BaseEntity
    {
        public string SerialNumber { get; set; }
        public string? Description { get; set; }
        [ForeignKey("PalletStatusId")]
        public virtual PalletStatus? PalletStatus { get; set; }
        public int? PalletStatusId { get; set; }
        public int TotalQuilts { get; set; }
        public bool? AssignedToCustomer { get; set; }
        public bool? CreatedByCompany { get; set; }
        public bool? IsMockPallet { get; set; }

        // Navigation properties
        public virtual ICollection<Quilt>? Quilts { get; set; }
    }
}