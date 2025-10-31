using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Raspored
{
    internal class Ispit
    {
        private int id;
        private String predmetNaziv;
        private DateOnly datum;
        private TimeOnly pocetak;
        private int trajanjeMin;
        private int bodoviIspita;
        private String tehnikaProvjere;

        #region Getteri
        public int Id { get => id; }
        public string PredmetNaziv { get => predmetNaziv; }
        public DateOnly Datum { get => datum; }
        public TimeOnly Pocetak { get => pocetak; }
        public int TrajanjeMin { get => trajanjeMin; }
        public int BodoviIspita { get => bodoviIspita; }
        public string TehnikaProvjere { get => tehnikaProvjere; }
        #endregion 

        public String Prikazi() { return ""; }

        public bool DozvoliPreklapanje(Ispit ispit) { return false; }

        public (float, int) IzracunajTezinuIPreporuku() { return (0.0f, 0);  }
    }
}
