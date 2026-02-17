using System.ComponentModel.DataAnnotations;

namespace QuiltTracker.Data.Model.Inventory
{
    public class MasterQuiltType
    {
        public int Id { get; set; }
        [Required]
        public string Type { get; set; }
    }
}
