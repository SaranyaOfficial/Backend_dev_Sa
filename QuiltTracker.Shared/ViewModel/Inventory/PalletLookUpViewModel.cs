using QuiltTracker.Shared.ViewModel.Shipment;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuiltTracker.Shared.ViewModel.Inventory
{
    public class PalletLookUpViewModel
    {
        public string? SerialNumber { get; set; }
        public string? Description { get; set; }
        public int TotalQuilts { get; set; }
        public int PalletStatusId { get; set; }
        public string? PalletStatus { get; set; }
        public int? LocationId { get; set; }
        public string? Location { get; set; }
        public string Destination { get; set; }
        // New for Quilt details 
        public List<PalletQuiltViewModel> Quilts { get; set; } = new List<PalletQuiltViewModel>();
    }

    public class PalletQuiltViewModel
    {
        public string SerialNumber { get; set; }
        public string Status { get; set; }
    }

}
