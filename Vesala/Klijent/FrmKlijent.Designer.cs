namespace Klijent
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
            lblKoriscena = new Label();
            lblPokusaji = new Label();
            label1 = new Label();
            txtSlovo = new TextBox();
            btnPosalji = new Button();
            lblStatus = new Label();
            SuspendLayout();
            //
            // lblKoriscena
            //
            lblKoriscena.AutoSize = true;
            lblKoriscena.Location = new Point(20, 120);
            lblKoriscena.Name = "lblKoriscena";
            lblKoriscena.Text = "korišćena slova:";
            //
            // lblPokusaji
            //
            lblPokusaji.AutoSize = true;
            lblPokusaji.Location = new Point(20, 150);
            lblPokusaji.Name = "lblPokusaji";
            lblPokusaji.Text = "preostali broj pokušaja: 10";
            //
            // label1
            //
            label1.AutoSize = true;
            label1.Location = new Point(20, 185);
            label1.Name = "label1";
            label1.Text = "slovo";
            //
            // txtSlovo
            //
            txtSlovo.CharacterCasing = CharacterCasing.Upper;
            txtSlovo.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            txtSlovo.Location = new Point(20, 205);
            txtSlovo.MaxLength = 1;
            txtSlovo.Name = "txtSlovo";
            txtSlovo.Size = new Size(60, 39);
            txtSlovo.TabIndex = 0;
            txtSlovo.TextAlign = HorizontalAlignment.Center;
            //
            // btnPosalji
            //
            btnPosalji.Location = new Point(95, 210);
            btnPosalji.Name = "btnPosalji";
            btnPosalji.Size = new Size(90, 30);
            btnPosalji.TabIndex = 1;
            btnPosalji.Text = "pošalji";
            btnPosalji.UseVisualStyleBackColor = true;
            btnPosalji.Click += btnPosalji_Click;
            //
            // lblStatus
            //
            lblStatus.AutoSize = true;
            lblStatus.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblStatus.Location = new Point(20, 260);
            lblStatus.Name = "lblStatus";
            lblStatus.Text = "";
            //
            // FrmKlijent
            //
            AcceptButton = btnPosalji;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(420, 295);
            Controls.Add(lblKoriscena);
            Controls.Add(lblPokusaji);
            Controls.Add(label1);
            Controls.Add(txtSlovo);
            Controls.Add(btnPosalji);
            Controls.Add(lblStatus);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "FrmKlijent";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Vešala";
            Load += FrmKlijent_Load;
            FormClosing += FrmKlijent_FormClosing;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblKoriscena;
        private Label lblPokusaji;
        private Label label1;
        private TextBox txtSlovo;
        private Button btnPosalji;
        private Label lblStatus;
    }
}
