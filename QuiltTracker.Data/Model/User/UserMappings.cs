using QuiltTracker.Data.Model.Customer;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuiltTracker.Data.Model.User
{
    public class UserMappings
    {
        [Key]
        public int Id { get; set; }
        public int UserId { get; set; }
        [ForeignKey("UserId")]
        public virtual ApplicationIdentityUser User { get; set; }
        public int? CustomerId { get; set; }
        [ForeignKey("CustomerId")]
        public virtual Customer.Customer? Customer { get; set; }
        public int? LocationId { get; set; }
        [ForeignKey("LocationId")]
        public virtual Location? Location { get; set; }
        public int? RegionId { get; set; }
        [ForeignKey("RegionId")]
        public virtual Company? Company { get; set; }
        public int? CustGroupId { get; set; }
        [ForeignKey("CustGroupId")]
        public virtual CustGroup? CustGroup { get; set; }
    }
}
