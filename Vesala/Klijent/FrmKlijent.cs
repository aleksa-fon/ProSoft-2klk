using Common.Communication;
using Common.Domain;

namespace Klijent
{
    public partial class FrmKlijent : Form
    {
        private Label[] polja = new Label[5];
        private List<char> iskoriscena = new List<char>();
        private bool zatvaram = false;

        public FrmKlijent(int redniBroj)
        {
            InitializeComponent();
            Text = $"Vešala - igrač {redniBroj}";
            NapraviPolja();
        }

        private void NapraviPolja()
        {
            for (int i = 0; i < 5; i++)
            {
                Label naslov = new Label
                {
                    Text = $"{i + 1}. slovo",
                    AutoSize = true,
                    Location = new Point(25 + i * 80, 15)
                };
                Controls.Add(naslov);

                Label polje = new Label
                {
                    Width = 60,
                    Height = 60,
                    Location = new Point(20 + i * 80, 40),
                    BorderStyle = BorderStyle.FixedSingle,
                    BackColor = Color.White,
                    Font = new Font("Segoe UI", 18F, FontStyle.Bold),
                    TextAlign = ContentAlignment.MiddleCenter
                };
                Controls.Add(polje);
                polja[i] = polje;
            }
        }

        private void FrmKlijent_Load(object sender, EventArgs e)
        {
            new Thread(Osluskuj) { IsBackground = true }.Start();
        }

        // Stalno čita sve što server pošalje: odgovore na slova i kraj igre
        private void Osluskuj()
        {
            try
            {
                while (true)
                {
                    Response response = Communication.Instance.Primi();

                    switch (response.Operation)
                    {
                        case Operation.Pogodi:
                            if (!response.Uspeh)
                            {
                                Invoke(new Action(() => MessageBox.Show(response.Greska)));
                            }
                            else
                            {
                                RezultatPoteza r = Receiver.Convert<RezultatPoteza>(response.Rezultat);
                                Invoke(new Action(() => PrikaziRezultat(r)));
                            }
                            break;

                        case Operation.Kraj:
                            string poruka = Receiver.Convert<string>(response.Rezultat);
                            Invoke(new Action(() => PrikaziKraj(poruka)));
                            break;
                    }
                }
            }
            catch
            {
                if (!zatvaram)
                {
                    Invoke(new Action(() =>
                    {
                        MessageBox.Show("Veza sa serverom je prekinuta.");
                        Close();
                    }));
                }
            }
        }

        private void PrikaziRezultat(RezultatPoteza r)
        {
            foreach (Slovo s in r.Pogodjena)
                polja[s.Pozicija].Text = s.Znak.ToString();

            iskoriscena.Add(r.Znak);
            lblKoriscena.Text = "korišćena slova: " + string.Join(", ", iskoriscena);
            lblPokusaji.Text = "preostali broj pokušaja: " + r.PreostaloPokusaja;

            if (r.Zavrsio)
            {
                txtSlovo.Enabled = false;
                btnPosalji.Enabled = false;
                lblStatus.Text = r.PogodioRec
                    ? "Pogodili ste reč! Čeka se drugi igrač..."
                    : "Potrošili ste sve pokušaje. Čeka se drugi igrač...";
            }
        }

        private void PrikaziKraj(string poruka)
        {
            txtSlovo.Enabled = false;
            btnPosalji.Enabled = false;
            lblStatus.Text = poruka;
            MessageBox.Show(poruka, "Kraj igre");
        }

        private void btnPosalji_Click(object sender, EventArgs e)
        {
            string tekst = txtSlovo.Text.Trim();
            if (tekst.Length != 1 || !char.IsLetter(tekst[0]))
            {
                MessageBox.Show("Unesite jedno slovo.");
                return;
            }

            try
            {
                Communication.Instance.PosaljiSlovo(char.ToUpper(tekst[0]));
                txtSlovo.Clear();
                txtSlovo.Focus();
            }
            catch
            {
                MessageBox.Show("Greška pri slanju.");
            }
        }

        private void FrmKlijent_FormClosing(object sender, FormClosingEventArgs e)
        {
            zatvaram = true;
            Communication.Instance.Zatvori();
        }
    }
}
