using System;
using System.Security.Cryptography;
namespace upg7
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hur många elever vill du kolla närvaron på?");
            int antal = int.Parse(Console.ReadLine());

            for (int i = 0; i < antal; i++)
            {
                Console.WriteLine("Skriv in namn på eleven:");
                Närvarande pi = new Närvarande();
                pi.namn = Console.ReadLine();

                pi.Meny();
            }
        }
    }
    
}