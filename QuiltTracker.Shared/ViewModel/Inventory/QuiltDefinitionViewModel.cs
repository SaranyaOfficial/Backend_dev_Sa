using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuiltTracker.Shared.ViewModel.Inventory
{
    public class QuiltDefinitionViewModel
    {
        public int Id { get; set; }
        public string? Description { get; set; }
        public string? Type { get; set; }
        public string? PartNumber { get; set; }
        public int? MaxPallet { get; set; }
    }
}
