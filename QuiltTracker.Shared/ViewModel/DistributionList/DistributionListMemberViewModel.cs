using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuiltTracker.Shared.ViewModel.DistributionList
{
    public class DistributionListMemberViewModel
    {
        //public int Id { get; set; }
        public int GroupMemberId { get; set; }
        public UserBaseViewModel? GroupMember { get; set; }
    }
}
