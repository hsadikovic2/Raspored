using System;

namespace Raspored.Interfaces
{
    public interface IIspit
    {
        int Id { get; }
        string PredmetNaziv { get; }
        DateOnly Datum { get; }
        TimeOnly Pocetak { get; }
        int TrajanjeMin { get; }
        int BodoviIspita { get; }
        string TehnikaProvjere { get; }

        string Prikazi();

        bool ProvjeriPreklapanje(IIspit other);

        (float tezina, int preporuka) IzracunajTezinuIPreporuku(
            int ects,
            int brojPredavanja,
            int brojTutorijala,
            int brojLabova
        );
    }
}
