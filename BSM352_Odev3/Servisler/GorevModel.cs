namespace BSM352_Odev3.Servisler
{
    // Yapılacaklar için görev modeli
    public class GorevModel
    {
        // Firebase tarafından verilen benzersiz anahtar
        // Silme ve güncelleme işlemlerinde kullanılır
        public string Key { get; set; }

        // Görev başlığı
        public string Baslik { get; set; }

        // Görev detayı
        public string Detay { get; set; }

        // Görev tarihi (örn: 06.07.2023)
        public string Tarih { get; set; }

        // Görev saati (örn: 14:00)
        public string Saat { get; set; }

        // Görev yapıldı mı bilgisi (Checkbox)
        public bool YapildiMi { get; set; }
    }
}
