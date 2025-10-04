using System;

namespace CalisanYonetimi
{
    // Satış Temsilcisi sınıfı - Calisan sınıfından türetilir
    public class SatisTemsilcisi : Calisan
    {
        // Constructor - base sınıfın constructor'ını çağırır
        public SatisTemsilcisi(string ad, string soyad, string departman) 
            : base(ad, soyad, departman)
        {
        }

        // Abstract Gorev metodunu implement eder
        public override void Gorev()
        {
            Console.WriteLine("Satış temsilcisi olarak çalışıyorum.");
        }
    }
}
