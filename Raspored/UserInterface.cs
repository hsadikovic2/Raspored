using System;
using System.Collections.Generic;
using System.Threading;

namespace Raspored
{
    internal class UserInterface
    {
        private Raspored raspored;

        public UserInterface(Raspored raspored)
        {
            this.raspored = raspored;
        }

        public void Pokreni()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("======================================");
                Console.WriteLine("          PLANER UČENJA MENI          ");
                Console.WriteLine("======================================");
                Console.WriteLine("1. Dodaj predmet");
                Console.WriteLine("2. Dodaj termin učenja");
                Console.WriteLine("3. Dodaj ispit");
                Console.WriteLine("4. Prikaži raspored (dan)");
                Console.WriteLine("5. Prikaži raspored (sedmica)");
                Console.WriteLine("6. Prikaži raspored (mjesec)");
                Console.WriteLine("7. Prikaži sve predmete");
                Console.WriteLine("8. Prikaži sve ispite");
                Console.WriteLine("0. Izlaz");
                Console.WriteLine("======================================");
                Console.Write("Odabir: ");

                string choice = Console.ReadLine() ?? "";

                switch (choice)
                {
                    case "1":
                        DodajPredmet();
                        break;
                    case "2":
                        DodajTermin();
                        break;
                    case "3":
                        DodajIspit();
                        break;
                    case "4":
                        PrikaziRaspored('d');
                        break;
                    case "5":
                        PrikaziRaspored('w');
                        break;
                    case "6":
                        PrikaziRaspored('m');
                        break;
                    case "7":
                        PrikaziSvePredmete();
                        break;
                    case "8":
                        PrikaziSveIspite();
                        break;
                    case "0":
                        Console.WriteLine("\nZatvaranje aplikacije...");
                        Thread.Sleep(1200);
                        return;
                    default:
                        Console.WriteLine("\n[X] Nepoznata opcija! Pokušajte ponovo.");
                        Thread.Sleep(2000);
                        break;
                }
            }
        }


        // ───────────────────────────────────────────────
        private void DodajPredmet()
        {
            Console.Clear();
            Console.WriteLine("=== Dodavanje predmeta ===");

            Console.Write("Naziv predmeta: ");
            string naziv = Console.ReadLine() ?? "";
            if (string.IsNullOrWhiteSpace(naziv))
            {
                Console.WriteLine("[X] Naziv ne može biti prazan.");
                Thread.Sleep(2000);
                return;
            }

            Console.Write("ECTS bodovi (broj): ");
            if (!int.TryParse(Console.ReadLine(), out int ects))
            {
                Console.WriteLine("[X] Neispravan unos ECTS bodova!");
                Thread.Sleep(2000);
                return;
            }

            Console.Write("Šifra predmeta (npr. MAT101): ");
            string kod = Console.ReadLine() ?? "";

            Console.Write("Broj predavanja (broj): ");
            if (!int.TryParse(Console.ReadLine(), out int brojPredavanja))
            {
                Console.WriteLine("[X] Neispravan unos broja predavanja!");
                Thread.Sleep(2000);
                return;
            }

            Console.Write("Broj labova/tutova (broj): ");
            if (!int.TryParse(Console.ReadLine(), out int brojLabova))
            {
                Console.WriteLine("[X] Neispravan unos broja labova!");
                Thread.Sleep(2000);
                return;
            }

            Predmet predmet = new Predmet(naziv, ects, kod, brojPredavanja, brojLabova);
            raspored.DodajPredmet(predmet);

            Console.WriteLine($"\n[OK] Predmet '{naziv}' uspješno dodan!");
            Console.WriteLine("\nVraćanje na glavni meni...");
            Thread.Sleep(3000);
            Console.Clear();
        }

        // ───────────────────────────────────────────────
        private void DodajTermin()
        {
            Console.Clear();
            Console.WriteLine("=== Dodavanje termina učenja ===");

            Console.Write("Naziv predmeta: ");
            string predmet = Console.ReadLine() ?? "";
            if (string.IsNullOrWhiteSpace(predmet))
            {
                Console.WriteLine("[X] Naziv predmeta ne može biti prazan.");
                Thread.Sleep(2000);
                return;
            }

            Console.Write("Datum (YYYY-MM-DD): ");
            if (!DateOnly.TryParse(Console.ReadLine(), out DateOnly datum))
            {
                Console.WriteLine("[X] Neispravan format datuma!");
                Thread.Sleep(2000);
                return;
            }

            Console.Write("Vrijeme početka (HH:MM): ");
            if (!TimeOnly.TryParse(Console.ReadLine(), out TimeOnly pocetak))
            {
                Console.WriteLine("[X] Neispravan format vremena!");
                Thread.Sleep(2000);
                return;
            }

            Console.Write("Trajanje u minutama: ");
            if (!int.TryParse(Console.ReadLine(), out int trajanje))
            {
                Console.WriteLine("[X] Neispravan unos trajanja!");
                Thread.Sleep(2000);
                return;
            }

            Console.Write("Tema: ");
            string tema = Console.ReadLine() ?? "";

            TerminUcenja termin = new TerminUcenja(
                id: new Random().Next(1, 10000),
                predmetNaziv: predmet,
                datum: datum,
                pocetak: pocetak,
                trajanjeMin: trajanje,
                tema: tema,
                metodaRaspodjele: "Manual",
                blokovi: new List<(int, string)>()
            );

            raspored.DodajTermin(termin);
            Console.WriteLine("\nVraćanje na glavni meni...");
            Thread.Sleep(3000);
            Console.Clear();
        }

        // ───────────────────────────────────────────────
        private void DodajIspit()
        {
            Console.Clear();
            Console.WriteLine("=== Dodavanje ispita ===");

            Console.Write("Predmet: ");
            string predmet = Console.ReadLine() ?? "";
            if (string.IsNullOrWhiteSpace(predmet))
            {
                Console.WriteLine("[X] Naziv predmeta ne može biti prazan.");
                Thread.Sleep(2000);
                return;
            }

            Console.Write("Datum (YYYY-MM-DD): ");
            if (!DateOnly.TryParse(Console.ReadLine(), out DateOnly datum))
            {
                Console.WriteLine("[X] Neispravan format datuma!");
                Thread.Sleep(2000);
                return;
            }

            Console.Write("Vrijeme početka (HH:MM): ");
            if (!TimeOnly.TryParse(Console.ReadLine(), out TimeOnly pocetak))
            {
                Console.WriteLine("[X] Neispravan format vremena!");
                Thread.Sleep(2000);
                return;
            }

            Console.Write("Trajanje u minutama: ");
            if (!int.TryParse(Console.ReadLine(), out int trajanje))
            {
                Console.WriteLine("[X] Neispravan unos trajanja!");
                Thread.Sleep(2000);
                return;
            }

            Console.Write("Bodovi ispita: ");
            if (!int.TryParse(Console.ReadLine(), out int bodovi))
            {
                Console.WriteLine("[X] Neispravan unos bodova!");
                Thread.Sleep(2000);
                return;
            }

            Console.Write("Tehnika provjere (npr. pismeno, usmeno): ");
            string tehnika = Console.ReadLine() ?? "";

            Ispit ispit = new Ispit(predmet, datum, pocetak, trajanje, bodovi, tehnika);
            raspored.DodajIspit(ispit);

            Console.WriteLine("\n[OK] Ispit uspješno dodan!\nVraćanje na glavni meni...");
            Thread.Sleep(3000);
            Console.Clear();
        }

        // ───────────────────────────────────────────────
        private void PrikaziRaspored(char mode)
        {
            Console.Clear();
            Console.WriteLine(raspored.PrikaziRaspored(mode));
            Console.WriteLine("\nPritisnite bilo koju tipku za povratak na meni...");
            Console.ReadKey();
        }

        // ───────────────────────────────────────────────
        // ───────────────────────────────────────────────
        private void PrikaziSvePredmete()
        {
            Console.Clear();
            Console.WriteLine("=== Lista predmeta ===");

            var predmeti = raspored.Predmeti;
            if (predmeti == null || predmeti.Count == 0)
            {
                Console.WriteLine("Nema dodatih predmeta.");
            }
            else
            {
                foreach (var p in predmeti)
                {
                    Console.WriteLine($"° {p.Naziv} ({p.Kod})  |  ECTS: {p.Ects}  ");
                }
            }

            Console.WriteLine("\nPritisnite bilo koju tipku za povratak na meni...");
            Console.ReadKey();
        }

        private void PrikaziSveIspite()
        {
            Console.Clear();
            Console.WriteLine("=== Lista ispita ===");

            var ispiti = raspored.Ispiti;
            if (ispiti == null || ispiti.Count == 0)
            {
                Console.WriteLine("Nema zakazanih ispita.");
            }
            else
            {
                foreach (var i in ispiti)
                {
                    Console.WriteLine($"° Ispit iz {i.PredmetNaziv} dana {i.Datum} u {i.Pocetak} sati.");
                }
            }

            Console.WriteLine("\nPritisnite bilo koju tipku za povratak na meni...");
            Console.ReadKey();
        }
    }
}
