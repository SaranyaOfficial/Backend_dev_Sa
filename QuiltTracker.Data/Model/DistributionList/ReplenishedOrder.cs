using QuiltTracker.Data.Model.Customer;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuiltTracker.Data.Model
{
    public class ReplenishedOrder
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        [ForeignKey("UserId")]
        public virtual ApplicationIdentityUser? User { get; set; }
        public int ThresholdId { get; set; }
        [ForeignKey("ThresholdId")]
        public virtual LocationThreshold? LocationThreshold { get; set; }
        public DateTime CreatedDate { get; set; }
        public bool IsAccepted { get; set; }
        public bool IsProcessed { get; set; }
    }
}
