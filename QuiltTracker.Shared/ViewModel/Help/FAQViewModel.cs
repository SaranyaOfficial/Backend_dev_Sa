using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuiltTracker.Shared.ViewModel.Help
{
    public class FAQViewModel
    {
        public int Id { get; set; }
        public int ApplicationId { get; set; }
        public string Question { get; set; }
        public string Answer { get; set; }
    }
}
