using Microsoft.AspNetCore.Identity;
using QuiltTracker.Data.Model.Shipment;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuiltTracker.Data.Model.User
{
    public class ShipmentConfiguration
    {
        public int Id { get; set; }
        [ForeignKey("InventoryStatusConfigurationId")]
        public int InventoryStatusConfigurationId { get; set; }
        public virtual InventoryStatusConfiguration InventoryStatusConfiguration { get; set; }
        [ForeignKey("ShipmentTypeId")]
        public int ShipmentTypeId { get; set; }
        public virtual ShipmentType ShipmentType { get; set; }
        [ForeignKey("ToLocationTypeId")]
        public int ToLocationTypeId { get; set; }
        public virtual LocationType ToLocationType { get; set; }
        public bool IncreseEOLCount { get; set; }
        public bool IsActive { get; set; }
    }
}
