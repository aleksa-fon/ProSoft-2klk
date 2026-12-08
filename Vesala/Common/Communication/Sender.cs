using System.Net.Sockets;
using System.Text.Json;

namespace Common.Communication
{
    public class Sender
    {
        private StreamWriter writer;

        public Sender(Socket socket)
        {
            writer = new StreamWriter(new NetworkStream(socket));
            writer.AutoFlush = true;
        }

        // Svaki objekat se salje kao jedan JSON red
        public void Send(object obj)
        {
            string json = JsonSerializer.Serialize(obj);
            writer.WriteLine(json);
        }
    }
}
