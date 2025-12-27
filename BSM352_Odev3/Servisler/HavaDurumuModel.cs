namespace BSM352_Odev3.Servisler
{
    public class HavaDurumuModel
    {
        // Şehir adı (BARTIN, ISTANBUL vb.)
        public string SehirAdi { get; set; }

        // MGM'nin verdiği hava durumu widget linki
        // WebView bu linki açarak hava durumunu gösterir
        public string WidgetUrl =>
            $"https://www.mgm.gov.tr/sunum/tahmin-klasik-5070.aspx?m={SehirAdi}&basla=1&bitir=5&rC=111&rZ=fff";
    }
}
