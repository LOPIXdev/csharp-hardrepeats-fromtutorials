using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Metotlar5._1
{
    internal class Program
    { //5. uygulamanın biraz farklı cozumu yeni kavramlar var (out int)
        static void Main(string[] args)
        {
            Console.Write("Dizi kaç elemandan oluşsun: ");
            int kactane = int.Parse(Console.ReadLine());
            int[] dizi = new int[kactane];
            for (int i = 0; i< dizi.Length; i++)
            {
                Console.Write(i +" . elemanı giriniz: ");
                dizi[i]= int.Parse(Console.ReadLine());
            }

            enkveenbbul(dizi, out int enb, out int enk); //buradan da out int komutuyla aradaki köprüyü kurup diğer fonksyiondaki değişkenleri main fonksiyonuna alıyoruz
            Console.WriteLine("en buyuk deger: "+ enb);
            Console.WriteLine("en kucuk deger: "+ enk);
            Console.ReadLine();

        }
        private static void enkveenbbul (int[] dizi2, out int enb, out int enk) //1. Burada out int diyerek kapalı fonksiyondaki elemanı return yerine kullanarak main foknksyionuna gönderiyoruz
        {
            enk = dizi2[0];
            enb = dizi2[0];
            foreach (int i in dizi2)
            {
                if (i < enk)
                {
                    enk = i;
                }
                if (i > enb)
                {
                    enb = i;
                }
            }
                
        }
            



    }
}
