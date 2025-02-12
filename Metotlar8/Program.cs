using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
/*
 *  Dizi İçindeki En Küçük ve En Büyük Sayıyı Bulma (Dizi + Döngü + Metot)
Kullanıcıdan 7 sayı al. Bu sayıları bir dizi içinde sakla. Bir metot kullanarak dizideki en küçük ve en büyük sayıyı bul ve ekrana yazdır.
*/
namespace Metotlar8
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] dizimain = new int[7];
            for (int i = 0; i < dizimain.Length; i++)
            {
                Console.Write((i + 1) + ". elemani giriniz: ");
                int alinan = Convert.ToInt32(Console.ReadLine());
                dizimain[i] = alinan;
            }
            metot1(dizimain);
            
        }
        static void metot1(int[] dizi1)
        {
            int enb = dizi1[0];
            int enk = dizi1[0];
            for (int i = 0; i < dizi1.Length; i++)
            {
                if (dizi1[i] > enb)
                {
                    enb = dizi1[i]; // kodlar satırda eşitliğin sağından başlar eşitlikte yer değşitrimek sonucu değiştirir
                }
                if (dizi1[i] < enk)
                {
                    enk = dizi1[i];
                }
             }
            Console.WriteLine("En buyuk sayi: "+ enb);
            Console.WriteLine("En kucuk sayi: "+ enk);
            Console.ReadLine();
        }
    }
}
