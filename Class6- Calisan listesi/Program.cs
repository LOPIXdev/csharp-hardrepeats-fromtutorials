using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Linq;
using System.Security.Permissions;
using System.Text;
using System.Threading.Tasks;
/*
 * Çalışan sınıfı, çalışan adı, soyadı, maaşı, çalışma süresi ve departmanı gibi bilgilere sahip olacak.
Yapıcı metotla bu bilgileri alacak.
Kullanıcı, çalışanın bilgilerini görüntüleyebilecek, maaş hesaplaması yapabilecek ve çalışanın departmanını öğrenebilecek.
İşlemler:

Çalışan bilgilerini göster
Çalışan maaşını göster
Çalışan departmanını göster
Çıkış yap
Özellikler:

Çalışan sınıfı, ad, soyad, maas, calismaSuresi, departman gibi private değişkenlere sahip olacak.
CalisanBilgileriniGoster() metodu, çalışanın bilgilerini ekrana yazdıracak.
CalisanMaasiniGoster() metodu, çalışanın maaşını gösterecek.
CalisanDepartmaniniGoster() metodu, çalışanın departmanını gösterecek.
*/
namespace Class6__Calisan_listesi
{
    class calisanclass
    {
        private string calisanad;
        private string calisansoyad;
        private int calisanmaas;
        private int calisansaat;
        private string calisandepartman;

        public calisanclass(string ad, string soyad, int maas, int saat, string departman)
        {
            calisanad = ad;
            calisansoyad = soyad;
            calisanmaas = maas;
            calisansaat = saat;
            calisandepartman = departman;

        }
        public void bilgilerigosterclass()
        {
            Console.WriteLine("Calısan adı: " + calisanad);
            Console.WriteLine("Calisan soyadi " + calisansoyad);

        }
        public void maasgosterclass()
        {
            Console.WriteLine("Calısan maas" + calisanmaas); 

        }
        public void departmangosterclass()
        {
            Console.WriteLine("Calısan departman: " + calisandepartman);

        }

    }
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Sisteme hosgeldiniz..");
            calisanclass calisanmain = new calisanclass("Berk", "Sacti", 15000, 9, "IT");
            Console.WriteLine("Lutfen yapmak istediginiz islemi seciniz: \n1-Çalışan bilgilerini göster\r\n2-Çalışan maaşını göster\r\n3-Çalışan departmanını göster\r\n4-Çıkış yap");

        DON:
            bool dongu = true;
            while (dongu)
            {
                Console.WriteLine("Tekrar tuslama yapınız: ");
                char alinantus = char.Parse(Console.ReadLine());
                switch (alinantus)
                {
                    case '1':
                        calisanmain.bilgilerigosterclass(); break;
                    case '2':
                        calisanmain.maasgosterclass(); break;
                    case '3':
                        calisanmain.departmangosterclass(); break;
                    case '4':
                        dongu = false;
                        Environment.Exit(0);
                        break;
                    default:
                        Console.WriteLine("Yanlis tuslama yaptiniz..");
                        goto DON;
                }
            }
        }
    }
}
