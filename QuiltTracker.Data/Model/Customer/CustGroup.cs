using System.ComponentModel.DataAnnotations.Schema;

namespace QuiltTracker.Data.Model.Customer
{
    public class CustGroup
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string CustomerNumber { get; set; }
        public string? PhoneNumber { get; set; }
        public virtual City? City { get; set; }
        public int? CountryId { get; set; }
        [ForeignKey("CountryId")]
        public virtual Country? Country { get; set; }
        public bool SpecialCustomer { get; set; }
        public int? CustNum { get; set; }
        public int? CustomerTypeId { get; set; }
        [ForeignKey("CustomerTypeId")]
        public virtual CustomerType? CustomerType { get; set; }
        public int EOL { get; set; }
        public string Message { get; set; }
        public bool IsFreightForwarder { get; set; }
        public bool IsCustom { get; set; } = false;
        public bool isDeleted { get; set; } = false;
        public bool Active { get; set; } = true;
        public bool IsProtectedShipment { get; set; }

    }
}
