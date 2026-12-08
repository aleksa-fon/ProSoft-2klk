using Common.Communication;
using Common.Domain;

namespace Klijent
{
    public partial class FrmKlijent : Form
    {
        private Button[,] dugmad = new Button[3, 3];

        public FrmKlijent()
        {
            InitializeComponent();
            NapraviTabelu();
        }

        private void NapraviTabelu()
        {
            for (int r = 0; r < 3; r++)
            {
                for (int k = 0; k < 3; k++)
                {
                    Button dugme = new Button
                    {
                        Width = 60,
                        Height = 60,
                        Location = new Point(20 + k * 65, 20 + r * 65),
                        Font = new Font("Segoe UI", 14F, FontStyle.Bold),
                        Tag = new Polje { Red = r, Kolona = k }
                    };
                    dugme.Click += Polje_Click;

                    Controls.Add(dugme);
                    dugmad[r, k] = dugme;
                }
            }
        }

        private void Polje_Click(object sender, EventArgs e)
        {
            Button dugme = (Button)sender;
            Polje polje = (Polje)dugme.Tag;

            try
            {
                Response response = Communication.Instance.Proveri(polje);

                if (!response.Uspeh)
                {
                    MessageBox.Show(response.Greska);
                    return;
                }

                RezultatPoteza r = Receiver.Convert<RezultatPoteza>(response.Rezultat);

                dugme.Text = r.Cifra.ToString();
                dugme.BackColor = r.Cifra == -1 ? Color.LightCoral : Color.LightGreen;
                dugme.Enabled = false;
                lblPokusaji.Text = "Preostalo pokušaja: " + r.PreostaloPokusaja;

                if (r.Kraj) KrajIgre(r);
            }
            catch
            {
                MessageBox.Show("Greška u komunikaciji sa serverom.");
            }
        }
        private void KrajIgre(RezultatPoteza r)
        {
            foreach (Button dugme in dugmad)
                dugme.Enabled = false;

            if (r.Pobeda)
            {
                MessageBox.Show($"Pobedili ste! Šifra za novi nivo je: {r.Sifra}");
            }
            else
            {
                foreach (Polje p in r.SkriveneCifre)
                {
                    Button dugme = dugmad[p.Red, p.Kolona];
                    dugme.Text = p.Cifra.ToString();
                    dugme.BackColor = Color.Gold;
                }
                MessageBox.Show("Izgubili ste. Žuta polja su pozicije skrivenih cifara.");
            }

            Close();
        }
        private void FrmKlijent_FormClosing(object sender, FormClosingEventArgs e)
        {
            Communication.Instance.Zatvori();
        }
    }
}