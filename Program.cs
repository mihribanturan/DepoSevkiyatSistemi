namespace DepoSevkiyatSistemi
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();
            Application.ThreadException += (s, e) =>
    MessageBox.Show(e.Exception.Message, "Beklenmeyen Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            if (!DepoSevkiyatSistemi.Data.VeriTabani.BaglantiTestEt(out string hata))
            {
                MessageBox.Show("Veritabanına bağlanılamadı:\n" + hata, "Bağlantı Hatası",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            Application.Run(new AnaForm());
        }
    }
}