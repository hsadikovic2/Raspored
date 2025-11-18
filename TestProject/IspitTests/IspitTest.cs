using Microsoft.VisualStudio.TestTools.UnitTesting;
using Raspored;
using System;

namespace TestProject.IspitTests
{
    [TestClass]
    public class IspitTest
    {
        private DateOnly tomorrow;

        public TestContext TestContext { get; set; }

        [TestInitialize]
        public void Setup()
        {
            // Use a fixed deterministic date to avoid flakiness on CI or different time zones.
            tomorrow = new DateOnly(2025, 11, 19);
        }

        // ------------------ DATA DRIVEN TEST (XML) --------------------

        [TestMethod]
        [DataSource(
            "Microsoft.VisualStudio.TestTools.DataSource.XML",
            "IspitData.xml",
            "TestCase",
            DataAccessMethod.Sequential)]
        public void Constructor_UsingXmlData_ShouldAssignPropertiesCorrectly()
        {
            // Arrange - reading data from XML
            string predmet = TestContext.DataRow["Predmet"].ToString();
            int trajanje = int.Parse(TestContext.DataRow["Trajanje"].ToString());
            int bodovi = int.Parse(TestContext.DataRow["Bodovi"].ToString());
            string tehnika = TestContext.DataRow["Tehnika"].ToString();

            // Act
            var ispit = new Ispit(predmet, tomorrow, new TimeOnly(10, 0), trajanje, bodovi, tehnika);

            // Assert
            Assert.AreEqual(predmet, ispit.PredmetNaziv);
            Assert.AreEqual(trajanje, ispit.TrajanjeMin);
            Assert.AreEqual(bodovi, ispit.BodoviIspita);
            Assert.AreEqual(tehnika, ispit.TehnikaProvjere);
        }

        // ------------------ UNIT TESTS --------------------------

        [TestMethod]
        public void Constructor_SetsProperties()
        {
            var ispit = new Ispit("Matematika", tomorrow, new TimeOnly(10, 0), 60, 50, "Oralno");

            Assert.AreEqual("Matematika", ispit.PredmetNaziv);
            Assert.AreEqual(tomorrow, ispit.Datum);
            Assert.AreEqual(new TimeOnly(10, 0), ispit.Pocetak);
            Assert.AreEqual(60, ispit.TrajanjeMin);
            Assert.AreEqual(50, ispit.BodoviIspita);
            Assert.AreEqual("Oralno", ispit.TehnikaProvjere);
        }

        [TestMethod]
        public void Prikazi_ShouldReturnFormattedStringContainingKeyParts()
        {
            var pocetak = new TimeOnly(9, 30);
            var ispit = new Ispit("Fizika", tomorrow, pocetak, 90, 100, "Pismeno");

            var result = ispit.Prikazi();

            Assert.IsTrue(result.Contains("Fizika"));
            Assert.IsTrue(result.Contains("Trajanje: 90 min"));
            Assert.IsTrue(result.Contains("Bodovi: 100"));
            Assert.IsTrue(result.Contains("Provjera: Pismeno"));
            // Use the instance's formatted time to avoid brittle hard-coded literals
            Assert.IsTrue(result.Contains(pocetak.ToString("HH:mm")));
        }

        [TestMethod]
        public void ProvjeriPreklapanje_NullOther_ReturnsTrue()
        {
            var ispit = new Ispit("Engleski", tomorrow, new TimeOnly(8, 0), 60, 20, "Online");
            Assert.IsTrue(ispit.ProvjeriPreklapanje(null));
        }

        [TestMethod]
        public void ProvjeriPreklapanje_DifferentDate_ReturnsTrue()
        {
            var ispit1 = new Ispit("A", tomorrow, new TimeOnly(10, 0), 60, 10, "X");
            var ispit2 = new Ispit("B", tomorrow.AddDays(1), new TimeOnly(10, 0), 60, 10, "Y");

            Assert.IsTrue(ispit1.ProvjeriPreklapanje(ispit2));
        }

        [TestMethod]
        public void ProvjeriPreklapanje_OverlapSameDay_ReturnsTrue()
        {
            var ispit1 = new Ispit("A", tomorrow, new TimeOnly(10, 0), 60, 10, "X");
            var ispit2 = new Ispit("B", tomorrow, new TimeOnly(10, 30), 60, 10, "Y");

            Assert.IsTrue(ispit1.ProvjeriPreklapanje(ispit2));
        }

        [TestMethod]
        public void ProvjeriPreklapanje_NoOverlapSameDay_ReturnsFalse()
        {
            var ispit1 = new Ispit("A", tomorrow, new TimeOnly(8, 0), 60, 10, "X");
            var ispit2 = new Ispit("B", tomorrow, new TimeOnly(9, 0), 60, 10, "Y");

            Assert.IsFalse(ispit1.ProvjeriPreklapanje(ispit2));
        }

        [TestMethod]
        public void IzracunajTezinuIPreporuku_ComputesExpectedValues()
        {
            var ispit = new Ispit("Model", tomorrow, new TimeOnly(12, 0), 45, 20, "Hybrid");

            int ects = 6, pred = 10, tutor = 5, lab = 3;

            var (tezina, preporuka) = ispit.IzracunajTezinuIPreporuku(ects, pred, tutor, lab);

            Assert.AreEqual(20.3f, tezina, 0.0001f);
            Assert.AreEqual(45, preporuka);
        }

        [TestMethod]
        public void Ids_AreSequentialForNewInstances()
        {
            var first = new Ispit("Prvi", tomorrow, new TimeOnly(7, 0), 30, 5, "X");
            var second = new Ispit("Drugi", tomorrow, new TimeOnly(8, 0), 30, 5, "Y");

            Assert.AreEqual(first.Id + 1, second.Id);
        }
    }
}
