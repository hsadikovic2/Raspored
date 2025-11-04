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
        private string predmetNaziv;
        private DateOnly datum;
        private TimeOnly pocetak;
        private int trajanjeMin;
        private int bodoviIspita;
        private string tehnikaProvjere;
        private static int nextId = 1;

        #region Getteri
        public int Id => id;
        public string PredmetNaziv => predmetNaziv;
        public DateOnly Datum => datum;
        public TimeOnly Pocetak => pocetak;
        public int TrajanjeMin => trajanjeMin;
        public int BodoviIspita => bodoviIspita;
        public string TehnikaProvjere => tehnikaProvjere;
        #endregion

        #region Konstruktor
        public Ispit(string predmetNaziv, DateOnly datum, TimeOnly pocetak, int trajanjeMin,
                      int bodoviIspita, string tehnikaProvjere)
        {
            this.id = nextId++;
            this.predmetNaziv = predmetNaziv;
            this.datum = datum;
            this.pocetak = pocetak;
            this.trajanjeMin = trajanjeMin;
            this.bodoviIspita = bodoviIspita;
            this.tehnikaProvjere = tehnikaProvjere;
        }
        #endregion

        #region Metode

        /// <summary>
        /// Prikazuje informacije o ispitu u formi stringa.
        /// </summary>
        public string Prikazi()
        {
            return $"[ISPIT #{id}] {predmetNaziv} | Datum: {datum} | Pocetak: {pocetak:HH\\:mm} | " +
                   $"Trajanje: {trajanjeMin} min | Bodovi: {bodoviIspita} | Provjera: {tehnikaProvjere}";
        }

        /// <summary>
        /// Provjerava preklapanje dva ispita istog dana
        /// </summary>
        public bool DozvoliPreklapanje(Ispit other)
        {
            if (other == null) return true;

            if (this.datum != other.datum)
                return true; // nisu isti dan → mogu se održati

            var start1 = this.pocetak;
            var end1 = this.pocetak.AddMinutes(this.trajanjeMin);

            var start2 = other.pocetak;
            var end2 = other.pocetak.AddMinutes(other.trajanjeMin);

            // logika preklapanja
            bool overlap = start1 < end2 && start2 < end1;
            return !overlap;
        }

        /// <summary>
        /// Računa težinu ispita i preporuku sati učenja.
        /// Težina se računa na osnovu ECTS, broja predavanja i vježbi/labova.
        /// </summary>
        public (float tezina, int preporuka) IzracunajTezinuIPreporuku(
            int ects, int brojPredavanja, int brojTutorijala, int brojLabova)
        {
            // Model težine (primjer koji se može prilagoditi):
            // ECTS ima najveći utjecaj
            float tezina = ects * 1.5f +
                           brojPredavanja * 0.7f +
                           brojTutorijala * 0.5f +
                           brojLabova * 0.6f;

            // Preporuka sati učenja (složen algoritam)
            // Formula: 2.2h učenja po jedinici težine
            int preporuceniSati = (int)Math.Ceiling(tezina * 2.2f);

            return (tezina, preporuceniSati);
        }

        #endregion
    }
}
