using Microsoft.JSInterop;

namespace AiChatApp.Components.Services;

public sealed class ClientIdProvider
{
    private readonly IJSRuntime _js;
    private string? _id;

    public ClientIdProvider(IJSRuntime js) => _js = js;

    public async Task<string> GetAsync()
    {
        if (_id is not null)
        {
            return _id;
        }

        _id = await _js.InvokeAsync<string>("clientId.getOrCreate");
        return _id;
    }
}