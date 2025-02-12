using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
/*
 * 1. Kütüphane Kitap Takip Sistemi 📚
Bir kütüphane sistemi yapacaksın. Sistemde bir kitap nesnesi olacak. Bu nesne kitapAdi, yazar, yayinYili, sayfaSayisi ve kitapTuru bilgilerini içerecek.

Gereksinimler:
✅ Erişim belirleyiciler private olacak.
✅ Yapıcı metot kullanarak değerleri atayacaksın.
✅ Şu metotlar olacak:

KitapBilgileriGoster(): Kitabın tüm bilgilerini ekrana yazdırır.
KitapTuruGetir(): Kitabın türünü döndürür.
KitapYasiHesapla(): Kitabın kaç yıllık olduğunu hesaplar.
Menü:
1: Kitap bilgilerini göster
2: Kitap türünü öğren
3: Kitap kaç yıllık hesapla
4: Çıkış
*/
namespace Class3_Kutuphane
{
    class kitaplar
    {
        private string kitapbilgisi;
        private string kitapturu;
        private int kitapyili;

        public kitaplar(string _kitapbilgisi, string _kitapturu, int _kitapyili)
        {
            kitapbilgisi = _kitapbilgisi;
            kitapturu = _kitapturu;
            kitapyili = _kitapyili;
        }
        public void KitapBilgileriGoster()
        {
            Console.WriteLine("Kitap bilgisi: " + kitapbilgisi);
        }
        public void KitapTuruGetir()
        {
            Console.WriteLine("Kitap turu: " + kitapturu);
        }
        public void KitapYasiHesapla()
        {
            Console.WriteLine("Kitap yassi: " + kitapyili);
        }


    }

    //---------------------------------------------------------------
    internal class Program
    {
        static void Main(string[] args)
        {
            kitaplar kitapmain = new kitaplar("Saphiens", "Biyografi", 1999);
            Console.WriteLine("1: Kitap bilgilerini göster\r\n2: Kitap türünü öğren\r\n3: Kitap kaç yıllık hesapla\r\n4: Çıkış");
            bool dongu = true;
            while (dongu)
            {
                string alinan = Console.ReadLine();
                switch (alinan)
                {
                    case "1":
                        kitapmain.KitapBilgileriGoster(); break;

                    case "2":
                        kitapmain.KitapTuruGetir(); break;
                    case "3":
                        kitapmain.KitapYasiHesapla(); break;
                    case "4":
                        dongu = false;
                        break;
                }

            }
        }
    }
}
