using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Raspored
{
    internal class Raspored
    {
        private List<TerminUcenja> termini;
        private List<Ispit> ispiti;
        private List<Predmet> predmeti;

        public Raspored()
        {
            termini = new List<TerminUcenja>();
            ispiti = new List<Ispit>();
            predmeti = new List<Predmet>();
        }
        public List<Predmet> Predmeti => predmeti;
        public List<Ispit> Ispiti => ispiti;
        public List<TerminUcenja> Termini => termini;

        public void DodajPredmet(Predmet predmet)
        {
            if (!predmeti.Contains(predmet) && predmet != null)
            {
                predmeti.Add(predmet);
            }
        }

        public void DodajTermin(TerminUcenja termin)
        {
            if (termin == null)
            {
                Console.WriteLine("Neispravan termin.");
                return;
            }

            if (termini.Count != 0)
            {
                foreach (TerminUcenja t in termini)
                {
                    // Provjeravamo samo termine istog dana
                    if (t.Datum == termin.Datum)
                    {
                        var start1 = t.Pocetak;
                        var end1 = t.Pocetak.AddMinutes(t.TrajanjeMin);
                        var start2 = termin.Pocetak;
                        var end2 = termin.Pocetak.AddMinutes(termin.TrajanjeMin);

                        // Ako se vremena preklapaju
                        if (start1 < end2 && start2 < end1)
                        {
                            Console.WriteLine($"Termin se ne može dodati zbog preklapanja sa terminom učenja predmeta {t.PredmetNaziv}.");
                            return;
                        }
                    }
                }
            }

            // Ako nismo našli preklapanje — dodaj termin
            termini.Add(termin);
            Console.WriteLine($"Termin za učenje {termin.PredmetNaziv} uspješno dodan za {termin.Datum} u {termin.Pocetak} sati.");
        }

        public void DodajIspit(Ispit ispit)
        {
            if (!ispiti.Contains(ispit) && ispit != null)
            {
                ispiti.Add(ispit);
            }
        }

        public string PrikaziRaspored(char mode = 'w')
        {
            if (termini == null || termini.Count == 0)
                return "Nema unesenih termina.";

            StringBuilder sb = new StringBuilder();
            DateOnly today = DateOnly.FromDateTime(DateTime.Now);

            if (mode == 'd') // DAY MODE
            {
                var dnevni = termini.Where(t => t.Datum == today).OrderBy(t => t.Pocetak).ToList();
                sb.AppendLine("+--------+----------------------+-----------+");
                sb.AppendLine("|  Sati  |       Predmet        | Trajanje  |");
                sb.AppendLine("+--------+----------------------+-----------+");

                foreach (var t in dnevni)
                {
                    string predmet = t.PredmetNaziv.Length > 20 ? t.PredmetNaziv.Substring(0, 20) : t.PredmetNaziv.PadRight(20);
                    sb.AppendLine($"| {t.Pocetak:HH\\:mm}  | {predmet} | {t.TrajanjeMin,5} min |");
                }

                if (dnevni.Count == 0)
                    sb.AppendLine("|  -     |     Nema termina     |     -     |");

                sb.AppendLine("+--------+----------------------+-----------+");
            }

            else if (mode == 'w') // WEEK MODE
            {
                DateOnly startOfWeek = today.AddDays(-(int)today.DayOfWeek + 1);
                DateOnly endOfWeek = startOfWeek.AddDays(6);
                var sedmicni = termini
                    .Where(t => t.Datum >= startOfWeek && t.Datum <= endOfWeek)
                    .OrderBy(t => t.Datum)
                    .ThenBy(t => t.Pocetak)
                    .ToList();

                string[] dani = { "Pon", "Uto", "Sri", "Cet", "Pet", "Sub", "Ned" };
                sb.AppendLine("+" + string.Join("+", dani.Select(_ => new string('-', 12))) + "+");
                sb.AppendLine("|" + string.Join("|", dani.Select(d => d.PadCenter(12))) + "|");
                sb.AppendLine("+" + string.Join("+", dani.Select(_ => new string('-', 12))) + "+");

                for (int row = 0; row < 5; row++) // up to 5 rows per column
                {
                    sb.Append("|");
                    for (int i = 0; i < 7; i++)
                    {
                        var dan = startOfWeek.AddDays(i);
                        var terminiDana = sedmicni.Where(t => t.Datum == dan).ToList();
                        string text = row < terminiDana.Count
                            ? $"{terminiDana[row].PredmetNaziv.Truncate(8)} {terminiDana[row].Pocetak:HH}h"
                            : "";
                        sb.Append(text.PadRight(12) + "|");
                    }
                    sb.AppendLine();
                }

                sb.AppendLine("+" + string.Join("+", dani.Select(_ => new string('-', 12))) + "+");
            }

            else if (mode == 'm') // MONTH MODE
            {
                int daysInMonth = DateTime.DaysInMonth(today.Year, today.Month);
                for (int d = 1; d <= daysInMonth; d++)
                {
                    DateOnly date = new DateOnly(today.Year, today.Month, d);
                    var dnevni = termini.Where(t => t.Datum == date).ToList();
                    if (dnevni.Count == 0)
                        sb.AppendLine($"{d}. {today.Month}. - ");
                    else
                        sb.AppendLine($"{d}. {today.Month}. - {string.Join(", ", dnevni.Select(t => t.PredmetNaziv.Truncate(12)))}");
                }
            }

            return sb.ToString();
        }
    }
    
    // pomocna klasa
    public static class StringExtensions
    {
        public static string Truncate(this string str, int length)
        {
            return str.Length > length ? str.Substring(0, length - 1) + "…" : str;
        }

        public static string PadCenter(this string str, int width)
        {
            int pad = width - str.Length;
            int padLeft = pad / 2 + str.Length;
            return str.PadLeft(padLeft).PadRight(width);
        }
    }
}