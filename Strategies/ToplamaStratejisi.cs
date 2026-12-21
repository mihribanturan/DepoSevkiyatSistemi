using System;
using System.Collections.Generic;
using System.Text;
using DepoSevkiyatSistemi.Exceptions;
using DepoSevkiyatSistemi.Models;

namespace DepoSevkiyatSistemi.Strategies
{
    public abstract class ToplamaStratejisi
    {
        public abstract string Ad { get; }

        protected abstract IEnumerable<StokPartisi> PartileriSirala(IEnumerable<StokPartisi> partiler);

        public List<ToplamaSatiri> SatirlariOlustur(Siparis siparis, IEnumerable<StokPartisi> tumPartiler)
        {
            var satirlar = new List<ToplamaSatiri>();
            var partiListesi = tumPartiler.ToList();
            var ihtiyaclar = siparis.Kalemler
               .GroupBy(k => k.Urun.Id)
               .Select(g => new { Urun = g.First().Urun, Miktar = g.Sum(k => k.Miktar) });

            foreach (var ihtiyac in ihtiyaclar)
            {
                var urunPartileri = partiListesi
                    .Where(p => p.Urun.Id == ihtiyac.Urun.Id && p.Miktar > 0)
                    .ToList();  

                int mevcut = urunPartileri.Sum(p => p.Miktar);
                if (mevcut < ihtiyac.Miktar)
                    throw new YetersizStokException(ihtiyac.Urun.Ad, ihtiyac.Miktar, mevcut);

                int kalan = ihtiyac.Miktar;
                foreach (var parti in PartileriSirala(urunPartileri))
                {
                    if (kalan == 0) break;
                    int alinacak = Math.Min(kalan, parti.Miktar);
                    satirlar.Add(new ToplamaSatiri(siparis.SiparisNo, parti, alinacak));
                    kalan -= alinacak;
                }
            }
            return satirlar;
        }

        public override string ToString() => Ad;
    }
}
