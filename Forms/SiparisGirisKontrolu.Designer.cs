namespace DepoSevkiyatSistemi.Forms
{
    partial class SiparisGirisKontrolu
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
            txtMusteriAdi = new TextBox();
            txtAdres = new TextBox();
            label2 = new Label();
            label3 = new Label();
            cmbOncelik = new ComboBox();
            btnMusteriEkle = new Button();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            cmbMusteri = new ComboBox();
            txtSiparisNo = new TextBox();
            dtpTeslim = new DateTimePicker();
            chkEkspres = new CheckBox();
            label7 = new Label();
            label8 = new Label();
            cmbUrun = new ComboBox();
            nudMiktar = new NumericUpDown();
            btnKalemEkle = new Button();
            lstKalemler = new ListBox();
            btnSiparisKaydet = new Button();
            dgvSiparisler = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)nudMiktar).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvSiparisler).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(30, 27);
            label1.Name = "label1";
            label1.Size = new Size(85, 20);
            label1.TabIndex = 0;
            label1.Text = "Müşteri Adı";
            // 
            // txtMusteriAdi
            // 
            txtMusteriAdi.Location = new Point(120, 24);
            txtMusteriAdi.Name = "txtMusteriAdi";
            txtMusteriAdi.Size = new Size(125, 27);
            txtMusteriAdi.TabIndex = 1;
            // 
            // txtAdres
            // 
            txtAdres.Location = new Point(120, 69);
            txtAdres.Name = "txtAdres";
            txtAdres.Size = new Size(125, 27);
            txtAdres.TabIndex = 2;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(30, 63);
            label2.Name = "label2";
            label2.Size = new Size(47, 20);
            label2.TabIndex = 3;
            label2.Text = "Adres";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(34, 117);
            label3.Name = "label3";
            label3.Size = new Size(58, 20);
            label3.TabIndex = 4;
            label3.Text = "Öncelik";
            // 
            // cmbOncelik
            // 
            cmbOncelik.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbOncelik.FormattingEnabled = true;
            cmbOncelik.Location = new Point(118, 123);
            cmbOncelik.Name = "cmbOncelik";
            cmbOncelik.Size = new Size(151, 28);
            cmbOncelik.TabIndex = 5;
            // 
            // btnMusteriEkle
            // 
            btnMusteriEkle.BackColor = Color.FromArgb(242, 140, 40);
            btnMusteriEkle.FlatAppearance.BorderSize = 0;
            btnMusteriEkle.FlatStyle = FlatStyle.Flat;
            btnMusteriEkle.ForeColor = Color.White;
            btnMusteriEkle.Location = new Point(308, 48);
            btnMusteriEkle.Name = "btnMusteriEkle";
            btnMusteriEkle.Size = new Size(123, 35);
            btnMusteriEkle.TabIndex = 6;
            btnMusteriEkle.Text = "Müşteri Ekle";
            btnMusteriEkle.UseVisualStyleBackColor = false;
            btnMusteriEkle.Click += btnMusteriEkle_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(34, 183);
            label4.Name = "label4";
            label4.Size = new Size(58, 20);
            label4.TabIndex = 7;
            label4.Text = "Müşteri";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(34, 230);
            label5.Name = "label5";
            label5.Size = new Size(77, 20);
            label5.TabIndex = 8;
            label5.Text = "Sipariş No";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(34, 268);
            label6.Name = "label6";
            label6.Size = new Size(90, 20);
            label6.TabIndex = 9;
            label6.Text = "Teslim Tarihi";
            // 
            // cmbMusteri
            // 
            cmbMusteri.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbMusteri.FormattingEnabled = true;
            cmbMusteri.Location = new Point(120, 183);
            cmbMusteri.Name = "cmbMusteri";
            cmbMusteri.Size = new Size(151, 28);
            cmbMusteri.TabIndex = 10;
            // 
            // txtSiparisNo
            // 
            txtSiparisNo.Location = new Point(120, 227);
            txtSiparisNo.MaxLength = 5;
            txtSiparisNo.Name = "txtSiparisNo";
            txtSiparisNo.Size = new Size(125, 27);
            txtSiparisNo.TabIndex = 11;
            txtSiparisNo.Text = "S-";
            // 
            // dtpTeslim
            // 
            dtpTeslim.Location = new Point(137, 267);
            dtpTeslim.Name = "dtpTeslim";
            dtpTeslim.Size = new Size(250, 27);
            dtpTeslim.TabIndex = 12;
            // 
            // chkEkspres
            // 
            chkEkspres.AutoSize = true;
            chkEkspres.Location = new Point(389, 207);
            chkEkspres.Name = "chkEkspres";
            chkEkspres.Size = new Size(126, 24);
            chkEkspres.TabIndex = 13;
            chkEkspres.Text = "Ekspres sipariş";
            chkEkspres.UseVisualStyleBackColor = true;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(34, 306);
            label7.Name = "label7";
            label7.Size = new Size(40, 20);
            label7.TabIndex = 14;
            label7.Text = "Ürün";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(31, 329);
            label8.Name = "label8";
            label8.Size = new Size(51, 20);
            label8.TabIndex = 15;
            label8.Text = "Miktar";
            // 
            // cmbUrun
            // 
            cmbUrun.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbUrun.FormattingEnabled = true;
            cmbUrun.Location = new Point(116, 302);
            cmbUrun.Name = "cmbUrun";
            cmbUrun.Size = new Size(151, 28);
            cmbUrun.TabIndex = 16;
            // 
            // nudMiktar
            // 
            nudMiktar.Location = new Point(107, 337);
            nudMiktar.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            nudMiktar.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudMiktar.Name = "nudMiktar";
            nudMiktar.Size = new Size(150, 27);
            nudMiktar.TabIndex = 17;
            nudMiktar.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // btnKalemEkle
            // 
            btnKalemEkle.BackColor = Color.FromArgb(31, 48, 68);
            btnKalemEkle.FlatAppearance.BorderSize = 0;
            btnKalemEkle.FlatStyle = FlatStyle.Flat;
            btnKalemEkle.ForeColor = Color.White;
            btnKalemEkle.Location = new Point(309, 319);
            btnKalemEkle.Name = "btnKalemEkle";
            btnKalemEkle.Size = new Size(94, 29);
            btnKalemEkle.TabIndex = 18;
            btnKalemEkle.Text = "Kalem Ekle";
            btnKalemEkle.UseVisualStyleBackColor = false;
            btnKalemEkle.Click += btnKalemEkle_Click;
            // 
            // lstKalemler
            // 
            lstKalemler.FormattingEnabled = true;
            lstKalemler.Location = new Point(420, 268);
            lstKalemler.Name = "lstKalemler";
            lstKalemler.Size = new Size(150, 104);
            lstKalemler.TabIndex = 19;
            // 
            // btnSiparisKaydet
            // 
            btnSiparisKaydet.BackColor = Color.FromArgb(242, 140, 40);
            btnSiparisKaydet.FlatAppearance.BorderSize = 0;
            btnSiparisKaydet.FlatStyle = FlatStyle.Flat;
            btnSiparisKaydet.ForeColor = Color.White;
            btnSiparisKaydet.Location = new Point(607, 297);
            btnSiparisKaydet.Name = "btnSiparisKaydet";
            btnSiparisKaydet.Size = new Size(121, 29);
            btnSiparisKaydet.TabIndex = 20;
            btnSiparisKaydet.Text = "Sipariş Kaydet";
            btnSiparisKaydet.UseVisualStyleBackColor = false;
            btnSiparisKaydet.Click += btnSiparisKaydet_Click;
            // 
            // dgvSiparisler
            // 
            dgvSiparisler.AllowUserToAddRows = false;
            dgvSiparisler.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvSiparisler.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvSiparisler.Dock = DockStyle.Bottom;
            dgvSiparisler.Location = new Point(0, 450);
            dgvSiparisler.Name = "dgvSiparisler";
            dgvSiparisler.ReadOnly = true;
            dgvSiparisler.RowHeadersWidth = 51;
            dgvSiparisler.Size = new Size(950, 100);
            dgvSiparisler.TabIndex = 21;
            // 
            // SiparisGirisKontrolu
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(dgvSiparisler);
            Controls.Add(btnSiparisKaydet);
            Controls.Add(lstKalemler);
            Controls.Add(btnKalemEkle);
            Controls.Add(nudMiktar);
            Controls.Add(cmbUrun);
            Controls.Add(label8);
            Controls.Add(label7);
            Controls.Add(chkEkspres);
            Controls.Add(dtpTeslim);
            Controls.Add(txtSiparisNo);
            Controls.Add(cmbMusteri);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(btnMusteriEkle);
            Controls.Add(cmbOncelik);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(txtAdres);
            Controls.Add(txtMusteriAdi);
            Controls.Add(label1);
            Name = "SiparisGirisKontrolu";
            Size = new Size(950, 550);
            ((System.ComponentModel.ISupportInitialize)nudMiktar).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvSiparisler).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox txtMusteriAdi;
        private TextBox txtAdres;
        private Label label2;
        private Label label3;
        private ComboBox cmbOncelik;
        private Button btnMusteriEkle;
        private Label label4;
        private Label label5;
        private Label label6;
        private ComboBox cmbMusteri;
        private TextBox txtSiparisNo;
        private DateTimePicker dtpTeslim;
        private CheckBox chkEkspres;
        private Label label7;
        private Label label8;
        private ComboBox cmbUrun;
        private NumericUpDown nudMiktar;
        private Button btnKalemEkle;
        private ListBox lstKalemler;
        private Button btnSiparisKaydet;
        private DataGridView dgvSiparisler;
    }
}
