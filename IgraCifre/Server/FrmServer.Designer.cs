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
            lblAdmin = new Label();
            dgvTabela = new DataGridView();
            btnPokreni = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvTabela).BeginInit();
            SuspendLayout();
            // 
            // lblAdmin
            // 
            lblAdmin.AutoSize = true;
            lblAdmin.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblAdmin.Location = new Point(20, 15);
            lblAdmin.Name = "lblAdmin";
            lblAdmin.Text = "Administrator:";
            // 
            // dgvTabela
            // 
            dgvTabela.AllowUserToAddRows = false;
            dgvTabela.AllowUserToDeleteRows = false;
            dgvTabela.AllowUserToResizeColumns = false;
            dgvTabela.AllowUserToResizeRows = false;
            dgvTabela.ColumnHeadersVisible = false;
            dgvTabela.RowHeadersVisible = false;
            dgvTabela.ScrollBars = ScrollBars.None;
            dgvTabela.Location = new Point(20, 45);
            dgvTabela.Name = "dgvTabela";
            dgvTabela.Size = new Size(183, 183);
            dgvTabela.TabIndex = 0;
            // 
            // btnPokreni
            // 
            btnPokreni.Location = new Point(225, 45);
            btnPokreni.Name = "btnPokreni";
            btnPokreni.Size = new Size(120, 35);
            btnPokreni.TabIndex = 1;
            btnPokreni.Text = "Pokreni igru";
            btnPokreni.UseVisualStyleBackColor = true;
            btnPokreni.Click += btnPokreni_Click;
            // 
            // FrmServer
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(370, 250);
            Controls.Add(lblAdmin);
            Controls.Add(dgvTabela);
            Controls.Add(btnPokreni);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "FrmServer";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Server";
            FormClosing += FrmServer_FormClosing;
            ((System.ComponentModel.ISupportInitialize)dgvTabela).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        

        #endregion

        private Label lblAdmin;
        private DataGridView dgvTabela;
        private Button btnPokreni;
    }
}