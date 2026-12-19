using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;

namespace DepoSevkiyatSistemi.Services
{
    public static class Dogrulayici
    {
        public const int BarkodUzunluk = 6;

        public static bool BarkodGecerliMi(string barkod)
            => Regex.IsMatch(barkod ?? "", $@"^\d{{{BarkodUzunluk}}}$");

        public static bool SiparisNoGecerliMi(string siparisNo)
            => Regex.IsMatch(siparisNo ?? "", @"^S-\d{3}$");
    }
}
