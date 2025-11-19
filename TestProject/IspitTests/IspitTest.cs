using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using Raspored.Interfaces;
using System.Xml.Linq;
using System.Reflection;
using System.IO;
using System;
using System.Collections.Generic;
using System.Linq;

namespace IspitTests
{
    [TestClass]
    public class IspitTest
    {
        private DateOnly date = DateOnly.FromDateTime(DateTime.Now).AddDays(1);

        // ------------------------
        // XML DATA LOADERS
        // ------------------------
        public static IEnumerable<object[]> LoadXmlIspitDataOverlapping()
        {
            string path = Path.Combine(AppContext.BaseDirectory, "IspitTests", "IspitData.xml");
            var doc = XDocument.Load(path);

            foreach (var set in doc.Root.Elements("Set"))
            {
                string expected = set.Element("Expected").Value;
                if (expected == "Throws")
                {
                    yield return new object[]
                    {
                        TimeOnly.Parse(set.Element("Start1").Value),
                        int.Parse(set.Element("Duration1").Value),
                        TimeOnly.Parse(set.Element("Start2").Value),
                        int.Parse(set.Element("Duration2").Value),
                        set.Element("Description").Value,
                    };
                }
            }
        }

        public static IEnumerable<object[]> LoadXmlIspitDataNonOverlapping()
        {
            string path = Path.Combine(AppContext.BaseDirectory, "IspitTests", "IspitData.xml");
            var doc = XDocument.Load(path);

            foreach (var set in doc.Root.Elements("Set"))
            {
                string expected = set.Element("Expected").Value;
                if (expected != "Throws")
                {
                    yield return new object[]
                    {
                        TimeOnly.Parse(set.Element("Start1").Value),
                        int.Parse(set.Element("Duration1").Value),
                        TimeOnly.Parse(set.Element("Start2").Value),
                        int.Parse(set.Element("Duration2").Value),
                        set.Element("Description").Value,
                    };
                }
            }
        }

        // ------------------------
        // DATA-DRIVEN: ProvjeriPreklapanje - Ispiti koji se preklapaju
        // ------------------------
        [DataTestMethod]
        [DynamicData(nameof(LoadXmlIspitDataOverlapping), DynamicDataSourceType.Method)]
        public void ProvjeriPreklapanje_DvaIspitaIstiDanSePreklapaju_VracaTrue(
            TimeOnly start1, int duration1,
            TimeOnly start2, int duration2,
            string description)
        {
            // Arrange
            var ispAssembly = typeof(IIspit).Assembly;
            var ispType = ispAssembly.GetType("Raspored.Ispit", throwOnError: true);

            object o1 = Activator.CreateInstance(ispType,
                new object[] { "PredmetA", date, start1, duration1, 5, "pismeno" });
            object o2 = Activator.CreateInstance(ispType,
                new object[] { "PredmetB", date, start2, duration2, 5, "pismeno" });

            var i1 = (IIspit)o1;
            var i2 = (IIspit)o2;

            // Act
            bool overlap = i1.ProvjeriPreklapanje(i2);

            // Assert
            Assert.IsTrue(overlap, description);
        }

        // ------------------------
        // DATA-DRIVEN: ProvjeriPreklapanje - Ispiti koji se NE preklapaju
        // ------------------------
        [DataTestMethod]
        [DynamicData(nameof(LoadXmlIspitDataNonOverlapping), DynamicDataSourceType.Method)]
        public void ProvjeriPreklapanje_DvaIspitaIstiDanNeSePreklapaju_VracaFalse(
            TimeOnly start1, int duration1,
            TimeOnly start2, int duration2,
            string description)
        {
            // Arrange
            var ispAssembly = typeof(IIspit).Assembly;
            var ispType = ispAssembly.GetType("Raspored.Ispit", throwOnError: true);

            object o1 = Activator.CreateInstance(ispType,
                new object[] { "PredmetA", date, start1, duration1, 5, "pismeno" });
            object o2 = Activator.CreateInstance(ispType,
                new object[] { "PredmetB", date, start2, duration2, 5, "pismeno" });

            var i1 = (IIspit)o1;
            var i2 = (IIspit)o2;

            // Act
            bool overlap = i1.ProvjeriPreklapanje(i2);

            // Assert
            Assert.IsFalse(overlap, description);
        }

        // ------------------------
        // UNIT: ProvjeriPreklapanje null-case (real implementation)
        // ------------------------
        [TestMethod]
        public void ProvjeriPreklapanje_NullUlaz_VracaTrue()
        {
            // Arrange
            var ispAssembly = typeof(IIspit).Assembly;
            var ispType = ispAssembly.GetType("Raspored.Ispit", throwOnError: true);

            object o1 = Activator.CreateInstance(ispType,
                new object[] { "PredmetA", date, TimeOnly.Parse("10:00"), 60, 5, "pismeno" });

            var i1 = (IIspit)o1;

            // Act & Assert
            Assert.IsTrue(i1.ProvjeriPreklapanje(null));
        }

        // ------------------------
        // UNIT: IzracunajTezinuIPreporuku (real implementation)
        // ------------------------
        [DataTestMethod]
        [DataRow(6, 20, 5, 2)]  // sample input
        [DataRow(3, 10, 2, 0)]  // smaller weights
        public void IzracunajTezinuIPreporuku_RazlicitiUlazi_VracaOcekivanuVrijednost(int ects, int brojPred, int brojTutor, int brojLab)
        {
            // Arrange
            var ispAssembly = typeof(IIspit).Assembly;
            var ispType = ispAssembly.GetType("Raspored.Ispit", throwOnError: true);

            object o = Activator.CreateInstance(ispType,
                new object[] { "PredmetA", date, TimeOnly.Parse("09:00"), 60, 5, "pismeno" });

            var i = (IIspit)o;

            // Calculate expected values using the same formula found in Ispit.cs
            float expectedTezina = ects * 1.5f +
                                   brojPred * 0.7f +
                                   brojTutor * 0.5f +
                                   brojLab * 0.6f;

            int expectedPreporuka = (int)Math.Ceiling(expectedTezina * 2.2f);

            // Act
            var (tezina, preporuka) = i.IzracunajTezinuIPreporuku(ects, brojPred, brojTutor, brojLab);

            // Assert
            Assert.AreEqual(expectedTezina, tezina, 0.0001f);
            Assert.AreEqual(expectedPreporuka, preporuka);
        }

        // ------------------------
        // MOCK-BASED: Example Raspored add behaviour (TDD style, mock repo + mock IIspit)
        // ------------------------
        [TestMethod]
        public void Raspored_DodajIspit_ValidanIspit_DodajeIspitNaListu()
        {
            // Arrange - kreiramo pravi Raspored objekat
            var raspAssembly = typeof(IIspit).Assembly;
            var raspType = raspAssembly.GetType("Raspored.Raspored", throwOnError: true);
            object raspObj = Activator.CreateInstance(raspType); // Prazan konstruktor

            // Kreiramo pravi Ispit objekat
            var ispitType = raspAssembly.GetType("Raspored.Ispit", throwOnError: true);
            object ispitObj = Activator.CreateInstance(ispitType,
                new object[] { "Matematika", date, TimeOnly.Parse("10:00"), 90, 5, "pismeno" });

            var ispit = (IIspit)ispitObj;

            // Dobijemo referencu na listu ispita
            var ispitiProperty = raspType.GetProperty("Ispiti",
                BindingFlags.Instance | BindingFlags.Public);

            // Act - pozivamo DodajIspit
            var dodajMethod = raspType.GetMethod("DodajIspit",
                BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
            dodajMethod.Invoke(raspObj, new object[] { ispit });

            // Assert - provjeravamo da je ispit dodan u listu
            var ispiti = (List<IIspit>)ispitiProperty.GetValue(raspObj);
            Assert.AreEqual(1, ispiti.Count);
            Assert.AreEqual(ispit, ispiti[0]);
        }
    }
}