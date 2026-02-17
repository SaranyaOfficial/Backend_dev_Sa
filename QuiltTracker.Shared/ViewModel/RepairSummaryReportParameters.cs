using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using QuiltTracker.Shared.ViewModel;

namespace QuiltTracker.Shared.ViewModel
{
    public class RepairSummaryReportParameters : PagingParameters
    {
        public List<int> CustomerGroupIds { get; set; } = new();
        public string? SortByColumn { get; set; }
        public bool SortDescendingOrder { get; set; }

        // NEW: Filters
        public int? CustomerId { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }

    }
}
