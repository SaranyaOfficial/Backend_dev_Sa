using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuiltTracker.Shared.ViewModel
{
    public class RepairSummaryReportResponseModel
    {
        public int TotalReturned { get; set; }
        public int TotalCleaned { get; set; }
        public int TotalRepaired { get; set; }
        public int TotalRetired { get; set; }
        public List<RepairSummaryReportLocationViewModel> ReportDetails { get; set; }
        public PagingParameterValues PagingParameters { get; set; }
    }

}
