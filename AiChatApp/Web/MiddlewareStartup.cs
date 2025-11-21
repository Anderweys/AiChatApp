using AiChatApp.Middlewares;

namespace AiChatApp.Web;

public static class MiddlewareStartup
{
    public static IApplicationBuilder UseOriginRefererGuard(this IApplicationBuilder app)
        => app.UseMiddleware<OriginRefererGuardMiddleware>();
}