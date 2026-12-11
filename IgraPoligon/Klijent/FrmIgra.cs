using Common.Communication;
using Common.Domain;
using Common.Domain.Common.Domain;

namespace Klijent
{
    public partial class FrmIgra : Form
    {
        private const int VELICINA_POLJA = 60;
        private const int RAZMAK = 5;

        private int velicina;
        private Button[,] dugmad;

        public FrmIgra(int velicina, int maxPokusaja)
        {
            InitializeComponent();
            this.velicina = velicina;
            Text = $"Igra pogađanja - poligon {velicina}x{velicina}";
            NapraviTablu();
            lblPokusaji.Text = "Preostalo pokušaja: " + maxPokusaja;
        }

        private void NapraviTablu()
        {
            dugmad = new Button[velicina, velicina];
            int korak = VELICINA_POLJA + RAZMAK;

            for (int r = 0; r < velicina; r++)
            {
                for (int k = 0; k < velicina; k++)
                {
                    Button dugme = new Button
                    {
                        Width = VELICINA_POLJA,
                        Height = VELICINA_POLJA,
                        Location = new Point(20 + k * korak, 20 + r * korak),
                        Font = new Font("Segoe UI", 16F, FontStyle.Bold),
                        BackColor = Color.White,
                        Tag = new Polje { Red = r, Kolona = k }
                    };
                    dugme.Click += Polje_Click;

                    Controls.Add(dugme);
                    dugmad[r, k] = dugme;
                }
            }

            int dnoTable = 20 + velicina * korak;
            lblPokusaji.Location = new Point(20, dnoTable + 10);
            lblLegenda.Location = new Point(20, dnoTable + 40);

            ClientSize = new Size(Math.Max(40 + velicina * korak, 300), dnoTable + 75);
        }

        private void Polje_Click(object sender, EventArgs e)
        {
            Button dugme = (Button)sender;
            Polje polje = (Polje)dugme.Tag;

            try
            {
                Response response = Communication.Instance.Pogodi(polje);

                if (!response.Uspeh)
                {
                    MessageBox.Show(response.Greska ?? "Server je odbio potez.");
                    return;
                }

                RezultatPoteza r = Receiver.Convert<RezultatPoteza>(response.Rezultat);

                if (r.Pogodak)
                {
                    dugme.Text = "*";
                    dugme.BackColor = Color.LightGreen;
                }
                else
                {
                    dugme.Text = "X";
                    dugme.BackColor = Color.LightCoral;
                }
                dugme.Enabled = false;
                lblPokusaji.Text = "Preostalo pokušaja: " + r.PreostaloPokusaja;

                // korak 6: if (r.Kraj) KrajIgre(r);
            }
            catch
            {
                MessageBox.Show("Veza sa serverom je prekinuta.");
                Close();
            }
        }
    }
}