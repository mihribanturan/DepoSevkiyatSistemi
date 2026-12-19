using System;
using System.Collections.Generic;
using System.Text;

namespace DepoSevkiyatSistemi.Models
{
    public class ToplamaSatiri
    {
        public string SiparisNo { get; }
        public StokPartisi Parti { get; }
        public int Miktar { get; }

        public Urun Urun => Parti.Urun;
        public Lokasyon Lokasyon => Parti.Lokasyon;

        public ToplamaSatiri(string siparisNo, StokPartisi parti, int miktar)
        {
            if (miktar <= 0)
                throw new ArgumentException("Miktar sıfırdan büyük olmalı.");
            SiparisNo = siparisNo;
            Parti = parti ?? throw new ArgumentNullException(nameof(parti));
            Miktar = miktar;
        }
    }
}
