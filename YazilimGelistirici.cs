using System;

namespace CalisanYonetimi
{
    // Yazılım Geliştirici sınıfı - Calisan sınıfından türetilir
    public class YazilimGelistirici : Calisan
    {
        // Constructor - base sınıfın constructor'ını çağırır
        public YazilimGelistirici(string ad, string soyad, string departman) 
            : base(ad, soyad, departman)
        {
        }

        // Abstract Gorev metodunu implement eder
        public override void Gorev()
        {
            Console.WriteLine("Yazılım geliştirici olarak çalışıyorum.");
        }
    }
}
