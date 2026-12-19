using DepoSevkiyatSistemi.Models;
using DepoSevkiyatSistemi.Exceptions;
using DepoSevkiyatSistemi.Services;
using DepoSevkiyatSistemi.Strategies;
using DepoSevkiyatSistemi.Documents;
namespace DepoSevkiyatSistemi
{
    public partial class AnaForm : Form
    {
        private readonly DepoServisi _servis = new DepoServisi();
        public AnaForm()
        {
            InitializeComponent();
            urunStokKontrolu1.ServisiAyarla(_servis);
            siparisGirisKontrolu1.ServisiAyarla(_servis);
            oncelikKontrolu1.ServisiAyarla(_servis);
            toplamaKontrolu1.ServisiAyarla(_servis);
            paketlemeKontrolu1.ServisiAyarla(_servis);
            // Sekme değişince listeleri tazele (ürün ekledikten sonra sipariş ekranında görünsün)
            tabControl1.SelectedIndexChanged += (s, e) =>
            {
                try
                {
                    if (tabControl1.SelectedTab == tabSiparisGirisi)
                        siparisGirisKontrolu1.Yenile();
                    else if (tabControl1.SelectedTab == tabOncelik)
                        oncelikKontrolu1.Yenile();
                    else if (tabControl1.SelectedTab == tabToplama)
                        toplamaKontrolu1.Yenile();
                    else if (tabControl1.SelectedTab == tabPaketleme)
                        paketlemeKontrolu1.Yenile();
                }
                catch (VeriTabaniException ex)
                {
                    MessageBox.Show(ex.Message, "Veritabanı Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            };
        }
    }
}
