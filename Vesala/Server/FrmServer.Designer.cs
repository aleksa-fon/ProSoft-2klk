namespace Server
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
            label1 = new Label();
            btnPokreni = new Button();
            lblIgrac1 = new Label();
            lblIgrac2 = new Label();
            SuspendLayout();
            //
            // label1
            //
            label1.AutoSize = true;
            label1.Location = new Point(20, 20);
            label1.Name = "label1";
            label1.Text = "Zadata reč";
            //
            // btnPokreni
            //
            btnPokreni.Location = new Point(20, 125);
            btnPokreni.Name = "btnPokreni";
            btnPokreni.Size = new Size(150, 30);
            btnPokreni.TabIndex = 0;
            btnPokreni.Text = "Pokreni";
            btnPokreni.UseVisualStyleBackColor = true;
            btnPokreni.Click += btnPokreni_Click;
            //
            // lblIgrac1
            //
            lblIgrac1.AutoSize = true;
            lblIgrac1.Location = new Point(20, 175);
            lblIgrac1.Name = "lblIgrac1";
            lblIgrac1.Text = "Prvi korisnik: broj pokušaja / broj pogođenih";
            //
            // lblIgrac2
            //
            lblIgrac2.AutoSize = true;
            lblIgrac2.Location = new Point(20, 205);
            lblIgrac2.Name = "lblIgrac2";
            lblIgrac2.Text = "Drugi korisnik: broj pokušaja / broj pogođenih";
            //
            // FrmServer
            //
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(390, 245);
            Controls.Add(label1);
            Controls.Add(btnPokreni);
            Controls.Add(lblIgrac1);
            Controls.Add(lblIgrac2);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "FrmServer";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "SERVER PROGRAM";
            FormClosing += FrmServer_FormClosing;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Button btnPokreni;
        private Label lblIgrac1;
        private Label lblIgrac2;
    }
}
