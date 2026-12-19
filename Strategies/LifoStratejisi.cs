using System;
using System.Collections.Generic;
using System.Text;
using DepoSevkiyatSistemi.Models;

namespace DepoSevkiyatSistemi.Strategies
{
    public class LifoStratejisi : ToplamaStratejisi
    {
        public override string Ad => "LIFO (Son giren önce çıkar)";

        protected override IEnumerable<StokPartisi> PartileriSirala(IEnumerable<StokPartisi> partiler)
        {
            return partiler.OrderByDescending(p => p.GirisTarihi);   // en yeni önce
        }
    }
}
