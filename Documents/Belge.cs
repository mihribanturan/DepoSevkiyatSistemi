using System;
using System.Collections.Generic;
using System.Text;
using DepoSevkiyatSistemi.Models;

namespace DepoSevkiyatSistemi.Documents
{
    public abstract class Belge
    {
        protected Paket Paket { get; }

        public abstract string Baslik { get; }

        protected Belge(Paket paket)
        {
            Paket = paket ?? throw new ArgumentNullException(nameof(paket));
        }

        protected abstract string IcerikOlustur();

        public string Yazdir()
        {
            var sb = new StringBuilder();
            sb.AppendLine(new string('=', 40));
            sb.AppendLine(Baslik);
            sb.AppendLine(new string('=', 40));
            sb.AppendLine(IcerikOlustur());
            sb.AppendLine(new string('=', 40));
            return sb.ToString();
        }
    }
}
