using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using Raspored;
using Raspored.Interfaces;
using System;
using System.Net;
using System.Xml.Linq;

namespace TestProject.RasporedTests
{
    [TestClass]
    public class RasporedTest
    {
        private Raspored.Raspored raspored;
        private DateOnly danas, today;
        public TestContext TestContext { get; set; }

        public static IEnumerable<object[]> LoadXmlOverlapData()
        {
            string path = Path.Combine(AppContext.BaseDirectory, "RasporedTests", "OverlapTermini.xml");
            var doc = XDocument.Load(path);

            foreach (var node in doc.Root.Elements("OverlapSet"))
            {
                yield return new object[]
                {
                    TimeOnly.Parse(node.Element("Start1").Value),
                    int.Parse(node.Element("Duration1").Value),
                    TimeOnly.Parse(node.Element("Start2").Value),
                    int.Parse(node.Element("Duration2").Value),
                    node.Element("ExpectedResult").Value,
                    node.Element("Description").Value
                };
            }
        }

        public static IEnumerable<object[]> GetPredmetData()
        {
            string csvPath = Path.Combine(AppContext.BaseDirectory, "RasporedTests", "PredmetData.csv");
            if (!File.Exists(csvPath))
            {
                throw new FileNotFoundException($"CSV file not found at: {csvPath}. Please ensure its 'Copy to Output Directory' property is set to 'Copy always'.");
            }

            // Read all lines, skip the header (first line)
            var lines = File.ReadAllLines(csvPath).Skip(1);

            foreach (var line in lines)
            {
                var values = line.Split(',');

                // Basic validation (must have 6 columns)
                if (values.Length != 6) continue;

                yield return new object[]
                {
                    values[0].Trim(), // Name (string)
                    int.Parse(values[1].Trim()), // ECTS (int)
                    values[2].Trim(), // Code (string)
                    int.Parse(values[3].Trim()), // Duration (int)
                    int.Parse(values[4].Trim()), // Year (int)
                    values[5].Trim() // ExpectedResult (string)
                };
            }
        }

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

        /*
        [TestMethod]
        public void DodajPredmet_Valid_AddsToList()
        {
            var p = new Predmet("Matematika", 7, "IM2", 40, 20);
            raspored.DodajPredmet(p);

            Assert.AreEqual(1, raspored.Predmeti.Count);
            Assert.AreSame(p, raspored.Predmeti[0]);
        }
        */

        [TestMethod]
        [DynamicData(nameof(GetPredmetData), DynamicDataSourceType.Method)]
        public void DodajPredmet_Valid_AddsToList_CSV(string name, int ects, string code, int duration, int year, string expectedResult)
        {
            var p = new Predmet(name, ects, code, duration, year);

            if (expectedResult == "Success")
            {
                // ASSERT for successful addition
                raspored.DodajPredmet(p);
                Assert.AreEqual(1, raspored.Predmeti.Count, $"Expected 1 subject, but found {raspored.Predmeti.Count}");
                Assert.AreSame(p, raspored.Predmeti[0], "The added subject was not the same instance.");
            }
            else if (expectedResult == "Throw_Invalid")
            {
                // ASSERT for construction exception (e.g., negative duration, invalid ECTS)
                // Note: If the exception happens in the Predmet constructor, this assertion must be wrapped around the constructor call.
                // Assuming the constructor handles basic validation:
                Assert.Fail($"Test setup error: Invalid Predmet data ({name}) should have been caught in constructor or loader.");
            }
            else if (expectedResult == "Throw_Duplicate")
            {
                // To test duplicates, we must add it once successfully first.
                raspored.DodajPredmet(p); // First successful add
                Assert.ThrowsException<Exception>(() =>
                {
                    raspored.DodajPredmet(p); // Second add should throw
                }, $"Expected Duplicate Exception for subject: {name}");
            }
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
            var mockPredmet = new Mock<IPredmet>();
            raspored.DodajPredmet(mockPredmet.Object);

            Assert.ThrowsException<Exception>(() =>
            {
                raspored.DodajPredmet(mockPredmet.Object);
            });
        }

        // -----------------------
        //  DodajTermin tests
        // -----------------------

        [TestMethod]
        public void DodajTermin_Valid_AddsToList()
        {
            var mockTermin = new Mock<ITerminUcenja>();
            raspored.DodajTermin(mockTermin.Object);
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

        /*[TestMethod]
        public void DodajTermin_OverlappingSameDay_Throws()
        {
            var t1 = new TerminUcenja("Matematika", new DateOnly(2025, 12, 12), new TimeOnly(12, 0), 60, "tema", "metoda", new List<(int, string)>());
            var t2 = new TerminUcenja("Matematika", new DateOnly(2025, 12, 12), new TimeOnly(12, 30), 60, "tema", "metoda", new List<(int, string)>());

            raspored.DodajTermin(t1);

            Assert.ThrowsException<Exception>(() =>
            {
                raspored.DodajTermin(t2);
            });
        }*/

        // --- Data-Driven Test Preklapanja ---
        [DataTestMethod]
        [DynamicData(nameof(LoadXmlOverlapData), DynamicDataSourceType.Method)]
        public void DodajTermin_OverlapValidation_XML(
            TimeOnly start1, int duration1,
            TimeOnly start2, int duration2,
            string expectedResult, string description)
        {
            var t1 = new TerminUcenja("Termin 1", today.AddDays(1), start1, duration1, "tema", "metoda", new());
            raspored.DodajTermin(t1);

            var t2 = new TerminUcenja("Termin 2", today.AddDays(1), start2, duration2, "tema", "metoda", new());

            if (expectedResult == "Throws")
            {
                Assert.ThrowsException<Exception>(() => raspored.DodajTermin(t2), description);
            }
            else
            {
                raspored.DodajTermin(t2);
                Assert.AreEqual(2, raspored.Termini.Count, description);
            }
        }


        // -----------------------
        //  DodajIspit tests
        // -----------------------

        [TestMethod]
        public void DodajIspit_Valid_AddsToList()
        {
            var mockIspit = new Mock<IIspit>();
            raspored.DodajIspit(mockIspit.Object);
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

        /*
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
        }*/

        [TestMethod]
        public void DodajIspit_Overlapping_Throws_WithMocks()
        {
            var mockIspit1 = new Mock<IIspit>();
            var mockIspit2 = new Mock<IIspit>();

            mockIspit1.Setup(m => m.Datum).Returns(today.AddDays(1));
            mockIspit1.Setup(m => m.ProvjeriPreklapanje(It.IsAny<IIspit>())).Returns(true);

            mockIspit2.Setup(m => m.Datum).Returns(today.AddDays(1));
            mockIspit2.Setup(m => m.ProvjeriPreklapanje(It.IsAny<IIspit>())).Returns(true);

            raspored.DodajIspit(mockIspit1.Object);

            Assert.ThrowsException<Exception>(() =>
            {
                raspored.DodajIspit(mockIspit2.Object);
            });
        }


        // -----------------------
        //  PrikaziRaspored tests
        // -----------------------

        [TestMethod]
        public void PrikaziRaspored_NoTermini_EmptyMessage()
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
