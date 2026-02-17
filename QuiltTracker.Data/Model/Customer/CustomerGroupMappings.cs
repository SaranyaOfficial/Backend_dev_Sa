using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuiltTracker.Data.Model.Customer
{
    public class CustomerGroupMappings
    {
        [Key]
        public int Id { get; set; }
        public int CustomerId { get; set; }
        [ForeignKey("CustomerId")]
        public virtual Customer? Customer { get; set; }
        public int CustGroupId { get; set; }
        [ForeignKey("CustGroupId")]
        public virtual CustGroup? CustGroup { get; set; }
    }
}
