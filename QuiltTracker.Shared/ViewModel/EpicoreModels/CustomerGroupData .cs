using System.Text.Json.Serialization;

namespace QuiltTracker.Shared.ViewModel.EpicoreModels
{
    public class CustomerGroupParentData
    { 
        [JsonPropertyName("value")]
        public List<CustomerGroupData> Value { get; set; }
    }
    public class CustomerGroupData
    {
        [JsonPropertyName("CustGrup_Company")]
        public string CustGrup_Company { get; set; }
        [JsonPropertyName("CustGrup_GroupCode")]
        public string CustGrup_GroupCode { get; set; }
        [JsonPropertyName("CustGrup_GroupDesc")]
        public string CustGrup_GroupDesc { get; set; }
        [JsonPropertyName("CustGrup_SysRevID")]
        public Int64 CustGrup_SysRevID { get; set; }

    }

}
