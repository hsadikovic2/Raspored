using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Raspored.Interfaces;

namespace Raspored
{
    internal class Raspored
    {
        private List<ITerminUcenja> termini;
        private List<IIspit> ispiti;
        private List<IPredmet> predmeti;

        public Raspored()
        {
            termini = new List<ITerminUcenja>();
            ispiti = new List<IIspit>();
            predmeti = new List<IPredmet>();
        }
        public List<IPredmet> Predmeti => predmeti;
        public List<IIspit> Ispiti => ispiti;
        public List<ITerminUcenja> Termini => termini;

        public void DodajPredmet(IPredmet predmet)
        {
            if (predmet == null) throw new Exception("Neispravno formiran predmet - nije dodan u listu predmeta.");
            for (int i = 0; i < predmeti.Count; i++)
            {
                if (predmeti[i] == predmet) throw new Exception("Predmet vec postoji u listi predmeta.");
            }
            predmeti.Add(predmet);
        }

        public void DodajTermin(ITerminUcenja termin)
        {
            if (termin == null)
            {
                throw new Exception("Neispravno formiran termin ucenja - nije dodan u listu termina.");
            }
            for (int i=0; i<termini.Count; i++)
            {
                ITerminUcenja t = termini[i];
                // Provjeravamo samo termine istog dana
                if (t.Datum == termin.Datum)
                {
                    if (t.ProvjeriPreklapanje(termin))
                    {
                        throw new Exception("Nije moguce dodati termin zbog preklapanja u vremenu sa drugim terminom.");
                    }
                }
            }

            // Ako nismo našli preklapanje — dodaj termin
            termini.Add(termin);
        }

        public void DodajIspit(IIspit ispit)
        {
            if (ispit == null) throw new Exception("Neispravno formiran ispit - nije dodan u listu ispita.");
            for (int i = 0; i < ispiti.Count; i++) {
                if (ispiti[i] == ispit) throw new Exception("Ispit vec postoji u listi ispita.");
            }
            for (int i = 0; i < ispiti.Count; i++) {
                IIspit t = ispiti[i];
                if (t.Datum == ispit.Datum)
                {
                    if (t.ProvjeriPreklapanje(ispit))
                    {
                        throw new Exception("Nije moguce dodati ispit - postoji preklapanje u vremenu sa drugim ispitom.");
                    }
                }
            }
            // Ako nismo našli preklapanje — dodaj ispit
            ispiti.Add(ispit);
        }

        public string PrikaziRaspored(char mode = 'w')
        {
            if (termini == null || termini.Count == 0)
                return "Nema unesenih termina.";

            StringBuilder sb = new StringBuilder();
            DateOnly today = DateOnly.FromDateTime(DateTime.Now);

            // pomoćna metoda za filtriranje datuma
            List<ITerminUcenja> FilterByDate(Func<ITerminUcenja, bool> predicate)
            {
                List<ITerminUcenja> result = new List<ITerminUcenja>();
                foreach (var t in termini)
                    if (predicate(t))
                        result.Add(t);
                return result;
            }

            // Ručno implementiran merge-sort algoritam
            List<ITerminUcenja> MergeSort(List<ITerminUcenja> list, Comparison<ITerminUcenja> cmp)
            {
                if (list.Count <= 1) return list;
                int mid = list.Count / 2;
                var left = MergeSort(list.GetRange(0, mid), cmp);
                var right = MergeSort(list.GetRange(mid, list.Count - mid), cmp);
                return Merge(left, right, cmp);
            }

            List<ITerminUcenja> Merge(List<ITerminUcenja> left, List<ITerminUcenja> right, Comparison<ITerminUcenja> cmp)
            {
                List<ITerminUcenja> result = new List<ITerminUcenja>();
                int i = 0, j = 0;
                while (i < left.Count && j < right.Count)
                {
                    if (cmp(left[i], right[j]) <= 0)
                        result.Add(left[i++]);
                    else
                        result.Add(right[j++]);
                }
                while (i < left.Count) result.Add(left[i++]);
                while (j < right.Count) result.Add(right[j++]);
                return result;
            }

            // --- DAY MODE ---
            if (mode == 'd')
            {
                var dnevni = FilterByDate(t => t.Datum == today);
                dnevni = MergeSort(dnevni, (a, b) => a.Pocetak.CompareTo(b.Pocetak));

                sb.AppendLine("+--------+----------------------+-----------+");
                sb.AppendLine("|  Sati  |       Predmet        | Trajanje  |");
                sb.AppendLine("+--------+----------------------+-----------+");

                if (dnevni.Count == 0)
                {
                    sb.AppendLine("|  -     |     Nema termina     |     -     |");
                }
                else
                {
                    for (int i = 0; i < dnevni.Count; i++) 
                    {
                        var t = dnevni[i];
                        string predmet = t.PredmetNaziv.Length > 20 ? t.PredmetNaziv.Substring(0, 20) : t.PredmetNaziv.PadRight(20);
                        sb.AppendLine($"| {t.Pocetak:HH\\:mm}  | {predmet} | {t.TrajanjeMin,5} min |");
                    }
                }

                sb.AppendLine("+--------+----------------------+-----------+");
            }

            // --- WEEK MODE ---
            else if (mode == 'w')
            {
                DateOnly danas = DateOnly.FromDateTime(DateTime.Now);

                // C# DayOfWeek: Sunday=0, Monday=1, ..., Saturday=6
                int diff = (7 + (danas.DayOfWeek - DayOfWeek.Monday)) % 7;
                DateOnly startOfWeek = danas.AddDays(-diff);
                DateOnly endOfWeek = startOfWeek.AddDays(6);
                Console.WriteLine($"Start of week: {startOfWeek:dd.MM}");
                Console.WriteLine($"End of week:   {endOfWeek:dd.MM}");

                var sedmicni = FilterByDate(t => t.Datum >= startOfWeek && t.Datum <= endOfWeek);
                sedmicni = MergeSort(sedmicni, (a, b) =>
                {
                    int cmp = a.Datum.CompareTo(b.Datum);
                    if (cmp == 0) cmp = a.Pocetak.CompareTo(b.Pocetak);
                    return cmp;
                });

                string[] dani = { "Pon", "Uto", "Sri", "Cet", "Pet", "Sub", "Ned" };
                sb.AppendLine("+" + string.Join("+", CreateArray(7, new string('-', 12))) + "+");
                sb.AppendLine("|" + string.Join("|", CreateArray(dani.Length, i => dani[i].PadCenter(12))) + "|");
                sb.AppendLine("+" + string.Join("+", CreateArray(7, new string('-', 12))) + "+");

                for (int row = 0; row < 5; row++)
                {
                    sb.Append("|");
                    for (int i = 0; i < 7; i++)
                    {
                        DateOnly dan = startOfWeek.AddDays(i);
                        List<ITerminUcenja> terminiDana = new List<ITerminUcenja>();
                        for (int j=0; j<sedmicni.Count; j++)
                        {
                            var t = sedmicni[j];
                            if (t.Datum == dan)
                                terminiDana.Add(t);
                        }

                        string text = row < terminiDana.Count
                            ? $"{Truncate(terminiDana[row].PredmetNaziv, 8)} {terminiDana[row].Pocetak:HH}h"
                            : "";
                        sb.Append(text.PadRight(12) + "|");
                    }
                    sb.AppendLine();
                }

                sb.AppendLine("+" + string.Join("+", CreateArray(7, new string('-', 12))) + "+");
            }

            // --- MONTH MODE ---
            else if (mode == 'm')
            {
                int daysInMonth = DateTime.DaysInMonth(today.Year, today.Month);

                for (int d = 1; d <= daysInMonth; d++)
                {
                    DateOnly date = new DateOnly(today.Year, today.Month, d);
                    List<ITerminUcenja> dnevni = new List<ITerminUcenja>();
                    for (int i=0; i<termini.Count; i++)
                    {
                        var t = termini[i];
                        if (t.Datum == date)
                            dnevni.Add(t);
                    }

                    if (dnevni.Count == 0)
                        sb.AppendLine($"{d}. {today.Month}. - ");
                    else
                    {
                        StringBuilder line = new StringBuilder($"{d}. {today.Month}. - ");
                        for (int i = 0; i < dnevni.Count; i++)
                        {
                            if (i > 0) line.Append(", ");
                            line.Append(Truncate(dnevni[i].PredmetNaziv, 12));
                        }
                        sb.AppendLine(line.ToString());
                    }
                }
            }

            return sb.ToString();
        }

        // TDD implementirana funkcija - testovi u TestProject/RasporedTests/UkupneMinuteUSedmiciTest.cs
        public int IzracunajUkupneMinuteUSedmici(int godina, int sedmica)
        {
            // Provjeri da li su godina i sedmica validni
            if (sedmica < 1 || sedmica > 53)
                throw new ArgumentOutOfRangeException("Sedmica mora biti izmedju 1 i 53.");
            if (godina < 1)
                throw new ArgumentOutOfRangeException("Godina mora biti pozitivan broj.");

            int ukupnoMinuta = 0;
            foreach (var termin in termini)
            {
                DateOnly datum = termin.Datum;
                // Dobij sedmicu i godinu termina
                int terminGodina = datum.Year;
                int terminSedmica = System.Globalization.CultureInfo.InvariantCulture.Calendar.GetWeekOfYear(
                                       datum.ToDateTime(new TimeOnly(0, 0)),
                                                          System.Globalization.CalendarWeekRule.FirstDay,
                                                                             DayOfWeek.Monday);

                // Ako se godina i sedmica poklapaju, dodaj trajanje termina
                if (terminGodina == godina && terminSedmica == sedmica)
                {
                    ukupnoMinuta += termin.TrajanjeMin;
                }
            }

            return ukupnoMinuta;
        }


        // --- Pomoćne funkcije ---
        private static string[] CreateArray(int n, string value)
        {
            string[] arr = new string[n];
            for (int i = 0; i < n; i++) arr[i] = value;
            return arr;
        }
        private static string[] CreateArray(int n, Func<int, string> f)
        {
            string[] arr = new string[n];
            for (int i = 0; i < n; i++) arr[i] = f(i);
            return arr;
        }
        private static string Truncate(string str, int length)
        {
            return str.Length > length ? str.Substring(0, length - 3) + "…" : str;
        }
    }

    // pomocna klasa
    public static class StringExtensions
    {
        public static string PadCenter(this string str, int width)
        {
            int pad = width - str.Length;
            int padLeft = pad / 2 + str.Length;
            return str.PadLeft(padLeft).PadRight(width);
        }
    }
}