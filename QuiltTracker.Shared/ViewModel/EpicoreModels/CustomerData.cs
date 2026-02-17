using System.Text.Json.Serialization;

namespace QuiltTracker.Shared.ViewModel.EpicoreModels
{
    public class CustomerParentData
    { 
        [JsonPropertyName("value")]
        public List<CustomerData> Value { get; set; }
    }
    public class CustomerData
    {
        [JsonPropertyName("Customer_Company")]
        public string Customer_Company { get; set; }
        [JsonPropertyName("Customer_CustID")]
        public string Customer_CustId { get; set; }
        [JsonPropertyName("Customer_CustNum")]
        public int Customer_CustNum { get; set; }
        [JsonPropertyName("Customer_Name")]
        public string Customer_Name { get; set; }
        [JsonPropertyName("Customer_City")]
        public string Customer_City { get; set; }
        [JsonPropertyName("Customer_State")]
        public string Customer_State { get; set; }
        [JsonPropertyName("Customer_Country")]
        public string Customer_Country { get; set; }
        [JsonPropertyName("Customer_GroupCode")]
        public string Customer_GroupCode { get; set; }
        [JsonPropertyName("Customer_PhoneNum")]
        public string Customer_PhoneNum { get; set; }
        [JsonPropertyName("Customer_CheckBox01")]
        public bool Customer_CheckBox01 { get; set; }
        [JsonPropertyName("Customer_FreightForwarder_c")]
        public bool Customer_FreightForwarder_c { get; set; }
        [JsonPropertyName("Customer_SysRevID")]
        public Int64 Customer_SysRevID { get; set; }
    }
}
