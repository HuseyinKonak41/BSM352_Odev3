namespace BSM352_Odev3.Servisler
{
    // Kur bilgilerini tutan model sınıfı
    public class KurModel
    {
        public string Tur { get; set; }   // Dolar, Euro, Altın vb.
        public string Alis { get; set; }  // Alış fiyatı
        public string Satis { get; set; } // Satış fiyatı
        public string Fark { get; set; }  // Günlük değişim
        public string Yon { get; set; }   // Yükseliş / düşüş oku
        public Color Renk { get; set; }   // Ok rengi (yeşil/kırmızı)
    }
}
