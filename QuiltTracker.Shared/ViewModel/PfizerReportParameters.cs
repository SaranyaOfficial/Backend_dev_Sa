using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuiltTracker.Shared.ViewModel
{
    // QuiltTracker.Shared.ViewModel/PfizerReportParameters.cs (New)
    public class PfizerReportParameters : PagingParameters
    {


        // Filters 
        public List<int> CustomerGroupIds { get; set; } = new List<int>();
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public List<int> LocationIds { get; set; } = new List<int>(); // Filter for Location(s)
        public int? QuiltStatusId { get; set; } // Filter for Quilt Status (Cleaned, Repaired, Retired)
        public string? PartNumber { get; set; } // Filter for Quilt Type (Part Number)

        // For Sorting within the final dataset (not applied directly to database for complex aggregation)
        public string? SortByLocationColumn { get; set; }
        public bool SortLocationDescending { get; set; } = false; 

    }

}
