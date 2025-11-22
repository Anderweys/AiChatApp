using AiChatApp.Components;
using AiChatApp.Configurations;
using AiChatApp.Services.Abst;
using AiChatApp.Services.Impl;
using AiChatApp.Web;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.HttpOverrides;

var builder = WebApplication.CreateBuilder(args);

// options
builder.Services.AddOptions<ChatOptions>()
    .Bind(builder.Configuration.GetSection("Chat"))
    .ValidateDataAnnotations().ValidateOnStart();
builder.Services.AddOptions<GroqOptions>()
    .Bind(builder.Configuration.GetSection("Groq"))
    .ValidateDataAnnotations().ValidateOnStart();

builder.Services.Configure<ForwardedHeadersOptions>(opts =>
{
    opts.ForwardedHeaders =
        ForwardedHeaders.XForwardedProto |
        ForwardedHeaders.XForwardedHost |
        ForwardedHeaders.XForwardedFor;

    opts.KnownNetworks.Clear();
    opts.KnownProxies.Clear();
});

// services
builder.Services.AddRazorComponents().AddInteractiveServerComponents();
builder.Services.AddControllers();

builder.Services.AddChatRateLimiting();
builder.Services.AddGroqServices();

builder.Services.AddSingleton<IMessageStorage, MessageStorage>();
builder.Services.AddScoped<AiChatApp.Components.Services.ClientIdProvider>();
builder.Services.AddScoped<AiChatApp.Components.Services.ChatApiClient>();
builder.Services.AddScoped(sp =>
{
    var nav = sp.GetRequiredService<NavigationManager>();
    return new HttpClient { BaseAddress = new Uri(nav.BaseUri) };
});

var app = builder.Build();

app.UseForwardedHeaders();

if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
}

app.UseHttpsRedirection();

app.UseOriginRefererGuard();

app.UseRateLimiter();

app.MapStaticAssets();
app.UseAntiforgery();

app.MapControllers().RequireRateLimiting("chat-per-aid");

app.MapRazorComponents<App>().AddInteractiveServerRenderMode();

app.Run();