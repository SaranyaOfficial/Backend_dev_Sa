using System.Text.Json.Serialization;

namespace QuiltTracker.Shared.ViewModel.EpicoreModels
{
    public class AddSaleOrder
    {
        [JsonPropertyName("OpenOrder")]
        public bool OpenOrder { get; set; }
        [JsonPropertyName("VoidOrder")]
        public bool VoidOrder { get; set; }
        [JsonPropertyName("Company")]
        public string Company { get; set; }
        [JsonPropertyName("CustNum")]
        public int CustNum { get; set; }
        [JsonPropertyName("PONum")]
        public string PONum { get; set; }
        [JsonPropertyName("ShipToNum")]
        public string ShipToNum { get; set; }
        [JsonPropertyName("ShipViaCode")]
        public string ShipViaCode {  get; set; }
        [JsonPropertyName("RequestDate")]
        public string RequestDate { get; set; }
        [JsonPropertyName("OrderDate")]
        public string OrderDate { get; set; }
        [JsonPropertyName("NeedByDate")]
        public string NeedByDate { get; set; }
        [JsonPropertyName("InvoiceComment")]
        public string InvoiceComment { get; set; }
        [JsonPropertyName("QuiltTrackerOrder_c")]
        public string QuiltTrackerOrder_c { get; set; }
        [JsonPropertyName("OrderDtls")]
        public Orderdtl[] OrderDtls { get; set; }
    }

    public class Orderdtl
    {
        [JsonPropertyName("VoidLine")]
        public bool VoidLine { get; set; }
        [JsonPropertyName("OpenLine")]
        public bool OpenLine { get; set; }
        [JsonPropertyName("Company")]
        public string Company { get; set; }
        [JsonPropertyName("OrderNum")]
        public int OrderNum { get; set; }
        [JsonPropertyName("OrderLine")]
        public int OrderLine { get; set; }
        [JsonPropertyName("PartNum")]
        public string PartNum { get; set; }
        [JsonPropertyName("OrderQty")]
        public int OrderQty { get; set; }
        [JsonPropertyName("SellingQuantity")]
        public int SellingQuantity { get; set; }
    }

    public class SaleOrderResponse
    {
        [JsonPropertyName("Company")]
        public string Company { get; set; }
        [JsonPropertyName("OrderNum")]
        public int OrderNum { get; set; }
    }

    public class ConfirmSaleOrderResponse
    {
        [JsonPropertyName("Company")]
        public string Company { get; set; }
        [JsonPropertyName("OrderNum")]
        public int OrderNum { get; set; }
        [JsonPropertyName("ReadyToCalc")]
        public bool ReadyToCalc { get; set; }
    }

}
