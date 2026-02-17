namespace QuiltTracker.Data.Enum
{
    public enum ReceiveShipmentErrorTypeEnum
    {
        IncorrectSerialNumber = 1,
        IncorrectOrderMapping,
        IncorrectInventoryStatus,
        ConsignedLocationError,
        ReceiveError,
        IncorrectPartNumber,
        SameLocationAsDestination
    }
}
