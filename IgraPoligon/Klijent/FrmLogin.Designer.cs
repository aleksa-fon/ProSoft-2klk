using System.Xml.Linq;
using static System.Net.Mime.MediaTypeNames;

namespace Klijent
{
    partial class FrmLogin
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            label1 = new Label();
            txtEmail = new TextBox();
            label2 = new Label();
            txtSifra = new TextBox();
            label3 = new Label();
            cmbKategorija = new ComboBox();
            btnPrijava = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(20, 23);
            label1.Name = "label1";
            label1.Text = "Email:";
            // 
            // txtEmail
            // 
            txtEmail.Location = new Point(150, 20);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(200, 23);
            txtEmail.TabIndex = 0;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(20, 58);
            label2.Name = "label2";
            label2.Text = "Šifra:";
            // 
            // txtSifra
            // 
            txtSifra.Location = new Point(150, 55);
            txtSifra.Name = "txtSifra";
            txtSifra.Size = new Size(200, 23);
            txtSifra.TabIndex = 1;
            txtSifra.UseSystemPasswordChar = true;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(20, 93);
            label3.Name = "label3";
            label3.Text = "Kategorija poligona:";
            // 
            // cmbKategorija
            // 
            cmbKategorija.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbKategorija.Items.AddRange(new object[] { "3X3", "4X4", "5X5" });
            cmbKategorija.Location = new Point(150, 90);
            cmbKategorija.Name = "cmbKategorija";
            cmbKategorija.Size = new Size(200, 23);
            cmbKategorija.TabIndex = 2;
            // 
            // btnPrijava
            // 
            btnPrijava.Location = new Point(150, 130);
            btnPrijava.Name = "btnPrijava";
            btnPrijava.Size = new Size(200, 30);
            btnPrijava.TabIndex = 3;
            btnPrijava.Text = "Prijavi se";
            btnPrijava.UseVisualStyleBackColor = true;
            btnPrijava.Click += btnPrijava_Click;
            // 
            // FrmLogin
            // 
            AcceptButton = btnPrijava;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(374, 180);
            Controls.Add(label1);
            Controls.Add(txtEmail);
            Controls.Add(label2);
            Controls.Add(txtSifra);
            Controls.Add(label3);
            Controls.Add(cmbKategorija);
            Controls.Add(btnPrijava);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "FrmLogin";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Prijava";
            FormClosing += FrmLogin_FormClosing;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox txtEmail;
        private Label label2;
        private TextBox txtSifra;
        private Label label3;
        private ComboBox cmbKategorija;
        private Button btnPrijava;
    }
}