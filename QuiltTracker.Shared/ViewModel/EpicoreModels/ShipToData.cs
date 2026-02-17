using System.Text.Json.Serialization;

namespace QuiltTracker.Shared.ViewModel.EpicoreModels
{
    public class ShipToParentData
    { 
        [JsonPropertyName("value")]
        public List<ShipToData> Value { get; set; }
    }
    public class ShipToData
    {
        [JsonPropertyName("ShipTo_Company")]
        public string ShipTo_Company { get; set; }
        [JsonPropertyName("ShipTo_CustNum")]
        public int ShipTo_CustNum { get; set; }
        [JsonPropertyName("ShipTo_ShipToNum")]
        public string ShipTo_ShipToNum { get; set; }
        [JsonPropertyName("ShipTo_Name")]
        public string ShipTo_Name { get; set; }
        [JsonPropertyName("ShipTo_Address1")]
        public string ShipTo_Address1 { get; set; }
        [JsonPropertyName("ShipTo_Address2")]
        public string ShipTo_Address2 { get; set; }
        [JsonPropertyName("ShipTo_Address3")]
        public string ShipTo_Address3 { get; set; }
        [JsonPropertyName("ShipTo_City")]
        public string ShipTo_City { get; set; }
        [JsonPropertyName("ShipTo_State")]
        public string ShipTo_State { get; set; }
        [JsonPropertyName("ShipTo_ZIP")]
        public string ShipTo_ZIP { get; set; }
        [JsonPropertyName("ShipTo_Country")]
        public string ShipTo_Country { get; set; }
        [JsonPropertyName("ShipTo_PhoneNum")]
        public string ShipTo_PhoneNum { get; set; }
        [JsonPropertyName("ShipTo_Consignment_c")]
        public bool ShipTo_Consignment_c { get; set; }
        [JsonPropertyName("ShipTo_SysRevID")]
        public Int64 ShipTo_SysRevID { get; set; }
        [JsonPropertyName("Customer_FreightForwarder_c")]
        public bool Customer_FreightForwarder_c { get; set; }
        [JsonPropertyName("ShipTo_NotUsedQT_c")]
        public bool ShipTo_NotUsedQT_c { get; set; }

    }

}
