using AiChatApp.Configurations;
using Microsoft.Extensions.Options;

namespace AiChatApp.Middlewares;

public sealed class OriginRefererGuardMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ChatOptions _opt;

    public OriginRefererGuardMiddleware(RequestDelegate next, IOptions<ChatOptions> opt)
    { _next = next; _opt = opt.Value; }

    public async Task Invoke(HttpContext ctx, IWebHostEnvironment env, ILogger<OriginRefererGuardMiddleware> log)
    {
        if (!ctx.Request.Path.StartsWithSegments(_opt.ApiPrefix))
        {   
            await _next(ctx);
            return;
        }

        if (env.IsDevelopment())
        {
            await _next(ctx);
            return;
        }

        bool Allowed(string? url)
        {
            if (string.IsNullOrWhiteSpace(url)) return false;
            if (!Uri.TryCreate(url, UriKind.Absolute, out var u)) return false;
            var norm = $"{u.Scheme}://{u.Host}:{u.Port}";
            return _opt.AllowedUrls.Contains(norm, StringComparer.OrdinalIgnoreCase);
        }

        var origin = ctx.Request.Headers.Origin.ToString();
        var referer = ctx.Request.Headers.Referer.ToString();
        var host = $"{ctx.Request.Scheme}://{ctx.Request.Host.Host}:{ctx.Request.Host.Port ?? (ctx.Request.IsHttps ? 443 : 80)}";

        if (!(Allowed(origin) || Allowed(referer) || Allowed(host)))
        {
            log.LogWarning("Forbidden: Origin={Origin}, Referer={Referer}, Host={Host}", origin, referer, host);
            ctx.Response.StatusCode = StatusCodes.Status403Forbidden;
            return;
        }

        await _next(ctx);
    }
}