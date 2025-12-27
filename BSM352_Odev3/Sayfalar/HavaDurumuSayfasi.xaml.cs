using BSM352_Odev3.Servisler;
using System.Collections.ObjectModel;
using System.Text.Json; // JSON okuma/yazma için

namespace BSM352_Odev3.Sayfalar;

public partial class HavaDurumuSayfasi : ContentPage
{
    // Ekrandaki listeyi anýnda güncellemek için
    private ObservableCollection<HavaDurumuModel> sehirlerListesi =
        new ObservableCollection<HavaDurumuModel>();

    // Þehirlerin kaydedileceði dosya yolu
    private string dosyaYolu =
        Path.Combine(FileSystem.AppDataDirectory, "sehirler.json");

    public HavaDurumuSayfasi()
    {
        InitializeComponent();

        // CollectionView’e veri kaynaðýný baðla
        lstSehirler.ItemsSource = sehirlerListesi;

        // Daha önce kaydedilen þehirleri yükle
        VerileriYukle();
    }

    // Þehir ekleme butonu
    private async void Ekle_Clicked(object sender, EventArgs e)
    {
        string girilenSehir = await DisplayPromptAsync(
            "Þehir Ekle",
            "Lütfen þehir adýný giriniz (Örn: ÝZMÝR):",
            "Ekle",
            "Ýptal");

        if (!string.IsNullOrWhiteSpace(girilenSehir))
        {
            // Türkçe karakterleri düzeltip büyük harfe çevir
            string duzgunSehir =
                TurkceKarakterDuzelt(girilenSehir.ToUpper());

            // Listeye ekle
            sehirlerListesi.Add(
                new HavaDurumuModel { SehirAdi = duzgunSehir });

            // Dosyaya kaydet
            VerileriKaydet();
        }
    }

    // Þehir silme butonu
    private async void Sil_Clicked(object sender, EventArgs e)
    {
        var buton = sender as Button;
        string silinecekSehirAdi =
            buton.CommandParameter.ToString();

        bool cevap = await DisplayAlert(
            "Sil",
            $"{silinecekSehirAdi} þehrini silmek istiyor musunuz?",
            "Evet",
            "Hayýr");

        if (cevap)
        {
            var silinecekOge =
                sehirlerListesi.FirstOrDefault(
                    x => x.SehirAdi == silinecekSehirAdi);

            if (silinecekOge != null)
            {
                sehirlerListesi.Remove(silinecekOge);
                VerileriKaydet(); // Silme sonrasý kaydet
            }
        }
    }

    // WebView’leri yenilemek için listeyi tazeler
    private void Yenile_Clicked(object sender, EventArgs e)
    {
        var geciciListe =
            new List<HavaDurumuModel>(sehirlerListesi);

        sehirlerListesi.Clear();

        foreach (var item in geciciListe)
        {
            sehirlerListesi.Add(item);
        }
    }

    // Kayýtlý þehirleri dosyadan okur
    private void VerileriYukle()
    {
        if (File.Exists(dosyaYolu))
        {
            try
            {
                string jsonVeri = File.ReadAllText(dosyaYolu);
                var kayitliSehirler =
                    JsonSerializer.Deserialize<List<HavaDurumuModel>>(jsonVeri);

                if (kayitliSehirler != null)
                {
                    foreach (var sehir in kayitliSehirler)
                    {
                        sehirlerListesi.Add(sehir);
                    }
                }
            }
            catch
            {
                // Okuma hatasý olursa varsayýlan þehirleri yükle
                VarsayilanSehirleriYukle();
            }
        }
        else
        {
            // Ýlk açýlýþta varsayýlan þehirler
            VarsayilanSehirleriYukle();
        }
    }

    // Ýlk açýlýþ için hazýr þehirler
    private void VarsayilanSehirleriYukle()
    {
        sehirlerListesi.Add(new HavaDurumuModel { SehirAdi = "BARTIN" });
        sehirlerListesi.Add(new HavaDurumuModel { SehirAdi = "KOCAELI" });
        sehirlerListesi.Add(new HavaDurumuModel { SehirAdi = "ISTANBUL" });

        VerileriKaydet();
    }

    // Þehir listesini JSON olarak kaydeder
    private void VerileriKaydet()
    {
        string jsonVeri =
            JsonSerializer.Serialize(sehirlerListesi);

        File.WriteAllText(dosyaYolu, jsonVeri);
    }

    // Türkçe karakterleri Ýngilizce karþýlýðýna çevirir
    private string TurkceKarakterDuzelt(string metin)
    {
        return metin
            .Replace('Ç', 'C')
            .Replace('Ð', 'G')
            .Replace('Ý', 'I')
            .Replace('Ö', 'O')
            .Replace('Þ', 'S')
            .Replace('Ü', 'U')
            .Replace('ç', 'c')
            .Replace('ð', 'g')
            .Replace('ý', 'i')
            .Replace('ö', 'o')
            .Replace('þ', 's')
            .Replace('ü', 'u');
    }
}
