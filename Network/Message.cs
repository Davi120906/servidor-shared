using System.Text.Json;

namespace Asteroides.Shared
{
    public enum MessageType
    {
        Connect,
        UpdateState,
        PlayerAction,
        Disconnect
    }

    public class Message
    {
        public MessageType Type { get; set; }
        public string Data { get; set; } = "";

        public static string Serialize(Message msg) =>
            JsonSerializer.Serialize(msg);

        public static Message Deserialize(string json) =>
            JsonSerializer.Deserialize<Message>(json)!;
    }
}