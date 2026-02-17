using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuiltTracker.Data.Model.Common
{
    public class QuiltAction
    {
        public int Id { get; set; }
        public string Action { get; set; }
        public bool IsActive { get; set; }
    }
}
