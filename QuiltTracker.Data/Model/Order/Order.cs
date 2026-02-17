using QuiltTracker.Data.Model.Customer;
using QuiltTracker.Data.Model.Inventory;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuiltTracker.Data.Model.Order
{
    public class Order : BaseEntity
    {
        public string OrderNumber { get; set; }
        public int? OrderTypeId { get; set; }
        public virtual OrderType? OrderType { get; set; }
        public DateTime OrderDate { get; set; }
        public int QuiltsOrdered { get; set; }
        public int TotalQuilts { get; set; }
        public int? OrderStatusId { get; set; }
        public virtual OrderStatus? OrderStatus { get; set; }
        public virtual Location? ShipTo { get; set; }
        public int CustomerId { get; set; }
        public string PONumber { get; set; }
        public int? ShipToCustNum { get; set; }
        public string ShipToNum { get; set; }
        public Int64? SysRevID { get; set; }
        public bool IsEpicoreIntegrated { get; set; }
        public string? ShipViaCode { get; set; }
        public int? SaleOrderCount { get; set; }
        public bool? IsSaleOrder { get; set; }
        public int? OrderNickNameId { get; set; }
        public virtual OrderNickName? OrderNickName { get; set; }
        public virtual Customer.Customer Customer { get; set; }
        public virtual ICollection<OrderInfo>? OrderInfo { get; set; }
        public virtual ThirdPartyBilling? ThirdPartyBillingDetails { get; set; }
        public virtual ICollection<QuiltMappings>? QuiltMappings { get; set; }
        
        public virtual ICollection<QuiltLocation>? QuiltLocations { get; set; }
        //public bool IsPrivate { get; set; }
    }

    public class OrderInfo
    {
        public int Id { get; set; }
        public int QuiltsAdded { get; set; }
        public int QuiltsRemaining { get; set; }
        public DateTime AddedOn { get; set; }
        public int OrderId { get; set; }
        public int? QuiltTypeId { get; set; }
        public int? PartNumberId { get; set; }
        public bool OpenLine { get; set; }
        public int? OrderLine { get; set; }
        public int? PackNum { get; set; }
        public bool IsReceiptDone { get; set; }
        // public virtual Order? Order { get; set; }
        public virtual QuiltType? QuiltType { get; set; }
        public virtual InventoryMappings? PartNumber { get; set; }
    }

    public class OrderInfoDetail : BaseEntity
    {
        public virtual int OrderInfoId { get; set; }
        [ForeignKey("OrderInfoId")]
        public virtual OrderInfo OrderInfo { get; set; }
        public int QuiltsAssigned { get; set; }
        public DateTime AssignedOn { get; set; }
    }
}
