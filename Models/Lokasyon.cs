using System;
using System.Collections.Generic;
using System.Text;

namespace DepoSevkiyatSistemi.Models
{
    public class Lokasyon
    {
        public int Koridor { get; }
        public int Raf { get; }

        public Lokasyon(int koridor, int raf) //yapıcı metod (constructor)
        {
            if (koridor <= 0 || raf <= 0)
                throw new ArgumentException("Koridor ve raf 1'den küçük olamaz.");// geçersiz değer girildiğinde hata fırlatır
            Koridor = koridor; // Sınıf özelliği= constructora gönderilen parametre
            Raf = raf;
        }

        public int MesafeHesapla(Lokasyon diger)
        {
            return Math.Abs(Koridor - diger.Koridor) * 10 //abs=mutlak iki koridor arasındaki fark bul 10 ile çaro
                 + Math.Abs(Raf - diger.Raf);// koridor farkını 10 birim üzerinden, raf farkını 1 birim üzerinden hesapladık
        }

        public override string ToString() => $"K{Koridor}-R{Raf}";
    }
}
