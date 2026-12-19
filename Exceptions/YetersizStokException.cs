using System;
using System.Collections.Generic;
using System.Text;

namespace DepoSevkiyatSistemi.Exceptions
{
    public class YetersizStokException : Exception
    {
        public string UrunAdi { get; }
        public int IstenenMiktar { get; }
        public int MevcutMiktar { get; }

        public YetersizStokException(string urunAdi, int istenen, int mevcut)
            : base($"'{urunAdi}' için yeterli stok yok. İstenen: {istenen}, Mevcut: {mevcut}")
        {
            UrunAdi = urunAdi;
            IstenenMiktar = istenen;
            MevcutMiktar = mevcut;
        }
    }
}
