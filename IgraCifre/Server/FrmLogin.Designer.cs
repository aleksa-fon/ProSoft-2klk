using System.Xml.Linq;
using static System.Net.Mime.MediaTypeNames;

namespace Server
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
            txtLozinka = new TextBox();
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
            txtEmail.Location = new Point(90, 20);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(200, 23);
            txtEmail.TabIndex = 0;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(20, 58);
            label2.Name = "label2";
            label2.Text = "Lozinka:";
            // 
            // txtLozinka
            // 
            txtLozinka.Location = new Point(90, 55);
            txtLozinka.Name = "txtLozinka";
            txtLozinka.Size = new Size(200, 23);
            txtLozinka.TabIndex = 1;
            txtLozinka.UseSystemPasswordChar = true;
            // 
            // btnPrijava
            // 
            btnPrijava.Location = new Point(90, 95);
            btnPrijava.Name = "btnPrijava";
            btnPrijava.Size = new Size(200, 30);
            btnPrijava.TabIndex = 2;
            btnPrijava.Text = "Prijavi se";
            btnPrijava.UseVisualStyleBackColor = true;
            btnPrijava.Click += btnPrijava_Click;
            // 
            // FrmLogin
            // 
            AcceptButton = btnPrijava;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(314, 145);
            Controls.Add(label1);
            Controls.Add(txtEmail);
            Controls.Add(label2);
            Controls.Add(txtLozinka);
            Controls.Add(btnPrijava);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "FrmLogin";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Server - prijava";
            ResumeLayout(false);
            PerformLayout();
        }

        

        #endregion

        private Label label1;
        private TextBox txtEmail;
        private Label label2;
        private TextBox txtLozinka;
        private Button btnPrijava;
    }
}