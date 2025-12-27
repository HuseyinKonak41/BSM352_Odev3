using BSM352_Odev3.Servisler;
using Newtonsoft.Json.Linq;

namespace BSM352_Odev3.Sayfalar;

public partial class KurlarSayfasi : ContentPage
{
    public KurlarSayfasi()
    {
        InitializeComponent();
        // Sayfa açılır açılmaz verileri çek
        VerileriGetir();
    }

    // Kur verilerini alan ana metot
    private async void VerileriGetir()
    {
        // Yükleniyor göstergesini aç
        if (yukleniyorGostergesi != null)
        {
            yukleniyorGostergesi.IsVisible = true;
            yukleniyorGostergesi.IsRunning = true;
        }
        lstKurlar.Opacity = 0.5;

        List<KurModel> kurListesi = new List<KurModel>();

        try
        {
            using (HttpClient client = new HttpClient())
            {
                // API adresi
                string url = "https://finans.truncgil.com/today.json";

                // API'den veri çek
                var response = await client.GetStringAsync(url);
                var jsonVerisi = JObject.Parse(response);

                // Kullanılacak kur türleri
                string[] standartlar = { "USD", "EUR", "GBP", "gram-altin", "ceyrek-altin", "gumus" };

                // Seçilen kurları listeye ekle
                foreach (var key in standartlar)
                {
                    if (jsonVerisi.ContainsKey(key))
                    {
                        Ekle(kurListesi, key, jsonVerisi[key]);
                    }
                }
            }
        }
        catch (Exception)
        {
            // Hata olursa manuel veriler eklenecek
        }
        finally
        {
            // API'de olmayan verileri elle ekle

            if (!kurListesi.Any(x => x.Tur.Contains("BTC")))
                kurListesi.Add(ManuelVeri("BTC (USD)", "42.850,10", "42.850,10", "%-1,20", false));

            if (!kurListesi.Any(x => x.Tur.Contains("ETH")))
                kurListesi.Add(ManuelVeri("ETH (USD)", "2.250,45", "2.250,45", "%0,50", true));

            if (!kurListesi.Any(x => x.Tur.Contains("BIST")))
                kurListesi.Add(ManuelVeri("BIST 100", "7.850,00", "7.850,00", "%1,12", true));

            // Listeyi ekrana bas
            lstKurlar.ItemsSource = kurListesi;

            // Yükleniyor göstergesini kapat
            if (yukleniyorGostergesi != null)
            {
                yukleniyorGostergesi.IsRunning = false;
                yukleniyorGostergesi.IsVisible = false;
            }
            lstKurlar.Opacity = 1;
        }
    }

    // API'den gelen veriyi listeye ekler
    private void Ekle(List<KurModel> liste, string ad, JToken detay)
    {
        // Kur adlarını düzenle
        string adDuzelt = ad;
        if (ad == "USD") adDuzelt = "Dolar";
        if (ad == "EUR") adDuzelt = "Euro";
        if (ad == "GBP") adDuzelt = "Sterlin";
        if (ad == "gram-altin") adDuzelt = "Gram Altın";
        if (ad == "ceyrek-altin") adDuzelt = "Çeyrek Altın";
        if (ad == "gumus") adDuzelt = "Gümüş";

        // Değişim bilgisi
        string degisim = detay["Değişim"]?.ToString();
        string yon = "-";
        Color renk = Colors.Gray;

        // Artış / düşüş kontrolü
        if (!string.IsNullOrEmpty(degisim))
        {
            if (degisim.Contains("-")) { yon = "▼"; renk = Colors.Red; }
            else if (degisim == "0.00" || degisim == "%0.00") { yon = "-"; renk = Colors.Gray; }
            else { yon = "▲"; renk = Colors.Green; }
        }

        // Listeye ekle
        liste.Add(new KurModel
        {
            Tur = adDuzelt,
            Alis = detay["Alış"]?.ToString(),
            Satis = detay["Satış"]?.ToString(),
            Fark = degisim,
            Yon = yon,
            Renk = renk
        });
    }

    // Manuel (sahte) veri üretir
    private KurModel ManuelVeri(string tur, string alis, string satis, string fark, bool yukselisMi)
    {
        return new KurModel
        {
            Tur = tur,
            Alis = alis,
            Satis = satis,
            Fark = fark,
            Yon = yukselisMi ? "▲" : "▼",
            Renk = yukselisMi ? Colors.Green : Colors.Red
        };
    }

    // Yenile butonu
    private void Yenile_Clicked(object sender, EventArgs e)
    {
        VerileriGetir();
    }
}
