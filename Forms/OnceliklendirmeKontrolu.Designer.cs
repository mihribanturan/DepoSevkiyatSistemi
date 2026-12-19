namespace DepoSevkiyatSistemi.Forms
{
    partial class OnceliklendirmeKontrolu
    {
        /// <summary> 
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            btnYenile = new Button();
            lblAciklama = new Label();
            dgvOncelik = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgvOncelik).BeginInit();
            SuspendLayout();
            // 
            // btnYenile
            // 
            btnYenile.BackColor = Color.FromArgb(31, 48, 68);
            btnYenile.FlatAppearance.BorderSize = 0;
            btnYenile.FlatStyle = FlatStyle.Flat;
            btnYenile.ForeColor = Color.White;
            btnYenile.Location = new Point(104, 61);
            btnYenile.Name = "btnYenile";
            btnYenile.Size = new Size(173, 29);
            btnYenile.TabIndex = 0;
            btnYenile.Text = "Listeyi Yenile";
            btnYenile.UseVisualStyleBackColor = false;
            btnYenile.Click += btnYenile_Click;
            // 
            // lblAciklama
            // 
            lblAciklama.AutoSize = true;
            lblAciklama.Location = new Point(112, 118);
            lblAciklama.Name = "lblAciklama";
            lblAciklama.Size = new Size(446, 20);
            lblAciklama.TabIndex = 1;
            lblAciklama.Text = "Puan = müşteri önceliği x100 + eksprs 200 + teslim tarihi yakınlığı ";
            // 
            // dgvOncelik
            // 
            dgvOncelik.AllowUserToAddRows = false;
            dgvOncelik.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvOncelik.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvOncelik.Dock = DockStyle.Bottom;
            dgvOncelik.Location = new Point(0, 453);
            dgvOncelik.Name = "dgvOncelik";
            dgvOncelik.ReadOnly = true;
            dgvOncelik.RowHeadersWidth = 51;
            dgvOncelik.Size = new Size(982, 150);
            dgvOncelik.TabIndex = 2;
            // 
            // OnceliklendirmeKontrolu
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(dgvOncelik);
            Controls.Add(lblAciklama);
            Controls.Add(btnYenile);
            Name = "OnceliklendirmeKontrolu";
            Size = new Size(982, 603);
            ((System.ComponentModel.ISupportInitialize)dgvOncelik).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnYenile;
        private Label lblAciklama;
        private DataGridView dgvOncelik;
    }
}
