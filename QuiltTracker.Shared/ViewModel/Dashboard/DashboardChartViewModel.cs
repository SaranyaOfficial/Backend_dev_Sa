using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuiltTracker.Shared.ViewModel.Dashboard
{
    public class DashboardChartViewModel
    {
        public List<string> Labels { get; set; }
        public List<int> Series { get; set; }
        public int TotalCount { get; set; }
    }
}
