using QuiltTracker.Data.Model.Customer;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuiltTracker.Data.Model
{
    public class LogInHistory : BaseEntity
    {
        public int UserId { get; set; }
        [ForeignKey("UserId")]
        public virtual ApplicationIdentityUser? User { get; set; }
        public string Token { get; set; }
        public DateTime? Login { get; set; }
        public DateTime? LastUsedTime { get; set; }
        public int LoginSourceId { get; set; }
        public bool IsShipped { get; set; }
        public bool IsReceived { get; set; }
        public virtual ICollection<LoginActivityDetail>? LoginActivityDetails { get; set; }
    }

    public class LoginActivityDetail : BaseEntity 
    {
        [ForeignKey("LogInHistoryId")]
        public virtual LogInHistory? LogInHistory { get; set; }
        public int? LogInHistoryId { get; set; }
        public virtual Order.Order? Order { get; set; }
        public int ShipmentId { get; set; }
        public int ShippedCount { get; set; }
        public int ReceivedCount { get; set; }
    }
}
