using System;
using System.Collections.Generic;
using System.Text;
namespace DepoSevkiyatSistemi.Models
{
    public class StokPartisi
    {
        private int _miktar;

        public int Id { get; }
        public Urun Urun { get; }
        public DateTime GirisTarihi { get; }
        public Lokasyon Lokasyon { get; }

        public int Miktar => _miktar;

        // Veritabanından okurken kullanılır (miktar 0 olabilir)
        public StokPartisi(int id, Urun urun, int miktar, DateTime girisTarihi, Lokasyon lokasyon)
        {
            if (miktar < 0)
                throw new ArgumentException("Miktar negatif olamaz.");
            Id = id;
            Urun = urun ?? throw new ArgumentNullException(nameof(urun));
            _miktar = miktar;
            GirisTarihi = girisTarihi;
            Lokasyon = lokasyon ?? throw new ArgumentNullException(nameof(lokasyon));
        }

        // Yeni stok girişi için: miktar sıfırdan büyük olmalı
        public StokPartisi(Urun urun, int miktar, DateTime girisTarihi, Lokasyon lokasyon)
            : this(0, urun, miktar, girisTarihi, lokasyon)
        {
            if (miktar <= 0)
                throw new ArgumentException("Miktar sıfırdan büyük olmalı.");
        }

        public void StoktanDus(int adet)
        {
            if (adet <= 0)
                throw new ArgumentException("Düşülecek adet pozitif olmalı.");
            if (adet > _miktar)
                throw new InvalidOperationException("Partide yeterli stok yok.");
            _miktar -= adet;
        }
    }
}