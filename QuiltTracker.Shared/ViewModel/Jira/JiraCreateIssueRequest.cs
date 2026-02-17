namespace QuiltTracker.Shared.ViewModel
{
    public class JiraCreateIssueRequest
    {
        public Fields fields { get; set; }
    }

    public class Fields
    {
        public Project? project { get; set; }
        public string? summary { get; set; }
        public IssueType? issuetype { get; set; }
        public string? description { get; set; }
        public Reporter? reporter { get; set; }
        public string? customfield_10010 { get; set; }//request type
        public Priority? priority { get; set; }
        public DateTime customfield_10107 { get; set; }//Created Date
        public string? customfield_10555 { get; set; }//phone no
        public Browser? customfield_10523 { get; set; }//Browser Used
        public string? customfield_10524 { get; set; }// Other Browser
        public AppMode? customfield_10588 { get; set; }//App Mode

        public MobilePlatform? customfield_10589 { get; set; }//Mobile Platform

    }

    public class Project { public string? key { get; set; } }
    public class IssueType { public int Id { get; set; } }

    public class Priority { public string? Id { get; set; } }

    public class Browser { public string? Id { get; set; } }

    public class AppMode { public string? Id { get; set; } }

    public class MobilePlatform { public string? Id { get; set; } }

    public class Reporter { public string? accountId { get; set; } }

    public class Issue
    {
        public string? Key { get; set; }
    }

    public class UploadFileContent
    {
        public string Id { get; set; }
        public string Filename { get; set; }
        public string Content { get; set; }
    }


    public class JiraResponse
    {
        public string? IssueKey { get; set; }
        public bool Result { get; set; }
        public string Message { get; set; }

    }

    public class JiraDataViewModel
    {
        public int Id { get; set; }
        public string JiraId { get; set; }
        public string Name { get; set; }

    }
}
