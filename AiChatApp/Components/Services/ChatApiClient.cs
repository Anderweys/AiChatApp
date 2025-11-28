using AiChatApp.Components.Models;

namespace AiChatApp.Components.Services;

public sealed class ChatApiClient
{
    private readonly HttpClient _http;
    public ChatApiClient(HttpClient http)
    {
        _http = http;
    }

    public Task SetClientIdAsync(string id)
    {
        _http.DefaultRequestHeaders.Remove("X-Client-Id");
        _http.DefaultRequestHeaders.Add("X-Client-Id", id);
        return Task.CompletedTask;
    }

    public async Task<List<UiMessage>> GetMessagesAsync(MessageChatType type, CancellationToken ct = default)
    {
        var res = await _http.GetAsync($"api/chat/history?messageType={type}", ct);
        if (!res.IsSuccessStatusCode) return new();
        var list = await res.Content.ReadFromJsonAsync<List<ApiMsg>>(cancellationToken: ct) ?? [];
        return list.Select(m => new UiMessage(m.role, m.content)).ToList();
    }

    public async Task<string?> SendAsync(MessageChatType type, string text, CancellationToken ct = default)
    {
        var payload = new { role = "user", content = text, messageType = type };
        var res = await _http.PostAsJsonAsync("api/chat", payload, ct);
        if (!res.IsSuccessStatusCode) return null;
        var dto = await res.Content.ReadFromJsonAsync<ApiSendResponse>(cancellationToken: ct);
        return dto?.content;
    }

    public async Task<bool> ClearAsync(MessageChatType type, CancellationToken ct = default)
        => (await _http.DeleteAsync($"api/chat?messageType={type}", ct)).IsSuccessStatusCode;

    public record ApiMsg(string role, string content);
    public record ApiSendResponse(string content);
}