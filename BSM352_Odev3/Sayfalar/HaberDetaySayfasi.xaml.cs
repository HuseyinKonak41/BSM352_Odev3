using BSM352_Odev3.Servisler;

namespace BSM352_Odev3.Sayfalar;

public partial class HaberDetaySayfasi : ContentPage
{
    // Detayý gösterilecek haber
    private HaberItem _secilenHaber;

    // Sayfa oluþturulurken seçilen haber alýnýr
    public HaberDetaySayfasi(HaberItem haber)
    {
        InitializeComponent();
        _secilenHaber = haber;

        // Temel bilgiler ekrana yazýlýr
        lblBaslik.Text = haber.title;
        lblTarih.Text = haber.pubDate;
        imgHaber.Source = haber.thumbnail;

        // Ýçerik hangisi doluysa o gösterilir
        if (!string.IsNullOrEmpty(haber.content))
            lblIcerik.Text = haber.content;
        else
            lblIcerik.Text = haber.description;
    }

    // Paylaþ butonuna basýldýðýnda çalýþýr
    private async void ShareClicked(object sender, EventArgs e)
    {
        if (_secilenHaber == null) return;

        // Haberin baðlantýsýný paylaþýr
        await Share.Default.RequestAsync(new ShareTextRequest
        {
            Uri = _secilenHaber.link,
            Title = _secilenHaber.title
        });
    }
}
