namespace Server
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Server server = new Server();
            server.Start();

            Console.WriteLine("Server je pokrenut (port 9993). Pritisnite ENTER za gašenje.");
            Console.ReadLine();

            server.Stop();
        }
    }
}