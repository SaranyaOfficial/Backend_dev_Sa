namespace QuiltTracker.Api.Middlewares
{
    public static class TrackLoginTimeMiddlewareExtensions
    {
        public static IApplicationBuilder UseTrackLoginTimeMiddleware(this IApplicationBuilder builder)
        {
            return builder.UseMiddleware<TrackLoginTimeMiddleware>();
        }
    }
}
