using System.Text.Json.Serialization;

namespace QuiltTracker.Shared.ViewModel.EpicoreModels
{
    public class OrderParentData
    {
        [JsonPropertyName("value")]
        public List<OrderData> Value { get; set; }
    }
    public class OrderData
    {
        [JsonPropertyName("OrderHed_OrderNum")]
        public int OrderHed_OrderNum { get; set; }
        [JsonPropertyName("OrderHed_Company")]
        public string OrderHed_Company { get; set; }
        [JsonPropertyName("OrderHed_CustNum")]
        public int OrderHed_CustNum { get; set; }
        [JsonPropertyName("OrderHed_OpenOrder")]
        public bool OrderHed_OpenOrder { get; set; }
        [JsonPropertyName("OrderHed_OrderDate")]
        public DateTime? OrderHed_OrderDate { get; set; }
        [JsonPropertyName("OrderHed_PONum")]
        public string OrderHed_PONum { get; set; }
        [JsonPropertyName("OrderHed_RequestDate")]
        public DateTime? OrderHed_RequestDate { get; set; }
        [JsonPropertyName("OrderHed_ShipToCustNum")]
        public int OrderHed_ShipToCustNum { get; set; }
        [JsonPropertyName("OrderHed_ShipToNum")]
        public string OrderHed_ShipToNum { get; set; }
        [JsonPropertyName("OrderHed_ShipViaCode")]
        public string OrderHed_ShipViaCode { get; set; }
        [JsonPropertyName("OrderDtl_OpenLine")]
        public bool OrderDtl_OpenLine { get; set; }
        [JsonPropertyName("OrderDtl_PartNum")]
        public string OrderDtl_PartNum { get; set; }
        [JsonPropertyName("OrderDtl_OrderQty")]
        public decimal? OrderDtl_OrderQty { get; set; }
        [JsonPropertyName("Calculated_ShippedQty")]
        public decimal? Calculated_ShippedQty { get; set; }
        [JsonPropertyName("OrderHed_SysRevID")]
        public Int64 OrderHed_SysRevID { get; set; }
        [JsonPropertyName("OrderDtl_OrderLine")]
        public int OrderDtl_OrderLine { get; set; }

    }
}
