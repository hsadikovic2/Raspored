/*using Raspored;

Raspored.Raspored r = new Raspored.Raspored();
r.DodajTermin(new TerminUcenja(1, "Matematika", new DateOnly(2025, 11, 3),  new TimeOnly(12, 0), 120, "Vježbe", "Manual", new()));
r.DodajTermin(new TerminUcenja(2, "Fizika", new DateOnly(2025, 11, 5), new TimeOnly(16, 0), 90, "Teorija", "Manual", new()));

Console.WriteLine(r.PrikaziRaspored('d'));
Console.WriteLine(r.PrikaziRaspored('w'));
Console.WriteLine(r.PrikaziRaspored('m'));
*/

using System;
using System.Collections.Generic;
using Raspored;

class Program
{
    static void Main(string[] args)
    {
        /*
        // Create sample data for testing
        var termin1 = new TerminUcenja(
            1,
            "Matematika",
            new DateOnly(2025, 11, 3),
            new TimeOnly(10, 0),
            90,
            "Integrali",
            "Jednaka raspodjela",
            new List<(int, string)> { (30, "Blok 1"), (30, "Blok 2"), (30, "Blok 3") }
        );

        var termin2 = new TerminUcenja(
            2,
            "Fizika",
            new DateOnly(2025, 11, 3),
            new TimeOnly(11, 0),
            60,
            "Kinematika",
            "Jednaka raspodjela",
            new List<(int, string)> { (20, "Blok A"), (40, "Blok B") }
        );

        // Test Prikazi()
        Console.WriteLine("Testing Prikazi():");
        Console.WriteLine(termin1.Prikazi());
        Console.WriteLine();

        // Test DozvoliPreklapanje()
        Console.WriteLine("Testing DozvoliPreklapanje():");
        bool preklapanje = termin1.DozvoliPreklapanje(termin2);
        Console.WriteLine($"Termin 1 overlaps with Termin 2: {preklapanje}");
        Console.WriteLine();

        // Test RaspodjeliVrijeme()
        Console.WriteLine("Testing RaspodjeliVrijeme():");
        var raspodjela = termin1.RaspodjeliVrijeme(70);
        Console.WriteLine("Raspodjela vremena:");
        foreach (var blok in raspodjela)
        {
            Console.WriteLine($"Trajanje: {blok.Item1} min, Opis: {blok.Item2}");
        }
        Console.WriteLine();

        // Test edge case for RaspodjeliVrijeme()
        Console.WriteLine("Testing RaspodjeliVrijeme() with edge case:");
        var edgeCaseRaspodjela = termin2.RaspodjeliVrijeme(30);
        Console.WriteLine("Raspodjela vremena:");
        foreach (var blok in edgeCaseRaspodjela)
        {
            Console.WriteLine($"Trajanje: {blok.Item1} min, Opis: {blok.Item2}");
        }
        */


        // Testiranje Predmet klase
        /*
        var termin1 = new TerminUcenja(
                       1,
                                  "Matematika",
                                             new DateOnly(2026, 1, 3),
                                                        new TimeOnly(10, 0),
                                                                   90,
                                                                              "Integrali",
                                                                                         "Jednaka raspodjela",
                                                                                                    new List<(int, string)> { (30, "Blok 1"), (30, "Blok 2"), (30, "Blok 3") }
                                                                                                           );
        var termin2 = new TerminUcenja(
                                  2,
                                                                   "Matematika",
                                                                                                               new DateOnly(2026, 11, 3),
                                                                                                                                                                      new TimeOnly(11, 0),
                                                                                                                                                                                                                                        60,
                                                                                                                                                                                                                                                                                                                     "Kinematika",
                                                                                                                                                                                                                                                                                                                                                                                                             "Jednaka raspodjela",
                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                new List<(int, string)> { (20, "Blok A"), (40, "Blok B") }
                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                          );
        var termin3 = new TerminUcenja(
                                             3,
                                                                                                               "Matematika",
                                                                                                                                                                                                                             new DateOnly(2025, 11, 4),
                                                                                                                                                                                                                                                                                                                                                                                                  new TimeOnly(9, 0),
                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                         120,
                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                             "Organska hemija",
                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                         "Fokusirana raspodjela",
                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                        new List<(int, string)> { (60, "Blok X"), (60, "Blok Y") }
                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                 );
        var ispit1 = new Ispit(
                                  1,
                                                                   "Matematika",
                                                                                                               new DateOnly(2025, 2, 15),
                                                                                                                                                                      new TimeOnly(9, 0),
                                                                                                                                                                                                                                        120,
                                                                                                                                                                                                                                                                                                                     100,
                                                                                                                                                                                                                                                                                                                                                                                                             "Pismeni"
                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                         );
        var ispit2 = new Ispit(
                                                        2,
                                                                                                                                                                      "Matematika",
                                                                                                                                                                                                                                                                                                                                                                                                  new DateOnly(2025, 12, 16),
                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                   new TimeOnly(14, 0),
                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                           90,
                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                       80, "Usmeni");
        var termini = new List<TerminUcenja> { termin1, termin2, termin3 };
        var ispiti = new List<Ispit> { ispit1, ispit2 };
        var predmet = new Predmet("Matematika", 6, "PRG101", 30, 15);
        foreach (var t in termini)
        {
            predmet.DodajTermin(t);
        }
        foreach (var i in ispiti)
        {
            predmet.DodajIspit(i);
        }

        Console.WriteLine(predmet.Prikazi());
        predmet.Sortiraj();
        Console.WriteLine(predmet.Prikazi());

        */
    }
}
/*
  
 TODO: Napraviti beskonacnu petlju gdje se pita korisnik za željeni prikaz rasporeda, ili za dodavanje termina/ispita/predmeta 

 */

/*ja*/