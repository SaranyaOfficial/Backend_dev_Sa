using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuiltTracker.Shared.ViewModel.Inventory
{
    public class AddQuiltConstructionViewModel
    {
        public int Id { get; set; }

        [Required]
        public string Construction { get; set; }
        
        [Required]
        public string Type { get; set; }
    }
}
