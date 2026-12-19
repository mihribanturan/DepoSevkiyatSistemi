using System;
using System.Collections.Generic;
using System.Text;
using DepoSevkiyatSistemi.Exceptions;
using DepoSevkiyatSistemi.Models;
using Microsoft.Data.SqlClient;

namespace DepoSevkiyatSistemi.Data
{
    public class UrunRepository : IRepository<Urun>
    {
        public List<Urun> Listele()
        {
            var sonuc = new List<Urun>();
            try
            {
                using var baglanti = VeriTabani.BaglantiAc();
                using var komut = new SqlCommand(
                    "SELECT Id, Barkod, Ad FROM Urunler ORDER BY Id", baglanti);
                using var okuyucu = komut.ExecuteReader();
                while (okuyucu.Read())
                {
                    sonuc.Add(new Urun(
                        okuyucu.GetInt32(0),
                        okuyucu.GetString(1).Trim(),
                        okuyucu.GetString(2)));
                }
            }
            catch (SqlException ex)
            {
                throw new VeriTabaniException("Ürünler okunamadı.", ex);
            }
            return sonuc;
        }

        public Urun Ekle(Urun urun)
        {
            try
            {
                using var baglanti = VeriTabani.BaglantiAc();
                using var komut = new SqlCommand(
                    "INSERT INTO Urunler (Barkod, Ad) OUTPUT INSERTED.Id VALUES (@barkod, @ad)",
                    baglanti);

                // Parametreli sorgu: SQL injection'a karşı koruma
                komut.Parameters.AddWithValue("@barkod", urun.Barkod);
                komut.Parameters.AddWithValue("@ad", urun.Ad);

                int yeniId = (int)komut.ExecuteScalar()!;
                return new Urun(yeniId, urun.Barkod, urun.Ad);
            }
            catch (SqlException ex) when (ex.Number == 2627 || ex.Number == 2601)
            {
                // UNIQUE kuralı ihlali: aynı barkod var
                throw new ArgumentException("Bu barkod zaten kayıtlı.");
            }
            catch (SqlException ex)
            {
                throw new VeriTabaniException("Ürün kaydedilemedi.", ex);
            }
        }
    }
}
