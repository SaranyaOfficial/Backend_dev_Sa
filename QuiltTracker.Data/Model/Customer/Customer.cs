using QuiltTracker.Data.Model.Order;
using QuiltTracker.Data.Model.User;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using Order = QuiltTracker.Data.Model.Order;

namespace QuiltTracker.Data.Model.Customer
{
    public class Customer : BaseEntity
    {
        public string CustomerNumber { get; set; }
        public string Name { get; set; }
        public string? PhoneNumber { get; set; }
        public string CustomerId { get; set; }
        public int? CountryId { get; set; }
        [ForeignKey("CountryId")]
        public virtual Country? Country { get; set; }
        public virtual City? City { get; set; }
        public virtual Company? Company { get; set; }
        public virtual CustomerGroup? CustomerGroup { get; set; }
        // Navigation Properties
        public virtual ICollection<Order.Order>? Orders { get; set; }  
       // public virtual ThirdPartyBilling? ThirdPartyBillingDetails { get; set; }
        public virtual ICollection<Carrier>? Carriers { get; set; }
        public virtual ICollection<UserMappings>? UserMappings { get; set; }
        public bool SpecialCustomer { get; set; }
        public int EOL { get;set; }
        public bool AllowReverse { get; set; }
        public string Message { get; set; }
        //public int CompanyId { get; set; }
        public string GroupCode {  get; set; }
        public bool IsEpicoreIntegrated { get; set; }
        public Int64? SysRevID { get; set; }
        public int? CustNum { get; set; }
        public int? CustomerTypeId { get; set; }
        [ForeignKey("CustomerTypeId")]
        public virtual CustomerType? CustomerType { get; set; }
        public int? CustGroupId { get; set; }
        [ForeignKey("CustGroupId")]
        public virtual CustGroup? CustGroup { get; set; }
        public bool IsFreightForwarder { get; set; }
        public bool IsProtectedShipment { get; set; }
    }
}
