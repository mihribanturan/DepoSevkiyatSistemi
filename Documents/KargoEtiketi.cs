using System;
using System.Collections.Generic;
using System.Text;
using DepoSevkiyatSistemi.Models;

namespace DepoSevkiyatSistemi.Documents
{
    public class KargoEtiketi : Belge
    {
        public KargoEtiketi(Paket paket) : base(paket) { }

        public override string Baslik => "KARGO ETİKETİ";

        protected override string IcerikOlustur()
        {
            var sb = new StringBuilder();
            sb.AppendLine($"ALICI : {Paket.Siparis.Musteri.Ad}");
            sb.AppendLine($"ADRES : {Paket.Siparis.Musteri.Adres}");
            sb.AppendLine();
            sb.AppendLine($"Paket No : {Paket.PaketNo}");
            sb.AppendLine($"Koli     : {Paket.KoliSayisi}   Ağırlık: {Paket.AgirlikKg} kg");
            if (Paket.Siparis.Ekspres)
                sb.AppendLine("*** EKSPRES ***");
            return sb.ToString();
        }
    }
}
