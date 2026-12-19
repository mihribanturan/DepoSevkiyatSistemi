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

namespace DepoSevkiyatSistemi.Forms
{
    public partial class SiparisGirisKontrolu : UserControl
    {

        private DepoServisi _servis = null!;
        // Taslak sipariş: kaydedilene kadar bu listede bekler
        private readonly List<(Urun Urun, int Miktar)> _taslakKalemler = new();
        public SiparisGirisKontrolu()
        {
            InitializeComponent();
            GridStili.Uygula(dgvSiparisler);
            cmbOncelik.DataSource = Enum.GetValues(typeof(MusteriOnceligi));
        }
        public void ServisiAyarla(DepoServisi servis)
        {
            _servis = servis;
            Yenile();
        }
        // Başka sekmeden bu sekmeye geçildiğinde listeleri güncellemek için public
        public void Yenile()
        {
            cmbMusteri.DataSource = null;
            cmbMusteri.DataSource = _servis.Musteriler.ToList();

            cmbUrun.DataSource = null;
            cmbUrun.DataSource = _servis.Urunler.ToList();

            dgvSiparisler.DataSource = _servis.Siparisler
                .Select(s => new
                {
                    SiparisNo = s.SiparisNo,
                    Musteri = s.Musteri.Ad,
                    Teslim = s.TeslimTarihi.ToShortDateString(),
                    Ekspres = s.Ekspres ? "Evet" : "Hayır",
                    KalemSayisi = s.Kalemler.Count,
                    Durum = s.Durum.ToString()
                }).ToList();
        }
        private void btnMusteriEkle_Click(object sender, EventArgs e)
        {
            try
            {
                var oncelik = (MusteriOnceligi)cmbOncelik.SelectedItem!;
                _servis.MusteriEkle(txtMusteriAdi.Text, txtAdres.Text, oncelik);
                txtMusteriAdi.Clear();
                txtAdres.Clear();
                Yenile();
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (VeriTabaniException ex)
            {
                MessageBox.Show(ex.Message, "Veritabanı Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnKalemEkle_Click(object sender, EventArgs e)
        {
            if (cmbUrun.SelectedItem is not Urun urun)
            {
                MessageBox.Show("Önce bir ürün seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            _taslakKalemler.Add((urun, (int)nudMiktar.Value));
            lstKalemler.Items.Add($"{urun.Ad} x{(int)nudMiktar.Value}");
        }

        private void btnSiparisKaydet_Click(object sender, EventArgs e)
        {
            try
            {
                if (cmbMusteri.SelectedItem is not Musteri musteri)
                    throw new GecersizSiparisException("Önce bir müşteri seçin.");
                if (_taslakKalemler.Count == 0)
                    throw new GecersizSiparisException("Siparişe en az bir kalem ekleyin.");

                var siparis = new Siparis(txtSiparisNo.Text.Trim(), musteri,
                                          dtpTeslim.Value, chkEkspres.Checked);
                foreach (var (urun, miktar) in _taslakKalemler)
                    siparis.KalemEkle(urun, miktar);

                _servis.SiparisEkle(siparis);

                _taslakKalemler.Clear();
                lstKalemler.Items.Clear();
                txtSiparisNo.Text = "S-";
                chkEkspres.Checked = false;
                Yenile();

                MessageBox.Show("Sipariş kaydedildi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (GecersizSiparisException ex)
            {
                MessageBox.Show(ex.Message, "Sipariş Hatası", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (VeriTabaniException ex)
            {
                MessageBox.Show(ex.Message, "Veritabanı Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
