namespace BSM352_Odev3.Sayfalar;

public partial class AyarlarSayfasi : ContentPage
{
    public AyarlarSayfasi()
    {
        InitializeComponent(); // XAML arayüzünü yükler

        // Sayfa açýldýðýnda mevcut tema kontrol edilir
        if (Application.Current.UserAppTheme == AppTheme.Dark)
        {
            swTema.IsToggled = true;  // Koyu tema açýksa switch açýk olsun
        }
        else
        {
            swTema.IsToggled = false; // Açýk tema ise switch kapalý olsun
        }
    }

    // Tema anahtarý deðiþtirildiðinde çalýþýr
    private void Switch_Toggled(object sender, ToggledEventArgs e)
    {
        // Switch açýksa koyu tema uygulanýr
        if (e.Value)
        {
            Application.Current.UserAppTheme = AppTheme.Dark;
        }
        // Switch kapalýysa açýk tema uygulanýr
        else
        {
            Application.Current.UserAppTheme = AppTheme.Light;
        }
    }
}
