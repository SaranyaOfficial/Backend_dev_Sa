namespace QuiltTracker.Data.Model.History
{
    public class QuiltReceiveHistory
    {
        public int Id { get; set; }
        public int QuiltId { get; set; }
        public int SourceId { get; set; }
        public int DestinationId { get; set; }
        public int UserId { get; set; }
        public DateTime ReceiveDate { get; set; }
    }
}
