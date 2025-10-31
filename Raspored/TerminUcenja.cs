using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Raspored
{
    internal class TerminUcenja
    {
        private int id;
        private String predmetNaziv;
        private DateOnly datum;
        private TimeOnly pocetak;
        private int trajanjeMin;
        private String tema;
        private String metodaRaspodjele;
        private List<(int, String)> blokovi;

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

        public String Prikazi() { return ""; }
        public bool DozvoliPreklapanje(TerminUcenja termin) {  return false; }
        public List<(int, String)> RaspodjeliVrijeme(int ukupnoTrajanjeMin) {
            List <(int, String)>  raspodjela = new List<(int, String) >();
            return raspodjela; 
        }
    }
}
