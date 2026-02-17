using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuiltTracker.Shared.ViewModel.DistributionList
{
    public class DistributionListViewModel
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public DateTime CreatedDate { get; set; }
        public int OwnerId { get; set; }
        public int EmailScenarioId { get; set; }
        public UserBaseViewModel? Owner { get; set; }
        public GenericViewModel? EmailScenario { get; set; }
        public List<DistributionListMemberViewModel>? DistributionListMembers { get; set; }
    }
}
