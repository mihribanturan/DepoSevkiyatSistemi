using System;
using System.Collections.Generic;
using System.Text;

namespace DepoSevkiyatSistemi.Exceptions
{
    public class VeriTabaniException : Exception
    {
        public VeriTabaniException(string mesaj, Exception ic)
            : base($"{mesaj} Ayrıntı: {ic.Message}", ic)
        {
        }
    }
}
