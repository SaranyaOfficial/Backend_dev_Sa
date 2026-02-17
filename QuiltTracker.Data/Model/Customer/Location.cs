using System.ComponentModel.DataAnnotations.Schema;

namespace QuiltTracker.Data.Model.Customer
{
    public class Location : BaseEntity
    {

        public string Name { get; set; }
        public string? NickName { get; set; }
        public int? LocationTypeId { get; set; }
        [ForeignKey("LocationTypeId")]
        public virtual LocationType? LocationType { get; set; }
        public string Address { get; set; }
        public string Address2 { get; set; }
        public string Address3 { get; set; }
        public string City { get; set; }
        public int? StateId { get; set; }
        [ForeignKey("StateId")]
        public virtual State? State { get; set; }
        public int? CountryId { get; set; }
        [ForeignKey("CountryId")]
        public virtual Country? Country { get; set; }
        public string Zip { get; set; }
        public string? PhoneNumber { get; set; }
        public int? CustomerId { get; set; }
        [ForeignKey("CustomerId")]
        public virtual Customer? Customer { get; set; }
        public string? LocationPartyName { get; set; }
        public string? LocationPartyPhoneNumber { get; set; }
        public decimal? Longitude { get; set; }
        public decimal? Latitude { get; set; }
        public int? LeasedInventoryScanned { get; set; }
        public int? PurchasedInventoryScanned { get; set; }
        public string ShipToNum { get; set; }
        public bool IsEpicoreIntegrated { get; set; }
        public Int64? SysRevID { get; set; }
        public int? RegionId { get; set; }
        [ForeignKey("RegionId")]
        public virtual Company? Company { get; set; }
        public bool IsConsigned { get; set; }
        public bool IsFreightForwarder { get; set; } = false;
        public bool NotUsedQT { get; set; } = false;

    }
}
