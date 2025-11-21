namespace AiChatApp.Models.Domain.MessageStorage;

public record MessageChat(string Role, string Content, MessageChatType MessageType);