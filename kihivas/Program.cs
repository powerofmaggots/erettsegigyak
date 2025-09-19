using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace kihivas
{
    internal class Program
    {
        static int osszeg(string sor)
        {

            int o = 0;
            for (int i = 0; i < sor.Length; i++)
            {
                if (sor[i] == 'U')
                {
                    o++;
                }
                if (sor[i] == 'G')
                {
                    o++;
                }
                if (sor[i] == 'F')
                {
                    o += 2;
                }
                if (sor[i] == 'K')
                {
                    o += 10;
                }
            }
            
            return o;
        }
        static string bravo(string sor)
        {
            int b = 0;
                if  (sor.Contains('U')&& sor.Contains('F') && sor.Contains('G') && sor.Contains('K'))
                {
                b++;
                }
            if(b==0)
            {
                return "Nem jár jutalom";
            }
            else
            {
                return "Bravó! Jutalma még 10 km";
            }
        }
        static int szam(string sor)
        {
            int i=osszeg(sor);
            if(bravo(sor)=="Bravó! Jutalma még 10 km")
            {
                i += 10;
            }
            return i;
        }
        static string siker(string sor)
        {
            int i = szam(sor);
            if (i >= 40)
            {
                return "Gratulálok, kihívás teljesítve!";
            }
            else
            { return "Legközelebb sikerül!"; }
        }


        static void Main(string[] args)
        {
            string a ="FFFGGGUUUFFFGGKKK";
            int i = szam(a);
            int b = osszeg(a);
            string c = bravo(a);
            string d = siker(a);
            
            Console.WriteLine("1. feladat");
            Console.WriteLine($"Adja meg az aktivitását:{a}");
            Console.WriteLine("2. feladat");
            Console.WriteLine($"Az elért távolság: {b}km");
            Console.WriteLine("3. feladat");
            Console.WriteLine($"{c}");
            Console.WriteLine("4. feladat");
            Console.WriteLine($"Eredménye: {i} km. {d}");


            Console.ReadKey();
        }
    }
}
