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
            Console.WriteLine("---------------------------------------------------------------------");

            List<int> szamok = new List<int>();
            Console.WriteLine("Add meg az első számot: ");
            int szam3 = int.Parse(Console.ReadLine());
            while (szam3 != 0)
            {
                Console.WriteLine("Add meg a következő számot: ");
                szam3 = int.Parse(Console.ReadLine());
                szamok.Add(szam3);
            }
            if (szamok.Count == 0)
            {
                Console.WriteLine("Nincs szám megadva.");
            }
            else
                {
                    int leggyakoribb = szamok[0], maxDb = 0; // leggyakoribb szám és előfordulásának száma
                for (int i = 0; i < szamok.Count; i++) // végigmegyünk a listán
                {
                        int db = 0;
                        for (int j = 0; j < szamok.Count; j++)
                            if (szamok[j] == szamok[i]) db++;

                        if (db > maxDb)
                        {
                            maxDb = db;
                            leggyakoribb = szamok[i];
                        }
                    }
                    Console.WriteLine($"A legtöbbször előforduló szám: {leggyakoribb}");
                }
            Console.WriteLine("------------------------------------------------------------");

            List<int> szamok1 = new List<int>();
            for(int i = 0; i < 10; i++)
            {
                Console.WriteLine("Adj meg egy számot: ");
                int szam4 = int.Parse(Console.ReadLine());
                szamok1.Add(szam4);
            }
            int paros_szamok = 0;
            int paratlan_szamok = 0;

            for (int i = 0; i < szamok1.Count; i++)
            {
                if (szamok1[i] % 2 == 0)
                    paros_szamok++;
                else
                    paratlan_szamok++;
            }

            Console.WriteLine($"Páros számok száma: {paros_szamok}");
            Console.WriteLine($"Páratlan számok száma: {paratlan_szamok}");

            Console.WriteLine("-----------------------------------------------");

            Console.WriteLine("Adj meg egy szót: ");
            string szoHossz = Console.ReadLine();
            int szamlalo = 0;
            while (true)
            {
                Console.WriteLine("Adj meg egy szót: ");
                szoHossz = Console.ReadLine();
                if (szoHossz == "vége")
                    break;

                if (szoHossz.Length > 5)
                    szamlalo++;
            }

            Console.WriteLine($"Összesen {szamlalo} olyan szó volt, amely hosszabb 5 karakternél.");

            Console.WriteLine("-------------------------------------------------------------------");

            int[] szamok2 = new int[5];
            int osszeg = 0;
            int darab = 0;

            Console.WriteLine("Add meg a jegyeid: ");

            while (true)
            {
                int jegy = int.Parse(Console.ReadLine());

                if (jegy == -1)
                    break;

                szamok2[jegy - 1]++;
                osszeg += jegy;
                darab++;
            }


            double atlag = (double)osszeg / darab;

            Console.WriteLine($"Átlag: {atlag:F2}");

            Console.WriteLine("----------------------------------------------------");

            Console.Write("Adj meg egy számot egytől tízig: ");
            int szam5 = int.Parse(Console.ReadLine());


            Console.WriteLine($"itt a {szam5} szorzótáblája");

            for (int i = 1; i <= 10; i++)
            {
                int eredmeny = szam5 * i;
                if (eredmeny % 3 == 0)
                {
                    Console.WriteLine($"{szam5} x {i} = {eredmeny}");
                }
            }
            Console.WriteLine("-----------------------------------------------");

            for (int i = 0; i < 10; i++)
            {
                Console.Write($"Add meg a(z) {i + 1}. számot: ");
                int szam = int.Parse(Console.ReadLine());

                if (szam > 0)
                    Console.Write("Pozitív, ");
                else if (szam < 0)
                    Console.Write("Negatív, ");
                else
                    Console.Write("Nulla, ");

                if (szam % 2 == 0)
                    Console.Write("páros, ");
                else
                    Console.Write("páratlan, ");

                if (szam % 3 == 0)
                    Console.WriteLine("osztható 3-mal.");
                else
                    Console.WriteLine("nem osztható 3-mal.");
            }
            Console.WriteLine("-----------------------------------");

            string jelszo1 = "";
            string jelszo2 = "";

            while (true)
            {
                Console.Write("Add meg a jelszót: ");
                jelszo1 = Console.ReadLine();

                Console.Write("add meg megint a jelszót: ");
                jelszo2 = Console.ReadLine();

                if (jelszo1 == jelszo2)
                {
                    Console.WriteLine("Tovább léphetsz");
                    break;
                }
                else
                {
                    Console.WriteLine("Próbáld újra");
                }
            }

            Console.Write("Adj meg bármilyen szöveget: ");
            string szoveg = Console.ReadLine();

            string visszafele = "";

            for (int i = szoveg.Length - 1; i >= 0; i--)
            {
                visszafele += szoveg[i];
            }

            Console.WriteLine("Visszafelé: " + visszafele);
            Console.WriteLine("------------------------------------");

            List<int> szamok5 = new List<int>();

            int db1 = 0;

            for (int i = 1; i <= 10; i++)
            {
                for (int j = 1; j <= 10; j++)
                {
                    if (i % j == 0)
                    {
                        db1++;
                    }
                }

                if (db1 <= 2)
                {
                    szamok5.Add(i);
                }

                db1 = 0;
            }

            foreach (var item in szamok5)
            {
                Console.WriteLine(item);

            }
            Console.WriteLine($"{szamok5.Count} prím szám van.");

        }
    }
}
