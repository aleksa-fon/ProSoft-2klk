using System.Net.Sockets;
using System.Text.Json;

namespace Common.Communication
{
    public class Receiver
    {
        private StreamReader reader;

        public Receiver(Socket socket)
        {
            reader = new StreamReader(new NetworkStream(socket));
        }

        public T Receive<T>()
        {
            string json = reader.ReadLine();
            if (json == null)
                throw new IOException("Veza je prekinuta.");
            return JsonSerializer.Deserialize<T>(json);
        }

        // Argument/Rezultat stignu kao JsonElement, ovim ih pretvaramo u pravi tip
        public static T Convert<T>(object obj)
        {
            return ((JsonElement)obj).Deserialize<T>();
        }
    }
}
