using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuiltTracker.Shared.ViewModel
{
    public class LoginViewModel
    {
        public string EmailId { get; set; }
        public string Password { get; set; }
        public int LoginSourceId { get; set; }
    }
}
