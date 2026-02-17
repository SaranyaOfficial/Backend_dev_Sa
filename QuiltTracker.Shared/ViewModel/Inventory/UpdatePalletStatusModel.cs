using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuiltTracker.Shared.ViewModel.Inventory
{
    public class UpdatePalletStatusModel
    {
        public int[] PalletIds { get; set; }
        public int PalletStatusId { get; set; }
        public int RetiredStatusId { get; set; }

        public List<int> QuiltRepairTypes { get; set; } = new();
    }
}
