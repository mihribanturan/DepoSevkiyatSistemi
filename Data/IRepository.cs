using System;
using System.Collections.Generic;
using System.Text;

namespace DepoSevkiyatSistemi.Data
{
    public interface IRepository<T>
    {
        List<T> Listele();

        T Ekle(T varlik);
    }
}
