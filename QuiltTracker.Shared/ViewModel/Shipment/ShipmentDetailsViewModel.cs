using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuiltTracker.Shared.ViewModel.Shipment
{
    public class ShipmentDetailsViewModel
    {
        public int Id { get; set; }
        public string OrderNumber { get; set; }
        public string? ShipmentNumber { get; set; }
        public string Origin { get; set; }
        public string Destination { get; set; }
        public string AdditionalNotes { get; set; }
        public List<ShipmentInfoViewModel> ShipmentInfo { get; set; } = new List<ShipmentInfoViewModel>();

        //Add new for drill down
        public List<PalletInfoViewModel> Pallets { get; set; } = new List<PalletInfoViewModel>();

        public List<ShipmentInfoViewModel> UnassignedQuilts { get; set; } = new List<ShipmentInfoViewModel>();
    }
     
    public class ShipmentInfoViewModel
    {
        public string SerialNumber { get; set; }
        public string Status { get; set; }
        public DateTime? Date { get; set; }
    }

    public class PalletInfoViewModel
    {
        public string? PalletSerialNumber { get; set; }
        public string Status { get; set; }
        public DateTime? Date { get; set; }

        // REQUIRED for drill-down
        public List<ShipmentInfoViewModel> Quilts { get; set; }
            = new List<ShipmentInfoViewModel>();

    }
}
