using System;
using System.Collections.Generic;
using System.Text;

namespace DepoSevkiyatSistemi.Exceptions
{
    public class GecersizSiparisException : Exception
    {
        public GecersizSiparisException(string mesaj) : base(mesaj)
        {
        }
    }
}
