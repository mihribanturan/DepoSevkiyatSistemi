using System;
using System.Collections.Generic;
using System.Text;
using DepoSevkiyatSistemi.Exceptions;
using DepoSevkiyatSistemi.Models;
using DepoSevkiyatSistemi.Strategies;
using DepoSevkiyatSistemi.Data;
using Microsoft.Data.SqlClient;

namespace DepoSevkiyatSistemi.Services
{
    public class DepoServisi
    {
        private readonly IRepository<Urun> _urunRepo = new UrunRepository();
        private readonly IRepository<Musteri> _musteriRepo = new MusteriRepository();
        private readonly StokRepository _stokRepo = new StokRepository();
        private readonly SiparisRepository _siparisRepo = new SiparisRepository();

        private readonly SiparisOnceliklendirici _onceliklendirici = new SiparisOnceliklendirici();
        private readonly RotaOptimizasyonu _rota = new RotaOptimizasyonu();
        public IReadOnlyList<Urun> Urunler => _urunRepo.Listele();
        public IReadOnlyList<Musteri> Musteriler => _musteriRepo.Listele();
        public IReadOnlyList<StokPartisi> Partiler => _stokRepo.Listele();
        public IReadOnlyList<Siparis> Siparisler => _siparisRepo.Listele();

        public Urun UrunEkle(string barkod, string ad)
        {
            var yeni = new Urun(0, barkod, ad);   // doğrulama (barkod, ad) burada çalışır
            return _urunRepo.Ekle(yeni);
        }

        public void StokGirisi(Urun urun, int miktar, DateTime girisTarihi, Lokasyon lokasyon)
        {
            _stokRepo.Ekle(new StokPartisi(urun, miktar, girisTarihi, lokasyon));
        }

        public int ToplamStok(Urun urun)
        {
            return _stokRepo.Listele().Where(p => p.Urun.Id == urun.Id).Sum(p => p.Miktar);
        }

        public Musteri MusteriEkle(string ad, string adres, MusteriOnceligi oncelik)
        {
            var yeni = new Musteri(0, ad, adres, oncelik);
            return _musteriRepo.Ekle(yeni);
        }

        public void SiparisEkle(Siparis siparis)
        {
            _siparisRepo.Ekle(siparis);   // aynı numara varsa GecersizSiparisException fırlar
        }

        public List<Siparis> BekleyenSiparisleriGetir()
        {
            var bekleyenler = _siparisRepo.Listele().Where(s => s.Durum == SiparisDurumu.Beklemede);
            return _onceliklendirici.Sirala(bekleyenler);
        }

        public int OncelikPuani(Siparis siparis) => _onceliklendirici.PuanHesapla(siparis);

        public ToplamaListesi ToplamaListesiOlustur(Siparis siparis, ToplamaStratejisi strateji)
        {
            if (siparis.Durum != SiparisDurumu.Beklemede)
                throw new GecersizSiparisException("Bu sipariş zaten işleme alınmış.");
            if (siparis.Kalemler.Count == 0)
                throw new GecersizSiparisException("Ürünsüz sipariş için liste oluşturulamaz.");

            var partiler = _stokRepo.Listele();

            var satirlar = strateji.SatirlariOlustur(siparis, partiler);

            var sirali = _rota.Optimize(satirlar);

            // 3) Bellekteki partilerden düş ve durumu doğrula
            foreach (var satir in sirali)
                satir.Parti.StoktanDus(satir.Miktar);
            siparis.DurumGuncelle(SiparisDurumu.Toplaniyor);

            // 4) Stok düşümü ve sipariş durumu TEK transaction'da veritabanına yazılır
            try
            {
                using var baglanti = VeriTabani.BaglantiAc();
                using var islem = baglanti.BeginTransaction();
                try
                {
                    _stokRepo.MiktarlariGuncelle(sirali.Select(s => s.Parti).Distinct(), baglanti, islem);
                    _siparisRepo.DurumGuncelle(siparis.SiparisNo, SiparisDurumu.Toplaniyor, baglanti, islem);
                    islem.Commit();
                }
                catch
                {
                    islem.Rollback();
                    throw;
                }
            }
            catch (SqlException ex)
            {
                throw new VeriTabaniException("Toplama kaydedilemedi, işlem geri alındı.", ex);
            }

            return new ToplamaListesi(siparis, strateji.Ad, sirali, _rota.ToplamMesafe(sirali));
        }

        private readonly PaketRepository _paketRepo = new PaketRepository();
        public IReadOnlyList<Paket> Paketler => _paketRepo.Listele();

        public Paket Paketle(Siparis siparis, int koliSayisi, double agirlikKg)
        {
            if (siparis.Durum != SiparisDurumu.Toplaniyor)
                throw new GecersizSiparisException("Sadece toplanmış sipariş paketlenebilir.");

            var paket = new Paket("P-" + siparis.SiparisNo, siparis, koliSayisi, agirlikKg);
            siparis.DurumGuncelle(SiparisDurumu.Paketlendi);

            try
            {
                using var baglanti = VeriTabani.BaglantiAc();
                using var islem = baglanti.BeginTransaction();
                try
                {
                    _paketRepo.Ekle(paket, baglanti, islem);
                    _siparisRepo.DurumGuncelle(siparis.SiparisNo, SiparisDurumu.Paketlendi, baglanti, islem);
                    islem.Commit();
                }
                catch
                {
                    islem.Rollback();
                    throw;
                }
            }
            catch (SqlException ex)
            {
                throw new VeriTabaniException("Paket kaydedilemedi, işlem geri alındı.", ex);
            }

            return paket;
        }

        public List<Siparis> ToplanmisSiparisleriGetir()
        {
            return _siparisRepo.Listele().Where(s => s.Durum == SiparisDurumu.Toplaniyor).ToList();
        }
        public void SevkEt(Paket paket)
        {
            if (paket.Siparis.Durum != SiparisDurumu.Paketlendi)
                throw new GecersizSiparisException("Sadece paketlenmiş sipariş sevk edilebilir.");

            paket.Siparis.DurumGuncelle(SiparisDurumu.SevkEdildi);
            _siparisRepo.DurumGuncelle(paket.Siparis.SiparisNo, SiparisDurumu.SevkEdildi);
        }
    }
}
