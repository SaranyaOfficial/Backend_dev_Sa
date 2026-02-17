namespace QuiltTracker.Shared.ViewModels.Reports
{
    public class RepairTypeDataViewModel
    {
        public int QuiltId { get; set; }
        public int RepairTypeId { get; set; }
        public string RepairTypeName { get; set; } = string.Empty;
        public int DefaultStatusId { get; set; }
    }
}