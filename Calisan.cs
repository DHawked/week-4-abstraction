using System;

namespace CalisanYonetimi
{
    // Abstract sınıf - ortak özellikleri ve abstract metodu içerir
    public abstract class Calisan
    {
        // Ortak özellikler
        public string Ad { get; set; }
        public string Soyad { get; set; }
        public string Departman { get; set; }

        // Constructor
        public Calisan(string ad, string soyad, string departman)
        {
            Ad = ad;
            Soyad = soyad;
            Departman = departman;
        }

        // Abstract metod - her alt sınıf kendi implementasyonunu yapacak
        public abstract void Gorev();

        // Ortak bilgileri gösteren metod
        public void BilgileriGoster()
        {
            Console.WriteLine($"Ad: {Ad} {Soyad}");
            Console.WriteLine($"Departman: {Departman}");
        }
    }
}
