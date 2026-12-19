using System;
using System.Collections.Generic;
using System.Text;
using DepoSevkiyatSistemi.Models;

namespace DepoSevkiyatSistemi.Documents
{
    public class Irsaliye : Belge
    {
        public Irsaliye(Paket paket) : base(paket) { }

        public override string Baslik => "SEVK İRSALİYESİ";

        protected override string IcerikOlustur()
        {
            var sb = new StringBuilder();
            sb.AppendLine($"İrsaliye No : IRS-{Paket.PaketNo}");
            sb.AppendLine($"Tarih       : {DateTime.Now:dd.MM.yyyy HH:mm}");
            sb.AppendLine($"Sipariş No  : {Paket.Siparis.SiparisNo}");
            sb.AppendLine($"Müşteri     : {Paket.Siparis.Musteri.Ad}");
            sb.AppendLine($"Adres       : {Paket.Siparis.Musteri.Adres}");
            sb.AppendLine();
            sb.AppendLine("Ürünler:");
            foreach (var kalem in Paket.Siparis.Kalemler)
                sb.AppendLine($"  - {kalem.Urun.Ad} x{kalem.Miktar}");
            sb.AppendLine();
            sb.AppendLine($"Koli: {Paket.KoliSayisi}   Ağırlık: {Paket.AgirlikKg} kg");
            return sb.ToString();
        }
    }
}
