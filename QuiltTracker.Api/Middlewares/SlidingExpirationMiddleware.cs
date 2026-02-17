using QuitTracker.Service.IServices;
using QuitTracker.Service.Services;
using System.IdentityModel.Tokens.Jwt;

namespace QuiltTracker.Api.Middlewares
{
    public class SlidingExpirationMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<SlidingExpirationMiddleware> _logger;

        public SlidingExpirationMiddleware(RequestDelegate next,
            ILogger<SlidingExpirationMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        // Here you can inject your services if needed
        // I've injected JwtTokenService to reissue jwt token if more than half of the timeout interval has elapsed

        public async Task InvokeAsync(HttpContext context, IUserAuthService userAuthService)
        {
            //try
            //{
            string authorization = context.Request.Headers["Authorization"];

            JwtSecurityToken token = null;
            string tokenValue = "";
            if (!string.IsNullOrEmpty(authorization) && authorization.ToLower().StartsWith("bearer"))
            {
                tokenValue = authorization.Substring(7);
                // trim 'Bearer ' from the start
            }
            if (!string.IsNullOrEmpty(tokenValue) && tokenValue != "null")
            {
                token = new JwtSecurityTokenHandler().ReadJwtToken(authorization[7..]);
                var tokenData = userAuthService.ValidateUser(tokenValue, token.ValidTo > DateTime.UtcNow);
                if (!tokenData)
                {
                    throw new UnauthorizedAccessException();
                }
                
                if (token.ValidTo > DateTime.UtcNow)
                {
                    TimeSpan timeElapsed = DateTime.UtcNow.Subtract(token.ValidFrom);
                    TimeSpan timeRemaining = token.ValidTo.Subtract(DateTime.UtcNow);

                    //if more than half of the timeout interval has elapsed.
                    if (timeRemaining < timeElapsed)
                    {
                        var newTokenString = await userAuthService.ReissueTokenAsync(token.Claims.ToList());
                        context.Response.Headers.Add("Set-Authorization", newTokenString);
                        await userAuthService.UpdateTokenForLogin(tokenValue, newTokenString);
                    }
                    //else
                    //{
                    //    await userAuthService.TrackLoginTime(tokenData, false);
                    //}
                }
                //else
                //{
                //    await userAuthService.TrackLoginTime(tokenData, true);
                //}

            }

            await _next(context);
            //}
            //catch (Exception e)
            //{
            //    _logger.LogError(e, e.Message);
            //}

        }
    }
}
