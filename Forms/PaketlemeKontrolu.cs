using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using DepoSevkiyatSistemi.Documents;
using DepoSevkiyatSistemi.Exceptions;
using DepoSevkiyatSistemi.Models;
using DepoSevkiyatSistemi.Services;


namespace DepoSevkiyatSistemi.Forms
{
    public partial class PaketlemeKontrolu : UserControl
    {
        private DepoServisi _servis = null!;

        public PaketlemeKontrolu()
        {
            InitializeComponent();
            cmbBelge.Items.Add("Sevk İrsaliyesi");
            cmbBelge.Items.Add("Kargo Etiketi");
            cmbBelge.SelectedIndex = 0;
        }
        public void ServisiAyarla(DepoServisi servis)
        {
            _servis = servis;
            Yenile();
        }

        public void Yenile()
        {
            cmbSiparis.DataSource = null;
            cmbSiparis.DataSource = _servis.ToplanmisSiparisleriGetir();
            cmbPaket.DisplayMember = "PaketNo";
            cmbPaket.DataSource = null;
            cmbPaket.DataSource = _servis.Paketler.ToList();
        }
        private void btnPaketle_Click(object sender, EventArgs e)
        {
            try
            {
                if (cmbSiparis.SelectedItem is not Siparis siparis)
                    throw new GecersizSiparisException("Paketlenecek toplanmış sipariş yok.");

                var paket = _servis.Paketle(siparis, (int)nudKoli.Value, (double)nudAgirlik.Value);
                Yenile();
                foreach (var oge in cmbPaket.Items)
                {
                    if (oge is Paket p && p.PaketNo == paket.PaketNo)
                        cmbPaket.SelectedItem = oge;
                }

                MessageBox.Show($"Paket oluşturuldu: {paket.PaketNo}", "Bilgi",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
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

        private void btnBelgeGoster_Click(object sender, EventArgs e)
        {
            if (cmbPaket.SelectedItem is not Paket paket)
            {
                MessageBox.Show("Önce paketlenmiş bir sipariş seçin.", "Uyarı",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Polimorfizm: değişken Belge türünde, içindeki nesne seçime göre değişir
            Belge belge = cmbBelge.SelectedIndex == 0
                ? new Irsaliye(paket)
                : new KargoEtiketi(paket);

            txtBelge.Text = belge.Yazdir();   // Aynı çağrı, farklı çıktı
        }

        private void btnSevkEt_Click(object sender, EventArgs e)
        {
            try
            {
                if (cmbPaket.SelectedItem is not Paket paket)
                    throw new GecersizSiparisException("Önce bir paket seçin.");

                _servis.SevkEt(paket);
                MessageBox.Show($"{paket.Siparis.SiparisNo} sevk edildi.", "Bilgi",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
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
