using System;
using System.Collections.Generic;
using System.Text;
using DepoSevkiyatSistemi.Exceptions;
using DepoSevkiyatSistemi.Models;
using Microsoft.Data.SqlClient;

namespace DepoSevkiyatSistemi.Data
{
    public class PaketRepository : IRepository<Paket>
    {
        public List<Paket> Listele()
        {
            var sonuc = new List<Paket>();
            try
            {
                var siparisler = new SiparisRepository().Listele().ToDictionary(s => s.SiparisNo);

                using var baglanti = VeriTabani.BaglantiAc();
                using var komut = new SqlCommand(
                    @"SELECT PaketNo, SiparisNo, KoliSayisi, AgirlikKg, PaketlemeTarihi
                      FROM Paketler ORDER BY PaketlemeTarihi", baglanti);
                using var okuyucu = komut.ExecuteReader();
                while (okuyucu.Read())
                {
                    sonuc.Add(new Paket(
                        okuyucu.GetString(0),
                        siparisler[okuyucu.GetString(1)],
                        okuyucu.GetInt32(2),
                        okuyucu.GetDouble(3),
                        okuyucu.GetDateTime(4)));
                }
            }
            catch (SqlException ex)
            {
                throw new VeriTabaniException("Paketler okunamadı.", ex);
            }
            return sonuc;
        }

        // Tek başına ekleme (arayüzün gerektirdiği)
        public Paket Ekle(Paket paket)
        {
            try
            {
                using var baglanti = VeriTabani.BaglantiAc();
                Ekle(paket, baglanti, null);
                return paket;
            }
            catch (SqlException ex)
            {
                throw new VeriTabaniException("Paket kaydedilemedi.", ex);
            }
        }

        // Başka bir işlemin transaction'ına katılan sürüm
        public void Ekle(Paket paket, SqlConnection baglanti, SqlTransaction? islem)
        {
            using var komut = new SqlCommand(
                @"INSERT INTO Paketler (PaketNo, SiparisNo, KoliSayisi, AgirlikKg, PaketlemeTarihi)
                  VALUES (@no, @siparis, @koli, @agirlik, @tarih)", baglanti, islem);
            komut.Parameters.AddWithValue("@no", paket.PaketNo);
            komut.Parameters.AddWithValue("@siparis", paket.Siparis.SiparisNo);
            komut.Parameters.AddWithValue("@koli", paket.KoliSayisi);
            komut.Parameters.AddWithValue("@agirlik", paket.AgirlikKg);
            komut.Parameters.AddWithValue("@tarih", paket.PaketlemeTarihi);
            komut.ExecuteNonQuery();
        }
    }
}
