namespace AiChatApp.Configurations;

public class GroqOptions
{
    public required string BaseUrl { get; set; }
    public required string ApiKey { get; set; }
    public required string Model { get; set; }
    public required string Role { get; set; }
    public required string Content { get; set; }
    public required int MaxMessages { get; set; }
    public required int CompressEvery { get; set; }
}