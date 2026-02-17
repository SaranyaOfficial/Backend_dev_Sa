using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using QuiltTracker.Data;
using QuiltTracker.Data.Model;
using QuiltTracker.Shared.ViewModel;
using QuitTracker.Service.IServices;
using RestSharp;
using System.Net;
using System.Text;

namespace QuitTracker.Service.Services
{
    public class JiraService : IJiraService
    {
        private readonly QTDBContext _dbContext;
        private readonly BaseViewModel _baseViewModel;
        private readonly IConfiguration _configuration;
        public JiraService(QTDBContext dbContext, BaseViewModel baseViewModel, IConfiguration configuration)
        {
            _dbContext = dbContext;
            _baseViewModel = baseViewModel;
            _configuration = configuration;
        }

        public async Task<JiraResponse> CreateIssueAsync(FeedbackModel issueModel, string? name)
        {
            try
            {
                Issue? issue = null;
                RestResponse uploadResult = new();
                var issueRequest = new JiraCreateIssueRequest
                {
                    fields = new Fields
                    {
                        summary = issueModel.Summary,
                        description = issueModel.Description,
                        reporter = new Reporter { accountId = name },
                        project = new Project { key = _configuration["JiraSettings:ProjectKey"] },
                        issuetype = new IssueType { Id = Convert.ToInt32(_configuration["JiraSettings:IssueType"]) },
                        customfield_10010 = issueModel.IssueType,
                        priority = new Priority { Id = issueModel.Priority },
                        customfield_10107 = issueModel.Date,
                        customfield_10555 = issueModel.Contact,
                        customfield_10523 = new Browser { Id = issueModel.BrowserUsed },
                        customfield_10524 = issueModel.OtherBrowser,
                        customfield_10588 = new AppMode { Id = issueModel.AppMode },
                        customfield_10589 = new MobilePlatform { Id = issueModel.MobilePlatform }
                    }
                };

                var client = new RestClient(_configuration["JiraSettings:BaseUrl"]);
                var request = new RestRequest("rest/api/2/issue", Method.Post);
                request.AddHeader("Authorization", $"Basic {Convert.ToBase64String(Encoding.ASCII.GetBytes($"{_configuration["JiraSettings:Username"]}:{_configuration["JiraSettings:ApiToken"]}"))}");
                request.AddJsonBody(issueRequest);
                var response = await client.ExecuteAsync(request);

                if (response.IsSuccessful && response.Content != null)
                {
                    issue = JsonConvert.DeserializeObject<Issue>(response.Content);
                    //if (issueModel.File != null && issueModel.File.Count != 0)
                    //{
                    //    foreach (var item in issueModel.File)
                    //    {
                    //        uploadResult = await UploadAttachmentAsync(issue?.Key, item);
                    //        if (uploadResult.IsSuccessful && uploadResult.Content != null)
                    //        {
                    //            List<UploadFileContent>? attachmentResponses = JsonConvert.DeserializeObject<List<UploadFileContent>>(uploadResult.Content);
                    //            if (attachmentResponses != null && attachmentResponses.Any())
                    //            {
                    //                fileData.Append(attachmentResponses[0].Content + "||");
                    //            }
                    //        }
                    //    }
                    //}
                }
                return await AddJiraFeedbackAsync(issueModel, response.IsSuccessful, uploadResult.IsSuccessful, issue?.Key);
            }
            catch (Exception ex)
            {
                JiraResponse jiraResponse = new();
                _baseViewModel.ChangeState(BaseViewModel.SuccessMessage, HttpStatusCode.Created, 0);
                jiraResponse.Result = false;
                jiraResponse.Message = "Could not add Jira Feedback list." + ex;
                return jiraResponse;
            }
        }

        public async Task<BaseViewModel> UploadJiraAttachment(List<IFormFile> file, string issueKey)
        {
            try
            {
                StringBuilder fileData = new();
                var jiraFeedback = _dbContext.JiraFeedback.FirstOrDefault(x => x.IssueKey == issueKey);
                if (jiraFeedback == null)
                {
                    _baseViewModel.ChangeState("Jira Feedback not found,", HttpStatusCode.BadRequest);
                    return null;
                }
                if (file != null && file.Count != 0)
                {
                    foreach (var item in file)
                    {
                        RestResponse uploadResult = await UploadAttachmentAsync(issueKey, item);
                        if (uploadResult.IsSuccessful && uploadResult.Content != null)
                        {
                            List<UploadFileContent>? attachmentResponses = JsonConvert.DeserializeObject<List<UploadFileContent>>(uploadResult.Content);
                            if (attachmentResponses != null && attachmentResponses.Any())
                            {
                                fileData.Append(attachmentResponses[0].Content + "||");
                            }
                        }
                    }
                    jiraFeedback.File = fileData.ToString();
                    var update = await _dbContext.SaveChangesAsync();
                    if (update > 0)
                        _baseViewModel.ChangeState("Jira Feedback updated successfully.", HttpStatusCode.OK, id: Convert.ToInt32(jiraFeedback.Id));

                    else
                        _baseViewModel.ChangeState("No changes made to Jira Feedback", HttpStatusCode.NotModified, id: Convert.ToInt32(jiraFeedback.Id));
                }
                _baseViewModel.ChangeState("File Uploaded Successfully!", System.Net.HttpStatusCode.OK, jiraFeedback.Id, fileData.ToString());
                return _baseViewModel;
            }
            catch
            {
                _baseViewModel.ChangeState("Something went wrong. Please try again later.", HttpStatusCode.InternalServerError);
                return _baseViewModel;

            }
        }

        private async Task<RestResponse> UploadAttachmentAsync(string? issueId, IFormFile file)
        {
            var client = new RestClient(_configuration["JiraSettings:BaseUrl"]);
            var request = new RestRequest($"rest/api/2/issue/{issueId}/attachments", Method.Post);

            request.AddHeader("Authorization", GetBasicAuthHeader());
            request.AddHeader("X-Atlassian-Token", "no-check");

            using var memoryStream = new MemoryStream();
            await file.CopyToAsync(memoryStream);
            var fileBytes = memoryStream.ToArray();

            request.AddFile("file", fileBytes, file.FileName);

            return await client.ExecuteAsync(request);
        }

        private string GetBasicAuthHeader()
        {
            var authToken = Convert.ToBase64String(System.Text.Encoding.ASCII.GetBytes($"{_configuration["JiraSettings:Username"]}:{_configuration["JiraSettings:ApiToken"]}"));
            return $"Basic {authToken}";
        }

        public async Task<JiraResponse> AddJiraFeedbackAsync(FeedbackModel issueModel, bool isCreated, bool isUploaded, string? issueKey)
        {
            try
            {
                JiraResponse jiraResponse = new();
                var issueRequest = new JiraFeedback
                {
                    IssueKey = issueKey,
                    IsCreated = isCreated,
                    IsUploaded = isUploaded,
                    Summary = issueModel.Summary,
                    Description = issueModel.Description,
                    IssueId = _dbContext.IssueTypes.FirstOrDefault(x => x.JiraId == issueModel.IssueType && x.Active).Id,
                    PriorityId = _dbContext.Severity.FirstOrDefault(x => x.JiraId == issueModel.Priority && x.Active).Id,
                    Contact = issueModel.Contact,
                    BrowsersId = _dbContext.Browsers.FirstOrDefault(x => x.JiraId == issueModel.BrowserUsed && x.Active).Id,
                    OtherBrowser = issueModel.OtherBrowser,
                    CreatedDate = issueModel.Date,
                    AppModeId = _dbContext.AppMode.FirstOrDefault(x => x.JiraId == issueModel.AppMode && x.Active).Id,
                    MobilePlatformId = _dbContext.MobilePlatform.FirstOrDefault(x => x.JiraId == issueModel.MobilePlatform && x.Active).Id
                };

                await _dbContext.JiraFeedback.AddAsync(issueRequest);
                var added = await _dbContext.SaveChangesAsync();
                if (added > 0)
                {
                    _baseViewModel.ChangeState(BaseViewModel.SuccessMessage, HttpStatusCode.Created, id: issueRequest.Id);
                    jiraResponse.IssueKey = issueRequest.IssueKey;
                    jiraResponse.Result = true;
                    jiraResponse.Message = "Issue Created";
                }
                else
                {
                    _baseViewModel.ChangeState(BaseViewModel.SuccessMessage, HttpStatusCode.Created, id: issueRequest.Id);
                    jiraResponse.Result = false;
                    jiraResponse.Message = "Could not add Jira Feedback list.";
                }
                return jiraResponse;

            }
            catch (Exception ex)
            {
                JiraResponse jiraResponse = new();
                _baseViewModel.ChangeState(BaseViewModel.SuccessMessage, HttpStatusCode.Created, 0);
                jiraResponse.Result = false;
                jiraResponse.Message = "Issue Occur in add Jira Feedback list." + ex;
                return jiraResponse;
            }
        }

        public async Task<IEnumerable<JiraDataViewModel>> GetBrowser()
        {
            var browsers = await _dbContext.Browsers.Where(m => m.Active).OrderBy(m => m.Name).ToListAsync();
            var browserData = browsers.Select(s => new JiraDataViewModel()
            {
                Id = s.Id,
                Name = s.Name,
                JiraId = s.JiraId,
            });
            _baseViewModel.ChangeState(BaseViewModel.SuccessMessage, HttpStatusCode.OK);
            return browserData;
        }

        public async Task<IEnumerable<JiraDataViewModel>> GetIssueType()
        {
            var issueTypes = await _dbContext.IssueTypes.Where(m => m.Active).OrderBy(m => m.Name).ToListAsync();
            var issueTypeData = issueTypes.Select(s => new JiraDataViewModel()
            {
                Id = s.Id,
                Name = s.Name,
                JiraId = s.JiraId,
            });
            _baseViewModel.ChangeState(BaseViewModel.SuccessMessage, HttpStatusCode.OK);
            return issueTypeData;
        }

        public async Task<IEnumerable<JiraDataViewModel>> GetSeverity()
        {
            var severities = await _dbContext.Severity.Where(m => m.Active).OrderBy(m => m.Name).ToListAsync();
            var severityData = severities.Select(s => new JiraDataViewModel()
            {
                Id = s.Id,
                Name = s.Name,
                JiraId = s.JiraId,
            });
            _baseViewModel.ChangeState(BaseViewModel.SuccessMessage, HttpStatusCode.OK);
            return severityData;
        }

        public async Task<IEnumerable<JiraDataViewModel>> GetAppMode()
        {
            var appModes = await _dbContext.AppMode.Where(m => m.Active).OrderBy(m => m.Name).ToListAsync();
            var appMode = appModes.Select(s => new JiraDataViewModel()
            {
                Id = s.Id,
                Name = s.Name,
                JiraId = s.JiraId,
            });
            _baseViewModel.ChangeState(BaseViewModel.SuccessMessage, HttpStatusCode.OK);
            return appMode;
        }

        public async Task<IEnumerable<JiraDataViewModel>> GetMobilePlatform()
        {
            var mobilePlatforms = await _dbContext.MobilePlatform.Where(m => m.Active && m.Id != 3).OrderBy(m => m.Name).ToListAsync();
            var mobilePlatform = mobilePlatforms.Select(s => new JiraDataViewModel()
            {
                Id = s.Id,
                Name = s.Name,
                JiraId = s.JiraId,
            });
            _baseViewModel.ChangeState(BaseViewModel.SuccessMessage, HttpStatusCode.OK);
            return mobilePlatform;
        }
    }
}
