using Common.Communication;
using KlijentAppSolution;

namespace KlijentAppKolokvijum
{
    public partial class FrmKlijent : Form
    {
        private bool zatvaram = false;
        private List<int> izbrisani = new List<int>();

        public FrmKlijent()
        {
            InitializeComponent();
        }

        private void FrmKlijent_Load(object sender, EventArgs e)
        {
            new Thread(Osluskuj) { IsBackground = true }.Start();
        }

        private void btnObrisi_Click(object sender, EventArgs e)
        {
            try
            {
                Communication.Instance.ObrisiBroj();
            }
            catch
            {
                MessageBox.Show("Greška pri slanju zahteva.");
            }
        }

        private void Osluskuj()
        {
            try
            {
                while (true)
                {
                    Response response = Communication.Instance.Primi();

                    switch (response.Operation)
                    {
                        case Operation.ObrisiBroj:
                            if (response.Uspeh)
                            {
                                int broj = Reciever.Convert<int>(response.Rezultat);
                                Invoke(new Action(() => DodajIzbrisan(broj)));
                            }
                            else
                            {
                                Invoke(new Action(() => MessageBox.Show(response.Greska ?? "Server je odbio zahtev bez objašnjenja.")));
                            }
                            break;

                        case Operation.SviIzbrisani:
                            Invoke(new Action(KrajIgre));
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
                        lblVeza.Text = "Veza sa serverom je prekinuta!";
                        lblVeza.ForeColor = Color.Red;
                        btnObrisi.Enabled = false;
                    }));
                }
            }
        }

        private void DodajIzbrisan(int broj)
        {
            izbrisani.Add(broj);
            lblIzbrisani.Text = "Brojevi koje je korisnik izbrisao: " + string.Join(", ", izbrisani);
            lblUkupno.Text = "Ukupno izbrisanih brojeva: " + izbrisani.Count;
        }

        private void KrajIgre()
        {
            btnObrisi.Enabled = false;
            lblIgra.Text = "IGRA JE ZAVRŠENA";
            lblIgra.ForeColor = Color.Red;
        }

        private void FrmKlijent_FormClosing(object sender, FormClosingEventArgs e)
        {
            zatvaram = true;
            Communication.Instance.Zatvori();
        }
    }
}