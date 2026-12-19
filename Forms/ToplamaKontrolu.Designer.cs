namespace DepoSevkiyatSistemi.Forms
{
    partial class ToplamaKontrolu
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
            label1 = new Label();
            cmbSiparis = new ComboBox();
            cmbStrateji = new ComboBox();
            label2 = new Label();
            lblOzet = new Label();
            btnListeOlustur = new Button();
            dgvToplama = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgvToplama).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(53, 27);
            label1.Name = "label1";
            label1.Size = new Size(53, 20);
            label1.TabIndex = 0;
            label1.Text = "Sipariş";
            // 
            // cmbSiparis
            // 
            cmbSiparis.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbSiparis.FormattingEnabled = true;
            cmbSiparis.Location = new Point(152, 19);
            cmbSiparis.Name = "cmbSiparis";
            cmbSiparis.Size = new Size(372, 28);
            cmbSiparis.TabIndex = 1;
            // 
            // cmbStrateji
            // 
            cmbStrateji.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbStrateji.FormattingEnabled = true;
            cmbStrateji.Location = new Point(152, 71);
            cmbStrateji.Name = "cmbStrateji";
            cmbStrateji.Size = new Size(372, 28);
            cmbStrateji.TabIndex = 2;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(53, 79);
            label2.Name = "label2";
            label2.Size = new Size(56, 20);
            label2.TabIndex = 3;
            label2.Text = "Strateji";
            // 
            // lblOzet
            // 
            lblOzet.AutoSize = true;
            lblOzet.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblOzet.Location = new Point(187, 144);
            lblOzet.Name = "lblOzet";
            lblOzet.Size = new Size(0, 20);
            lblOzet.TabIndex = 4;
            // 
            // btnListeOlustur
            // 
            btnListeOlustur.BackColor = Color.FromArgb(242, 140, 40);
            btnListeOlustur.FlatAppearance.BorderSize = 0;
            btnListeOlustur.FlatStyle = FlatStyle.Flat;
            btnListeOlustur.ForeColor = Color.White;
            btnListeOlustur.Location = new Point(588, 41);
            btnListeOlustur.Name = "btnListeOlustur";
            btnListeOlustur.Size = new Size(211, 29);
            btnListeOlustur.TabIndex = 5;
            btnListeOlustur.Text = "Toplama Listesi Oluştur";
            btnListeOlustur.UseVisualStyleBackColor = false;
            btnListeOlustur.Click += btnListeOlustur_Click;
            // 
            // dgvToplama
            // 
            dgvToplama.AllowUserToAddRows = false;
            dgvToplama.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvToplama.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvToplama.Dock = DockStyle.Bottom;
            dgvToplama.Location = new Point(0, 223);
            dgvToplama.Name = "dgvToplama";
            dgvToplama.ReadOnly = true;
            dgvToplama.RowHeadersWidth = 51;
            dgvToplama.Size = new Size(982, 380);
            dgvToplama.TabIndex = 6;
            // 
            // ToplamaKontrolu
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(dgvToplama);
            Controls.Add(btnListeOlustur);
            Controls.Add(lblOzet);
            Controls.Add(label2);
            Controls.Add(cmbStrateji);
            Controls.Add(cmbSiparis);
            Controls.Add(label1);
            Name = "ToplamaKontrolu";
            Size = new Size(982, 603);
            ((System.ComponentModel.ISupportInitialize)dgvToplama).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private ComboBox cmbSiparis;
        private ComboBox cmbStrateji;
        private Label label2;
        private Label lblOzet;
        private Button btnListeOlustur;
        private DataGridView dgvToplama;
    }
}
