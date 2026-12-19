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
    public partial class OnceliklendirmeKontrolu : UserControl
    {
        private DepoServisi _servis = null!;

        public OnceliklendirmeKontrolu()
        {
            InitializeComponent();
            GridStili.Uygula(dgvOncelik);
        }
        public void ServisiAyarla(DepoServisi servis)
        {
            _servis = servis;
            Yenile();
        }

        public void Yenile()
        {
            var sirali = _servis.BekleyenSiparisleriGetir();

            dgvOncelik.DataSource = sirali
                .Select((s, i) => new
                {
                    Sira = i + 1,
                    SiparisNo = s.SiparisNo,
                    Musteri = s.Musteri.Ad,
                    MusteriOnceligi = s.Musteri.Oncelik.ToString(),
                    Ekspres = s.Ekspres ? "Evet" : "Hayır",
                    Teslim = s.TeslimTarihi.ToShortDateString(),
                    Puan = _servis.OncelikPuani(s)
                }).ToList();
        }
        private void btnYenile_Click(object sender, EventArgs e)
        {
            Yenile();

        }
    }
}
