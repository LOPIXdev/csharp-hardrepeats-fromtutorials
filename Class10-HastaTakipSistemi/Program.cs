using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
/*
 * Hasta Takip Sistemi
Bir hastane için Hasta Takip Sistemi yapacaksın. Sistemde bir Hasta nesnesi olacak. Bu nesne aşağıdaki bilgileri içerecek:

Adı ve Soyadı
Yaşı
Hastalık Türü
Kayıt Yılı
🛠 Gereksinimler:
✅ Erişim belirleyiciler private olacak (Encapsulation)
✅ Yapıcı metot (constructor) kullanarak değerler atanacak
✅ Aşağıdaki metotlar olacak:

HastaBilgileriniGoster() → Hastanın tüm bilgilerini ekrana yazdırır.
HastalikTuruGetir() → Hastanın hastalık türünü döndürür.
HastaKacYillik() → Hastanın kaç yıldır kayıtlı olduğunu hesaplar.
IlacTurleri() → Hastalık turune gore kullanmasi gereken ilaclari gosterir
📌 Menü:
1️- Hasta bilgilerini göster
2️- Hastalık türünü öğren
3️- Hastanın kaç yıldır kayıtlı olduğunu hesapla
4- Hastalık turune gore kullanmasi gereken ilaclari goster
5- Çıkış

Bu sistem sayesinde bir hastanın bilgilerini saklayıp, sorgulayabiliriz. Kütüphane sistemine benzer ama farklı bir senaryo! 🚀

Kodunu yazmamı ister misin? 
*/

namespace Class10_HastaTakipSistemi
{
    class HastaBilgileriClass
    {
        private string hastaad { get; set; }

        private string kayitlihastaad = "Bilal Berk";
        private string kayitlihastasoyad = "Sacti";
        private string hastasoyad { get; set; }
        private int hastayas { get; set; }

        private int kayitlihastayas = 23;

        private int kayitlikayityil = 2020;
        private int kayityil { get; set; }


        private string[] kayitlihastaliklar = { "Bipolar Bozukluk", "OKB", "Anksiyete", "Skalyoz" };
        private string[][] ilaclar;




        public void KayitliHastaBilgileriniGoster()
        {
            Console.WriteLine("Hasta adi: " + kayitlihastaad);
            Console.WriteLine("Hasta soyadi: " + kayitlihastasoyad);
            Console.WriteLine("Hasta yasi: " + kayitlihastayas);
            Console.WriteLine("kayit yili: " + kayitlikayityil);

        }
        public void kayitlihastahastalikbilgileri()
        {
            for (int i = 0; i < kayitlihastaliklar.Length; i++)
            {
                Console.Write("Hastaliklariniz: " + kayitlihastaliklar[i] + " , ");
            }


        }
        public void hastalikbilgileri(string[] hastalikdizisi)
        {
            for (int i = 0; i < hastalikdizisi.Length; i++)
            {
                Console.WriteLine("Hastalıklar:" + hastalikdizisi[i]);
            }


        }
        public void HastaBilgileriniGoster(string Hastaad, string Hastasoyad, int Hastayas, int Kayityil)
        {
            Console.WriteLine("Hasta adi: " + Hastaad);
            Console.WriteLine("Hasta soyadi: " + Hastasoyad);
            Console.WriteLine("Hasta yasi: " + Hastayas);
            Console.WriteLine("kayit yili: " + Kayityil);
        }

        public int kayitlihastakayitsuresi()
        {
            return (DateTime.Now.Year - kayitlikayityil);
        }
        public void kayitlihastailaclar()
        {
            ilaclar = new string[4][];
            ilaclar[0] = new string[] { "Lithium", "Depakote", "Seroquel" };  // Bipolar Bozukluk
            ilaclar[1] = new string[] { "Fluoksetin", "Sertralin", "Paroksetin" };  // OKB
            ilaclar[2] = new string[] { "Alprazolam", "Klonazepam", "Buspiron" };  // Anksiyete
            ilaclar[3] = new string[] { "Gabapentin", "Ibuprofen", "Kas gevşetici" };  // Skolyoz
            for (int i = 0; i < kayitlihastaliklar.Length; i++)
            {
                Console.WriteLine("Hastalık: " + kayitlihastaliklar[i]);
                if (ilaclar[i] != null)  // ilaclar[i]'in null olup olmadığını kontrol edelim
                {
                    for (int j = 0; j < ilaclar[i].Length; j++)
                    {
                        Console.WriteLine($"{kayitlihastaliklar[i]} hastalığının ilacı: {ilaclar[i][j]}");
                    }
                    Console.WriteLine();
                }

            }




            //---------------------------------------------------------------------------------------
        }
        internal class Program
        {
            static void Main(string[] args)
            {
                Console.WriteLine("Sistemimize hhosgeldiniz. Lutfen bilgileri giriniz.");
                Console.Write("Sisteme kayıtlı olup olmadığınızı öğrenmek için lütfen 11 haneli TC kimlik numaranızı giriniz: ");
                long tcalinan = long.Parse(Console.ReadLine());
                Console.WriteLine("Lutfen adinizi giriniz: ");
                string alinanad = Console.ReadLine();
                Console.WriteLine("Lutfen soyadinizi giriniz: ");
                string alinansoyad = Console.ReadLine();
                HastaBilgileriClass hastamain = new HastaBilgileriClass();

                if (tcalinan == 50362137388 || alinanad.Equals("bilal berk", StringComparison.OrdinalIgnoreCase) && alinansoyad.Equals("saçtı", StringComparison.OrdinalIgnoreCase) || alinansoyad.Equals("sacti", StringComparison.OrdinalIgnoreCase))
                {
                    Console.WriteLine("Kaydiniz sistemimizde bulundu..");
                    Console.WriteLine("Yapmak isteediginiz islemi seciniz:");
                    while (true)
                    {
                        Console.WriteLine("1️- Hasta bilgilerini göster\r\n2️- Hastalık türünü öğren\r\n3️- Hastanın kaç yıldır kayıtlı olduğunu hesapla\r\n4- Hastalık turune gore kullanmasi gereken ilaclari goster\r\n5- Çıkış");
                        char alinanrakam1 = char.Parse(Console.ReadLine());
                        switch (alinanrakam1)
                        {
                            case '1':
                                hastamain.KayitliHastaBilgileriniGoster();
                                break;
                            case '2':
                                hastamain.kayitlihastahastalikbilgileri();
                                break;
                            case '3':
                                Console.WriteLine("Kayıtlı olduğu süre:" + hastamain.kayitlihastakayitsuresi());
                                break;
                            case '4':
                                hastamain.kayitlihastailaclar();
                                break;
                            case '5':
                                Console.WriteLine("Çıkış yapılıyor..");
                                Environment.Exit(0);
                                break;
                            default:
                                Console.WriteLine("Yanlış tuşlama yaptınız..");
                                break;
                        }
                    }
                }
                else
                {
                    Console.WriteLine("Kaydınız bulunamadı lütfen kaydınızı yapınız.");
                    Console.WriteLine("Yasınızı giriniz:");
                    int alinanyas = int.Parse(Console.ReadLine());
                    int kayityilinew = DateTime.Now.Year;
                    Console.WriteLine("Hangi hastaliklara sahipsiniz? Giriniz.(once kac adet hastaliginiz var onu rakamla giriniz.)");
                    int alinansayihastalik = int.Parse(Console.ReadLine());
                    string[] alinanhastaliksayisidizi = new string[alinansayihastalik];
                    for (int i = 0; i < alinanhastaliksayisidizi.Length; i++)
                    {
                        Console.Write($"{i + 1}. Hastalık:");
                        string hastaliklaralinan = Console.ReadLine();
                        alinanhastaliksayisidizi[i] = hastaliklaralinan;
                    }
                    Console.WriteLine("Tebrikler! Kaydınız başarıyla oluşturuldu. Ana menüye aktarılıyorsunuz..");
                    while (true)
                    {
                        Console.WriteLine("1️- Hasta bilgilerini göster\r\n2️- Hastalık türünü öğren\r\n3️- Hastanın kaç yıldır kayıtlı olduğunu hesapla\r\n4- Çıkış");
                        string alinanrakam = Console.ReadLine();
                        switch (alinanrakam)
                        {
                            case "1":
                                hastamain.HastaBilgileriniGoster(alinanad, alinansoyad, alinanyas, kayityilinew);
                                break;
                            case "2":
                                hastamain.hastalikbilgileri(alinanhastaliksayisidizi);
                                break;
                            case "3":
                                Console.WriteLine("Kayıt yılı:" + DateTime.Now);
                                break;
                            case "4":
                                Console.WriteLine("Çıkış yapılıyor..");
                                Environment.Exit(0);
                                break;
                            case "5":
                                Console.WriteLine("Yanlıs tuslama yaptınız..");
                                break;
                        }
                    }
                }

            }
        }
    }
}
