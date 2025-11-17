using System;
using System.Collections.Generic;

namespace Raspored.Interfaces
{
    public interface ITerminUcenja
    {
        int Id { get; }
        string PredmetNaziv { get; }
        DateOnly Datum { get; }
        TimeOnly Pocetak { get; }
        int TrajanjeMin { get; }
        string Tema { get; }
        string MetodaRaspodjele { get; }
        List<(int, string)> Blokovi { get; }

        string Prikazi();

        bool ProvjeriPreklapanje(ITerminUcenja termin);

        List<(int, string)> RaspodjeliVrijeme(int ukupnoTrajanjeMin);
    }
}
