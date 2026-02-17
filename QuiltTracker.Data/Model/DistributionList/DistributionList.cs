using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuiltTracker.Data.Model
{
    public class DistributionList : BaseEntity
    {
        public string Name { get; set; }
        public int? OwnerId { get; set; }
        public int? EmailScenarioId { get; set; }
        public virtual EmailScenario? EmailScenario { get; set; }
        public virtual ApplicationIdentityUser? Owner { get; set; }
        public virtual ICollection<DistributionListMember> DistributionListMembers { get; set; } = new List<DistributionListMember>();
    }
}
