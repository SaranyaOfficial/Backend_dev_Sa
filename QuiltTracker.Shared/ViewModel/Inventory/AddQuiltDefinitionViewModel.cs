using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuiltTracker.Shared.ViewModel.Inventory
{
    public class AddQuiltDefinitionViewModel
    {
        public int Id { get; set; }
        
        [Required]
        public string Description { get; set; }
        
        [Required]
        public string Type { get; set; }
        public string? PartNumber { get; set; }
        public int? MaxPallet { get; set; }
    }
}
