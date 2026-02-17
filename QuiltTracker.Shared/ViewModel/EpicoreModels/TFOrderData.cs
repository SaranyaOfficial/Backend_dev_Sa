using System.Text.Json.Serialization;

namespace QuiltTracker.Shared.ViewModel.EpicoreModels
{
    public class TFOrderParentData
    {
        [JsonPropertyName("value")]
        public List<TFOrderData> Value { get; set; }
    }
    public class TFOrderData
    {
        [JsonPropertyName("TFOrdHed_TFOrdNum")]
        public string TFOrdHed_TFOrdNum { get; set; }
        [JsonPropertyName("TFOrdHed_Company")]
        public string TFOrdHed_Company { get; set; }
        [JsonPropertyName("TFOrdHed_CustNum_c")]
        public int TFOrdHed_CustNum_c { get; set; }
        [JsonPropertyName("TFOrdHed_OpenOrder")]
        public bool TFOrdHed_OpenOrder { get; set; }
        [JsonPropertyName("TFOrdHed_OrderDate")]
        public DateTime? TFOrdHed_OrderDate { get; set; }
        [JsonPropertyName("TFOrdHed_PO_c")]
        public string TFOrdHed_PO_c { get; set; }
        [JsonPropertyName("TFOrdHed_ShipViaCode")]
        public string TFOrdHed_ShipViaCode { get; set; }
        [JsonPropertyName("TFOrdDtl_RequestDate")]
        public DateTime? TFOrdDtl_RequestDate { get; set; }
        [JsonPropertyName("TFOrdHed_ShipToNum_c")]
        public string TFOrdHed_ShipToNum_c { get; set; }
        [JsonPropertyName("TFOrdDtl_OpenLine")]
        public bool TFOrdDtl_OpenLine { get; set; }
        [JsonPropertyName("TFOrdDtl_PartNum")]
        public string TFOrdDtl_PartNum { get; set; }
        [JsonPropertyName("TFOrdDtl_OurStockQty")]
        public decimal? TFOrdDtl_OurStockQty { get; set; }
        [JsonPropertyName("TFOrdDtl_OurStockShippedQty")]
        public decimal? TFOrdDtl_OurStockShippedQty { get; set; }
        [JsonPropertyName("TFOrdDtl_SysRevID")]
        public Int64 TFOrdDtl_SysRevID { get; set; }
        [JsonPropertyName("TFOrdDtl_TFOrdLine")]
        public int TFOrdDtl_TFOrdLine { get; set; }
        [JsonPropertyName("TFShipDtl_PackNum")]
        public int? TFShipDtl_PackNum { get; set; }

    }
}
