namespace QuiltTracker.Data.Model
{
    public class IssueTypes
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string JiraId { get; set; }
        public bool Active { get; set; }
    }
}
