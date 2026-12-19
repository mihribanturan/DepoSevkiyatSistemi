using System;
using System.Collections.Generic;
using System.Text;

namespace DepoSevkiyatSistemi.Models
{
    public class SiparisKalemi
    {
        public Urun Urun { get; }
        public int Miktar { get; }

        public SiparisKalemi(Urun urun, int miktar)
        {
            if (urun == null)
                throw new ArgumentNullException(nameof(urun));
            if (miktar <= 0)
                throw new ArgumentException("Miktar sıfırdan büyük olmalı.");
            Urun = urun;
            Miktar = miktar;
        }
    }
}
