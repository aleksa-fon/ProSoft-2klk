namespace ServerAppKolokvijum
{
    partial class FrmServer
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
            groupBox1 = new GroupBox();
            label1 = new Label();
            txtBroj = new TextBox();
            btnUnesi = new Button();
            label2 = new Label();
            txtUneti = new TextBox();
            groupBox2 = new GroupBox();
            lblStatus = new Label();
            btnPokreni = new Button();
            btnZaustavi = new Button();
            lblPoruka = new Label();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(label1);
            groupBox1.Controls.Add(txtBroj);
            groupBox1.Controls.Add(btnUnesi);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(txtUneti);
            groupBox1.Location = new Point(12, 12);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(340, 140);
            groupBox1.TabStop = false;
            groupBox1.Text = "Unos brojeva";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(10, 28);
            label1.Name = "label1";
            label1.Text = "Broj:";
            // 
            // txtBroj
            // 
            txtBroj.Location = new Point(110, 25);
            txtBroj.Name = "txtBroj";
            txtBroj.Size = new Size(210, 23);
            txtBroj.TabIndex = 0;
            // 
            // btnUnesi
            // 
            btnUnesi.Location = new Point(10, 60);
            btnUnesi.Name = "btnUnesi";
            btnUnesi.Size = new Size(90, 27);
            btnUnesi.TabIndex = 1;
            btnUnesi.Text = "Unesi broj";
            btnUnesi.UseVisualStyleBackColor = true;
            btnUnesi.Click += btnUnesi_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(10, 103);
            label2.Name = "label2";
            label2.Text = "Uneti brojevi:";
            // 
            // txtUneti
            // 
            txtUneti.Location = new Point(110, 100);
            txtUneti.Name = "txtUneti";
            txtUneti.ReadOnly = true;
            txtUneti.Size = new Size(210, 23);
            txtUneti.TabStop = false;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(lblStatus);
            groupBox2.Controls.Add(btnPokreni);
            groupBox2.Controls.Add(btnZaustavi);
            groupBox2.Location = new Point(12, 165);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(340, 110);
            groupBox2.TabStop = false;
            groupBox2.Text = "Server program status";
            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblStatus.ForeColor = Color.Red;
            lblStatus.Location = new Point(10, 30);
            lblStatus.Name = "lblStatus";
            lblStatus.Text = "Server program nije pokrenut!";
            // 
            // btnPokreni
            // 
            btnPokreni.Location = new Point(10, 65);
            btnPokreni.Name = "btnPokreni";
            btnPokreni.Size = new Size(150, 27);
            btnPokreni.TabIndex = 2;
            btnPokreni.Text = "Pokreni server program";
            btnPokreni.UseVisualStyleBackColor = true;
            btnPokreni.Click += btnPokreni_Click;
            // 
            // btnZaustavi
            // 
            btnZaustavi.Enabled = false;
            btnZaustavi.Location = new Point(175, 65);
            btnZaustavi.Name = "btnZaustavi";
            btnZaustavi.Size = new Size(150, 27);
            btnZaustavi.TabIndex = 3;
            btnZaustavi.Text = "Zaustavi server program";
            btnZaustavi.UseVisualStyleBackColor = true;
            btnZaustavi.Click += btnZaustavi_Click;
            // 
            // lblPoruka
            // 
            lblPoruka.AutoSize = true;
            lblPoruka.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblPoruka.ForeColor = Color.Red;
            lblPoruka.Location = new Point(12, 285);
            lblPoruka.Name = "lblPoruka";
            lblPoruka.Text = "";
            // 
            // FrmServer
            // 
            AcceptButton = btnUnesi;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(364, 320);
            Controls.Add(groupBox1);
            Controls.Add(groupBox2);
            Controls.Add(lblPoruka);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "FrmServer";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Server program";
            FormClosing += FrmServer_FormClosing;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private GroupBox groupBox1;
        private Label label1;
        private TextBox txtBroj;
        private Button btnUnesi;
        private Label label2;
        private TextBox txtUneti;
        private GroupBox groupBox2;
        private Label lblStatus;
        private Button btnPokreni;
        private Button btnZaustavi;
        private Label lblPoruka;
    }
}