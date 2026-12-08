using Common.Domain;

namespace Server
{
    public partial class FrmLogin : Form
    {
        public FrmLogin()
        {
            InitializeComponent();
        }

        

        private void btnPrijava_Click(object sender, EventArgs e)
        {
            Administrator admin = Controller.Instance.PrijaviAdmina(txtEmail.Text.Trim(), txtLozinka.Text);
            if(admin == null)
            {
                MessageBox.Show("Pogrešni kredencijali!");
                return;
            }

            Hide();
            new FrmServer(admin).ShowDialog();
            Close();
        }
    }
}
