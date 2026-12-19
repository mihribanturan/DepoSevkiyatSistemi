using System;
using System.Collections.Generic;
using System.Text;

namespace DepoSevkiyatSistemi.Models
{
    public class Musteri
    {
        private string _ad = string.Empty;
        private string _adres = string.Empty;

        public int Id { get; }
        public MusteriOnceligi Oncelik { get; set; }

        public string Ad
        {
            get => _ad;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Müşteri adı boş olamaz.");
                _ad = value.Trim();
            }
        }

        public string Adres
        {
            get => _adres;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Adres boş olamaz.");
                _adres = value.Trim();
            }
        }

        public Musteri(int id, string ad, string adres, MusteriOnceligi oncelik = MusteriOnceligi.Normal)
        {
            Id = id;
            Ad = ad;
            Adres = adres;
            Oncelik = oncelik;
        }

        public override string ToString() => $"{Ad} ({Oncelik})";
    }
}
