using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.Data.SqlClient;

namespace DepoSevkiyatSistemi.Data
{
    public static class VeriTabani
    {
        private const string _baglantiMetni =
            @"Server=localhost\SQLEXPRESS;Database=DepoSevkiyatDB;" +
            "Trusted_Connection=True;TrustServerCertificate=True;";

        public static string BaglantiMetni => _baglantiMetni;

        public static SqlConnection BaglantiAc()
        {
            var baglanti = new SqlConnection(_baglantiMetni);
            baglanti.Open();
            return baglanti;
        }

        public static bool BaglantiTestEt(out string hata)
        {
            try
            {
                using var baglanti = BaglantiAc();
                hata = string.Empty;
                return true;
            }
            catch (SqlException ex)
            {
                hata = ex.Message;
                return false;
            }
        }
    }
}
