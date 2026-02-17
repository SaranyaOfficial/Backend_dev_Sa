namespace QuiltTracker.Api.Middlewares
{
    public static class SlidingExpirationMiddlewareExtensions
    {
        public static IApplicationBuilder UseSlidingExpiration(this IApplicationBuilder builder)
        {
            return builder.UseMiddleware<SlidingExpirationMiddleware>();
        }
    }
}
