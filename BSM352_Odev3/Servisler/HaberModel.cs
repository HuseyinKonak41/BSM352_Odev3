using System.Collections.Generic;

namespace BSM352_Odev3.Servisler
{
    // RSS → JSON'dan gelen ana veri yapısı
    public class RssRoot
    {
        public string status { get; set; }      // İstek durumu
        public FeedInfo feed { get; set; }      // Kaynak bilgisi
        public List<HaberItem> items { get; set; } // Haber listesi
    }

    // RSS kaynağı bilgileri
    public class FeedInfo
    {
        public string url { get; set; }   // RSS linki
        public string title { get; set; } // Kaynak adı
    }

    // Tek bir haberin bilgileri
    public class HaberItem
    {
        public string title { get; set; }       // Haber başlığı
        public string pubDate { get; set; }     // Yayın tarihi
        public string link { get; set; }        // Haber linki
        public string guid { get; set; }        // Benzersiz ID
        public string author { get; set; }      // Yazar
        public string thumbnail { get; set; }   // Haber resmi
        public string description { get; set; } // Kısa açıklama
        public string content { get; set; }     // Detaylı içerik
    }
}
