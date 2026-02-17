using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuiltTracker.Shared.Dto.Reports
{
    public class RepairSummaryWithQuiltsSqlRow
    {
        public string? LocationName { get; set; }
        public int QuiltId { get; set; }
        public DateTime? ReceiveDate { get; set; }
        public string? SerialNumber { get; set; }
        public string? PartNumber { get; set; }

        public int TotalReturned { get; set; }
        public int Cleaned { get; set; }
        public int Repaired { get; set; }
        public int Retired { get; set; }

        public string? RepairTypeDescriptions { get; set; }
        public string? RetiredTypeDescriptions { get; set; }
    }
}

