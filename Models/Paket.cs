using System;
using System.Collections.Generic;
using System.Text;

namespace DepoSevkiyatSistemi.Models
{
    public class Paket
    {
        public string PaketNo { get; }
        public Siparis Siparis { get; }
        public int KoliSayisi { get; }
        public double AgirlikKg { get; }
        public DateTime PaketlemeTarihi { get; }

        public Paket(string paketNo, Siparis siparis, int koliSayisi, double agirlikKg)
        {
            if (siparis == null)
                throw new ArgumentNullException(nameof(siparis));
            if (koliSayisi <= 0)
                throw new ArgumentException("Koli sayısı sıfırdan büyük olmalı.");
            if (agirlikKg <= 0)
                throw new ArgumentException("Ağırlık sıfırdan büyük olmalı.");


            PaketNo = paketNo;
            Siparis = siparis;
            KoliSayisi = koliSayisi;
            AgirlikKg = agirlikKg;
            PaketlemeTarihi = DateTime.Now;
        }
        public Paket(string paketNo, Siparis siparis, int koliSayisi, double agirlikKg,
             DateTime paketlemeTarihi)
    : this(paketNo, siparis, koliSayisi, agirlikKg)
        {
            PaketlemeTarihi = paketlemeTarihi;
        }
        public override string ToString()
    => $"{PaketNo} - {Siparis.Musteri.Ad} ({KoliSayisi} koli)";
    }
}
