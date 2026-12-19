using System;
using System.Collections.Generic;
using System.Text;

namespace DepoSevkiyatSistemi.Models
{
    public class ToplamaListesi
    {
        public Siparis Siparis { get; }
        public string StratejiAdi { get; }
        public IReadOnlyList<ToplamaSatiri> Satirlar { get; }
        public int ToplamMesafe { get; }
        public DateTime OlusturmaTarihi { get; }

        public ToplamaListesi(Siparis siparis, string stratejiAdi,
                              IReadOnlyList<ToplamaSatiri> satirlar, int toplamMesafe)
        {
            Siparis = siparis;
            StratejiAdi = stratejiAdi;
            Satirlar = satirlar;
            ToplamMesafe = toplamMesafe;
            OlusturmaTarihi = DateTime.Now;
        }
    }
}
