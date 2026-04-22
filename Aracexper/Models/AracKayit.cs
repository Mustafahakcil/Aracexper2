using System.Collections.Generic;

namespace Aracexper2.Models
{
    public class AracBilgi
    {
        public string Plaka { get; set; } = "";
        public string IsimSoyisim { get; set; } = "";
        public string Marka { get; set; } = "";
        public string Model { get; set; } = "";
        public string Renk { get; set; } = "";
        public string Yil { get; set; } = "";
        public string Yakit { get; set; } = "";
        public string Km { get; set; } = "";
        public string AracTipi { get; set; } = "";
        public string Vites { get; set; } = "";
    }

    public class ParcaDurum
    {
        public string Ad { get; set; } = "";
        public string Durum { get; set; } = "Orijinal";
        public string Points { get; set; } = "";
        public string TextX { get; set; } = "";
        public string TextY { get; set; } = "";
    }

    public class AracKayit
    {
        public AracBilgi Bilgi { get; set; } = new();
        public List<ParcaDurum> Parcalar { get; set; } = new();
    }
}