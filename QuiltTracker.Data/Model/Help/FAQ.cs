using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuiltTracker.Data.Model
{
    public class FAQ:BaseEntity
    {        
        public int ApplicationId { get; set; }
        public string Question { get; set; }
        public string Answer { get; set; }
    }
}
