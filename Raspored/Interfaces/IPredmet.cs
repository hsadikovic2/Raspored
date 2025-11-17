using System;
using System.Collections.Generic;

namespace Raspored.Interfaces
{
    public interface IPredmet
    {
        string Naziv { get; }
        int Ects { get; }
        string Kod { get; }
        int BrojPredavanja { get; }
        int BrojLabova { get; }

        List<ITerminUcenja> Termini { get; }
        List<IIspit> Ispiti { get; }

        string Prikazi();

        Tuple<float, float, float> PreporuciBrojTermina(string tezinaPredmeta);

        void Sortiraj();

        void DodajTermin(ITerminUcenja termin);

        void DodajIspit(IIspit ispit);

        void IzbrisiTermin(int terminId);

        void IzbrisiIspit(int ispitId);
    }
}
