using System;
using System.Collections.Generic;
using System.Text;
using DepoSevkiyatSistemi.Exceptions;
using DepoSevkiyatSistemi.Models;
using Microsoft.Data.SqlClient;

namespace DepoSevkiyatSistemi.Data
{
    public class SiparisRepository : IRepository<Siparis>
    {
        public List<Siparis> Listele()
        {
            var sonuc = new List<Siparis>();
            try
            {
                var musteriler = new MusteriRepository().Listele().ToDictionary(m => m.Id);
                var urunler = new UrunRepository().Listele().ToDictionary(u => u.Id);
                var kalemler = new Dictionary<string, List<SiparisKalemi>>();

                using var baglanti = VeriTabani.BaglantiAc();

                // 1) Tüm kalemler
                using (var komut = new SqlCommand(
                    "SELECT SiparisNo, UrunId, Miktar FROM SiparisKalemleri ORDER BY Id", baglanti))
                using (var okuyucu = komut.ExecuteReader())
                {
                    while (okuyucu.Read())
                    {
                        string no = okuyucu.GetString(0);
                        if (!kalemler.ContainsKey(no))
                            kalemler[no] = new List<SiparisKalemi>();
                        kalemler[no].Add(new SiparisKalemi(
                            urunler[okuyucu.GetInt32(1)], okuyucu.GetInt32(2)));
                    }
                }

                // 2) Siparişler
                using (var komut = new SqlCommand(
                    @"SELECT SiparisNo, MusteriId, SiparisTarihi, TeslimTarihi, Ekspres, Durum
                      FROM Siparisler ORDER BY SiparisTarihi", baglanti))
                using (var okuyucu = komut.ExecuteReader())
                {
                    while (okuyucu.Read())
                    {
                        string no = okuyucu.GetString(0);
                        sonuc.Add(new Siparis(
                            no,
                            musteriler[okuyucu.GetInt32(1)],
                            okuyucu.GetDateTime(2),
                            okuyucu.GetDateTime(3),
                            okuyucu.GetBoolean(4),
                            (SiparisDurumu)okuyucu.GetInt32(5),
                            kalemler.TryGetValue(no, out var liste)
                                ? liste : new List<SiparisKalemi>()));
                    }
                }
            }
            catch (SqlException ex)
            {
                throw new VeriTabaniException("Siparişler okunamadı.", ex);
            }
            return sonuc;
        }

        // Sipariş ve kalemleri tek transaction'da yazılır: ya hepsi ya hiçbiri
        public Siparis Ekle(Siparis siparis)
        {
            try
            {
                using var baglanti = VeriTabani.BaglantiAc();
                using var islem = baglanti.BeginTransaction();
                try
                {
                    using (var komut = new SqlCommand(
                        @"INSERT INTO Siparisler
                            (SiparisNo, MusteriId, SiparisTarihi, TeslimTarihi, Ekspres, Durum)
                          VALUES (@no, @musteri, @siparisTarihi, @teslim, @ekspres, @durum)",
                        baglanti, islem))
                    {
                        komut.Parameters.AddWithValue("@no", siparis.SiparisNo);
                        komut.Parameters.AddWithValue("@musteri", siparis.Musteri.Id);
                        komut.Parameters.AddWithValue("@siparisTarihi", siparis.SiparisTarihi);
                        komut.Parameters.AddWithValue("@teslim", siparis.TeslimTarihi);
                        komut.Parameters.AddWithValue("@ekspres", siparis.Ekspres);
                        komut.Parameters.AddWithValue("@durum", (int)siparis.Durum);
                        komut.ExecuteNonQuery();
                    }

                    foreach (var kalem in siparis.Kalemler)
                    {
                        using var komut = new SqlCommand(
                            @"INSERT INTO SiparisKalemleri (SiparisNo, UrunId, Miktar)
                              VALUES (@no, @urun, @miktar)", baglanti, islem);
                        komut.Parameters.AddWithValue("@no", siparis.SiparisNo);
                        komut.Parameters.AddWithValue("@urun", kalem.Urun.Id);
                        komut.Parameters.AddWithValue("@miktar", kalem.Miktar);
                        komut.ExecuteNonQuery();
                    }

                    islem.Commit();
                }
                catch
                {
                    islem.Rollback();
                    throw;
                }
            }
            catch (SqlException ex) when (ex.Number == 2627 || ex.Number == 2601)
            {
                throw new GecersizSiparisException("Bu sipariş numarası zaten var.");
            }
            catch (SqlException ex)
            {
                throw new VeriTabaniException("Sipariş kaydedilemedi.", ex);
            }
            return siparis;
        }

        // Başka bir işlemin transaction'ına katılmak için
        public void DurumGuncelle(string siparisNo, SiparisDurumu durum,
                                  SqlConnection baglanti, SqlTransaction islem)
        {
            using var komut = new SqlCommand(
                "UPDATE Siparisler SET Durum = @durum WHERE SiparisNo = @no", baglanti, islem);
            komut.Parameters.AddWithValue("@durum", (int)durum);
            komut.Parameters.AddWithValue("@no", siparisNo);
            komut.ExecuteNonQuery();
        }

        // Tek başına güncelleme (paketleme, sevk)
        public void DurumGuncelle(string siparisNo, SiparisDurumu durum)
        {
            try
            {
                using var baglanti = VeriTabani.BaglantiAc();
                using var komut = new SqlCommand(
                    "UPDATE Siparisler SET Durum = @durum WHERE SiparisNo = @no", baglanti);
                komut.Parameters.AddWithValue("@durum", (int)durum);
                komut.Parameters.AddWithValue("@no", siparisNo);
                komut.ExecuteNonQuery();
            }
            catch (SqlException ex)
            {
                throw new VeriTabaniException("Sipariş durumu güncellenemedi.", ex);
            }
        }
    }
}
