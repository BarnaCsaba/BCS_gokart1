using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace BCS_gokart
{
    class Program
    {
        static Random rnd = new Random();

        // adatok
        static string palyaNev = "Colosseum Gokartpálya";
        static string cim = "5700 Gyula, Boráros utca 34.";
        static string telefon = "+36 20 534 1244";
        static string weboldal = "www.colosseumracers.hu";

        
        static int nyit = 8;
        static int zar = 19;

        class Versenyzo
        {
            public string Vezeteknev { get; set; }
            public string Keresztnev { get; set; }
            public DateTime SzuletesiIdo { get; set; }
            public bool Elmulte18 { get; set; }
            public string Azonosito { get; set; }
            public string Email { get; set; }

            public Versenyzo(string vezeteknev, string keresztnev, DateTime szuletes)
            {
                Vezeteknev = vezeteknev;
                Keresztnev = keresztnev;
                SzuletesiIdo = szuletes;
                Elmulte18 = (DateTime.Now.Year - szuletes.Year > 18) ||
                            (DateTime.Now.Year - szuletes.Year == 18 && DateTime.Now.DayOfYear >= szuletes.DayOfYear);

                string playerVeze = RemoveDiacritics(vezeteknev);
                string playerKeresz = RemoveDiacritics(keresztnev);
                Email = $"{playerVeze.ToLower()}.{playerKeresz.ToLower()}@gmail.com";

                string nevEkezetNelkul = RemoveDiacritics(vezeteknev + keresztnev);
                Azonosito = $"GO-{nevEkezetNelkul}-{szuletes:yyyyMMdd}";
            }

            public override string ToString()
            {
                return $"{Vezeteknev} {Keresztnev}, szül.: {SzuletesiIdo:yyyy.MM.dd}, Elmúlt 18? {Elmulte18}, ID: {Azonosito}, Email: {Email}";
            }

            private string RemoveDiacritics(string text)
            {
                var normalized = text.Normalize(NormalizationForm.FormD);
                var sb = new StringBuilder();
                foreach (var c in normalized)
                {
                    if (System.Globalization.CharUnicodeInfo.GetUnicodeCategory(c) !=
                        System.Globalization.UnicodeCategory.NonSpacingMark)
                    {
                        sb.Append(c);
                    }
                }
                return sb.ToString().Normalize(NormalizationForm.FormC);
            }
        }

        static DateTime RandomDatum(DateTime start, DateTime end)
        {
            int range = (end - start).Days;
            return start.AddDays(rnd.Next(range));
        }

        static void IdopontokKiirasa(DateTime tol, DateTime ig, Dictionary<DateTime, bool> foglalasok)
        {
            for (DateTime nap = tol.Date; nap <= ig.Date; nap = nap.AddDays(1))
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine($"\n{nap:yyyy.MM.dd} ({nap:dddd}):");
                for (int ora = nyit; ora < zar; ora++)
                {
                    DateTime idosav = new DateTime(nap.Year, nap.Month, nap.Day, ora, 0, 0);
                    if (foglalasok.ContainsKey(idosav) && foglalasok[idosav])
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine($"  {ora}:00 - {ora + 1}:00 -> FOGLALT");
                    }
                    else
                    {
                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.WriteLine($"  {ora}:00 - {ora + 1}:00 -> SZABAD");
                    }
                }
            }
            Console.ResetColor();
        }

        static void Main(string[] args)
        {
            Console.BackgroundColor = ConsoleColor.DarkGray;
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.DarkBlue;

            Console.WriteLine("*************************************");
            Console.WriteLine("Projekt neve: Gokart időpontfoglaló - Egyéni kisprojekt");
            Console.WriteLine("Készítette: BCS");
            Console.WriteLine("Kezdeti dátum: 2025.09.15");
            Console.WriteLine("*************************************");
            Console.WriteLine();
            Console.WriteLine($"Helyszín neve:  {palyaNev}");
            Console.WriteLine($"Cím: {cim}");
            Console.WriteLine($"Telefonszám: {telefon}");
            Console.WriteLine($"Weboldal: {weboldal}");
            Console.WriteLine();

            // beolvas
            string[] vezeteknevek = File.ReadAllText("vezeteknevek.txt")
                .Replace("'", "")
                .Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries)
                .Select(s => s.Trim())
                .ToArray();

            string[] keresztnevek = File.ReadAllText("keresztnevek.txt")
                .Replace("'", "")
                .Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries)
                .Select(s => s.Trim())
                .ToArray();

            // versenyzo szam 
            int versenyzoSzam = rnd.Next(1, 151);
            List<Versenyzo> versenyzok = new List<Versenyzo>();

            for (int i = 0; i < versenyzoSzam; i++)
            {
                string vezeteknev = vezeteknevek[rnd.Next(vezeteknevek.Length)];
                string keresztnev = keresztnevek[rnd.Next(keresztnevek.Length)];
                DateTime szuletes = RandomDatum(new DateTime(1960, 1, 1), new DateTime(2015, 12, 31));

                Versenyzo v = new Versenyzo(vezeteknev, keresztnev, szuletes);
                versenyzok.Add(v);
            }

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine($"\nGenerált versenyzők száma: {versenyzok.Count}\n");

            foreach (var v in versenyzok.Take(20)) 
            {
                Console.WriteLine(v);
            }

            // foglalo
            Dictionary<DateTime, bool> foglalasok = new Dictionary<DateTime, bool>();

            // naptar
            DateTime start = DateTime.Now.Date;
            DateTime end = new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.DaysInMonth(DateTime.Now.Year, DateTime.Now.Month));

            IdopontokKiirasa(start, end, foglalasok);

            Console.WriteLine("\nAdjon meg egy versenyző ID-t foglaláshoz:");
            string id = Console.ReadLine();

            Console.WriteLine("Adja meg a dátumot (ÉÉÉÉ.HH.NN):");
            DateTime datum = DateTime.Parse(Console.ReadLine());

            Console.WriteLine("Adja meg a kezdő órát (8-18):");
            int oraKezd = int.Parse(Console.ReadLine());

            Console.WriteLine("Adja meg a foglalás hosszát (1 vagy 2 óra):");
            int hossz = int.Parse(Console.ReadLine());

            for (int i = 0; i < hossz; i++)
            {
                DateTime idosav = new DateTime(datum.Year, datum.Month, datum.Day, oraKezd + i, 0, 0);
                foglalasok[idosav] = true;
            }

            Console.WriteLine("\n--- Frissített naptár ---");
            IdopontokKiirasa(start, end, foglalasok);

            Console.ForegroundColor = ConsoleColor.White;
            
            Console.ReadKey();
        }
    }
}