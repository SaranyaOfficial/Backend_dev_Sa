using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuiltTracker.Data.Model
{
    public class QuiltDefinition:BaseEntity
    {
        public string Description { get; set; }
        public string Type { get; set; }
        public string? PartNumber { get; set; }
        public int? MaxPallet { get; set; }
    }
}
