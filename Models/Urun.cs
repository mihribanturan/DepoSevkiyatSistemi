using DepoSevkiyatSistemi.Services;
using System;
using System.Collections.Generic;
using System.Text;

namespace DepoSevkiyatSistemi.Models
{
    public class Urun
    {
        private string _ad = string.Empty; //başta boş metin olarak çalışması için string.empty

        public int Id { get; }
        public string Barkod { get; }

        public string Ad
        {
            get => _ad;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Ürün adı boş olamaz.");
                _ad = value.Trim();//trim gereksiz boşlukları temizler
            }
        }

        public Urun(int id, string barkod, string ad) //kurucu metod(constructor)
        {
            if (!Dogrulayici.BarkodGecerliMi(barkod))
                throw new ArgumentException($"Barkod tam {Dogrulayici.BarkodUzunluk} haneli rakamlardan oluşmalı.");

            Id = id;
            Barkod = barkod;
            Ad = ad;
        }

        public override string ToString() => $"{Barkod} - {Ad}"; //metod ezme örn:123456-kalem
    }
}

