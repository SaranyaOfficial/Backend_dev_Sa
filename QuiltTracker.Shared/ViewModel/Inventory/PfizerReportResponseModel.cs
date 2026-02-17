using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuiltTracker.Shared.ViewModel.Inventory
{
    // QuiltTracker.Shared.ViewModel.Inventory/PfizerReportResponseModel.cs (New)
    // This structure aligns with the required response format (Total counts + Results array with details).
    public class PfizerReportResponseModel
    {
        // Top Level Summary for the client-side Grand Total row
        public int TotalReturned { get; set; }
        public int TotalCleaned { get; set; }
        public int TotalRepaired { get; set; }
        public int TotalRetired { get; set; }

        // Results in the hierarchical format (Location -> Part Number)
        public List<PfizerReportLocationViewModel> ReportDetails { get; set; } = new List<PfizerReportLocationViewModel>();

        // Paging metadata (although typically done at a single-tier level, including for structure alignment)
        public PagingParameterValues PagingParameters { get; set; }
    }
}
