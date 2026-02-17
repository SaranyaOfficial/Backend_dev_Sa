using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuiltTracker.Shared.ViewModel.DistributionList
{
    public class AddDistributionListMemberViewModel
    {
        [Required]
        public int GroupMemberId { get; set; }
    }
}
