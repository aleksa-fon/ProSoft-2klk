using System.Net.Sockets;
using System.Text.Json;

namespace Common.Communication
{
    public class Sender {
        private StreamWriter writer;
        public Sender(Socket socket)
        {
            writer = new StreamWriter(new NetworkStream(socket));
            writer.AutoFlush = true;
        }

        public void Send(object obj)
        {
            writer.WriteLine(JsonSerializer.Serialize(obj));
        }
    }
        
    
}
