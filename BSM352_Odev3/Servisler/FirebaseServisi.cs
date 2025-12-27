using Firebase.Database;
using Firebase.Database.Query;
using System.Linq;

namespace BSM352_Odev3.Servisler
{
    public class FirebaseServisi
    {
        // Firebase Realtime Database adresi
        private const string FirebaseUrl = "https://bsm352odev-default-rtdb.firebaseio.com/";

        // Firebase bağlantı nesnesi
        private readonly FirebaseClient firebase;

        public FirebaseServisi()
        {
            // Firebase bağlantısı oluşturulur
            firebase = new FirebaseClient(FirebaseUrl);
        }

        // Görevleri veritabanından listeleme
        public async Task<List<GorevModel>> GorevleriGetir()
        {
            // "Gorevler" düğümündeki tüm verileri al
            var veri = await firebase
                .Child("Gorevler")
                .OnceAsync<GorevModel>();

            // Firebase verisini modele dönüştür
            return veri.Select(x => new GorevModel
            {
                Key = x.Key,              // Görevin Firebase anahtarı
                Baslik = x.Object.Baslik,
                Detay = x.Object.Detay,
                Tarih = x.Object.Tarih,
                Saat = x.Object.Saat,
                YapildiMi = x.Object.YapildiMi
            }).ToList();
        }

        // Yeni görev ekleme
        public async Task GorevEkle(GorevModel gorev)
        {
            // Görevi "Gorevler" altına ekle
            await firebase
                .Child("Gorevler")
                .PostAsync(gorev);
        }

        // Var olan görevi güncelleme
        public async Task GorevGuncelle(GorevModel gorev)
        {
            // Firebase anahtarına göre güncelleme yap
            await firebase
                .Child("Gorevler")
                .Child(gorev.Key)
                .PutAsync(gorev);
        }

        // Görev silme
        public async Task GorevSil(string key)
        {
            // Anahtara göre görevi sil
            await firebase
                .Child("Gorevler")
                .Child(key)
                .DeleteAsync();
        }
    }
}
