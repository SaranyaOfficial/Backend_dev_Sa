using Microsoft.AspNetCore.Http;
using QuiltTracker.Shared.ViewModel;

namespace QuitTracker.Service.IServices
{
    public interface IJiraService
    {
        // Task<JiraIssueModel> GetIssueAsync(string issueKey);
        Task<JiraResponse> CreateIssueAsync(FeedbackModel issueModel, string? name);
        Task<IEnumerable<JiraDataViewModel>> GetBrowser();
        Task<IEnumerable<JiraDataViewModel>> GetIssueType();
        Task<IEnumerable<JiraDataViewModel>> GetSeverity();
        Task<IEnumerable<JiraDataViewModel>> GetAppMode();
        Task<IEnumerable<JiraDataViewModel>> GetMobilePlatform();
        Task<BaseViewModel> UploadJiraAttachment(List<IFormFile> file, string issueKey);

    }
}
