namespace Klijent
{
    partial class FrmIgra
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
            lblLegenda = new Label();
            SuspendLayout();
            // 
            // lblPokusaji
            // 
            lblPokusaji.AutoSize = true;
            lblPokusaji.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblPokusaji.Name = "lblPokusaji";
            lblPokusaji.Text = "Preostalo pokušaja:";
            // 
            // lblLegenda
            // 
            lblLegenda.AutoSize = true;
            lblLegenda.Name = "lblLegenda";
            lblLegenda.Text = "Zeleno * = pogođeno   Crveno X = promašeno   Belo = slobodno";
            // 
            // FrmIgra
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(300, 300);
            Controls.Add(lblPokusaji);
            Controls.Add(lblLegenda);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "FrmIgra";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Igra pogađanja";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblPokusaji;
        private Label lblLegenda;
    }
}