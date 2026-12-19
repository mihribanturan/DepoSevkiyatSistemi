using System;
using System.Collections.Generic;
using System.Text;
using DepoSevkiyatSistemi.Models;

namespace DepoSevkiyatSistemi.Strategies
{
    public class FifoStratejisi : ToplamaStratejisi
    {
        public override string Ad => "FIFO (Önce giren önce çıkar)";

        protected override IEnumerable<StokPartisi> PartileriSirala(IEnumerable<StokPartisi> partiler)
        {
            return partiler.OrderBy(p => p.GirisTarihi);   // en eski önce
        }
    }
}
