using System.ComponentModel.DataAnnotations.Schema;

namespace QuiltTracker.Data.Model.History
{
    public class QuiltMovementHistory
    {
        public int Id { get; set; }
        [ForeignKey("CustomerId")]
        public virtual Customer.Customer Customer { get; set; }
        [ForeignKey("LocationId")]
        public virtual Customer.Location Location { get; set; }
        [ForeignKey("QuiltTypeId")]
        public virtual QuiltType QuiltType { get; set; }
        public int OrderTypeId { get; set; }
        public int Onhand { get; set; }
        public int Inbound { get; set; }
        public int Outbound { get; set; }
        public DateTime Date { get; set; } 
        //public string OrderNumber { get; set; }
    }
}
