using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuiltTracker.Data.Model
{
    public class CompanyLocation : BaseEntity
    {
        public string Name { get; set; }
        public string Address { get; set; }
        public string City { get; set; }
        public int StateId { get; set; }
        public virtual State State { get; set; }
        public int LocationTypeId { get; set; }
        public virtual LocationType LocationType { get; set; }
        public int Zip { get; set; }
        public int QuiltShipped { get; set; }
        public string ResponsiblePartyName { get; set; }
        public string ResponsiblePartyPhoneNumber { get; set; }
    }
}
