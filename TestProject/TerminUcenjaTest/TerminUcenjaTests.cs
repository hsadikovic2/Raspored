using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using Raspored;
using Raspored.Interfaces;
using System;
using System.Collections.Generic;

namespace TestProject.TerminUcenjaTest
{
    [TestClass]
    public class TerminUcenjaTests
    {
        private DateOnly today;

        [TestInitialize]
        public void Setup()
        {
            today = DateOnly.FromDateTime(DateTime.Now);
        }

        public static IEnumerable<object[]> GetTerminData()
        {
            yield return new object[]
            {
                "Matematika", DateOnly.FromDateTime(DateTime.Now.AddDays(1)), new TimeOnly(10, 0), 90, "Integrali", "Manual", new List<(int, string)>(), "Success"
            };
            yield return new object[]
            {
                "Matematika", DateOnly.FromDateTime(DateTime.Now.AddDays(-1)), new TimeOnly(10, 0), 90, "Integrali", "Manual", new List<(int, string)>(), "Throw_InvalidDate"
            };
            yield return new object[]
            {
                "Matematika", DateOnly.FromDateTime(DateTime.Now.AddDays(1)), new TimeOnly(10, 0), 0, "Integrali", "Manual", new List<(int, string)>(), "Throw_InvalidDuration"
            };
        }

        [TestMethod]
        [DynamicData(nameof(GetTerminData), DynamicDataSourceType.Method)]
        public void Constructor_ValidationTests(string predmetNaziv, DateOnly datum, TimeOnly pocetak, int trajanjeMin, string tema, string metodaRaspodjele, List<(int, string)> blokovi, string expectedResult)
        {
            if (expectedResult == "Success")
            {
                var termin = new TerminUcenja(predmetNaziv, datum, pocetak, trajanjeMin, tema, metodaRaspodjele, blokovi);
                Assert.AreEqual(predmetNaziv, termin.PredmetNaziv);
                Assert.AreEqual(datum, termin.Datum);
                Assert.AreEqual(pocetak, termin.Pocetak);
                Assert.AreEqual(trajanjeMin, termin.TrajanjeMin);
            }
            else if (expectedResult == "Throw_InvalidDate")
            {
                Assert.ThrowsException<ArgumentException>(() =>
                {
                    new TerminUcenja(predmetNaziv, datum, pocetak, trajanjeMin, tema, metodaRaspodjele, blokovi);
                }, "Expected exception for invalid date.");
            }
            else if (expectedResult == "Throw_InvalidDuration")
            {
                Assert.ThrowsException<ArgumentException>(() =>
                {
                    new TerminUcenja(predmetNaziv, datum, pocetak, trajanjeMin, tema, metodaRaspodjele, blokovi);
                }, "Expected exception for invalid duration.");
            }
        }

        [TestMethod]
        public void Prikazi_ShouldReturnFormattedString()
        {
            // Arrange
            var termin = new TerminUcenja(
                "Matematika",
                today.AddDays(1),
                new TimeOnly(10, 0),
                90,
                "Integrali",
                "Manual",
                new List<(int, string)>());

            // Act
            var result = termin.Prikazi();

            // Assert
            Assert.IsTrue(result.Contains("Matematika"));
            Assert.IsTrue(result.Contains("10:00"));
            Assert.IsTrue(result.Contains("90 min"));
        }

        [TestMethod]
        public void ProvjeriPreklapanje_ShouldReturnTrue_WhenOverlapExists()
        {
            // Arrange
            var termin1 = new TerminUcenja(
                "Matematika",
                today.AddDays(1),
                new TimeOnly(10, 0),
                90,
                "Integrali",
                "Manual",
                new List<(int, string)>());

            var termin2 = new TerminUcenja(
                "Fizika",
                today.AddDays(1),
                new TimeOnly(10, 30),
                60,
                "Kinematika",
                "Manual",
                new List<(int, string)>());

            // Act
            var result = termin1.ProvjeriPreklapanje(termin2);

            // Assert
            Assert.IsTrue(result);
        }

        [TestMethod]
        public void RaspodjeliVrijeme_ShouldDistributeTimeCorrectly()
        {
            // Arrange
            var termin = new TerminUcenja(
                "Matematika",
                today.AddDays(1),
                new TimeOnly(10, 0),
                90,
                "Integrali",
                "Manual",
                new List<(int, string)> { (30, "Blok 1"), (30, "Blok 2"), (30, "Blok 3") });

            // Act
            var result = termin.RaspodjeliVrijeme(70);

            // Assert
            Assert.AreEqual(3, result.Count);
            Assert.AreEqual((30, "Blok 1"), result[0]);
            Assert.AreEqual((30, "Blok 2"), result[1]);
            Assert.AreEqual((10, "Blok 3"), result[2]);
        }
    }
}