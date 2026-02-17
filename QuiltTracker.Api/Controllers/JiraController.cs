using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QuiltTracker.Shared.Utilities;
using QuiltTracker.Shared.ViewModel;
using QuitTracker.Service.IServices;
using System.Security.Claims;

namespace QuiltTracker.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    [AuthorizeForExistingUser(UserRole.GlobalCompanyAdmin, UserRole.CustomerAdmin, UserRole.CustomerManager, UserRole.CustomerUser, UserRole.ConsignmentAdmin, UserRole.ConsignmentManager, UserRole.ConsignmentUser)]
    public class JiraController : ControllerBase
    {
        private readonly IJiraService _jiraService;
        private readonly BaseViewModel _baseViewModel;

        public JiraController(IJiraService jiraService, BaseViewModel baseViewModel)
        {
            _jiraService = jiraService;
            _baseViewModel = baseViewModel;
        }

        [HttpPost]
        public async Task<IActionResult> CreateJiraIssue([FromBody] FeedbackModel model)
        {
            var name = User.FindFirst(ClaimTypes.Name)?.Value;
            var response = await _jiraService.CreateIssueAsync(model, name);
            if (response == null)
                return StatusCode((int)_baseViewModel.statusCode, _baseViewModel);

            _baseViewModel.Data = response;
            return Ok(_baseViewModel);
        }

        [HttpPost("UploadJiraAttachment")]
        public async Task<BaseViewModel> UploadJiraAttachment(List<IFormFile> file, string issueKey)
        {
            return await _jiraService.UploadJiraAttachment(file, issueKey);
        }

        [HttpGet("Browser")]
        public async Task<IActionResult> GetBrowser()
        {
            var browsers = await _jiraService.GetBrowser();
            if (browsers == null)
                return StatusCode((int)_baseViewModel.statusCode, _baseViewModel);

            _baseViewModel.Data = browsers;
            return Ok(_baseViewModel);
        }

        [HttpGet("IssueType")]
        public async Task<IActionResult> GetIssueType()
        {
            var issueTypes = await _jiraService.GetIssueType();
            if (issueTypes == null)
                return StatusCode((int)_baseViewModel.statusCode, _baseViewModel);

            _baseViewModel.Data = issueTypes;
            return Ok(_baseViewModel);
        }

        [HttpGet("Severity")]
        public async Task<IActionResult> GetSeverity()
        {
            var severities = await _jiraService.GetSeverity();
            if (severities == null)
                return StatusCode((int)_baseViewModel.statusCode, _baseViewModel);

            _baseViewModel.Data = severities;
            return Ok(_baseViewModel);
        }

        [HttpGet("AppMode")]
        public async Task<IActionResult> GetAppMode()
        {
            var severities = await _jiraService.GetAppMode();
            if (severities == null)
                return StatusCode((int)_baseViewModel.statusCode, _baseViewModel);

            _baseViewModel.Data = severities;
            return Ok(_baseViewModel);
        }

        [HttpGet("MobilePlatform")]
        public async Task<IActionResult> GetMobilePlatform()
        {
            var severities = await _jiraService.GetMobilePlatform();
            if (severities == null)
                return StatusCode((int)_baseViewModel.statusCode, _baseViewModel);

            _baseViewModel.Data = severities;
            return Ok(_baseViewModel);
        }
    }
}
