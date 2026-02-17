namespace QuiltTracker.Shared.ViewModels.Reports
{
    public class QuiltRepairDataViewModel
    {
        public int LocationId { get; set; }
        public string LocationName { get; set; } = string.Empty;
        public int CustomerId { get; set; }
        public int QuiltId { get; set; }
        public string SerialNumber { get; set; } = string.Empty;
        public string PartNumber { get; set; } = string.Empty;
        public DateTime MaxReceiveDate { get; set; }
        public int QuiltStatusId { get; set; }
        public string QuiltStatusName { get; set; } = string.Empty;
        public int IsRetired { get; set; }
        public int IsRepaired { get; set; }
        public int IsCleaned { get; set; }
    }
}
