using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuiltTracker.Shared.ViewModel.Inventory
{
    public class UpdateQuiltStatusModel
    {
        public int[] QuiltIds { get; set; }
        public int QuiltStatusId { get; set; }
        public int RetiredStatusId { get; set; }

        public List<int> QuiltRepairTypes { get; set; } = new();
    }
}
