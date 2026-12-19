using System;
using System.Collections.Generic;
using System.Text;
using DepoSevkiyatSistemi.Exceptions;
using DepoSevkiyatSistemi.Models;
using Microsoft.Data.SqlClient;

namespace DepoSevkiyatSistemi.Data
{
    public class MusteriRepository : IRepository<Musteri>
    {
        public List<Musteri> Listele()
        {
            var sonuc = new List<Musteri>();
            try
            {
                using var baglanti = VeriTabani.BaglantiAc();
                using var komut = new SqlCommand(
                    "SELECT Id, Ad, Adres, Oncelik FROM Musteriler ORDER BY Id", baglanti);
                using var okuyucu = komut.ExecuteReader();
                while (okuyucu.Read())
                {
                    sonuc.Add(new Musteri(
                        okuyucu.GetInt32(0),
                        okuyucu.GetString(1),
                        okuyucu.GetString(2),
                        (MusteriOnceligi)okuyucu.GetInt32(3)));
                }
            }
            catch (SqlException ex)
            {
                throw new VeriTabaniException("Müşteriler okunamadı.", ex);
            }
            return sonuc;
        }

        public Musteri Ekle(Musteri musteri)
        {
            try
            {
                using var baglanti = VeriTabani.BaglantiAc();
                using var komut = new SqlCommand(
                    @"INSERT INTO Musteriler (Ad, Adres, Oncelik)
                      OUTPUT INSERTED.Id
                      VALUES (@ad, @adres, @oncelik)", baglanti);

                komut.Parameters.AddWithValue("@ad", musteri.Ad);
                komut.Parameters.AddWithValue("@adres", musteri.Adres);
                komut.Parameters.AddWithValue("@oncelik", (int)musteri.Oncelik);

                int yeniId = (int)komut.ExecuteScalar()!;
                return new Musteri(yeniId, musteri.Ad, musteri.Adres, musteri.Oncelik);
            }
            catch (SqlException ex)
            {
                throw new VeriTabaniException("Müşteri kaydedilemedi.", ex);
            }
        }
    }
}
