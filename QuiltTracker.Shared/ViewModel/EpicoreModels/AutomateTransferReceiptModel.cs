using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace QuiltTracker.Shared.ViewModel.EpicoreModels
{
    public class AutomateTransferReceiptModel
    {
        [JsonPropertyName("Company")]
        public string Company { get; set; }
        [JsonPropertyName("PackNum")]
        public int PackNum { get; set; }
    }
}
