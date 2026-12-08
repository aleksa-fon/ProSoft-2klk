using KlijentAppSolution;

namespace KlijentAppKolokvijum
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            try
            {
                Communication.Instance.Connect();
            }
            catch
            {
                MessageBox.Show("Server nije pokrenut.");
                return;
            }

            Application.Run(new FrmKlijent());
        }
    }
}