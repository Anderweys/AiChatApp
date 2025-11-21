namespace AiChatApp.Components.Models;

public enum MessageChatType { Single, History }

public record UiMessage(string role, string content);

public record ApiMsg(string role, string content);
public record ApiHistoryResponse(List<ApiMsg> items);
public record ApiSendResponse(string content);