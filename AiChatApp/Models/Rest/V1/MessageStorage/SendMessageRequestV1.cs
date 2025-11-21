using AiChatApp.Models.Domain.MessageStorage;

namespace AiChatApp.Models.Rest.V1.MessageStorage;

public sealed record SendMessageRequestV1(string Role, string Content, MessageChatType MessageType);