using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuiltTracker.Shared.ViewModel.Dashboard
{
    public class DashboardMapViewModel
    {
        public int TotalQuilts { get; set; }
        public int ServiceCenterQuilts { get; set; }
        public int ActiveQuilts { get; set; }
        public double AvgUsagePerQuilt { get; set; }
        public List<MapLocation> MapLocations { get; set; }
    }
    public class MapLocation
    {
        public int Id { get; set; }
        public string LocationName { get; set; }
        public decimal? Latitude { get; set; }
        public decimal? Longitude { get; set; }
        public List<MapLocationQuilt> MapLocationQuilts { get; set; }
    }
    public class MapLocationQuilt
    {
        public string Size { get; set; }
        public int Quantity { get; set; }
    }
}
