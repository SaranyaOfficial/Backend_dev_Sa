using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuiltTracker.Shared.ViewModel
{
    public class RepairSummaryReportLocationViewModel
    {
        public string LocationName { get; set; }
        public int TotalReturned { get; set; }
        public int CleanedTotal { get; set; }
        public int RepairedTotal { get; set; }
        public int RetiredTotal { get; set; }
        public List<RepairSummaryReportQuiltTypeDetailViewModel> QuiltTypeDetails { get; set; }
    }

}
