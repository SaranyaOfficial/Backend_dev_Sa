using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuiltTracker.Data.Model.User
{
    public class InventoryStatusConfiguration
    {
        public int Id { get; set; }
        [ForeignKey("RoleConfigurationId")]
        public int RoleConfigurationId { get; set; }
        public virtual RoleConfiguration RoleConfiguration { get; set; }
        [ForeignKey("QuiltStatusId")]
        public int QuiltStatusId { get; set; }
        public virtual QuiltStatus QuiltStatus { get; set; }
        public bool IsAssignedInventoryFilter { get; set; }
        public bool IsInStockInventoryFilter { get; set; }
        public bool IsForQuiltStatusChange { get; set; }
        public bool IsForReconcile { get; set; }
        public bool IsForAssignment { get; set; }
        public bool IsForPalletCreation { get; set; }
        public bool IsForPalletStatusChange { get; set; }
        public bool IsActive { get; set; }
        
    }
}
