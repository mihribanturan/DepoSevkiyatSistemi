namespace DepoSevkiyatSistemi
{
    partial class AnaForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AnaForm));
            tabControl1 = new TabControl();
            tabUrunStok = new TabPage();
            urunStokKontrolu1 = new DepoSevkiyatSistemi.Forms.UrunStokKontrolu();
            tabSiparisGirisi = new TabPage();
            siparisGirisKontrolu1 = new DepoSevkiyatSistemi.Forms.SiparisGirisKontrolu();
            tabOncelik = new TabPage();
            oncelikKontrolu1 = new DepoSevkiyatSistemi.Forms.OnceliklendirmeKontrolu();
            tabToplama = new TabPage();
            toplamaKontrolu1 = new DepoSevkiyatSistemi.Forms.ToplamaKontrolu();
            tabPaketleme = new TabPage();
            paketlemeKontrolu1 = new DepoSevkiyatSistemi.Forms.PaketlemeKontrolu();
            pnlUst = new Panel();
            picLogo = new PictureBox();
            label1 = new Label();
            lblBaslik = new Label();
            tabControl1.SuspendLayout();
            tabUrunStok.SuspendLayout();
            tabSiparisGirisi.SuspendLayout();
            tabOncelik.SuspendLayout();
            tabToplama.SuspendLayout();
            tabPaketleme.SuspendLayout();
            pnlUst.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picLogo).BeginInit();
            SuspendLayout();
            // 
            // tabControl1
            // 
            tabControl1.Controls.Add(tabUrunStok);
            tabControl1.Controls.Add(tabSiparisGirisi);
            tabControl1.Controls.Add(tabOncelik);
            tabControl1.Controls.Add(tabToplama);
            tabControl1.Controls.Add(tabPaketleme);
            tabControl1.Dock = DockStyle.Fill;
            tabControl1.Location = new Point(0, 70);
            tabControl1.Name = "tabControl1";
            tabControl1.SelectedIndex = 0;
            tabControl1.Size = new Size(982, 533);
            tabControl1.TabIndex = 0;
            // 
            // tabUrunStok
            // 
            tabUrunStok.BackColor = Color.FromArgb(244, 246, 249);
            tabUrunStok.Controls.Add(urunStokKontrolu1);
            tabUrunStok.Location = new Point(4, 29);
            tabUrunStok.Name = "tabUrunStok";
            tabUrunStok.Padding = new Padding(3);
            tabUrunStok.Size = new Size(974, 500);
            tabUrunStok.TabIndex = 0;
            tabUrunStok.Text = "Ürün ve Stok";
            // 
            // urunStokKontrolu1
            // 
            urunStokKontrolu1.BackColor = Color.FromArgb(244, 246, 249);
            urunStokKontrolu1.Dock = DockStyle.Fill;
            urunStokKontrolu1.Location = new Point(3, 3);
            urunStokKontrolu1.Name = "urunStokKontrolu1";
            urunStokKontrolu1.Size = new Size(968, 494);
            urunStokKontrolu1.TabIndex = 0;
            // 
            // tabSiparisGirisi
            // 
            tabSiparisGirisi.Controls.Add(siparisGirisKontrolu1);
            tabSiparisGirisi.Location = new Point(4, 29);
            tabSiparisGirisi.Name = "tabSiparisGirisi";
            tabSiparisGirisi.Padding = new Padding(3);
            tabSiparisGirisi.Size = new Size(974, 500);
            tabSiparisGirisi.TabIndex = 1;
            tabSiparisGirisi.Text = "Sipariş Girişi";
            tabSiparisGirisi.UseVisualStyleBackColor = true;
            // 
            // siparisGirisKontrolu1
            // 
            siparisGirisKontrolu1.BackColor = Color.FromArgb(244, 246, 249);
            siparisGirisKontrolu1.Dock = DockStyle.Fill;
            siparisGirisKontrolu1.Location = new Point(3, 3);
            siparisGirisKontrolu1.Name = "siparisGirisKontrolu1";
            siparisGirisKontrolu1.Size = new Size(968, 494);
            siparisGirisKontrolu1.TabIndex = 0;
            // 
            // tabOncelik
            // 
            tabOncelik.Controls.Add(oncelikKontrolu1);
            tabOncelik.Location = new Point(4, 29);
            tabOncelik.Name = "tabOncelik";
            tabOncelik.Padding = new Padding(3);
            tabOncelik.Size = new Size(974, 500);
            tabOncelik.TabIndex = 2;
            tabOncelik.Text = "Önceliklendirme";
            tabOncelik.UseVisualStyleBackColor = true;
            // 
            // oncelikKontrolu1
            // 
            oncelikKontrolu1.BackColor = Color.FromArgb(244, 246, 249);
            oncelikKontrolu1.Dock = DockStyle.Fill;
            oncelikKontrolu1.Location = new Point(3, 3);
            oncelikKontrolu1.Name = "oncelikKontrolu1";
            oncelikKontrolu1.Size = new Size(968, 494);
            oncelikKontrolu1.TabIndex = 0;
            // 
            // tabToplama
            // 
            tabToplama.Controls.Add(toplamaKontrolu1);
            tabToplama.Location = new Point(4, 29);
            tabToplama.Name = "tabToplama";
            tabToplama.Padding = new Padding(3);
            tabToplama.Size = new Size(974, 500);
            tabToplama.TabIndex = 3;
            tabToplama.Text = "Toplama";
            tabToplama.UseVisualStyleBackColor = true;
            // 
            // toplamaKontrolu1
            // 
            toplamaKontrolu1.BackColor = Color.FromArgb(244, 246, 249);
            toplamaKontrolu1.Dock = DockStyle.Fill;
            toplamaKontrolu1.Location = new Point(3, 3);
            toplamaKontrolu1.Name = "toplamaKontrolu1";
            toplamaKontrolu1.Size = new Size(968, 494);
            toplamaKontrolu1.TabIndex = 0;
            // 
            // tabPaketleme
            // 
            tabPaketleme.Controls.Add(paketlemeKontrolu1);
            tabPaketleme.Location = new Point(4, 29);
            tabPaketleme.Name = "tabPaketleme";
            tabPaketleme.Padding = new Padding(3);
            tabPaketleme.Size = new Size(974, 500);
            tabPaketleme.TabIndex = 4;
            tabPaketleme.Text = "Paketleme ve Belgeler";
            tabPaketleme.UseVisualStyleBackColor = true;
            // 
            // paketlemeKontrolu1
            // 
            paketlemeKontrolu1.BackColor = Color.FromArgb(244, 246, 249);
            paketlemeKontrolu1.Dock = DockStyle.Fill;
            paketlemeKontrolu1.Location = new Point(3, 3);
            paketlemeKontrolu1.Name = "paketlemeKontrolu1";
            paketlemeKontrolu1.Size = new Size(968, 494);
            paketlemeKontrolu1.TabIndex = 0;
            // 
            // pnlUst
            // 
            pnlUst.BackColor = Color.FromArgb(31, 42, 68);
            pnlUst.Controls.Add(picLogo);
            pnlUst.Controls.Add(label1);
            pnlUst.Controls.Add(lblBaslik);
            pnlUst.Dock = DockStyle.Top;
            pnlUst.Location = new Point(0, 0);
            pnlUst.Name = "pnlUst";
            pnlUst.Size = new Size(982, 70);
            pnlUst.TabIndex = 2;
            // 
            // picLogo
            // 
            picLogo.BackColor = Color.Transparent;
            picLogo.Image = (Image)resources.GetObject("picLogo.Image");
            picLogo.Location = new Point(16, 11);
            picLogo.Name = "picLogo";
            picLogo.Size = new Size(48, 48);
            picLogo.SizeMode = PictureBoxSizeMode.Zoom;
            picLogo.TabIndex = 2;
            picLogo.TabStop = false;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 9F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 162);
            label1.ForeColor = Color.White;
            label1.Location = new Point(93, 41);
            label1.Name = "label1";
            label1.Size = new Size(312, 20);
            label1.TabIndex = 1;
            label1.Text = "Sipariş Toplama ve Paketleme (Outbound)";
            // 
            // lblBaslik
            // 
            lblBaslik.AutoSize = true;
            lblBaslik.Font = new Font("Segoe UI", 18F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 162);
            lblBaslik.ForeColor = Color.White;
            lblBaslik.Location = new Point(65, 0);
            lblBaslik.Name = "lblBaslik";
            lblBaslik.Size = new Size(366, 41);
            lblBaslik.TabIndex = 0;
            lblBaslik.Text = "DEPO SEVKİYAT SİSTEMİ";
            // 
            // AnaForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(244, 246, 249);
            ClientSize = new Size(982, 603);
            Controls.Add(tabControl1);
            Controls.Add(pnlUst);
            Name = "AnaForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Depo Sevkiyat Sistemi";
            tabControl1.ResumeLayout(false);
            tabUrunStok.ResumeLayout(false);
            tabSiparisGirisi.ResumeLayout(false);
            tabOncelik.ResumeLayout(false);
            tabToplama.ResumeLayout(false);
            tabPaketleme.ResumeLayout(false);
            pnlUst.ResumeLayout(false);
            pnlUst.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picLogo).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private TabControl tabControl1;
        private TabPage tabUrunStok;
        private TabPage tabSiparisGirisi;
        private TabPage tabOncelik;
        private TabPage tabToplama;
        private TabPage tabPaketleme;
        private Forms.UrunStokKontrolu urunStokKontrolu1;
        private Forms.SiparisGirisKontrolu siparisGirisKontrolu1;
        private Forms.OnceliklendirmeKontrolu oncelikKontrolu1;
        private Forms.ToplamaKontrolu toplamaKontrolu1;
        private Forms.PaketlemeKontrolu paketlemeKontrolu1;
        private Panel pnlUst;
        private PictureBox picLogo;
        private Label label1;
        private Label lblBaslik;
    }
}
