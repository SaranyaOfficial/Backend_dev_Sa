using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuiltTracker.Data.Model.User
{
    public class RoleConfiguration
    {
        public int Id { get; set; }
        [ForeignKey("RoleId")]
        public int RoleId { get; set; }
        public virtual IdentityRole<int> Role { get; set; }
        [ForeignKey("ShipmentLocationTypeId")]
        public int? ShipmentLocationTypeId { get; set; }
        public virtual LocationType? ShipmentLocationType { get; set; }
        public bool AllowMockPalletShipment { get; set; }
        public bool ValidateUserMapping { get; set; }
        public bool AssignAndShipAllowed { get; set; }
        public bool IsActive { get; set; }
    }
}
