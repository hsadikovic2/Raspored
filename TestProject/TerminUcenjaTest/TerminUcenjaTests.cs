using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using Raspored;
using Raspored.Interfaces;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Xml.Linq;

namespace Raspored.TerminUcenjaTest
{
    [TestClass]
    public class TerminUcenjaTests
    {
        private DateOnly today;

        [TestInitialize]
        public void Setup()
        {
            today = DateOnly.FromDateTime(DateTime.Now);
            typeof(TerminUcenja)
                .GetField("nextId", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static)
                .SetValue(null, 1);
        }

        public static IEnumerable<object[]> LoadSuccessTestDataFromXml()
        {
            string path = Path.Combine(AppContext.BaseDirectory, "TerminUcenjaTest", "TerminUcenjaTestData.xml");
            var doc = XDocument.Load(path);

            foreach (var termin in doc.Root.Elements("Termin"))
            {
                if (termin.Element("ExpectedResult").Value == "Success")
                {
                    yield return new object[]
                    {
                        termin.Element("PredmetNaziv").Value,
                        DateOnly.Parse(termin.Element("Datum").Value),
                        TimeOnly.Parse(termin.Element("Pocetak").Value),
                        int.Parse(termin.Element("TrajanjeMin").Value),
                        termin.Element("Tema").Value,
                        termin.Element("MetodaRaspodjele").Value,
                        termin.Element("Blokovi").Elements("Blok").Select(b => (
                            int.Parse(b.Element("Trajanje").Value),
                            b.Element("Opis").Value
                        )).ToList()
                    };
                }
            }
        }

        public static IEnumerable<object[]> LoadInvalidDateTestDataFromXml()
        {
            string path = Path.Combine(AppContext.BaseDirectory, "TerminUcenjaTest", "TerminUcenjaTestData.xml");
            var doc = XDocument.Load(path);

            foreach (var termin in doc.Root.Elements("Termin"))
            {
                if (termin.Element("ExpectedResult").Value == "Throw_InvalidDate")
                {
                    yield return new object[]
                    {
                        termin.Element("PredmetNaziv").Value,
                        DateOnly.Parse(termin.Element("Datum").Value),
                        TimeOnly.Parse(termin.Element("Pocetak").Value),
                        int.Parse(termin.Element("TrajanjeMin").Value),
                        termin.Element("Tema").Value,
                        termin.Element("MetodaRaspodjele").Value,
                        termin.Element("Blokovi").Elements("Blok").Select(b => (
                            int.Parse(b.Element("Trajanje").Value),
                            b.Element("Opis").Value
                        )).ToList()
                    };
                }
            }
        }

        public static IEnumerable<object[]> LoadInvalidDurationTestDataFromXml()
        {
            string path = Path.Combine(AppContext.BaseDirectory, "TerminUcenjaTest", "TerminUcenjaTestData.xml");
            var doc = XDocument.Load(path);

            foreach (var termin in doc.Root.Elements("Termin"))
            {
                if (termin.Element("ExpectedResult").Value == "Throw_InvalidDuration")
                {
                    yield return new object[]
                    {
                        termin.Element("PredmetNaziv").Value,
                        DateOnly.Parse(termin.Element("Datum").Value),
                        TimeOnly.Parse(termin.Element("Pocetak").Value),
                        int.Parse(termin.Element("TrajanjeMin").Value),
                        termin.Element("Tema").Value,
                        termin.Element("MetodaRaspodjele").Value,
                        termin.Element("Blokovi").Elements("Blok").Select(b => (
                            int.Parse(b.Element("Trajanje").Value),
                            b.Element("Opis").Value
                        )).ToList()
                    };
                }
            }
        }

        [TestMethod]
        [DynamicData(nameof(LoadSuccessTestDataFromXml), DynamicDataSourceType.Method)]
        public void Konstruktor_ValidniPodaci_KreiraTerminUspjesno(
            string predmetNaziv, DateOnly datum, TimeOnly pocetak, int trajanjeMin,
            string tema, string metodaRaspodjele, List<(int, string)> blokovi)
        {
            // Act
            var termin = new TerminUcenja(predmetNaziv, datum, pocetak, trajanjeMin, tema, metodaRaspodjele, blokovi);

            // Assert
            Assert.AreEqual(predmetNaziv, termin.PredmetNaziv);
            Assert.AreEqual(datum, termin.Datum);
            Assert.AreEqual(pocetak, termin.Pocetak);
            Assert.AreEqual(trajanjeMin, termin.TrajanjeMin);
        }

        [TestMethod]
        [DynamicData(nameof(LoadInvalidDateTestDataFromXml), DynamicDataSourceType.Method)]
        public void Konstruktor_NevalidanDatum_BacaArgumentException(
            string predmetNaziv, DateOnly datum, TimeOnly pocetak, int trajanjeMin,
            string tema, string metodaRaspodjele, List<(int, string)> blokovi)
        {
            // Act & Assert
            Assert.ThrowsException<ArgumentException>(() =>
            {
                new TerminUcenja(predmetNaziv, datum, pocetak, trajanjeMin, tema, metodaRaspodjele, blokovi);
            }, "Expected exception for invalid date.");
        }

        [TestMethod]
        [DynamicData(nameof(LoadInvalidDurationTestDataFromXml), DynamicDataSourceType.Method)]
        public void Konstruktor_NevalidnoTrajanje_BacaArgumentException(
            string predmetNaziv, DateOnly datum, TimeOnly pocetak, int trajanjeMin,
            string tema, string metodaRaspodjele, List<(int, string)> blokovi)
        {
            // Act & Assert
            Assert.ThrowsException<ArgumentException>(() =>
            {
                new TerminUcenja(predmetNaziv, datum, pocetak, trajanjeMin, tema, metodaRaspodjele, blokovi);
            }, "Expected exception for invalid duration.");
        }

        public static IEnumerable<object[]> LoadPrikaziTestData()
        {
            string path = Path.Combine(AppContext.BaseDirectory, "TerminUcenjaTest", "TerminUcenjaTestData.xml");
            var doc = XDocument.Load(path);

            foreach (var test in doc.Root.Elements("PrikaziTest"))
            {
                yield return new object[]
                {
                    test.Element("PredmetNaziv").Value,
                    DateOnly.Parse(test.Element("Datum").Value),
                    TimeOnly.Parse(test.Element("Pocetak").Value),
                    int.Parse(test.Element("TrajanjeMin").Value),
                    test.Element("Tema").Value,
                    test.Element("MetodaRaspodjele").Value,
                    test.Element("ExpectedResult").Value
                };
            }
        }

        [TestMethod]
        [DynamicData(nameof(LoadPrikaziTestData), DynamicDataSourceType.Method)]
        public void Prikazi_ValidniPodaci_VracaFormatiraniString(
            string predmetNaziv, DateOnly datum, TimeOnly pocetak, int trajanjeMin,
            string tema, string metodaRaspodjele, string expectedResult)
        {
            // Arrange
            var termin = new TerminUcenja(predmetNaziv, datum, pocetak, trajanjeMin, tema, metodaRaspodjele, new List<(int, string)>());

            // Act
            var result = termin.Prikazi();

            // Assert
            Assert.IsTrue(result.Contains(expectedResult));
        }

        public static IEnumerable<object[]> LoadProvjeriPreklapanjeTestData()
        {
            string path = Path.Combine(AppContext.BaseDirectory, "TerminUcenjaTest", "TerminUcenjaTestData.xml");
            var doc = XDocument.Load(path);

            foreach (var test in doc.Root.Elements("ProvjeriPreklapanjeTest"))
            {
                yield return new object[]
                {
                    test.Element("Termin1").Element("PredmetNaziv").Value,
                    DateOnly.Parse(test.Element("Termin1").Element("Datum").Value),
                    TimeOnly.Parse(test.Element("Termin1").Element("Pocetak").Value),
                    int.Parse(test.Element("Termin1").Element("TrajanjeMin").Value),
                    test.Element("Termin2").Element("PredmetNaziv").Value,
                    DateOnly.Parse(test.Element("Termin2").Element("Datum").Value),
                    TimeOnly.Parse(test.Element("Termin2").Element("Pocetak").Value),
                    int.Parse(test.Element("Termin2").Element("TrajanjeMin").Value),
                    bool.Parse(test.Element("ExpectedResult").Value)
                };
            }
        }

        [TestMethod]
        [DynamicData(nameof(LoadProvjeriPreklapanjeTestData), DynamicDataSourceType.Method)]
        public void ProvjeriPreklapanje_DvaTermina_VracaStatusPreklapanja(
            string predmet1, DateOnly datum1, TimeOnly pocetak1, int trajanje1,
            string predmet2, DateOnly datum2, TimeOnly pocetak2, int trajanje2, bool expectedResult)
        {
            // Arrange
            var termin1 = new TerminUcenja(predmet1, datum1, pocetak1, trajanje1, "Tema1", "Manual", new List<(int, string)>());
            var termin2 = new TerminUcenja(predmet2, datum2, pocetak2, trajanje2, "Tema2", "Manual", new List<(int, string)>());

            // Act
            var result = termin1.ProvjeriPreklapanje(termin2);

            // Assert
            Assert.AreEqual(expectedResult, result);
        }

        public static IEnumerable<object[]> LoadRaspodjeliVrijemeTestData()
        {
            string path = Path.Combine(AppContext.BaseDirectory, "TerminUcenjaTest", "TerminUcenjaTestData.xml");
            var doc = XDocument.Load(path);

            foreach (var test in doc.Root.Elements("RaspodjeliVrijemeTest"))
            {
                yield return new object[]
                {
                    test.Element("PredmetNaziv").Value,
                    DateOnly.Parse(test.Element("Datum").Value),
                    TimeOnly.Parse(test.Element("Pocetak").Value),
                    int.Parse(test.Element("TrajanjeMin").Value),
                    test.Element("Tema").Value,
                    test.Element("MetodaRaspodjele").Value,
                    test.Element("Blokovi").Elements("Blok").Select(b => (
                        int.Parse(b.Element("Trajanje").Value),
                        b.Element("Opis").Value
                    )).ToList(),
                    int.Parse(test.Element("UkupnoTrajanje").Value),
                    test.Element("ExpectedResult").Elements("Blok").Select(b => (
                        int.Parse(b.Element("Trajanje").Value),
                        b.Element("Opis").Value
                    )).ToList()
                };
            }
        }

        [TestMethod]
        [DynamicData(nameof(LoadRaspodjeliVrijemeTestData), DynamicDataSourceType.Method)]
        public void RaspodjeliVrijeme_TrajanjeBlokovi_VracaRaspodjeljeneBlokove(
            string predmetNaziv, DateOnly datum, TimeOnly pocetak, int trajanjeMin,
            string tema, string metodaRaspodjele, List<(int, string)> blokovi,
            int ukupnoTrajanje, List<(int, string)> expectedResult)
        {
            // Arrange
            var termin = new TerminUcenja(predmetNaziv, datum, pocetak, trajanjeMin, tema, metodaRaspodjele, blokovi);

            // Act
            var result = termin.RaspodjeliVrijeme(ukupnoTrajanje);

            // Assert
            CollectionAssert.AreEqual(expectedResult, result);
        }
    }
}