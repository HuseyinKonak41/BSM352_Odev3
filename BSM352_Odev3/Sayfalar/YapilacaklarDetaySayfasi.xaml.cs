using BSM352_Odev3.Servisler;

namespace BSM352_Odev3.Sayfalar;

public partial class YapilacaklarDetaySayfasi : ContentPage
{
    FirebaseServisi servis = new FirebaseServisi();
    GorevModel _gelenGorev;

    public YapilacaklarDetaySayfasi(GorevModel gorev = null)
    {
        InitializeComponent();
        _gelenGorev = gorev;

        if (_gelenGorev != null)
        {
            // DÜZENLEME MODU: Verileri kutulara doldur
            txtBaslik.Text = _gelenGorev.Baslik;
            txtDetay.Text = _gelenGorev.Detay;
        }
    }

    private async void Kaydet_Clicked(object sender, EventArgs e)
    {
        if (string.IsNullOrEmpty(txtBaslik.Text))
        {
            await DisplayAlert("Hata", "Baþlýk boþ olamaz", "Tamam");
            return;
        }

        // --- HATA DÜZELTME KISMI ---
        // Bilgisayara "Merak etme deðer var" demek için .Value kullanýyoruz.

        // Tarihi string'e çevir (Gün.Ay.Yýl formatýnda)
        // Eðer deðer null gelirse bugünün tarihini al
        string tarihFormatli = dpTarih.Date.HasValue
                               ? dpTarih.Date.Value.ToString("dd.MM.yyyy")
                               : DateTime.Now.ToString("dd.MM.yyyy");

        // Saati string'e çevir (Saat:Dakika formatýnda)
        string saatFormatli = tpSaat.Time.HasValue
                              ? tpSaat.Time.Value.ToString(@"hh\:mm")
                              : "00:00";

        if (_gelenGorev == null)
        {
            // YENÝ KAYIT
            var yeniGorev = new GorevModel
            {
                Baslik = txtBaslik.Text,
                Detay = txtDetay.Text,
                Tarih = tarihFormatli,
                Saat = saatFormatli,
                YapildiMi = false
            };
            await servis.GorevEkle(yeniGorev);
        }
        else
        {
            // GÜNCELLEME
            _gelenGorev.Baslik = txtBaslik.Text;
            _gelenGorev.Detay = txtDetay.Text;
            _gelenGorev.Tarih = tarihFormatli;
            _gelenGorev.Saat = saatFormatli;

            await servis.GorevGuncelle(_gelenGorev);
        }

        await Navigation.PopAsync(); // Listeye geri dön
    }

    private async void Iptal_Clicked(object sender, EventArgs e)
    {
        await Navigation.PopAsync();
    }
}