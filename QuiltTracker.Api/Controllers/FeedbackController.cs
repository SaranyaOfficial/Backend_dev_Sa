    using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QuiltTracker.Shared.Utilities;
using QuiltTracker.Shared.ViewModel;
using QuiltTracker.Shared.ViewModel.Feedback;
using QuitTracker.Service.IServices;
using System.Security.Claims;

namespace QuiltTracker.Api.Controllers
{
    [Route("api/[controller]")]
    [Authorize]
    public class FeedbackController : ControllerBase
    {
        private readonly IFeedbackService _feedbackService;
        private readonly IMapper _mapper;
        private readonly BaseViewModel _baseViewModel;

        public FeedbackController(IFeedbackService feedbackService, IMapper mapper, BaseViewModel baseViewModel)
        {
            this._feedbackService = feedbackService;
            this._mapper = mapper;
            this._baseViewModel = baseViewModel;
        }

        [AuthorizeForExistingUser(UserRole.CustomerAdmin, UserRole.CustomerManager, UserRole.CustomerUser, UserRole.GlobalCompanyAdmin)]
        [HttpPost("AddFeedback")]
        public async Task<IActionResult> AddFeedback([FromBody] UserFeedbackViewModel model)
        {
            if (User.FindFirst(ClaimTypes.NameIdentifier)?.Value == null)
                return NotFound();

            var userId = Convert.ToInt32(User.FindFirst(ClaimTypes.NameIdentifier)?.Value);

            var role = User.FindFirst(ClaimTypes.Role)?.Value;

            if (userId > 0)
            {
                var result = await _feedbackService.AddFeedback(model, userId, role);
                if (result == null)
                    return BadRequest(_baseViewModel);

                else if (result == false)
                    return StatusCode(StatusCodes.Status500InternalServerError, _baseViewModel);

                return Ok(_baseViewModel);
            }

            return StatusCode(StatusCodes.Status500InternalServerError, _baseViewModel);
        }

        [AuthorizeForExistingUser(UserRole.MasterAdmin)]
        [HttpPost("GetFeedback")]
        public async Task<IActionResult> GetFeedback([FromBody] FeedbackParameters parameters)
        {

            PagedList<UserFeedbackModel> userFeedbacks = await _feedbackService.GetUserFeedbackAsync(parameters);
            if (userFeedbacks == null)
                return StatusCode((int)_baseViewModel.statusCode, _baseViewModel);

            _baseViewModel.Data = new
            {
                userFeedbacks.TotalCount,
                userFeedbacks.PageNumber,
                userFeedbacks.PageSize,
                userFeedbacks.TotalPages,
                userFeedbacks.HasPrevious,
                userFeedbacks.HasNext,
                Reports = userFeedbacks.AsEnumerable()
            };
            return Ok(_baseViewModel);
        }


    }
}
