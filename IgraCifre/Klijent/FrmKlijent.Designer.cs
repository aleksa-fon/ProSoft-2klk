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
            lblPokusaji = new Label();
            SuspendLayout();
            // 
            // lblPokusaji
            // 
            lblPokusaji.AutoSize = true;
            lblPokusaji.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblPokusaji.Location = new Point(20, 230);
            lblPokusaji.Name = "lblPokusaji";
            lblPokusaji.Text = "Preostalo pokušaja: 5";
            // 
            // FrmKlijent
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(235, 265);
            Controls.Add(lblPokusaji);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "FrmKlijent";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Pogodi pozicije";
            FormClosing += FrmKlijent_FormClosing;
            ResumeLayout(false);
            PerformLayout();
        }

        

        #endregion

        private Label lblPokusaji;
    }
}