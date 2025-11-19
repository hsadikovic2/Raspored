using Raspored.Interfaces;
using System;

using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Raspored
{
    public class TerminUcenja : ITerminUcenja
    {
        private int id;
        private String predmetNaziv;
        private DateOnly datum;
        private TimeOnly pocetak;
        private int trajanjeMin;
        private String tema;
        private String metodaRaspodjele;
        private List<(int, String)> blokovi;
        private static int nextId = 1;

        public TerminUcenja(string predmetNaziv, DateOnly datum, TimeOnly pocetak, int trajanjeMin, string tema, string metodaRaspodjele, List<(int, string)> blokovi)
        {
          
            if(datum < DateOnly.FromDateTime(DateTime.Now) || (datum == DateOnly.FromDateTime(DateTime.Now) && pocetak < TimeOnly.FromDateTime(DateTime.Now))) {
                throw new ArgumentException("Datum i vrijeme početka termina učenja ne mogu biti u prošlosti.");
            }


            if (trajanjeMin <= 0) {
                throw new ArgumentException("Trajanje termina učenja mora biti pozitivno.");
            }


            this.id = nextId++;
            this.predmetNaziv = predmetNaziv;
            this.datum = datum;
            this.pocetak = pocetak;
            this.trajanjeMin = trajanjeMin;
            this.tema = tema;
            this.metodaRaspodjele = metodaRaspodjele;
            this.blokovi = blokovi;
        }

        #region Getteri
        public int Id { get => id; }
        public string PredmetNaziv { get => predmetNaziv; }
        public DateOnly Datum { get => datum; }
        public TimeOnly Pocetak { get => pocetak; }
        public int TrajanjeMin { get => trajanjeMin; }
        public string Tema { get => tema; }
        public string MetodaRaspodjele { get => metodaRaspodjele; }
        public List<(int, string)> Blokovi { get => blokovi; }
        #endregion



        public String Prikazi()
        {
            return $"ID: {Id}, Predmet: {PredmetNaziv}, Datum: {Datum:yyyy-MM-dd}, " +
                   $"Početak: {Pocetak:HH:mm}, Trajanje: {TrajanjeMin} min, " +
                   $"Tema: {Tema}, Metoda: {MetodaRaspodjele}";
        }

        public bool ProvjeriPreklapanje(ITerminUcenja termin) {  
            var kraj = pocetak.AddMinutes(trajanjeMin);
            var drugiPocetak = termin.Pocetak;
            var drugiKraj = termin.Pocetak.AddMinutes(termin.TrajanjeMin);
            return !(kraj <= drugiPocetak || pocetak >= drugiKraj);
        }

        public List<(int, String)> RaspodjeliVrijeme(int ukupnoTrajanjeMin) {
            List <(int, String)>  raspodjela = new List<(int, String)>();
            int remainingTime = ukupnoTrajanjeMin;

            for(int i = 0; i < blokovi.Count; i++) {
                if (remainingTime <= 0) break;
                int dodijeljenoVrijeme = Math.Min(blokovi[i].Item1, remainingTime);
                raspodjela.Add((dodijeljenoVrijeme, blokovi[i].Item2));
                remainingTime -= dodijeljenoVrijeme;
            }

            return raspodjela; 
        }
    }
}
