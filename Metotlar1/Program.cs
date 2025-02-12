using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
//https://www.youtube.com/watch?v=UY8bM0G7yXY&list=PLKnjBHu2xXNPKBD9ZatMx5XHFIekWIU78&index=33 ilk 4 ders
namespace Metotlar1
{
    internal class Program
    {
        //erişim belirleyici + static + türü + metot adı    
        static void Main(string[] args) //klavyeden ekrana bir mesaj ir o mesajı 10 kere yazdırsın
        {
            Console.Write("metin girniz: ");
            string girilen = Console.ReadLine();
            mesaj(girilen);
            Console.ReadLine();
        }
        private static void mesaj(string alinan)
        {
            for (int i = 0; i < 10; i++)
            {
                Console.WriteLine(alinan);
            }
        }
    }
}
