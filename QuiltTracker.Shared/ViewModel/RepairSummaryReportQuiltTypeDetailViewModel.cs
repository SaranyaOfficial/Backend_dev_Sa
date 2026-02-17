using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuiltTracker.Shared.ViewModel
{
    public class RepairSummaryReportQuiltTypeDetailViewModel
    {
        public string PartNumber { get; set; }
        public int TotalReturned { get; set; }
        public int CleanedTotal { get; set; }
        public int RepairedTotal { get; set; }
        public int RetiredTotal { get; set; }

        // Changed from string to list of strings
        public List<string> AggregatedRepairTypes { get; set; } = new();
        public List<string> AggregatedDisposalReasons { get; set; } = new();

        public int CustomerId { get; set; }
        public DateTime? ReceivedDate { get; set; }
    }
}
