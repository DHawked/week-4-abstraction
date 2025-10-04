using System;

namespace CalisanYonetimi
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Çalışan Yönetim Sistemi ===\n");

            // Farklı türde çalışanlar oluştur
            Calisan hasan = new ProjeYoneticisi("Hasan", "Çıldırmış", "Proje Yönetimi");
            Calisan ayse = new YazilimGelistirici("Ayşe", "Demir", "Bilgi İşlem");
            Calisan mehmet = new SatisTemsilcisi("Mehmet", "Kaya", "Satış");

            // Çalışan listesi
            Calisan[] calisanlar = { hasan, ayse, mehmet };

            // Her çalışanın bilgilerini göster ve görevini çağır
            foreach (var calisan in calisanlar)
            {
                Console.WriteLine("--- Çalışan Bilgileri ---");
                calisan.BilgileriGoster();
                Console.Write("Görev: ");
                calisan.Gorev(); // Polymorphism - her çalışan kendi görevini söyler
                Console.WriteLine();
            }

            Console.WriteLine("Program tamamlandı. Çıkmak için bir tuşa basın...");
            Console.ReadKey();
        }
    }
}
