using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuiltTracker.Shared.ViewModel.Inventory
{
    // QuiltTracker.Shared.ViewModel.Inventory/PfizerReportQuiltTypeDetailViewModel.cs (New)
    public class PfizerReportQuiltTypeDetailViewModel
    {
        // Part Number / Quilt Type Level (Second Level in Hierarchy)
        public string PartNumber { get; set; }
        public int TotalReturned { get; set; }
        public int CleanedTotal { get; set; }
        public int RepairedTotal { get; set; }
        public int RetiredTotal { get; set; }

        // Aggregated strings from the logic: Repair type and disposal reason counts
        public string AggregatedRepairTypes { get; set; }
        public string AggregatedDisposalReasons { get; set; }
    }
}
