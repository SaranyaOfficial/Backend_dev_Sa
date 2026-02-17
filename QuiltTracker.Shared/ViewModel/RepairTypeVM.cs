using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuiltTracker.Shared.ViewModel
{
    public class RepairTypeVM
    {
        public int RepairTypeId { get; set; }
        public string RepairTypeName { get; set; }

        public int DefaultStatusId { get; set; }

        public bool IsActive { get; set; }
    }
}
