using QuiltTracker.Data.Model.Inventory;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuiltTracker.Data.Model
{
    public class QuiltType
    {
        public int Id { get; set; }        
        [Required]
        public string Type { get; set; }
        public int? MasterQuiltTypeId { get; set; }
        [ForeignKey("MasterQuiltTypeId")]
        public virtual MasterQuiltType? MasterQuiltType { get; set; }
    }
}
