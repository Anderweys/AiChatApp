using AiChatApp.Middlewares;
using AiChatApp.Models.Domain.MessageStorage;
using AiChatApp.Models.Rest.V1.MessageStorage;
using AiChatApp.Services.Abst;
using Microsoft.AspNetCore.Mvc;

namespace AiChatApp.Controllers;

[ApiController]
[Route("api/[controller]")]
[IgnoreAntiforgeryToken]
public class ChatController : ControllerBase
{
    [HttpGet("history")]
    [Produces("application/json")]
    public IActionResult History(
        [FromQuery] MessageChatType messageType,
        [FromServices] IMessageStorage store)
    {
        var clientId = Request.Headers["X-Client-Id"].FirstOrDefault() ?? "";
        if (string.IsNullOrWhiteSpace(clientId))
        {
            return BadRequest(new { error = "no_client_id" });
        }

        var history = store.GetMessages(clientId, messageType);
        var response = history
            .Select(_ => new ClientMessageV1(_.Role, _.Content))
            .ToArray();

        return Ok(response);
    }
    [HttpPost]
    public async Task<IActionResult> Post(
        [FromBody] SendMessageRequestV1 request,
        [FromServices] IGroqService groq,
        CancellationToken cancellationToken)
    {
        var clientId = Request.Headers["X-Client-Id"].FirstOrDefault() ?? "";
        if (string.IsNullOrWhiteSpace(clientId))
        {
            return BadRequest(new { error = "no_client_id" });
        }

        string answer = request.MessageType switch
        {
            MessageChatType.Single => await groq.SendSingleMessage(clientId, request.Content, cancellationToken),
            MessageChatType.History => await groq.SendWithHistory(clientId, request.Content, cancellationToken),
            _ => null!
        };
        if (answer is null) return BadRequest(new { error = "invalid_message_type" });

        return Ok(new { content = answer });
    }

    [HttpDelete]
    public IActionResult Clear(
        [FromQuery] MessageChatType messageType,
        [FromServices] IMessageStorage store)
    {
        var clientId = Request.Headers["X-Client-Id"].FirstOrDefault() ?? "";
        if (string.IsNullOrWhiteSpace(clientId))
        {
            return BadRequest(new { error = "no_client_id" });
        }

        if (string.IsNullOrEmpty(clientId))
        {
            return Forbid();
        }

        store.ClearMessages(clientId, messageType);
        return NoContent();
    }
}