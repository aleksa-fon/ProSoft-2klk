using Common.Communication;

namespace Klijent
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            int redniBroj;
            try
            {
                Communication.Instance.Connect();
                Response response = Communication.Instance.Povezi();

                if (!response.Uspeh)
                {
                    MessageBox.Show(response.Greska);
                    Communication.Instance.Zatvori();
                    return;
                }

                redniBroj = Receiver.Convert<int>(response.Rezultat);
            }
            catch
            {
                MessageBox.Show("Server nije pokrenut.");
                return;
            }

            Application.Run(new FrmKlijent(redniBroj));
        }
    }
}
