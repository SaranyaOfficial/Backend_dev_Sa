
using Microsoft.EntityFrameworkCore;
using QuiltTracker.Data.Model.Inventory;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuiltTracker.Data.Model
{
    [Index(nameof(SerialNumber))]
    public class Quilt : BaseEntity
    {
        public string SerialNumber { get; set; }
        public int? QuiltTypeId { get; set; }
        public virtual QuiltType? QuiltType { get; set; }
        [ForeignKey("QuiltStatusId")]
        public virtual QuiltStatus? QuiltStatus { get; set; }
        public int? QuiltStatusId { get; set; }
        public int? PalletId { get; set; }
        public bool? AssignedToCustomer { get; set; }
        // Navigation properties
        public virtual Pallet? Pallet { get; set; }
        [ForeignKey("QuiltSeriesId")]
        public virtual QuiltSeries? QuiltSeries { get; set; }
        public string? Notes { get; set; }
        public bool IsPrivate { get; set; }
        public int? CustomerId { get; set; }
        [ForeignKey("CustomerId")]
        public virtual Customer.Customer? Customer { get; set; }
        public DateTime? AssignedDate { get; set; }
        public int Inspection { get; set; } = 0;
        public int Cleaning { get; set; } = 0;
        public int Repairing { get; set; } = 0;
        public int Damaged { get; set; } = 0;
        public int ProtectedCount { get; set; } = 0;
        public bool IsConsigned { get; set; }
        public bool IsUsed { get; set; }
        public int Counter { get; set; } = 0;
        public int? TransferOrderId { get; set; }
        public int? LocationId { get; set; }
        [ForeignKey("LocationId")]
        public virtual Customer.Location? Location { get; set; }
        public int? MfgLocationId { get; set; }
        [ForeignKey("MfgLocationId")]
        public virtual Customer.Location? MfgLocation { get; set; }
        public int? RetiredStatusId { get; set; }
        [ForeignKey("RetiredStatusId")]
        public virtual QuiltStatus? RetiredStatus { get; set; }
    }
}
