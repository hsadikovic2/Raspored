using Raspored;

Raspored.Raspored r = new Raspored.Raspored();
r.DodajTermin(new TerminUcenja(1, "Matematika", new DateOnly(2025, 10, 31), new TimeOnly(12, 0), 120, "Vježbe", "Manual", new()));
r.DodajTermin(new TerminUcenja(2, "Fizika", new DateOnly(2025, 10, 31), new TimeOnly(16, 0), 90, "Teorija", "Manual", new()));

Console.WriteLine(r.PrikaziRaspored('d'));
Console.WriteLine(r.PrikaziRaspored('w'));
Console.WriteLine(r.PrikaziRaspored('m'));

/*
  
 TODO: Napraviti beskonacnu petlju gdje se pita korisnik za željeni prikaz rasporeda, ili za dodavanje termina/ispita/predmeta 

 */

 /*ja*/