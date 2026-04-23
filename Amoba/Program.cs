using System;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace Amoba
{
    class Program
    {
        static void Main(string[] args)
        {
            List<Allapot> allapotok = new List<Allapot>();

            string[] fajlNevek = File.ReadAllLines("jatekAllapotok.txt");

            foreach (string fajlNev in fajlNevek)
            {
                if (!string.IsNullOrWhiteSpace(fajlNev))
                {
                    string[] sorok = File.ReadAllLines(fajlNev);

                    string[] nevek = sorok[0].Split(';');
                    string jatekos1 = nevek[0];
                    string jatekos2 = nevek[1];

                    char[,] jatekTer = new char[5, 5];

                    for (int i = 0; i < 5; i++)
                    {
                        string[] cellak = sorok[i + 1].Split(';');

                        for (int j = 0; j < 5; j++)
                        {
                            jatekTer[i, j] = cellak[j][0];
                        }
                    }

                    allapotok.Add(new Allapot(jatekos1, jatekos2, jatekTer));
                }
            }

            Console.WriteLine("6. feladat");
            int jatekos1Nyert = 0, jatekos2Nyert = 0, dontetlen = 0, nincsLejatszva = 0;

            foreach (var allapot in allapotok)
            {
                int eredmeny = allapot.AllapotEllenorzese();

                if (eredmeny == 1)
                {
                    jatekos1Nyert++;
                }
                else if (eredmeny == 2)
                {
                    jatekos2Nyert++;
                }
                else if (eredmeny == 0)
                {
                    dontetlen++;
                }
                else
                {
                    nincsLejatszva++;
                }
            }

            Console.WriteLine($"Az 1. játékos nyert: {jatekos1Nyert} esetben");
            Console.WriteLine($"A 2. játékos nyert: {jatekos2Nyert} esetben");
            Console.WriteLine($"Döntetlen: {dontetlen} esetben");
            Console.WriteLine($"Még nincs lejátszva: {nincsLejatszva} esetben");
        }
    }
}
