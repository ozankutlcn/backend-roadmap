using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Practice
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Random rnd = new Random();

            int gercekSayi= rnd.Next(1, 100); // Sayı oluşturdu

            Console.WriteLine("Bir Sayı Giriniz");


            for (int kullaniciTahmin = int.Parse(Console.ReadLine()); kullaniciTahmin != gercekSayi;)
            {
                if(gercekSayi<kullaniciTahmin)
                {
                    Console.WriteLine("Daha Küçük Bir Sayı Giriniz");
                    kullaniciTahmin = int.Parse(Console.ReadLine());
                }
                else if (gercekSayi > kullaniciTahmin)
                {
                    Console.WriteLine("Daha Büyük Bir Sayı Giriniz");
                    kullaniciTahmin = int.Parse(Console.ReadLine());
                }
                if(gercekSayi == kullaniciTahmin)
                {
                    Console.WriteLine($"Tebrikler! Doğru Sayıyı Bildiniz:{gercekSayi}");
                    break;
                }
                
            }

        }
    }
}
