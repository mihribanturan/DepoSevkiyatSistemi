namespace DepoSevkiyatSistemi.Forms
{
    partial class PaketlemeKontrolu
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
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            cmbSiparis = new ComboBox();
            cmbBelge = new ComboBox();
            cmbPaket = new ComboBox();
            nudAgirlik = new NumericUpDown();
            nudKoli = new NumericUpDown();
            btnPaketle = new Button();
            btnBelgeGoster = new Button();
            txtBelge = new TextBox();
            btnSevkEt = new Button();
            ((System.ComponentModel.ISupportInitialize)nudAgirlik).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudKoli).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(50, 31);
            label1.Name = "label1";
            label1.Size = new Size(125, 20);
            label1.TabIndex = 0;
            label1.Text = "Toplanmış Sipariş";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(50, 64);
            label2.Name = "label2";
            label2.Size = new Size(76, 20);
            label2.TabIndex = 1;
            label2.Text = "Koli Sayısı";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(50, 117);
            label3.Name = "label3";
            label3.Size = new Size(86, 20);
            label3.TabIndex = 2;
            label3.Text = "Ağırlık (kg) ";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(50, 207);
            label4.Name = "label4";
            label4.Size = new Size(80, 20);
            label4.TabIndex = 3;
            label4.Text = "Belge Türü";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(50, 246);
            label5.Name = "label5";
            label5.Size = new Size(44, 20);
            label5.TabIndex = 4;
            label5.Text = "Paket";
            // 
            // cmbSiparis
            // 
            cmbSiparis.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbSiparis.FormattingEnabled = true;
            cmbSiparis.Location = new Point(197, 31);
            cmbSiparis.Name = "cmbSiparis";
            cmbSiparis.Size = new Size(151, 28);
            cmbSiparis.TabIndex = 5;
            // 
            // cmbBelge
            // 
            cmbBelge.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbBelge.FormattingEnabled = true;
            cmbBelge.Location = new Point(197, 204);
            cmbBelge.Name = "cmbBelge";
            cmbBelge.Size = new Size(151, 28);
            cmbBelge.TabIndex = 6;
            // 
            // cmbPaket
            // 
            cmbPaket.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbPaket.FormattingEnabled = true;
            cmbPaket.Location = new Point(197, 246);
            cmbPaket.Name = "cmbPaket";
            cmbPaket.Size = new Size(151, 28);
            cmbPaket.TabIndex = 7;
            // 
            // nudAgirlik
            // 
            nudAgirlik.DecimalPlaces = 1;
            nudAgirlik.Location = new Point(197, 115);
            nudAgirlik.Maximum = new decimal(new int[] { 10000, 0, 0, 0 });
            nudAgirlik.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudAgirlik.Name = "nudAgirlik";
            nudAgirlik.Size = new Size(150, 27);
            nudAgirlik.TabIndex = 8;
            nudAgirlik.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // nudKoli
            // 
            nudKoli.Location = new Point(197, 67);
            nudKoli.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudKoli.Name = "nudKoli";
            nudKoli.Size = new Size(150, 27);
            nudKoli.TabIndex = 9;
            nudKoli.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // btnPaketle
            // 
            btnPaketle.BackColor = Color.FromArgb(242, 140, 40);
            btnPaketle.FlatAppearance.BorderSize = 0;
            btnPaketle.FlatStyle = FlatStyle.Flat;
            btnPaketle.ForeColor = Color.White;
            btnPaketle.Location = new Point(435, 65);
            btnPaketle.Name = "btnPaketle";
            btnPaketle.Size = new Size(94, 29);
            btnPaketle.TabIndex = 10;
            btnPaketle.Text = "Paketle";
            btnPaketle.UseVisualStyleBackColor = false;
            btnPaketle.Click += btnPaketle_Click;
            // 
            // btnBelgeGoster
            // 
            btnBelgeGoster.BackColor = Color.FromArgb(31, 48, 68);
            btnBelgeGoster.FlatAppearance.BorderSize = 0;
            btnBelgeGoster.FlatStyle = FlatStyle.Flat;
            btnBelgeGoster.ForeColor = Color.White;
            btnBelgeGoster.Location = new Point(435, 199);
            btnBelgeGoster.Name = "btnBelgeGoster";
            btnBelgeGoster.Size = new Size(125, 28);
            btnBelgeGoster.TabIndex = 11;
            btnBelgeGoster.Text = "Belgeyi Göster";
            btnBelgeGoster.UseVisualStyleBackColor = false;
            btnBelgeGoster.Click += btnBelgeGoster_Click;
            // 
            // txtBelge
            // 
            txtBelge.Dock = DockStyle.Bottom;
            txtBelge.Font = new Font("Consolas", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 162);
            txtBelge.Location = new Point(0, 353);
            txtBelge.Multiline = true;
            txtBelge.Name = "txtBelge";
            txtBelge.ReadOnly = true;
            txtBelge.ScrollBars = ScrollBars.Vertical;
            txtBelge.Size = new Size(982, 250);
            txtBelge.TabIndex = 12;
            // 
            // btnSevkEt
            // 
            btnSevkEt.BackColor = Color.FromArgb(242, 140, 40);
            btnSevkEt.FlatAppearance.BorderSize = 0;
            btnSevkEt.FlatStyle = FlatStyle.Flat;
            btnSevkEt.ForeColor = Color.White;
            btnSevkEt.Location = new Point(669, 122);
            btnSevkEt.Name = "btnSevkEt";
            btnSevkEt.Size = new Size(115, 42);
            btnSevkEt.TabIndex = 13;
            btnSevkEt.Text = "Sevk Et";
            btnSevkEt.UseVisualStyleBackColor = false;
            btnSevkEt.Click += btnSevkEt_Click;
            // 
            // PaketlemeKontrolu
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(btnSevkEt);
            Controls.Add(txtBelge);
            Controls.Add(btnBelgeGoster);
            Controls.Add(btnPaketle);
            Controls.Add(nudKoli);
            Controls.Add(nudAgirlik);
            Controls.Add(cmbPaket);
            Controls.Add(cmbBelge);
            Controls.Add(cmbSiparis);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "PaketlemeKontrolu";
            Size = new Size(982, 603);
            ((System.ComponentModel.ISupportInitialize)nudAgirlik).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudKoli).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private ComboBox cmbSiparis;
        private ComboBox cmbBelge;
        private ComboBox cmbPaket;
        private NumericUpDown nudAgirlik;
        private NumericUpDown nudKoli;
        private Button btnPaketle;
        private Button btnBelgeGoster;
        private TextBox txtBelge;
        private Button btnSevkEt;
    }
}
