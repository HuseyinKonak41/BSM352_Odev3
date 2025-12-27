using BSM352_Odev3.Servisler;

namespace BSM352_Odev3.Sayfalar;

public partial class YapilacaklarSayfasi : ContentPage
{
    // Firebase ile görev iþlemlerini yapan servis
    FirebaseServisi servis = new FirebaseServisi();

    public YapilacaklarSayfasi()
    {
        InitializeComponent(); // XAML arayüzünü baþlatýr
    }

    // Sayfa ekrana her geldiðinde çalýþýr
    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await VerileriYukle(); // Görev listesini yeniler
    }

    // Firebase'den görevleri alýr ve listeye baðlar
    private async Task VerileriYukle()
    {
        var liste = await servis.GorevleriGetir();
        lstGorevler.ItemsSource = liste;
    }

    // Yeni görev ekleme sayfasýna geçiþ
    private async void Ekle_Clicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new YapilacaklarDetaySayfasi(null));
    }

    // Checkbox deðiþtiðinde görev durumu güncellenir
    private async void CheckBox_CheckedChanged(object sender, CheckedChangedEventArgs e)
    {
        var cb = sender as CheckBox;
        var gorev = cb?.BindingContext as GorevModel;

        if (gorev != null)
        {
            gorev.YapildiMi = e.Value;      // Yapýldý/Yapýlmadý bilgisi
            await servis.GorevGuncelle(gorev); // Firebase'e kaydet
        }
    }

    // Seçilen görevi düzenleme sayfasýna gönderir
    private async void Duzenle_Clicked(object sender, EventArgs e)
    {
        var btn = sender as Button;
        var secilenGorev = btn?.BindingContext as GorevModel;

        if (secilenGorev != null)
        {
            await Navigation.PushAsync(new YapilacaklarDetaySayfasi(secilenGorev));
        }
    }

    // Görev silme iþlemi
    private async void Sil_Clicked(object sender, EventArgs e)
    {
        var btn = sender as Button;
        var key = btn?.CommandParameter.ToString();

        if (!string.IsNullOrEmpty(key))
        {
            bool cevap = await DisplayAlert(
                "Silinsin mi?",
                "Bu görevi silmek istediðinize emin misiniz?",
                "EVET",
                "HAYIR");

            if (cevap)
            {
                await servis.GorevSil(key); // Firebase'den sil
                await VerileriYukle();      // Listeyi tekrar yükle
            }
        }
    }

    // Yenile butonuna basýlýnca liste güncellenir
    private async void Yenile_Clicked(object sender, EventArgs e)
    {
        await VerileriYukle();
    }
}
