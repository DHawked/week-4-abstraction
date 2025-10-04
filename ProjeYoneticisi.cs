using System;

namespace CalisanYonetimi
{
    // Proje Yöneticisi sınıfı - Calisan sınıfından türetilir
    public class ProjeYoneticisi : Calisan
    {
        // Constructor - base sınıfın constructor'ını çağırır
        public ProjeYoneticisi(string ad, string soyad, string departman) 
            : base(ad, soyad, departman)
        {
        }

        // Abstract Gorev metodunu implement eder
        public override void Gorev()
        {
            Console.WriteLine("Proje yöneticisi olarak çalışıyorum.");
        }
    }
}
