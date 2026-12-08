using Common.Communication;
using Common.Domain;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Server
{
    public partial class FrmServer : Form
    {
        private Server server;

        public FrmServer()
        {
            InitializeComponent();
        }
        public FrmServer(Administrator admin)
        {
            InitializeComponent();
            lblAdmin.Text = $"Administraotor: {admin.Ime} {admin.Prezime} ({admin.Email})";
            PripremiTabelu();
        }

        private void PripremiTabelu()
        {
            dgvTabela.ColumnCount = 3;
            dgvTabela.Rows.Add(3);

            foreach (DataGridViewColumn kolona in dgvTabela.Columns)
            {
                kolona.Width = 60;
                ((DataGridViewTextBoxColumn)kolona).MaxInputLength = 1;
            }
            foreach (DataGridViewRow red in dgvTabela.Rows)
                red.Height = 60;

            dgvTabela.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvTabela.DefaultCellStyle.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
        }

        private List<Polje> ProcitajCifre()
        {
            List<Polje> cifre = new List<Polje>();

            for (int r = 0; r < 3; r++)
            {
                for (int k = 0; k < 3; k++)
                {
                    string tekst = dgvTabela.Rows[r].Cells[k].Value?.ToString().Trim();
                    if (string.IsNullOrEmpty(tekst))
                        continue;

                    if (!char.IsDigit(tekst[0]))
                    {
                        MessageBox.Show($"U polju ({r}, {k}) mora biti cifra.");
                        return null;
                    }

                    cifre.Add(new Polje { Red = r, Kolona = k, Cifra = int.Parse(tekst) });
                }
            }

            if (cifre.Count != 3)
            {
                MessageBox.Show("Morate uneti tačno 3 cifre.");
                return null;
            }

            if (cifre.Select(c => c.Cifra).Distinct().Count() != 3)
            {
                MessageBox.Show("Cifre ne smeju da se ponavljaju.");
                return null;
            }

            return cifre;
        }
        private void FrmServer_FormClosing(object sender, FormClosingEventArgs e)
        {
            server.Stop();
        }

        private void btnPokreni_Click(object sender, EventArgs e)
        {
            dgvTabela.EndEdit();

            List<Polje> tajna = ProcitajCifre();
            if (tajna == null)
                return;

            if (server == null)
            {
                server = new Server(this);
                server.Start();
            }
            server.NovaIgra(tajna);

            dgvTabela.ReadOnly = true;
            btnPokreni.Enabled = false;
            MessageBox.Show("Igra je pokrenuta. Igrač može da počne.");
        }

        public void IgraZavrsena()
        {
            Invoke(new Action(() =>
            {
                foreach (DataGridViewRow red in dgvTabela.Rows)
                    foreach (DataGridViewCell celija in red.Cells)
                        celija.Value = null;

                dgvTabela.ReadOnly = false;
                btnPokreni.Enabled = true;
                Text = "Server - igra završena, unesite nove cifre";
            }));
        }
    }
}
