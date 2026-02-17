using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using QuiltTracker.Shared.Utilities;
using QuiltTracker.Shared.ViewModel;
using QuitTracker.Service.IServices;
using System.Security.Claims;

namespace QuiltTracker.Api.Controllers
{
    //[Route("api/[controller]")]
    [ApiController]
    [ResponseCache(Location = ResponseCacheLocation.None, NoStore = true)]
    public class AuthController : ControllerBase
    {
        private readonly IUserAuthService _userAuthService;
        private readonly BaseViewModel _baseViewModel;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public AuthController(IUserAuthService userAuthService, BaseViewModel baseViewModel, IHttpContextAccessor httpContextAccessor)
        {
            _userAuthService = userAuthService;
            _baseViewModel = baseViewModel;
            _httpContextAccessor = httpContextAccessor;
        }

        [AllowAnonymous]
        [HttpPost("api/login")]
        public async Task<BaseViewModel> Login(LoginViewModel credentials)
        {
            if (!await _userAuthService.UserExists(credentials.EmailId))
                return _baseViewModel;

            var result = await _userAuthService.LoginUserAsync(credentials);
            if (result.Data != null && !string.IsNullOrWhiteSpace(result.Data?.RefreshToken))
                SetRefreshTokenInCookie(result.Data?.RefreshToken);
            return result;
        }

        private void SetRefreshTokenInCookie(string refreshToken)
        {
            if (refreshToken != null)
            {
                var cookieOptions = new CookieOptions
                {
                    HttpOnly = true,
                    Expires = DateTime.UtcNow.AddDays(Constants.JWT_EXPIRETIME),
                };
                Response.Cookies.Append("refreshToken", refreshToken, cookieOptions);
            }
        }

        [HttpPost("api/change-password")]
        [Authorize]
        public async Task<IActionResult> ChangeUserPassword(ChangePasswordViewModel model)
        {
            var userId = Convert.ToInt32(User.FindFirst(ClaimTypes.NameIdentifier)?.Value);
            var success = await _userAuthService.ChangeUserPassword(userId, model.CurrentPassword, model.NewPassword);
            if (success == null)
                return BadRequest(_baseViewModel);
            else if (success == true)
                return Ok(_baseViewModel);
            else
                return StatusCode(StatusCodes.Status500InternalServerError, _baseViewModel);
        }

        [HttpPost("api/admin-change-password")]
        [Authorize]
        public async Task<IActionResult> AdminChangeUserPassword(AdminChangePasswordViewModel model)
        {
            var success = await _userAuthService.ChangeUserPassword(model.UserId, model.CurrentPassword, model.NewPassword);
            if (success == null)
                return BadRequest(_baseViewModel);
            else if (success == true)
                return Ok(_baseViewModel);
            else
                return StatusCode(StatusCodes.Status500InternalServerError, _baseViewModel);
        }

        [HttpPost("api/forgot-password")]
        public async Task<IActionResult> ForgotPassword(string email)
        {
            if (!await _userAuthService.UserExists(email))
                return Ok(_baseViewModel);
            var success = await _userAuthService.ForgotPassword(email);
            if (success == null)
                return BadRequest(_baseViewModel);
            else if (success == true)
                return Ok(_baseViewModel);
            else
                return StatusCode(StatusCodes.Status500InternalServerError, _baseViewModel);
        }

        [HttpPost("api/reset-password")]
        public async Task<IActionResult> ResetPassword(ResetPasswordViewModel model)
        {
            if (!await _userAuthService.UserExists(model.Email))
                return BadRequest(_baseViewModel);

            var success = await _userAuthService.ResetPassword(model);
            if (success == null)
                return BadRequest(_baseViewModel);
            else if (success == true)
                return Ok(_baseViewModel);
            else
                return StatusCode(StatusCodes.Status500InternalServerError, _baseViewModel);
        }

        [Authorize]
        [AuthorizeForExistingUser]
        [HttpPost("api/logout")]
        public async Task<IActionResult> Logout()
        {
            var httpContext = _httpContextAccessor.HttpContext;
            string authorization = httpContext.Request.Headers["Authorization"];
            string tokenString = "";
            if (!string.IsNullOrEmpty(authorization) && authorization.ToLower().StartsWith("bearer"))
                tokenString = authorization.Substring(7); // trim 'Bearer ' from the start

            //var success = await _userAuthService.TrackLoginTime(tokenString, false);
            //if (success == null)
            //    return BadRequest(_baseViewModel);
            if (!string.IsNullOrEmpty(tokenString) && tokenString != "null")
            {
                var tokenExpired = _userAuthService.InValidateUserToken(tokenString);
            }
            return Ok(_baseViewModel);
           
        }
        [Authorize]
        [AuthorizeForExistingUser(UserRole.MasterAdmin)]
        [HttpGet("api/loginAsUser")]
        public async Task<IActionResult> LoginAsUser(string userId)
        {
            var response = await _userAuthService.LoginAsUser(userId);
            return StatusCode((int)response.statusCode, response);
        }
    }
}
