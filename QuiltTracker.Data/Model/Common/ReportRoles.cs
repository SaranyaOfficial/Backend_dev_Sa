using QuiltTracker.Data.Model.Inventory;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuiltTracker.Data.Model.Common
{
    public class ReportRoles
    {
        public int Id { get; set; }
        public int? ReportId { get; set; }
        public int RoleId { get; set; }
        public bool IsActive { get; set; }

        [ForeignKey("ReportId")]
        public virtual ReportType? ReportTypes { get; set; }
    }
}
