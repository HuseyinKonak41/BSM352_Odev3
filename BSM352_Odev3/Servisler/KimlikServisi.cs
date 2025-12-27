using Firebase.Auth;
using Newtonsoft.Json;

namespace BSM352_Odev3.Servisler
{
    public static class KimlikServisi
    {
        // Firebase projesine ait API anahtarı
        private static string ApiAnahtari = "AIzaSyColmyTvWNP80Xl0uuyYhy7dMXzrCyH8bI";

        // Firebase kimlik doğrulama nesnesi
        static FirebaseAuthProvider dogrulamaSaglayici =
            new FirebaseAuthProvider(new FirebaseConfig(ApiAnahtari));

        // Kullanıcı giriş işlemi
        public static async Task<string> GirisYap(string email, string sifre)
        {
            try
            {
                // Email ve şifre ile giriş yap
                var sonuc = await dogrulamaSaglayici
                    .SignInWithEmailAndPasswordAsync(email, sifre);

                // Giriş başarılıysa token döndür
                return sonuc.FirebaseToken;
            }
            catch (Exception ex)
            {
                // Hata olursa hata mesajını döndür
                return "HATA:" + ex.Message;
            }
        }

        // Kullanıcı kayıt işlemi
        public static async Task<string> KayitOl(string email, string sifre)
        {
            try
            {
                // Yeni kullanıcı oluştur
                var sonuc = await dogrulamaSaglayici
                    .CreateUserWithEmailAndPasswordAsync(email, sifre);

                // Kayıt başarılıysa token döndür
                return sonuc.FirebaseToken;
            }
            catch (Exception ex)
            {
                // Hata olursa hata mesajını döndür
                return "HATA:" + ex.Message;
            }
        }
    }
}
