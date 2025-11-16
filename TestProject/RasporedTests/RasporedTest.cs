using Microsoft.VisualStudio.TestTools.UnitTesting;
using Raspored;
using System;
using System.Net;

namespace TestProject.RasporedTests
{
    [TestClass]
    public class RasporedTest
    {
        private Raspored.Raspored raspored;
        private DateOnly danas, today;
        public TestContext TestContext { get; set; }

        [TestInitialize]
        public void Setup()
        {
            raspored = new Raspored.Raspored();
            danas = DateOnly.FromDateTime(DateTime.Now);
            today = danas;
        }

        // -----------------------
        //  DodajPredmet tests
        // -----------------------

        [TestMethod]
        public void DodajPredmet_Valid_AddsToList()
        {
            var p = new Predmet("Matematika", 7, "IM2", 40, 20);
            raspored.DodajPredmet(p);

            Assert.AreEqual(1, raspored.Predmeti.Count);
            Assert.AreSame(p, raspored.Predmeti[0]);
        }

        [TestMethod]
        public void DodajPredmet_Null_Throws()
        {
            Assert.ThrowsException<Exception>(() =>
            {
                raspored.DodajPredmet(null);
            });
        }

        [TestMethod]
        public void DodajPredmet_Duplicate_Throws()
        {
            var p = new Predmet("Matematika", 7, "IM2", 40, 20);
            raspored.DodajPredmet(p);

            Assert.ThrowsException<Exception>(() =>
            {
                raspored.DodajPredmet(p);
            });
        }

        // -----------------------
        //  DodajTermin tests
        // -----------------------

        [TestMethod]
        public void DodajTermin_Valid_AddsToList()
        {
            var t = new TerminUcenja("Matematika", new DateOnly(2025, 12, 12), new TimeOnly(12, 0), 60, "tema", "metoda", new List<(int, string)>());
            raspored.DodajTermin(t);
            Assert.AreEqual(1, raspored.Termini.Count);
        }

        [TestMethod]
        public void DodajTermin_Null_Throws()
        {
            Assert.ThrowsException<Exception>(() =>
            {
                raspored.DodajTermin(null);
            });
        }

        [TestMethod]
        public void DodajTermin_OverlappingSameDay_Throws()
        {
            var t1 = new TerminUcenja("Matematika", new DateOnly(2025, 12, 12), new TimeOnly(12, 0), 60, "tema", "metoda", new List<(int, string)>());
            var t2 = new TerminUcenja("Matematika", new DateOnly(2025, 12, 12), new TimeOnly(12, 30), 60, "tema", "metoda", new List<(int, string)>());

            raspored.DodajTermin(t1);

            Assert.ThrowsException<Exception>(() =>
            {
                raspored.DodajTermin(t2);
            });
        }

        // -----------------------
        //  DodajIspit tests
        // -----------------------

        [TestMethod]
        public void DodajIspit_Valid_AddsToList()
        {
            var ispit = new Ispit("Matematika", new DateOnly(2025, 12, 12), new TimeOnly(12, 0), 60, 20, "pismeno");
            raspored.DodajIspit(ispit);
            Assert.AreEqual(1, raspored.Ispiti.Count);
        }

        [TestMethod]
        public void DodajIspit_Null_Throws()
        {
            Assert.ThrowsException<Exception>(() =>
            {
                raspored.DodajIspit(null);
            });
        }

        [TestMethod]
        public void DodajIspit_Duplicate_Throws()
        {
            var i = new Ispit("Matematika", new DateOnly(2025, 12, 12), new TimeOnly(12, 0), 60, 20, "pismeno");
            raspored.DodajIspit(i);

            Assert.ThrowsException<Exception>(() =>
            {
                raspored.DodajIspit(i);
            });
        }

        [TestMethod]
        public void DodajIspit_Overlapping_Throws()
        {
            var i1 = new Ispit("Matematika", new DateOnly(2025, 12, 12), new TimeOnly(12, 0), 60, 20, "pismeno");
            var i2 = new Ispit("Programiranje", new DateOnly(2025, 12, 12), new TimeOnly(12, 30), 60, 20, "pismeno");

            raspored.DodajIspit(i1);

            Assert.ThrowsException<Exception>(() =>
            {
                raspored.DodajIspit(i2);
            });
        }

        // -----------------------
        //  PrikaziRaspored tests
        // -----------------------

        [TestMethod]
        public void PrikaziRaspored_NoTermini_ReturnsEmptyMessage()
        {
            string result = raspored.PrikaziRaspored();
            Assert.AreEqual("Nema unesenih termina.", result);
        }

        [TestMethod]
        public void PrikaziRaspored_DayMode_NoTerminiToday()
        {
            // Kreiraj termin u buducnosti, ali ne danas
            var futureDate = danas.AddDays(2);
            var t = new TerminUcenja("Fizika", futureDate, new TimeOnly(10, 0), 60, "tema", "metoda", new List<(int, string)>());

            raspored.DodajTermin(t);
            string output = raspored.PrikaziRaspored('d');

            Assert.IsTrue(output.Contains("Nema termina"));
            Assert.IsFalse(output.Contains("Fizika"));
        }

        [TestMethod]
        public void PrikaziRaspored_DayMode_Valid()
        {
            var t = new TerminUcenja("Matematika", danas, new TimeOnly(23, 59), 60, "tema", "metoda", new List<(int, string)>());

            raspored.DodajTermin(t);
            string output = raspored.PrikaziRaspored('d');

            Console.WriteLine(output);
            Assert.IsTrue(output.Contains("Mat"));
            Assert.IsTrue(output.Contains("23:59"));
        }

        [TestMethod]
        public void PrikaziRaspored_DayMode_SortedTermini()
        {
            var t2 = new TerminUcenja("Fizika", today, new TimeOnly(23, 0), 10, "tema", "metoda", new List<(int, string)>());
            var t3 = new TerminUcenja("Hemija", today, new TimeOnly(23, 30), 10, "tema", "metoda", new List<(int, string)>());
            var t1 = new TerminUcenja("Matematika", today, new TimeOnly(23, 45), 10, "tema", "metoda", new List<(int, string)>());

            raspored.DodajTermin(t1);
            raspored.DodajTermin(t2);
            raspored.DodajTermin(t3);

            string output = raspored.PrikaziRaspored('d');

            int indexFizika = output.IndexOf("Fizika");
            int indexHemija = output.IndexOf("Hemija");
            int indexMatematika = output.IndexOf("Matematika");

            Assert.IsTrue(indexFizika < indexHemija && indexHemija < indexMatematika);
        }


        [TestMethod]
        public void PrikaziRaspored_WeekMode_Valid()
        {
            var t = new TerminUcenja("Matematika", danas, new TimeOnly(22, 59), 60, "tema", "metoda", new List<(int, string)>());
            raspored.DodajTermin(t);

            string output = raspored.PrikaziRaspored('w');
            Assert.IsTrue(output.Contains("Mat"));
        }

        [TestMethod]
        public void PrikaziRaspored_WeekMode_MergeSort()
        {
            var t1 = new TerminUcenja("Fizika", today, new TimeOnly(23, 30), 5, "tema", "metoda", new List<(int, string)>());
            var t2 = new TerminUcenja("Biologija", today, new TimeOnly(23, 36), 5, "tema", "metoda", new List<(int, string)>());
            var t3 = new TerminUcenja("Hemija", today, new TimeOnly(23, 45), 5, "tema", "metoda", new List<(int, string)>());
            var t4 = new TerminUcenja("Matematika", today, new TimeOnly(23, 55), 5, "tema", "metoda", new List<(int, string)>());

            raspored.DodajTermin(t1);
            raspored.DodajTermin(t2);
            raspored.DodajTermin(t3);
            raspored.DodajTermin(t4);

            string output = raspored.PrikaziRaspored('w');

            Assert.IsTrue(output.Contains("Mat"));
            Assert.IsTrue(output.Contains("Fiz"));
            Assert.IsTrue(output.Contains("Hem"));
            Assert.IsTrue(output.Contains("Bio"));

            int indexBiologija = output.IndexOf("Bio");
            int indexMatematika = output.IndexOf("Mat");
            Assert.IsTrue(indexBiologija < indexMatematika, "Termin on same day not sorted by Pocetak");
        }


        [TestMethod]
        public void PrikaziRaspored_MonthMode_Valid()
        {
            var t = new TerminUcenja("Matematika", danas, new TimeOnly(23, 59), 60, "tema", "metoda", new List<(int, string)>());

            raspored.DodajTermin(t);
            string output = raspored.PrikaziRaspored('m');
            Assert.IsTrue(output.Contains("1."));
            Assert.IsTrue(output.Contains("Matematika"));
        }
    }
}
