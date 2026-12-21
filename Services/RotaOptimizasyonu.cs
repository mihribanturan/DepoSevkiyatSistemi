using System;
using System.Collections.Generic;
using System.Text;
using DepoSevkiyatSistemi.Models;

namespace DepoSevkiyatSistemi.Services
{
    public class RotaOptimizasyonu
    {
        private readonly Lokasyon _baslangic = new Lokasyon(1, 1);

        public List<ToplamaSatiri> Optimize(IEnumerable<ToplamaSatiri> satirlar)
        {
            var kalanlar = satirlar.ToList();
            var sirali = new List<ToplamaSatiri>();
            var simdiki = _baslangic;

            while (kalanlar.Count > 0)
            {
                var enYakin = kalanlar
                    .OrderBy(s => simdiki.MesafeHesapla(s.Lokasyon))
                    .First();

                sirali.Add(enYakin);
                kalanlar.Remove(enYakin);
                simdiki = enYakin.Lokasyon;
            }
            return sirali;
        }

        public int ToplamMesafe(IReadOnlyList<ToplamaSatiri> satirlar)
        {
            int toplam = 0;
            var simdiki = _baslangic;
            foreach (var satir in satirlar)
            {
                toplam += simdiki.MesafeHesapla(satir.Lokasyon);
                simdiki = satir.Lokasyon;
            }
            return toplam;
        }
    }
}
