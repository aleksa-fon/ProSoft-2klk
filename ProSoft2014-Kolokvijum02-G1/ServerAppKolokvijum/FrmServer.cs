namespace ServerAppKolokvijum
{
    public partial class FrmServer : Form
    {
        private Server server;

        public FrmServer()
        {
            InitializeComponent();
        }

        private void btnUnesi_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtBroj.Text.Trim(), out int broj))
            {
                MessageBox.Show("Unesite ceo broj.");
                return;
            }

            string greska = Controller.Instance.DodajBroj(broj);
            if (greska != null)
            {
                MessageBox.Show(greska);
                return;
            }

            txtUneti.Text = Controller.Instance.Prikaz();
            txtBroj.Clear();
            txtBroj.Focus();
        }

        private void btnPokreni_Click(object sender, EventArgs e)
        {
            if (server == null)
            {
                if (Controller.Instance.BrojBrojeva != 4)
                {
                    MessageBox.Show("Pre pokretanja morate uneti tačno 4 broja.");
                    return;
                }
                server = new Server(this);
            }

            try
            {
                server.Start();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Greška pri pokretanju: " + ex.Message);
                return;
            }

            PrikaziStatus(true);
        }

        private void btnZaustavi_Click(object sender, EventArgs e)
        {
            server.Stop();
            PrikaziStatus(false);
        }

        private void PrikaziStatus(bool pokrenut)
        {
            if (pokrenut)
            {
                lblStatus.Text = "Server program je pokrenut!";
                lblStatus.ForeColor = Color.Green;
            }
            else
            {
                lblStatus.Text = "Server program nije pokrenut!";
                lblStatus.ForeColor = Color.Red;
            }

            btnPokreni.Enabled = !pokrenut;
            btnZaustavi.Enabled = pokrenut;
            btnUnesi.Enabled = false;
            txtBroj.Enabled = false;
        }

        public void OsveziListu(string prikaz)
        {
            Invoke(new Action(() => txtUneti.Text = prikaz));
        }

        public void PrikaziSviIzbrisani()
        {
            Invoke(new Action(() => lblPoruka.Text = "IZBRISANI SU SVI BROJEVI"));
        }

        private void FrmServer_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (btnZaustavi.Enabled)
                server.Stop();
        }
    }
}