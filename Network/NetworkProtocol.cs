using System;
using System.Net.Sockets;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Asteroides.Shared.Network
{
    public static class NetworkProtocol
    {
        // Porta padrão do servidor
        public const int DefaultPort = 5000;

        // Codificação padrão
        private static readonly Encoding Encoding = Encoding.UTF8;

        /// <summary>
        /// Envia uma mensagem serializada pelo stream de rede.
        /// </summary>
        public static async Task SendMessageAsync(NetworkStream stream, Message msg)
        {
            var json = Message.Serialize(msg);
            var data = Encoding.GetBytes(json + "\n"); // usa \n como delimitador
            await stream.WriteAsync(data, 0, data.Length);
        }

        /// <summary>
        /// Lê uma mensagem completa do stream (até encontrar \n).
        /// </summary>
        public static async Task<Message?> ReadMessageAsync(NetworkStream stream)
        {
            var buffer = new byte[4096];
            var sb = new StringBuilder();

            while (true)
            {
                int read = await stream.ReadAsync(buffer, 0, buffer.Length);
                if (read == 0) return null; // desconectado

                sb.Append(Encoding.GetString(buffer, 0, read));

                // Mensagem delimitada por newline
                var text = sb.ToString();
                int idx;
                while ((idx = text.IndexOf('\n')) >= 0)
                {
                    var line = text[..idx];
                    sb.Remove(0, idx + 1);

                    if (!string.IsNullOrWhiteSpace(line))
                    {
                        try
                        {
                            return Message.Deserialize(line);
                        }
                        catch (JsonException)
                        {
                            Console.WriteLine("Erro ao desserializar mensagem: " + line);
                        }
                    }

                    text = sb.ToString();
                }
            }
        }
    }
}
