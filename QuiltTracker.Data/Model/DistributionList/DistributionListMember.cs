using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuiltTracker.Data.Model
{
    public class DistributionListMember : BaseEntity
    {
        public int DistributionListId { get; set; }
        public virtual DistributionList DistributionList { get; set; }
        public int? GroupMemberId { get; set; }
        public virtual ApplicationIdentityUser? GroupMember { get; set; }
    }
}
