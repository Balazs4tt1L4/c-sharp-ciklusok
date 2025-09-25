using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ciklusok1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Add meg az első számot: ");
            int szam1 = int.Parse(Console.ReadLine());
            Console.WriteLine("Add meg az első számot: ");
            int szam2 = int.Parse(Console.ReadLine());

            if (szam1 < szam2)
            {
                Console.WriteLine($"A nagyobb szám {szam2} és a két szám között {szam2 - szam1 - 1} szám van!");
            }
            else if (szam1 > szam2)
            {
                Console.WriteLine($"A nagyobb szám {szam1} és a két szám között {szam1 - szam2 - 1} szám van!");
            }
            else
            {
                Console.WriteLine("A két szám egyenlő!");
            }

        }
    }
}
