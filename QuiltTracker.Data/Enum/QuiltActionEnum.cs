using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuiltTracker.Data.Enum
{
    public enum QuiltActionEnum
    {
        StatusChangedTo = 1,
        AddedToPallet,
        RemovedFromPallet,
        AssignedToCustomer,
        UnassignedFromCustomer,
        ShippedToLocation,
        ReceivedAtLocation,
        ReconciledToStatus,
        MarkedPrivateToCustomer,
        RemovedFromPrivateQuilt, 
        RemovedFromShipment,
        EOLReached,
        EOLIncreasedBy
    }

}
