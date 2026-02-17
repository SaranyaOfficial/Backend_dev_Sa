using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuiltTracker.Data.Model.User
{
    public class ReceiveShipmentConfiguration
    {
        public int Id { get; set; }
        [ForeignKey("InventoryStatusConfigurationId")]
        public int InventoryStatusConfigurationId { get; set; }
        public virtual InventoryStatusConfiguration InventoryStatusConfiguration { get; set; }
        [ForeignKey("FromLocationTypeId")]
        public int FromLocationTypeId { get; set; }
        public virtual LocationType FromLocationType { get; set; }
        [ForeignKey("QuiltMappingStatusId")]
        public int? QuiltMappingStatusId { get; set; }
        public virtual QuiltStatus? QuiltMappingStatus { get; set; }
        [ForeignKey("ReceiveQuiltStatusId")]
        public int? ReceiveQuiltStatusId { get; set; }
        public virtual QuiltStatus? ReceiveQuiltStatus { get; set; }
        public bool OverridePrivateCustomer { get; set; }
        public bool AutoShipmentAllowed { get; set; }
        public bool KeepCustomerMapping { get; set; }
        public bool ResetEOLCount { get; set; }
        public bool UnassignFromCustomer { get; set; }
        public bool IsActive { get; set; }
    }
}
