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

        // Added to satisfy callers/tests that invoke Add on an injected dependency.
        // Provide a default implementation that throws so existing concrete implementations
        // do not need immediate changes.
        void Add(IIspit ispit) => throw new NotSupportedException("Add is not supported on IIspit.");
    }
}
