using AiChatApp.Components;
using AiChatApp.Components.Services;
using AiChatApp.Configurations;
using AiChatApp.Services.Abst;
using AiChatApp.Services.Impl;
using AiChatApp.Web;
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
builder.Services.AddScoped<ClientIdProvider>();
builder.Services.AddHttpClient<ChatApiClient>(client =>
{
    var publicUrl = builder.Configuration["PublicUrl"];

    if (string.IsNullOrWhiteSpace(publicUrl))
        throw new Exception("PublicUrl env variable is not set");

    client.BaseAddress = new Uri(publicUrl);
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