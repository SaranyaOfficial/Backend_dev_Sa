using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuiltTracker.Shared.ViewModel.Inventory
{
    // QuiltTracker.Shared.ViewModel.Inventory/PfizerReportLocationViewModel.cs (New)
    public class PfizerReportLocationViewModel
    {
        // Location Level (First Level in Hierarchy)
        public string LocationName { get; set; }
        public int TotalReturned { get; set; } // Sum of all below Part Numbers for this location
        public int CleanedTotal { get; set; }
        public int RepairedTotal { get; set; }
        public int RetiredTotal { get; set; }

        public List<PfizerReportQuiltTypeDetailViewModel> QuiltTypeDetails { get; set; } = new List<PfizerReportQuiltTypeDetailViewModel>();
    }
}
