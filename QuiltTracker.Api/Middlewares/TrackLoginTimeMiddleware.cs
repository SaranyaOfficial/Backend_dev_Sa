using QuitTracker.Service.IServices;
using QuitTracker.Service.Services;
using System.IdentityModel.Tokens.Jwt;

namespace QuiltTracker.Api.Middlewares
{
    public class TrackLoginTimeMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<TrackLoginTimeMiddleware> _logger;

        public TrackLoginTimeMiddleware(RequestDelegate next,
            ILogger<TrackLoginTimeMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context, IUserAuthService userAuthService)
        {
            try
            {
                string authorization = context.Request.Headers["Authorization"];

                string token = "";
                if (!string.IsNullOrEmpty(authorization) && authorization.ToLower().StartsWith("bearer"))
                    token = authorization.Substring(7); // trim 'Bearer ' from the start

                if (token != null)
                {
                    //userAuthService.TrackLoginTime(token, false);
                }

            }
            catch (Exception e)
            {
                _logger.LogError(e, e.Message);
            }

            await _next(context);
        }
    }
}
