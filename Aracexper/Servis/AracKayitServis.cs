using Aracexper2.Models;
using System.Collections.Generic;

namespace Aracexper2.Servis
{
    public class AracKayitServis
    {
        public List<AracKayit> Kayitlar { get; set; } = new();

        public void Ekle(AracKayit kayit)
        {
            Kayitlar.Add(kayit);
        }
    }
}