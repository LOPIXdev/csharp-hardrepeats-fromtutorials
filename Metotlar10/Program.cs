using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
/*
 Rastgele Sayı Listesi İçinde Arama (Dizi + Random + Döngü + If + Metot)
Açıklama: Rastgele oluşturulan bir dizi içinde, kullanıcıdan alınan bir sayının olup olmadığını kontrol eden bir metot yaz.*/

namespace Metotlar10
{
    internal class Program
    {
        static void Main()
        {
            // Rastgele dizi oluştur
            int[] sayilar = new int[20];
            Random rasgele = new Random();

            for (int i = 0; i < sayilar.Length; i++)
            {
                sayilar[i] = rasgele.Next(1, 101);
            }

            // Diziyi göster
            Console.WriteLine("Dizi oluuşturuldu.");

            // Kullanıcıdan sayı al
            int aranan;
            bool gecerliGiris;
            do
            {
                Console.Write("Aranacak sayıyı girin (1-100): ");
                gecerliGiris = int.TryParse(Console.ReadLine(), out aranan);
                if (!gecerliGiris)
                {
                    Console.WriteLine("Geçersiz giriş! Lütfen bir sayı yazın.");
                }
            } while (!gecerliGiris);

            // Arama yap ve sonucu göster
            if (SayiVarMi(sayilar, aranan))
                Console.WriteLine($"-> {aranan} dizide bulundu!");
            else
                Console.WriteLine($"-> {aranan} dizide yok!");
            Console.ReadLine();
        }

        // Dizide sayı arama metodu
        static bool SayiVarMi(int[] dizi, int arananSayi)
        {
            foreach (int sayi in dizi)
            {
                if (sayi == arananSayi)
                    return true;
            }
            return false;
        }
    }
}
