namespace BSM352_Odev3;

public partial class App : Application
{
    public App()
    {
        InitializeComponent();
        // Buradaki "MainPage = ..." satırını sildik, çünkü aşağıda yapacağız.
    }

    // Tek yetkili burası olacak:
    protected override Window CreateWindow(IActivationState activationState)
    {
        // Uygulama açılırken "Sayfalar" klasöründeki "GirisSayfasi"nı pencere olarak aç diyoruz.
        return new Window(new Sayfalar.GirisSayfasi());
    }
}