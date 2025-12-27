using BSM352_Odev3.Servisler;
using Newtonsoft.Json;

namespace BSM352_Odev3.Sayfalar;

public partial class HaberlerSayfasi : ContentPage
{
    // Kategori adlarý ve RSS adresleri
    private Dictionary<string, string> kategoriler = new Dictionary<string, string>
    {
        { "Gündem", "https://www.trthaber.com/gundem_articles.rss" },
        { "Ekonomi", "https://www.trthaber.com/ekonomi_articles.rss" },
        { "Spor", "https://www.trthaber.com/spor_articles.rss" }, // Spor'da bazen görsel olmayabilir
        { "Bilim", "https://www.trthaber.com/bilim_teknoloji_articles.rss" },
        { "Güncel", "https://www.trthaber.com/guncel_articles.rss" },
        { "Eðitim", "https://www.trthaber.com/egitim_articles.rss" }
    };

    // Seçili olan kategori butonu
    private Button _seciliButon;

    public HaberlerSayfasi()
    {
        InitializeComponent();
        KategorileriOlustur();
        // Sayfa açýldýðýnda gündem haberlerini getir
        HaberleriGetir("https://www.trthaber.com/gundem_articles.rss");
    }

    // Üstteki kategori butonlarýný oluþturur
    private void KategorileriOlustur()
    {
        foreach (var kat in kategoriler)
        {
            Button btn = new Button
            {
                Text = kat.Key,
                CornerRadius = 20,
                HeightRequest = 40,
                FontSize = 14,
                Padding = new Thickness(15, 0),
                BackgroundColor = Colors.White,
                TextColor = Colors.Black,
                BorderColor = Colors.Gray,
                BorderWidth = 1,
                Margin = new Thickness(0, 0, 5, 0)
            };

            // Butona týklanýnca haberleri getir
            btn.Clicked += (s, e) =>
            {
                ButonRenginiGuncelle(btn);
                HaberleriGetir(kat.Value);
            };

            // Varsayýlan seçili kategori
            if (kat.Key == "Gündem")
            {
                ButonRenginiGuncelle(btn);
            }

            stkKategoriler.Children.Add(btn);
        }
    }

    // Seçili butonun rengini günceller
    private void ButonRenginiGuncelle(Button tiklananButon)
    {
        if (_seciliButon != null)
        {
            _seciliButon.BackgroundColor = Colors.White;
            _seciliButon.TextColor = Colors.Black;
        }

        tiklananButon.BackgroundColor = Color.FromArgb("#E63946");
        tiklananButon.TextColor = Colors.White;
        _seciliButon = tiklananButon;
    }

    // RSS üzerinden haberleri çeker
    private async void HaberleriGetir(string rssUrl)
    {
        if (yukleniyor.IsRunning) return; // Tekrar çaðrýlmasýný engeller

        yukleniyor.IsVisible = true;
        yukleniyor.IsRunning = true;
        lstHaberler.Opacity = 0; // Yüklenirken gizle

        try
        {
            using (HttpClient client = new HttpClient())
            {
                // RSS'i JSON'a çeviren servis
                string apiLink = $"https://api.rss2json.com/v1/api.json?rss_url={rssUrl}";
                var response = await client.GetStringAsync(apiLink);

                var veri = JsonConvert.DeserializeObject<RssRoot>(response);

                if (veri != null && veri.items != null)
                {
                    lstHaberler.ItemsSource = veri.items;
                }
            }
        }
        catch (Exception ex)
        {
            // Hata mesajý göster
            await DisplayAlert("Hata", "Haberler alýnamadý: " + ex.Message, "Tamam");
        }
        finally
        {
            yukleniyor.IsRunning = false;
            yukleniyor.IsVisible = false;
            lstHaberler.Opacity = 1;
        }
    }

    // Habere týklanýnca detay sayfasýna gider
    private async void HaberTiklandi(object sender, TappedEventArgs e)
    {
        // Týklanan kart
        var frame = sender as Frame;

        // Seçilen haber verisi
        var secilenHaber = frame?.BindingContext as HaberItem;

        if (secilenHaber != null)
        {
            await Navigation.PushAsync(new HaberDetaySayfasi(secilenHaber));
        }
    }
}
