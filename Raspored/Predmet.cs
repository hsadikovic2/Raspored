using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Raspored
{
    internal class Predmet
    {
        private String naziv;
        private int ects;
        private String kod;
        private int brojPredavanja;
        private int brojLabova;

        #region Getteri
        public string Naziv { get => naziv; }
        public int Ects { get => ects; }
        public string Kod { get => kod; }
        public int BrojPredavanja { get => brojPredavanja; }
        public int BrojLabova { get => brojLabova; }
        #endregion

        public String Prikazi()
        {
            return "";
        }
        public int PreporuciBrojTermina(String preferencija)
        {
            return 0;
        }
        public void Sortiraj() { }
    }
}
