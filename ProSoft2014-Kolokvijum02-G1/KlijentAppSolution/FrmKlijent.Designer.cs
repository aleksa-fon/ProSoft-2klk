namespace KlijentAppKolokvijum
{
    partial class FrmKlijent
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
            lblVeza = new Label();
            groupBox1 = new GroupBox();
            btnObrisi = new Button();
            lblIzbrisani = new Label();
            lblUkupno = new Label();
            lblIgra = new Label();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // lblVeza
            // 
            lblVeza.AutoSize = true;
            lblVeza.Location = new Point(12, 9);
            lblVeza.Name = "lblVeza";
            lblVeza.Text = "Klijent je povezan sa serverom!";
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(btnObrisi);
            groupBox1.Controls.Add(lblIzbrisani);
            groupBox1.Controls.Add(lblUkupno);
            groupBox1.Controls.Add(lblIgra);
            groupBox1.Location = new Point(12, 30);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(380, 190);
            groupBox1.TabStop = false;
            // 
            // btnObrisi
            // 
            btnObrisi.Location = new Point(15, 20);
            btnObrisi.Name = "btnObrisi";
            btnObrisi.Size = new Size(100, 30);
            btnObrisi.TabIndex = 0;
            btnObrisi.Text = "Obriši broj";
            btnObrisi.Click += btnObrisi_Click;
            btnObrisi.UseVisualStyleBackColor = true;
            // 
            // lblIzbrisani
            // 
            lblIzbrisani.AutoSize = true;
            lblIzbrisani.Location = new Point(15, 70);
            lblIzbrisani.Name = "lblIzbrisani";
            lblIzbrisani.Text = "Brojevi koje je korisnik izbrisao:";
            // 
            // lblUkupno
            // 
            lblUkupno.AutoSize = true;
            lblUkupno.Location = new Point(15, 100);
            lblUkupno.Name = "lblUkupno";
            lblUkupno.Text = "Ukupno izbrisanih brojeva:";
            // 
            // lblIgra
            // 
            lblIgra.AutoSize = true;
            lblIgra.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblIgra.Location = new Point(15, 135);
            lblIgra.Name = "lblIgra";
            lblIgra.Text = "IGRA JE U TOKU!";
            // 
            // FrmKlijent
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(404, 232);
            Controls.Add(lblVeza);
            Controls.Add(groupBox1);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "FrmKlijent";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Klijent aplikacija";
            Load += FrmKlijent_Load;
            FormClosing += FrmKlijent_FormClosing;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblVeza;
        private GroupBox groupBox1;
        private Button btnObrisi;
        private Label lblIzbrisani;
        private Label lblUkupno;
        private Label lblIgra;
    }
}