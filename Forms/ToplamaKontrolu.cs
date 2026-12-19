using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using DepoSevkiyatSistemi.Exceptions;
using DepoSevkiyatSistemi.Models;
using DepoSevkiyatSistemi.Services;
using DepoSevkiyatSistemi.Strategies;


namespace DepoSevkiyatSistemi.Forms
{
    public partial class ToplamaKontrolu : UserControl
    {

        private DepoServisi _servis = null!;
        public ToplamaKontrolu()
        {
            InitializeComponent();
            GridStili.Uygula(dgvToplama);

            // Polimorfizm: ComboBox'a ToplamaStratejisi türünde nesneler ekleniyor.
            // Görünen yazı, her sınıfın ToString() (yani Ad) değerinden gelir.
            cmbStrateji.Items.Add(new FifoStratejisi());
            cmbStrateji.Items.Add(new LifoStratejisi());
            cmbStrateji.SelectedIndex = 0;
        }
        public void ServisiAyarla(DepoServisi servis)
        {
            _servis = servis;
            Yenile();
        }

        public void Yenile()
        {
            cmbSiparis.DataSource = null;
            cmbSiparis.DataSource = _servis.BekleyenSiparisleriGetir();
        }
        private void btnListeOlustur_Click(object sender, EventArgs e)
        {
            try
            {
                if (cmbSiparis.SelectedItem is not Siparis siparis)
                    throw new GecersizSiparisException("Toplanacak bekleyen sipariş yok.");

                // Hangi strateji seçilirse seçilsin aynı çağrı yapılır (polimorfizm)
                var strateji = (ToplamaStratejisi)cmbStrateji.SelectedItem!;
                var liste = _servis.ToplamaListesiOlustur(siparis, strateji);

                lblOzet.Text = $"Sipariş: {siparis.SiparisNo}  |  {liste.StratejiAdi}  |  Toplam mesafe: {liste.ToplamMesafe}";

                dgvToplama.DataSource = liste.Satirlar
                    .Select((s, i) => new
                    {
                        Sira = i + 1,
                        Raf = s.Lokasyon.ToString(),
                        Urun = s.Urun.Ad,
                        Miktar = s.Miktar,
                        PartiGirisTarihi = s.Parti.GirisTarihi.ToShortDateString()
                    }).ToList();

                Yenile();
            }
          
            catch (YetersizStokException ex)
            {
                dgvToplama.DataSource = null;
                lblOzet.Text = string.Empty;
                MessageBox.Show(ex.Message, "Stok Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (GecersizSiparisException ex)
            {
                MessageBox.Show(ex.Message, "Sipariş Hatası", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (VeriTabaniException ex)
            {
                MessageBox.Show(ex.Message, "Veritabanı Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
