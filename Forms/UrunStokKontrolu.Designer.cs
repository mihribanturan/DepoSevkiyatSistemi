namespace DepoSevkiyatSistemi.Forms
{
    partial class UrunStokKontrolu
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
            txtBarkod = new TextBox();
            label2 = new Label();
            txtUrunAdi = new TextBox();
            btnUrunEkle = new Button();
            label3 = new Label();
            cmbUrun = new ComboBox();
            label4 = new Label();
            nudMiktar = new NumericUpDown();
            label5 = new Label();
            dtpGiris = new DateTimePicker();
            label6 = new Label();
            label7 = new Label();
            nudKoridor = new NumericUpDown();
            nudRaf = new NumericUpDown();
            btnStokGir = new Button();
            dgvStok = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)nudMiktar).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudKoridor).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudRaf).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvStok).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(95, 27);
            label1.Name = "label1";
            label1.Size = new Size(56, 20);
            label1.TabIndex = 0;
            label1.Text = "Barkod";
            // 
            // txtBarkod
            // 
            txtBarkod.Location = new Point(180, 20);
            txtBarkod.Name = "txtBarkod";
            txtBarkod.Size = new Size(125, 27);
            txtBarkod.TabIndex = 1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(95, 63);
            label2.Name = "label2";
            label2.Size = new Size(67, 20);
            label2.TabIndex = 2;
            label2.Text = "Ürün Adı";
            // 
            // txtUrunAdi
            // 
            txtUrunAdi.Location = new Point(180, 63);
            txtUrunAdi.Name = "txtUrunAdi";
            txtUrunAdi.Size = new Size(125, 27);
            txtUrunAdi.TabIndex = 3;
            // 
            // btnUrunEkle
            // 
            btnUrunEkle.BackColor = Color.FromArgb(242, 140, 40);
            btnUrunEkle.FlatAppearance.BorderSize = 0;
            btnUrunEkle.FlatStyle = FlatStyle.Flat;
            btnUrunEkle.ForeColor = Color.White;
            btnUrunEkle.Location = new Point(336, 44);
            btnUrunEkle.Name = "btnUrunEkle";
            btnUrunEkle.Size = new Size(94, 29);
            btnUrunEkle.TabIndex = 4;
            btnUrunEkle.Text = "Ürün Ekle";
            btnUrunEkle.UseVisualStyleBackColor = false;
            btnUrunEkle.Click += btnUrunEkle_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(95, 119);
            label3.Name = "label3";
            label3.Size = new Size(40, 20);
            label3.TabIndex = 5;
            label3.Text = "Ürün";
            // 
            // cmbUrun
            // 
            cmbUrun.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbUrun.FormattingEnabled = true;
            cmbUrun.Location = new Point(177, 111);
            cmbUrun.Name = "cmbUrun";
            cmbUrun.Size = new Size(151, 28);
            cmbUrun.TabIndex = 6;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(95, 162);
            label4.Name = "label4";
            label4.Size = new Size(51, 20);
            label4.TabIndex = 7;
            label4.Text = "Miktar";
            // 
            // nudMiktar
            // 
            nudMiktar.Location = new Point(176, 155);
            nudMiktar.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            nudMiktar.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudMiktar.Name = "nudMiktar";
            nudMiktar.Size = new Size(150, 27);
            nudMiktar.TabIndex = 8;
            nudMiktar.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(95, 202);
            label5.Name = "label5";
            label5.Size = new Size(77, 20);
            label5.TabIndex = 9;
            label5.Text = "Giriş Tarihi";
            // 
            // dtpGiris
            // 
            dtpGiris.Location = new Point(180, 202);
            dtpGiris.Name = "dtpGiris";
            dtpGiris.Size = new Size(250, 27);
            dtpGiris.TabIndex = 10;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(456, 119);
            label6.Name = "label6";
            label6.Size = new Size(59, 20);
            label6.TabIndex = 11;
            label6.Text = "Koridor";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(456, 155);
            label7.Name = "label7";
            label7.Size = new Size(31, 20);
            label7.TabIndex = 12;
            label7.Text = "Raf";
            // 
            // nudKoridor
            // 
            nudKoridor.Location = new Point(591, 119);
            nudKoridor.Maximum = new decimal(new int[] { 20, 0, 0, 0 });
            nudKoridor.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudKoridor.Name = "nudKoridor";
            nudKoridor.Size = new Size(150, 27);
            nudKoridor.TabIndex = 13;
            nudKoridor.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // nudRaf
            // 
            nudRaf.Location = new Point(591, 162);
            nudRaf.Maximum = new decimal(new int[] { 50, 0, 0, 0 });
            nudRaf.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudRaf.Name = "nudRaf";
            nudRaf.Size = new Size(150, 27);
            nudRaf.TabIndex = 14;
            nudRaf.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // btnStokGir
            // 
            btnStokGir.BackColor = Color.FromArgb(242, 140, 40);
            btnStokGir.FlatAppearance.BorderSize = 0;
            btnStokGir.FlatStyle = FlatStyle.Flat;
            btnStokGir.ForeColor = Color.White;
            btnStokGir.Location = new Point(776, 131);
            btnStokGir.Name = "btnStokGir";
            btnStokGir.Size = new Size(94, 29);
            btnStokGir.TabIndex = 15;
            btnStokGir.Text = "Stok Girişi";
            btnStokGir.UseVisualStyleBackColor = false;
            btnStokGir.Click += btnStokGir_Click;
            // 
            // dgvStok
            // 
            dgvStok.AllowUserToAddRows = false;
            dgvStok.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvStok.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvStok.Dock = DockStyle.Bottom;
            dgvStok.Location = new Point(0, 354);
            dgvStok.Name = "dgvStok";
            dgvStok.ReadOnly = true;
            dgvStok.RowHeadersWidth = 51;
            dgvStok.Size = new Size(950, 196);
            dgvStok.TabIndex = 16;
            // 
            // UrunStokKontrolu
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(dgvStok);
            Controls.Add(btnStokGir);
            Controls.Add(nudRaf);
            Controls.Add(nudKoridor);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(dtpGiris);
            Controls.Add(label5);
            Controls.Add(nudMiktar);
            Controls.Add(label4);
            Controls.Add(cmbUrun);
            Controls.Add(label3);
            Controls.Add(btnUrunEkle);
            Controls.Add(txtUrunAdi);
            Controls.Add(label2);
            Controls.Add(txtBarkod);
            Controls.Add(label1);
            Name = "UrunStokKontrolu";
            Size = new Size(950, 550);
            ((System.ComponentModel.ISupportInitialize)nudMiktar).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudKoridor).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudRaf).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvStok).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox txtBarkod;
        private Label label2;
        private TextBox txtUrunAdi;
        private Button btnUrunEkle;
        private Label label3;
        private ComboBox cmbUrun;
        private Label label4;
        private NumericUpDown nudMiktar;
        private Label label5;
        private DateTimePicker dtpGiris;
        private Label label6;
        private Label label7;
        private NumericUpDown nudKoridor;
        private NumericUpDown nudRaf;
        private Button btnStokGir;
        private DataGridView dgvStok;
    }
}
