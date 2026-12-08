namespace Server
{
    public partial class FrmServer : Form
    {
        private Server server;
        private Label[] polja = new Label[5];

        public FrmServer()
        {
            InitializeComponent();
            NapraviPolja();
        }

        private void NapraviPolja()
        {
            for (int i = 0; i < 5; i++)
            {
                Label polje = new Label
                {
                    Width = 60,
                    Height = 60,
                    Location = new Point(20 + i * 70, 50),
                    BorderStyle = BorderStyle.FixedSingle,
                    BackColor = Color.White,
                    Font = new Font("Segoe UI", 18F, FontStyle.Bold),
                    TextAlign = ContentAlignment.MiddleCenter
                };
                Controls.Add(polje);
                polja[i] = polje;
            }
        }

        private void btnPokreni_Click(object sender, EventArgs e)
        {
            server = new Server(this);
            server.Start();

            for (int i = 0; i < 5; i++)
                polja[i].Text = server.Rec[i].ToString();

            btnPokreni.Enabled = false;
        }

        public void PrikaziStanje(int redniBroj, int pokusaji, int pogodjeni)
        {
            Invoke(new Action(() =>
            {
                if (redniBroj == 1)
                    lblIgrac1.Text = $"Prvi korisnik: broj pokušaja / broj pogođenih ({pokusaji}/{pogodjeni})";
                else
                    lblIgrac2.Text = $"Drugi korisnik: broj pokušaja / broj pogođenih ({pokusaji}/{pogodjeni})";
            }));
        }

        public void PrikaziKraj(string poruka)
        {
            Invoke(new Action(() => Text = "KRAJ: " + poruka));
        }

        private void FrmServer_FormClosing(object sender, FormClosingEventArgs e)
        {
            server?.Stop();
        }
    }
}
