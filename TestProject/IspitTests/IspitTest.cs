TestProject\IspitTests\IspitTest.cs
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Raspored;
using Raspored.Interfaces;
using System;

namespace TestProject.IspitTests
{
    [TestClass]
    public class IspitTest
    {
        private DateOnly tomorrow;

        [TestInitialize]
        public void Setup()
        {
            tomorrow = DateOnly.FromDateTime(DateTime.Now.AddDays(1));
        }

        [TestMethod]
        public void Constructor_SetsProperties()
        {
            // Arrange
            var predmet = "Matematika";
            var datum = tomorrow;
            var pocetak = new TimeOnly(10, 0);
            var trajanje = 60;
            var bodovi = 50;
            var tehnika = "Oralno";

            // Act
            var ispit = new Ispit(predmet, datum, pocetak, trajanje, bodovi, tehnika);

            // Assert
            Assert.AreEqual(predmet, ispit.PredmetNaziv);
            Assert.AreEqual(datum, ispit.Datum);
            Assert.AreEqual(pocetak, ispit.Pocetak);
            Assert.AreEqual(trajanje, ispit.TrajanjeMin);
            Assert.AreEqual(bodovi, ispit.BodoviIspita);
            Assert.AreEqual(tehnika, ispit.TehnikaProvjere);
        }

        [TestMethod]
        public void Prikazi_ShouldReturnFormattedStringContainingKeyParts()
        {
            // Arrange
            var ispit = new Ispit("Fizika", tomorrow, new TimeOnly(9, 30), 90, 100, "Pismeno");

            // Act
            var result = ispit.Prikazi();

            // Assert - check important parts are present and time formatted as HH:mm
            Assert.IsTrue(result.Contains("Fizika"));
            Assert.IsTrue(result.Contains("Trajanje: 90 min"));
            Assert.IsTrue(result.Contains("Bodovi: 100"));
            Assert.IsTrue(result.Contains("Provjera: Pismeno"));
            Assert.IsTrue(result.Contains("09:30"));
        }

        [TestMethod]
        public void ProvjeriPreklapanje_NullOther_ReturnsTrue()
        {
            // Arrange
            var ispit = new Ispit("Engleski", tomorrow, new TimeOnly(8, 0), 60, 20, "Online");

            // Act
            var result = ispit.ProvjeriPreklapanje(null);

            // Assert
            Assert.IsTrue(result);
        }

        [TestMethod]
        public void ProvjeriPreklapanje_DifferentDate_ReturnsTrue()
        {
            // Arrange
            var ispit1 = new Ispit("A", tomorrow, new TimeOnly(10, 0), 60, 10, "X");
            var ispit2 = new Ispit("B", tomorrow.AddDays(1), new TimeOnly(10, 0), 60, 10, "Y");

            // Act
            var result = ispit1.ProvjeriPreklapanje(ispit2);

            // Assert - implementation returns true when dates differ
            Assert.IsTrue(result);
        }

        [TestMethod]
        public void ProvjeriPreklapanje_OverlapSameDay_ReturnsTrue()
        {
            // Arrange
            var ispit1 = new Ispit("A", tomorrow, new TimeOnly(10, 0), 60, 10, "X"); // 10:00 - 11:00
            var ispit2 = new Ispit("B", tomorrow, new TimeOnly(10, 30), 60, 10, "Y"); // 10:30 - 11:30

            // Act
            var result = ispit1.ProvjeriPreklapanje(ispit2);

            // Assert - implementation returns true for overlapping same-day exams
            Assert.IsTrue(result);
        }

        [TestMethod]
        public void ProvjeriPreklapanje_NoOverlapSameDay_ReturnsFalse()
        {
            // Arrange
            var ispit1 = new Ispit("A", tomorrow, new TimeOnly(8, 0), 60, 10, "X"); // 08:00 - 09:00
            var ispit2 = new Ispit("B", tomorrow, new TimeOnly(9, 0), 60, 10, "Y"); // 09:00 - 10:00

            // Act
            var result = ispit1.ProvjeriPreklapanje(ispit2);

            // Assert - back-to-back (end == start) -> no overlap according to implementation
            Assert.IsFalse(result);
        }

        [TestMethod]
        public void IzracunajTezinuIPreporuku_ComputesExpectedValues()
        {
            // Arrange
            var ispit = new Ispit("Model", tomorrow, new TimeOnly(12, 0), 45, 20, "Hybrid");

            // Example values:
            // ects = 6 -> 6*1.5 = 9
            // predavanja = 10 -> 10*0.7 = 7
            // tutorijali = 5 -> 5*0.5 = 2.5
            // labovi = 3 -> 3*0.6 = 1.8
            // tezina = 9 + 7 + 2.5 + 1.8 = 20.3
            // preporuka = ceil(20.3 * 2.2) = ceil(44.66) = 45
            int ects = 6, pred = 10, tutor = 5, lab = 3;

            // Act
            var (tezina, preporuka) = ispit.IzracunajTezinuIPreporuku(ects, pred, tutor, lab);

            // Assert (use small tolerance for float)
            Assert.AreEqual(20.3f, tezina, 0.0001f);
            Assert.AreEqual(45, preporuka);
        }

        [TestMethod]
        public void Ids_AreSequentialForNewInstances()
        {
            // Arrange & Act
            var first = new Ispit("Prvi", tomorrow, new TimeOnly(7, 0), 30, 5, "X");
            var second = new Ispit("Drugi", tomorrow, new TimeOnly(8, 0), 30, 5, "Y");

            // Assert - Id should increment by 1 between consecutive instances
            Assert.AreEqual(first.Id + 1, second.Id);
        }
    }
}