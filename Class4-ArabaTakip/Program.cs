using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
/*
 2. Araba Takip Uygulaması 🚗
Bir araba nesnesi oluşturacaksın. Bu nesne marka, model, yil, yakitTuru ve kilometre bilgilerini içerecek.

Gereksinimler:
✅ Erişim belirleyiciler private olacak.
✅ Yapıcı metot ile değişkenlere değer atanacak.
✅ Şu metotlar olacak:

ArabaBilgileriGoster(): Arabanın tüm bilgilerini ekrana yazdırır.
YakitTuruGetir(): Arabanın yakıt türünü döndürür.
KacYillikAraba(): Arabanın kaç yıllık olduğunu hesaplar.
Menü:
1: Araba bilgilerini göster
2: Yakıt türünü öğren
3: Kaç yıllık olduğunu hesapla
4: Çıkış
*/
namespace Class4_ArabaTakip
{
    class ArabaClass
    {
        private string arababilgileri;
        private string yakituru;
        private int yili;


        public ArabaClass(string _arababilgileri, string _yakituru, int _yili)
        {
            arababilgileri = _arababilgileri;
            yakituru = _yakituru;
            yili = _yili;
        }

        public void ArabaBilgileriGoster()
        {
            Console.WriteLine("Araba Bilgisi: " + arababilgileri);
        }
        public void YakitTuruGetir()
        {
            Console.WriteLine("Yakıt turu: "+ yakituru);
        }
        public void KacYillikAraba()
        {
            Console.WriteLine("Kac yillik: "+ yili);
        }

    //--------------------------------------------------------------------------

    internal class Program
        {
            static void Main(string[] args)
            {
            ArabaClass arabamain = new ArabaClass("mercedes", "LPG", 2013);
                Console.WriteLine("Sistemimize hosgeldiniz....");
                Console.WriteLine("Yapmak istediginiz islemi seciniz: \n1: Araba bilgilerini göster\r\n2: Yakıt türünü öğren\r\n3: Kaç yıllık olduğunu hesapla\r\n4: Çıkış");
               
                bool dongu = true;
                while (dongu)
                {
                    string alinan = Console.ReadLine();
                    switch (alinan)
                    {
                        case "1":
                            arabamain.ArabaBilgileriGoster(); break;
                            case "2":
                            arabamain.YakitTuruGetir(); break;
                            case "3":
                            arabamain.KacYillikAraba(); break;
                        case "4":
                            Environment.Exit(0); break;
                    }
                    Console.WriteLine("\nYapmak istediginiz islemi seciniz: \n1: Araba bilgilerini göster\r\n2: Yakıt türünü öğren\r\n3: Kaç yıllık olduğunu hesapla\r\n4: Çıkış");


                }
            }
        }
    }
}
