using System;
using System.Collections.Generic;
using System.Text;
using DepoSevkiyatSistemi.Exceptions;
using DepoSevkiyatSistemi.Models;
using Microsoft.Data.SqlClient;

namespace DepoSevkiyatSistemi.Data
{
    public class StokRepository : IRepository<StokPartisi>
    {
        public List<StokPartisi> Listele()
        {
            var sonuc = new List<StokPartisi>();
            try
            {
                using var baglanti = VeriTabani.BaglantiAc();
                using var komut = new SqlCommand(
                    @"SELECT s.Id, s.UrunId, u.Barkod, u.Ad,
                             s.Miktar, s.GirisTarihi, s.Koridor, s.Raf
                      FROM StokPartileri s
                      JOIN Urunler u ON u.Id = s.UrunId
                      ORDER BY s.Id", baglanti);
                using var okuyucu = komut.ExecuteReader();
                while (okuyucu.Read())
                {
                    var urun = new Urun(
                        okuyucu.GetInt32(1),
                        okuyucu.GetString(2).Trim(),
                        okuyucu.GetString(3));

                    sonuc.Add(new StokPartisi(
                        okuyucu.GetInt32(0),
                        urun,
                        okuyucu.GetInt32(4),
                        okuyucu.GetDateTime(5),
                        new Lokasyon(okuyucu.GetInt32(6), okuyucu.GetInt32(7))));
                }
            }
            catch (SqlException ex)
            {
                throw new VeriTabaniException("Stok bilgisi okunamadı.", ex);
            }
            return sonuc;
        }

        public StokPartisi Ekle(StokPartisi parti)
        {
            try
            {
                using var baglanti = VeriTabani.BaglantiAc();
                using var komut = new SqlCommand(
                    @"INSERT INTO StokPartileri (UrunId, Miktar, GirisTarihi, Koridor, Raf)
                      OUTPUT INSERTED.Id
                      VALUES (@urunId, @miktar, @tarih, @koridor, @raf)", baglanti);

                komut.Parameters.AddWithValue("@urunId", parti.Urun.Id);
                komut.Parameters.AddWithValue("@miktar", parti.Miktar);
                komut.Parameters.AddWithValue("@tarih", parti.GirisTarihi);
                komut.Parameters.AddWithValue("@koridor", parti.Lokasyon.Koridor);
                komut.Parameters.AddWithValue("@raf", parti.Lokasyon.Raf);

                int yeniId = (int)komut.ExecuteScalar()!;
                return new StokPartisi(yeniId, parti.Urun, parti.Miktar,
                                       parti.GirisTarihi, parti.Lokasyon);
            }
            catch (SqlException ex)
            {
                throw new VeriTabaniException("Stok girişi kaydedilemedi.", ex);
            }
        }

        public void MiktarlariGuncelle(IEnumerable<StokPartisi> partiler)
        {
            try
            {
                using var baglanti = VeriTabani.BaglantiAc();
                using var islem = baglanti.BeginTransaction();
                try
                {
                    foreach (var parti in partiler)
                    {
                        using var komut = new SqlCommand(
                            "UPDATE StokPartileri SET Miktar = @miktar WHERE Id = @id",
                            baglanti, islem);
                        komut.Parameters.AddWithValue("@miktar", parti.Miktar);
                        komut.Parameters.AddWithValue("@id", parti.Id);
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
            catch (SqlException ex)
            {
                throw new VeriTabaniException("Stok güncellenemedi.", ex);
            }
        }
        // Dışarıdan verilen transaction'a katılır (toplamada sipariş durumuyla birlikte yazılır)
        public void MiktarlariGuncelle(IEnumerable<StokPartisi> partiler,
                                       SqlConnection baglanti, SqlTransaction islem)
        {
            foreach (var parti in partiler)
            {
                using var komut = new SqlCommand(
                    "UPDATE StokPartileri SET Miktar = @miktar WHERE Id = @id", baglanti, islem);
                komut.Parameters.AddWithValue("@miktar", parti.Miktar);
                komut.Parameters.AddWithValue("@id", parti.Id);
                komut.ExecuteNonQuery();
            }
        }
    }
}
