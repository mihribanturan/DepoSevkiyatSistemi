using System;
using System.Collections.Generic;
using System.Text;
using DepoSevkiyatSistemi.Models;

namespace DepoSevkiyatSistemi.Services
{
    public class SiparisOnceliklendirici
    {
        public int PuanHesapla(Siparis siparis)
        {
            int puan = (int)siparis.Musteri.Oncelik * 100;

            if (siparis.Ekspres)
                puan += 200;

            int kalanGun = (siparis.TeslimTarihi.Date - DateTime.Today).Days;
            puan += Math.Max(0, 30 - kalanGun) * 10;

            return puan;
        }

        public List<Siparis> Sirala(IEnumerable<Siparis> siparisler)
        {
            return siparisler
                .OrderByDescending(PuanHesapla)
                .ThenBy(s => s.SiparisTarihi)   // puan eşitse önce gelen sipariş
                .ToList();
        }
    }
}
