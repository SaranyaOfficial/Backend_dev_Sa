using System.ComponentModel.DataAnnotations.Schema;

namespace QuiltTracker.Data.Model.Shipment
{
    public class Shipment : BaseEntity
    {
        [ForeignKey("OrderId")]
        public virtual Order.Order? Order { get; set; }
        public virtual int ShipmentTypeId { get; set; }
        [ForeignKey("ShipmentTypeId")]
        public virtual ShipmentType ShipmentType { get; set; }
        [ForeignKey("SourceLocationId")]
        public virtual int SourceId { get; set; }
        [ForeignKey("DestinationLocationId")]
        public virtual int DestinationId { get; set; }
        public virtual int ShipmentETAId { get; set; }
        [ForeignKey("ShipmentETAId")]
        public virtual ShipmentETA ShipmentETA { get; set; }
        public int? CarrierId { get; set; }
        //[ForeignKey("CarrierId")]
        public virtual Customer.Carrier Carrier { get; set; }
        public int CustomerId { get; set; }
        public string? AdditionalNotes { get; set; }
        public string? PRONumber { get; set; }
        public string? ShipmentNumber { get; set; }
        public string? AirWayBillNo { get; set; }
        public virtual ICollection<ShipmentDetail>? ShipmentDetails { get; set; }
        public bool IsAutoShipment { get; set; } = false;
        public DateTime? ShippingDate { get; set; }
    }

    public class ShipmentDetail
    {
        public int Id { get; set; }
        public int ShipmentId { get; set; }
        public int QuiltId { get; set; }
        [ForeignKey("QuiltId")]
        public virtual Quilt Quilt { get; set; }
        [ForeignKey("QuiltStatusId")]
        public virtual int QuiltStatusId { get; set; }
        public DateTime? ShipDate { get; set; }
        public DateTime? ReceiveDate { get; set; }

    }
}
