using System;
using System.Text;
using System.Threading;

namespace Raspored
{
    public struct SimpleTime : IComparable<SimpleTime>
    {
        public int Hour { get; }
        public int Minute { get; }

        public SimpleTime(int hour, int minute)
        {
            if (hour < 0 || hour > 23 || minute < 0 || minute > 59)
                throw new ArgumentException("Invalid SimpleTime");
            Hour = hour;
            Minute = minute;
        }

        public override string ToString() => $"{Hour:D2}:{Minute:D2}";

        public int ToMinutes() => Hour * 60 + Minute;

        public int CompareTo(SimpleTime other)
        {
            if (Hour != other.Hour) return Hour.CompareTo(other.Hour);
            return Minute.CompareTo(other.Minute);
        }

        public override bool Equals(object? obj) => obj is SimpleTime t && t.Hour == Hour && t.Minute == Minute;
        public override int GetHashCode() => HashCode.Combine(Hour, Minute);
    }

    public struct SimpleDate : IComparable<SimpleDate>
    {
        public int Year { get; }
        public int Month { get; }
        public int Day { get; }

        public SimpleDate(int year, int month, int day)
        {
            Year = year;
            Month = month;
            Day = day;
            // basic validation
            if (year < 1 || month < 1 || month > 12 || day < 1 || day > DateTime.DaysInMonth(year, month))
                throw new ArgumentException("Invalid SimpleDate");
        }

        public override string ToString() => $"{Year:D4}-{Month:D2}-{Day:D2}";

        public int CompareTo(SimpleDate other)
        {
            if (Year != other.Year) return Year.CompareTo(other.Year);
            if (Month != other.Month) return Month.CompareTo(other.Month);
            return Day.CompareTo(other.Day);
        }

        public override bool Equals(object? obj) => obj is SimpleDate d && d.Year == Year && d.Month == Month && d.Day == Day;
        public override int GetHashCode() => HashCode.Combine(Year, Month, Day);
    }

    internal class Ispit : IComparable<Ispit>
    {
        private readonly int id;
        private readonly string predmetNaziv;
        private readonly SimpleDate datum;
        private readonly SimpleTime pocetak;
        private readonly int trajanjeMin;
        private readonly int bodoviIspita;
        private readonly string tehnikaProvjere;
        private static int nextId = 0;

        #region Getteri
        public int Id => id;
        public string PredmetNaziv => predmetNaziv;
        public SimpleDate Datum => datum;
        public SimpleTime Pocetak => pocetak;
        public int TrajanjeMin => trajanjeMin;
        public int BodoviIspita => bodoviIspita;
        public string TehnikaProvjere => tehnikaProvjere;
        #endregion

        #region Konstruktor
      public Ispit(string predmetNaziv, SimpleDate datum, SimpleTime pocetak, int trajanjeMin,
             int bodoviIspita, string tehnikaProvjere)
                {
                    this.id = Interlocked.Increment(ref nextId);

                    // Validacija parametara
                    if (string.IsNullOrWhiteSpace(predmetNaziv))
                        throw new ArgumentException("predmetNaziv");

                    if (datum.Year < 1 || datum.Month < 1 || datum.Day < 1)
                        throw new ArgumentException("datum");

                    if (trajanjeMin <= 0)
                        throw new ArgumentException("trajanjeMin");

                    if (bodoviIspita < 0)
                        throw new ArgumentException("bodoviIspita");

                    if (tehnikaProvjere != null && string.IsNullOrWhiteSpace(tehnikaProvjere))
                        throw new ArgumentException("tehnikaProvjere");

                    // Dodjela
                    this.predmetNaziv = predmetNaziv;
                    this.datum = datum;
                    this.pocetak = pocetak;
                    this.trajanjeMin = trajanjeMin;
                    this.bodoviIspita = bodoviIspita;
                    this.tehnikaProvjere = tehnikaProvjere ?? string.Empty;
                }

        #endregion

        #region Metode

        // Manual padded two-digit
        // Manual padded two-digit
            private static string Two(int x) => x < 10 ? "0" + x : x.ToString();

            public string Prikazi()
            {
                if (string.IsNullOrWhiteSpace(predmetNaziv))
                    throw new InvalidOperationException("PredmetNaziv nije inicijaliziran.");

                if (trajanjeMin <= 0)
                    throw new InvalidOperationException("Trajanje ispita je neispravno.");

                var sb = new StringBuilder();
                sb.Append("[ISPIT #").Append(id).Append("] ");
                sb.Append(predmetNaziv).Append(" | Datum: ").Append(datum.ToString());
                sb.Append(" | Pocetak: ").Append(pocetak.ToString());
                sb.Append(" | Trajanje: ").Append(trajanjeMin).Append(" min");
                sb.Append(" | Bodovi: ").Append(bodoviIspita);
                sb.Append(" | Provjera: ").Append(tehnikaProvjere);
                return sb.ToString();
            }

            // Returns true when exams overlap (same date and time ranges intersect)
            public bool ProvjeriPreklapanje(Ispit other)
            {
                if (other == null) throw new ArgumentNullException(nameof(other));
                
                if (!this.datum.Equals(other.datum)) return false; // different day -> no overlap

                if (this.trajanjeMin <= 0 || other.trajanjeMin <= 0)
                    throw new InvalidOperationException("Trajanje ispita nije valjano za preklapanje.");

                int start1 = this.pocetak.ToMinutes();
                int end1 = start1 + this.trajanjeMin;

                int start2 = other.pocetak.ToMinutes();
                int end2 = start2 + other.trajanjeMin;

                return start1 < end2 && start2 < end1;
            }

            // Manual weight and recommendation without fancy math helpers
            public (float tezina, int preporuka) IzracunajTezinuIPreporuku(
                int ects, int brojPredavanja, int brojTutorijala, int brojLabova)
            {
                if (ects < 0 || brojPredavanja < 0 || brojTutorijala < 0 || brojLabova < 0)
                    throw new ArgumentException("Svi ulazni parametri moraju biti nenegativni.");

                float tezina = 0f;
                tezina += ects * 1.5f;
                tezina += brojPredavanja * 0.7f;
                tezina += brojTutorijala * 0.5f;
                tezina += brojLabova * 0.6f;

                float raw = tezina * 2.2f;
                int preporuceniSati = (int)raw;
                if (preporuceniSati < raw) preporuceniSati += 1;

                return (tezina, preporuceniSati);
            }

            // Manual CSV export
            public string ToCsv()
            {
                if (string.IsNullOrWhiteSpace(predmetNaziv))
                    throw new InvalidOperationException("PredmetNaziv nije inicijaliziran.");

                if (trajanjeMin <= 0)
                    throw new InvalidOperationException("Trajanje ispita je neispravno.");

                var sb = new StringBuilder();
                sb.Append(id).Append(',');
                sb.Append(EscapeCsv(predmetNaziv)).Append(',');
                sb.Append(datum.ToString()).Append(',');
                sb.Append(pocetak.ToString()).Append(',');
                sb.Append(trajanjeMin).Append(',');
                sb.Append(bodoviIspita).Append(',');
                sb.Append(EscapeCsv(tehnikaProvjere));
                return sb.ToString();
            }

            private static string EscapeCsv(string s)
            {
                if (s == null) return "";
                bool needQuotes = s.IndexOf(',') >= 0 || s.IndexOf('"') >= 0;
                if (!needQuotes) return s;
                var sb = new StringBuilder();
                sb.Append('"');
                foreach (char c in s)
                {
                    if (c == '"') sb.Append("\"\""); else sb.Append(c);
                }
                sb.Append('"');
                return sb.ToString();
            }

            public int CompareTo(Ispit? other)
            {
                if (other == null) return 1;
                if (this.datum.Year < 1 || other.datum.Year < 1)
                    throw new InvalidOperationException("Datum ispita nije valjan za usporedbu.");
                return this.datum.CompareTo(other.datum) != 0
                    ? this.datum.CompareTo(other.datum)
                    : this.pocetak.CompareTo(other.pocetak);
            }

            public override bool Equals(object? obj)
            {
                var o = obj as Ispit;
                if (o == null) return false;
                return this.id == o.id;
            }

        public override int GetHashCode() => id;

    }

    #endregion
}