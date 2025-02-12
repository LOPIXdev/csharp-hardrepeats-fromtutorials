using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
/*
 *  2. Dizideki Tek ve Çift Sayıları Ayırma (Dizi + Döngü + If + Metot)
Açıklama: Kullanıcıdan bir dizi sayı al, bir metot içinde tek ve çift sayıları ayrı dizilere ayır ve ekrana yazdır.
*/
namespace Metotlar9
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Dizinin sayisini giriniz: ");
            int alinan1 = Convert.ToInt32(Console.ReadLine());
            int[] dizimain = new int[alinan1];
            for (int i = 0; i < dizimain.Length; i++)
            {
                Console.Write($"{i + 1} . degeri giriniz: ");
                dizimain[i] = Convert.ToInt32(Console.ReadLine());
               
            }
            dondurulen(dizimain);
            Console.ReadLine();
        }
        static void dondurulen(int[] dizimetot)
        {
            Console.Write("Çift sayılar: ");
            for (int i = 0; i < dizimetot.Length; i++)
            {
                if (dizimetot[i] % 2 == 0)
                {
                    Console.Write(dizimetot[i] + ", ");
                }

            }
            Console.Write("\n Tek sayilar: ");
                for (int i = 0; i < dizimetot.Length; i++)
                {
                    if (dizimetot[i] % 2 != 0)
                    {
                        Console.Write(dizimetot[i] + ", ");
                    }
                }
           
            }
        }
    }

