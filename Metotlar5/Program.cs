using System;
using System.Collections.Generic;
using System.Linq;
using System.Management.Instrumentation;
using System.Text;
using System.Threading.Tasks;
/*
 * En Küçük ve En Büyük Sayıyı Bulma (Dizi + Metot + Döngü)
Kullanıcıdan bir dizi uzunluğu al.
Kullanıcının girdiği rastgele sayıları bir diziye kaydet.
Metot kullanarak en küçük ve en büyük sayıyı bul.
Sonucu ekrana yazdır.
*/
namespace Metotlar5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("uzunluk giriniz: ");
            int uzunluk = Convert.ToInt32(Console.ReadLine());
            int[] dizi = new int[uzunluk];

            for (int i = 0; i < uzunluk; i++)
            {
                Console.Write($"{i+1} . sayiyi giriniz: ");
                dizi [i] = Convert.ToInt32(Console.ReadLine());
            }
            int mindeger = enkucukbul(dizi);
            int maxdeger = enbuyukbul(dizi);
            Console.WriteLine("en kucuk deger: " + mindeger);
            Console.WriteLine("en buyuk deger: "+ maxdeger);
            Console.ReadLine();
        }
        private static int enkucukbul (int[] dizi2)
        {
            int min = dizi2[0];  //alt kısım= dizi2 nin sayi. elemannını burada sayı temsil eder 
            foreach( int sayi in dizi2) //foreach döngüsü otomatik olarak dizinin tüm elemanlarını tek tek gezer. int sayi in dizi yazdığımızda, sayi değişkeni sırasıyla dizinin her bir elemanını temsil eder.
            { //[] kullanmamıza gerek yok çünkü foreach zaten dizinin elemanlarını direkt olarak bize verir.
                if (sayi<min)
                {
                    min=sayi;
                }
                
            }
            return min;
        }
        private static int enbuyukbul (int[] dizi3)
        {
            int max = dizi3[0];
            foreach (int sayi2 in dizi3)
            {
                if (sayi2>max)
                {
                    max=sayi2;
                }
            }
            return max;
        }

    }
}
