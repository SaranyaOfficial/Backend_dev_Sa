using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuiltTracker.Shared.ViewModel.Inventory
{
    public class QuiltPalletFilterParameters
    {
        public string[] SerialNumbers { get; set; }
        public bool individualQuiltsOnly { get; set; } = false;
        public bool customerDetailsRequired { get; set; } = false;
        public bool individualQuiltPallets { get; set; } = false;
    }
}
