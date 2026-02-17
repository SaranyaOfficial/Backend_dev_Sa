using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuiltTracker.Shared.ViewModel
{
    public class RepairSummaryLocationViewModel
    {
        public string? LocationName { get; set; }

        public int Returned { get; set; }
        public int Cleaned { get; set; }
        public int Repaired { get; set; }
        public int Retired { get; set; }

        public List<RepairSummaryPartViewModel> Parts { get; set; } = new();
    }

}
