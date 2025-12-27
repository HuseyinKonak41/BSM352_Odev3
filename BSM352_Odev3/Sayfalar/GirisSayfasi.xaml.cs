using BSM352_Odev3.Servisler; // KimlikServisi'ni kullanmak için gerekli

namespace BSM352_Odev3.Sayfalar;

public partial class GirisSayfasi : ContentPage
{
    // Ekranýn hangi modda olduðunu tutan deðiþken (True = Giriþ, False = Kayýt)
    bool GirisModuMu = true;

    public GirisSayfasi()
    {
        InitializeComponent();
    }

    // Ana Butona (Oturum Aç / Kayýt Ol) Basýlýnca Çalýþan Fonksiyon
    private async void IslemButonuTiklandi(object sender, EventArgs e)
    {
        // 1. Boþ Alan Kontrolü
        if (string.IsNullOrEmpty(txtEmail.Text) || string.IsNullOrEmpty(txtSifre.Text))
        {
            lblDurum.Text = "Lütfen e-posta ve þifreyi giriniz.";
            lblDurum.TextColor = Colors.Red;
            return;
        }

        // Kayýt modundaysak Ýsim de zorunlu olsun
        if (!GirisModuMu && string.IsNullOrEmpty(txtAdSoyad.Text))
        {
            lblDurum.Text = "Lütfen adýnýzý ve soyadýnýzý giriniz.";
            lblDurum.TextColor = Colors.Red;
            return;
        }

        // Ýþlem baþlýyor mesajý
        lblDurum.Text = "Ýþlem yapýlýyor...";
        lblDurum.TextColor = Colors.Orange;

        string token = null;

        // 2. Moduna göre (Giriþ mi Kayýt mý?) iþlem yap
        if (GirisModuMu)
        {
            // --- GÝRÝÞ MODU ---
            // Sadece giriþ yapmayý dener, token alýr.
            token = await KimlikServisi.GirisYap(txtEmail.Text, txtSifre.Text);
        }
        else
        {
            // --- KAYIT MODU ---
            token = await KimlikServisi.KayitOl(txtEmail.Text, txtSifre.Text);

            // ÖZEL DURUM: Eðer kayýt baþarýlýysa (Token geldi ve Hata yoksa)
            if (token != null && !token.StartsWith("HATA:"))
            {
                await DisplayAlert("Baþarýlý", "Kayýt iþleminiz tamamlandý. Lütfen giriþ yapýnýz.", "Tamam");

                // Modu otomatik olarak Giriþ Moduna çevir (Ekraný deðiþtir)
                ModDegistirTiklandi(sender, e);

                // Þifre kutusunu temizleyelim ki kullanýcý tekrar girsin
                txtSifre.Text = "";

                // Durum mesajýný temizle
                lblDurum.Text = "";

                // Ýþlemi burada kesiyoruz (return), böylece aþaðýya inip Ana Sayfayý açmýyor.
                return;
            }
        }

        // 3. Sonuç Kontrolü ve Yönlendirme (SADECE GÝRÝÞ ÝÞLEMÝ BURAYA DÜÞER)

        // Eðer token null deðilse VE "HATA:" ile baþlamýyorsa GÝRÝÞ baþarýlýdýr.
        if (token != null && !token.StartsWith("HATA:"))
        {
            await DisplayAlert("Hoþ Geldiniz", "Giriþ Baþarýlý!", "Tamam");

            // Ana Sayfaya (AppShell) Geçiþ
            Application.Current.MainPage = new AppShell();
        }
        else
        {
            // HATA VARSA:
            // KimlikServisi'nden dönen hata mesajýný alýyoruz.
            string hataMesaji = token ?? "Bilinmeyen bir hata oluþtu.";

            // "HATA:" ön ekini mesajdan temizleyip kullanýcýya gösterelim
            if (hataMesaji.StartsWith("HATA:"))
            {
                hataMesaji = hataMesaji.Substring(5); // Ýlk 5 karakteri at (HATA:)
            }

            // Ekrana uyarý kutusu aç
            await DisplayAlert("Hata Var!", hataMesaji, "Tamam");

            lblDurum.Text = "Ýþlem baþarýsýz oldu.";
            lblDurum.TextColor = Colors.Red;
        }
    }

    // Alttaki "Hesabýn yok mu? / Giriþ Yap" linkine basýlýnca
    private void ModDegistirTiklandi(object sender, EventArgs e)
    {
        // Modu tersine çevir (Giriþ ise Kayýt, Kayýt ise Giriþ yap)
        GirisModuMu = !GirisModuMu;

        if (GirisModuMu)
        {
            // GÝRÝÞ EKRANINA DÖNÜÞ
            lblBaslik.Text = "Hoþ Geldiniz";
            btnIslem.Text = "OTURUM AÇ";

            lblSoru.Text = "Hesabýn yok mu?";
            btnDegistir.Text = "HEMEN KAYIT OL";

            borderAdSoyad.IsVisible = false; // Ýsim kutusunu gizle
        }
        else
        {
            // KAYIT EKRANINA GEÇÝÞ
            lblBaslik.Text = "Yeni Kayýt";
            btnIslem.Text = "KAYIT OL";

            lblSoru.Text = "Zaten hesabýn var mý?";
            btnDegistir.Text = "GÝRÝÞ YAP";

            borderAdSoyad.IsVisible = true; // Ýsim kutusunu göster
        }

        // Hata mesajýný temizle
        lblDurum.Text = "";
    }
}