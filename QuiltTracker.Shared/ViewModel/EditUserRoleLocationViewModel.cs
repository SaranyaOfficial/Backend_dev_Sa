using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuiltTracker.Shared.ViewModel
{
    public class EditUserRoleLocationViewModel
    {
        [Required]

        public int UserId { get; set; }

        [Required]

        public int RoleId { get; set; }
        public int? CustomerId { get; set; }

        public int? LocationId { get; set; }

        public int? CustGroupId { get; set; }
        public int[] CustomerIds { get; set; } = Array.Empty<int>();
    }
}

