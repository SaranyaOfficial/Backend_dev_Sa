using System.ComponentModel.DataAnnotations.Schema;

namespace QuiltTracker.Data.Model
{
    public class JiraFeedback : BaseEntity
    {
        public string? Summary { get; set; }
        public string? Description { get; set; }
        public int IssueId { get; set; }
        [ForeignKey("IssueId")]
        public virtual IssueTypes? IssueTypes { get; set; }//Request Type in Jira customfield_10010
        public int PriorityId { get; set; }
        [ForeignKey("PriorityId")]
        public virtual Severity? Priority { get; set; }
        public int BrowsersId { get; set; }
        [ForeignKey("BrowsersId")]
        public virtual Browsers? Browsers { get; set; }//customfield_10523
        public string? OtherBrowser { get; set; } // customfield_10524
        public string? Contact { get; set; }//customfield_10555
        public string? File { get; set; }
        public string? IssueKey { get; set; }
        public bool IsCreated { get; set; }
        public bool IsUploaded { get; set; }
        public int AppModeId { get; set; }//customfield_10588
        [ForeignKey("AppModeId")]
        public virtual AppModes? AppMode { get; set; }
        public int MobilePlatformId { get; set; }//customfield_10589
        [ForeignKey("MobilePlatformId")]
        public virtual MobilePlatforms? MobilePlatform { get; set; }
    }
}
