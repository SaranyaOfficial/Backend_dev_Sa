using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuiltTracker.Data
{
    public enum OrderStatusEnum
    {
        Open = 1,
        PartiallyShipped,
        Active,
        Closed
    }

    public enum OrderTypeEnum
    {
        Leased = 1,
        Purchased,
        Transfer,
        Sale
    }
    public enum ShipmentTypeEnum
    {
        Protected = 1,
        Reverse,
        Transfer,
        InternalTransfer
    }

    public enum LocationTypeEnum
    {
        WarehouseLocation = 1,
        CustomerLocation,
        ConsignedLocation,
        ServiceCenterLocation
    }
}
