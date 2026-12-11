using Common.Communication;
using Common.Domain;

namespace Klijent
{
    public partial class FrmLogin : Form
    {
        public FrmLogin()
        {
            InitializeComponent();
            cmbKategorija.SelectedIndex = 0;
        }

        private void btnPrijava_Click(object sender, EventArgs e)
        {
            string email = txtEmail.Text.Trim();
            string sifra = txtSifra.Text;

            if (!email.Contains('@'))
            {
                MessageBox.Show("Email adresa mora da sadrži znak @.");
                return;
            }

            if (sifra == "" || !char.IsDigit(sifra[0]))
            {
                MessageBox.Show("Šifra mora da počne cifrom.");
                return;
            }

            if (!sifra.Any(c => char.IsDigit(c) || c == '_'))
            {
                MessageBox.Show("Šifra mora da sadrži barem jednu cifru ili znak _.");
                return;
            }

            PodaciZaPrijavu podaci = new PodaciZaPrijavu
            {
                Email = email,
                Sifra = sifra,
                Velicina = cmbKategorija.SelectedIndex + 3
            };

            try
            {
                Communication.Instance.Connect();
                Response response = Communication.Instance.Login(podaci);

                if (!response.Uspeh)
                {
                    MessageBox.Show(response.Greska);
                    return;
                }

                int maxPokusaja = Receiver.Convert<int>(response.Rezultat);
                Hide();
                new FrmIgra(podaci.Velicina, maxPokusaja).ShowDialog();
                Close();   // korak 5: otvaranje table
            }
            catch
            {
                Communication.Instance.Zatvori();
                MessageBox.Show("Server nije dostupan.");
            }
        }

        private void FrmLogin_FormClosing(object sender, FormClosingEventArgs e)
        {
            Communication.Instance.Zatvori();
        }
    }
}