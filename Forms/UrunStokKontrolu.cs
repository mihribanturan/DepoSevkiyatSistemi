using DepoSevkiyatSistemi.Exceptions;
using DepoSevkiyatSistemi.Models;
using DepoSevkiyatSistemi.Services;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace DepoSevkiyatSistemi.Forms
{
    public partial class UrunStokKontrolu : UserControl
    {
        private DepoServisi _servis = null!;
        public UrunStokKontrolu()
        {
            InitializeComponent();
            GridStili.Uygula(dgvStok);
        }
        // AnaForm bu metotla ortak servisi verecek
        public void ServisiAyarla(DepoServisi servis)
        {
            _servis = servis;
            Yenile();
        }
        private void btnUrunEkle_Click(object sender, EventArgs e)
        {
            try
            {
                _servis.UrunEkle(txtBarkod.Text.Trim(), txtUrunAdi.Text);
                txtBarkod.Clear();
                txtUrunAdi.Clear();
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

        private void btnStokGir_Click(object sender, EventArgs e)
        {
            try
            {
                if (cmbUrun.SelectedItem is not Urun urun)
                    throw new ArgumentException("Önce bir ürün seçin.");

                _servis.StokGirisi(urun, (int)nudMiktar.Value, dtpGiris.Value,
                                   new Lokasyon((int)nudKoridor.Value, (int)nudRaf.Value));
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
             private void Yenile()
        {
            cmbUrun.DataSource = null;
            cmbUrun.DataSource = _servis.Urunler.ToList();

            dgvStok.DataSource = _servis.Partiler
                .Select(p => new
                {
                    Urun = p.Urun.Ad,
                    Miktar = p.Miktar,
                    GirisTarihi = p.GirisTarihi.ToShortDateString(),
                    Raf = p.Lokasyon.ToString()
                }).ToList();
        }
    }
}
