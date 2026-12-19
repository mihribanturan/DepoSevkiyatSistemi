using System;
using System.Collections.Generic;
using System.Text;

namespace DepoSevkiyatSistemi.Models
{
    public enum SiparisDurumu //Sipariş durumu rastgele değil de aşağıdaki 4 durumdan biri olsun diye enum kullandık.
    {
        Beklemede,
        Toplaniyor,
        Paketlendi,
        SevkEdildi
    }
}
