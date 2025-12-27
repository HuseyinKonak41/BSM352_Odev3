namespace BSM352_Odev3;

public partial class App : Application
{
    public App()
    {
        InitializeComponent();
        // MainPage satırını kaldırdık, çünkü CreateWindow ile sayfa açacağız
    }

    // Uygulamanın açılacağı pencereyi belirleyen tek yer
    protected override Window CreateWindow(IActivationState activationState)
    {
        // Uygulama açılınca "GirisSayfasi" penceresi olarak açılır
        return new Window(new Sayfalar.GirisSayfasi());
    }
}
