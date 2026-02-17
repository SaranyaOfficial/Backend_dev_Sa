namespace QuiltTracker.Shared.ViewModel
{
    public class FeedbackModel
    {
        public string? Summary { get; set; }
        public string? Description { get; set; }
        public string? IssueType { get; set; }//Request Type in Jira customfield_10010
        public string? Priority { get; set; }
        // public string? Reporter { get; set; }
        public string? BrowserUsed { get; set; }//customfield_10523
        public string? OtherBrowser { get; set; } // customfield_10524
        public string? Contact { get; set; }//customfield_10555
        public DateTime Date { get; set; }//customfield_10107
        public string? AppMode { get; set; }
        public string? MobilePlatform { get; set; }
        //public List<IFormFile>? File { get; set; }
    }
}
