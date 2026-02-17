using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuiltTracker.Shared.ViewModel.Dashboard
{
    public class InventoryGraphRequestModel: DashboardGraphRequestModel
    {
        public int QuiltSize { get; set; }
    }
}
