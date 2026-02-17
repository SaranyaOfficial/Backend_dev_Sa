using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QuiltTracker.Shared.Utilities;
using QuiltTracker.Shared.ViewModel;
using QuitTracker.Service.IServices;

namespace QuiltTracker.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class UserGuideController : ControllerBase
    {
        private readonly IUserGuideService _userGuideService;
        private readonly BaseViewModel _baseViewModel;
        private readonly IMapper _mapper;
        public UserGuideController(IUserGuideService userGuideService, BaseViewModel baseViewModel, IMapper mapper)
        {
            _userGuideService = userGuideService;
            _baseViewModel = baseViewModel;
            _mapper = mapper;
        }

        [AuthorizeForExistingUser]
        [HttpGet("GetUserGuide")]
        public async Task<IActionResult> GetUserGuidelst()
        {
            var docLst = await _userGuideService.GetUserGuidelst();
            if (docLst == null)
                return StatusCode(StatusCodes.Status500InternalServerError, _baseViewModel);
            _baseViewModel.Data = _mapper.Map<List<Document>>(docLst);
            return Ok(_baseViewModel);
        }

        [AuthorizeForExistingUser(UserRole.MasterAdmin)]
        [HttpPost("UploadUserGuide")]
        public async Task<BaseViewModel> UploadUserGuide(IFormFile file)
        {
            var retVal = await _userGuideService.UploadUserGuide(file);
            return retVal;
        }

        [AuthorizeForExistingUser]
        [HttpGet("DownloadUserGuide")]
        public async Task<BaseViewModel> DownloadUserGuide(int documentId)
        {
            var retVal = await _userGuideService.DownloadUserGuide(documentId);
            return retVal;
        }

        [AuthorizeForExistingUser(UserRole.MasterAdmin)]
        [HttpPost("RemoveUserGuide")]
        public async Task<BaseViewModel> RemoveUserGuide(int documentId)
        {
            var retVal = await _userGuideService.RemoveUserGuide(documentId);
            return retVal;
        }
    }
}
