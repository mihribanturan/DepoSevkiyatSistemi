using DepoSevkiyatSistemi.Exceptions;
using DepoSevkiyatSistemi.Services;
using System;
using System.Collections.Generic;
using System.Text;

namespace DepoSevkiyatSistemi.Models
{
    public class Siparis
    {
        private readonly List<SiparisKalemi> _kalemler = new List<SiparisKalemi>();

        public string SiparisNo { get; }
        public Musteri Musteri { get; }
        public DateTime SiparisTarihi { get; }
        public DateTime TeslimTarihi { get; }
        public bool Ekspres { get; }
        public SiparisDurumu Durum { get; private set; }

        // Dışarıdan sadece okunabilir, ekleme sadece KalemEkle ile yapılır
        public IReadOnlyList<SiparisKalemi> Kalemler => _kalemler;

        public Siparis(string siparisNo, Musteri musteri, DateTime teslimTarihi, bool ekspres = false)
        {
            if (string.IsNullOrWhiteSpace(siparisNo))
                throw new GecersizSiparisException("Sipariş numarası boş olamaz.");
            if (musteri == null)
                throw new GecersizSiparisException("Sipariş için müşteri seçilmeli.");
            if (teslimTarihi.Date < DateTime.Today)
                throw new GecersizSiparisException("Teslim tarihi geçmişte olamaz.");
            if (!Dogrulayici.SiparisNoGecerliMi(siparisNo))
                throw new GecersizSiparisException("Sipariş no 'S-' ile başlayıp 3 rakam içermeli (örn. S-001).");

            SiparisNo = siparisNo;
            Musteri = musteri;
            SiparisTarihi = DateTime.Now;
            TeslimTarihi = teslimTarihi;
            Ekspres = ekspres;
            Durum = SiparisDurumu.Beklemede;
        }
        public Siparis(string siparisNo, Musteri musteri, DateTime siparisTarihi,
               DateTime teslimTarihi, bool ekspres, SiparisDurumu durum,
               IEnumerable<SiparisKalemi> kalemler)
        {
            SiparisNo = siparisNo;
            Musteri = musteri ?? throw new ArgumentNullException(nameof(musteri));
            SiparisTarihi = siparisTarihi;
            TeslimTarihi = teslimTarihi;
            Ekspres = ekspres;
            Durum = durum;
            _kalemler.AddRange(kalemler);
        }
        public void KalemEkle(Urun urun, int miktar)
        {
            if (Durum != SiparisDurumu.Beklemede)
                throw new GecersizSiparisException("Sadece beklemedeki siparişe ürün eklenebilir.");
            _kalemler.Add(new SiparisKalemi(urun, miktar));
        }

        public void DurumGuncelle(SiparisDurumu yeniDurum)
        {
            if (yeniDurum <= Durum)
                throw new GecersizSiparisException("Sipariş durumu geri alınamaz.");
            if (_kalemler.Count == 0)
                throw new GecersizSiparisException("Ürünsüz sipariş işleme alınamaz.");
            Durum = yeniDurum;
        }
        public override string ToString()
    => $"{SiparisNo} - {Musteri.Ad} - Teslim: {TeslimTarihi:dd.MM.yyyy}{(Ekspres ? " (EKSPRES)" : "")}";
    }
}
