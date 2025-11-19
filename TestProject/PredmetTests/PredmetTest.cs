using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using Raspored;
using Raspored.Interfaces;
using static System.Runtime.InteropServices.JavaScript.JSType;


namespace TestProject.PredmetTests
{
    [TestClass]
    public class PredmetTest
    {
        private Predmet globalPredmet;

        [TestInitialize]
        public void TestInitialize()
        {
            globalPredmet = new Predmet("Osnove elektrotehnike", 7, "OE541", 25, 15);
        }


        [TestMethod]
        public void Konstruktor_ValidniParametri_KreiraObjekat()
        {
            Predmet predmet = new Predmet("Matematika", 6, "MAT101", 30, 15);

            Assert.AreEqual("Matematika", predmet.Naziv);
            Assert.AreEqual(6, predmet.Ects);  
            Assert.AreEqual("MAT101", predmet.Kod);
            Assert.AreEqual(30, predmet.BrojPredavanja);
            Assert.AreEqual(15, predmet.BrojLabova);
            Assert.IsTrue(predmet.Termini.Count == 0);
            Assert.IsTrue(predmet.Ispiti.Count == 0);
        }


        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void Konstruktor_PrazanNaziv_BacaIzuzetak()
        {
            Predmet predmet = new Predmet("  ", 6, "MAT101", 30, 15);
        }


        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void Konstruktor_NullKod_BacaIzuzetak()
        {
            Predmet predmet = new Predmet("Matematika", 6, null, 30, 15);
        }


        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void Konstruktor_NegativanEcts_BacaIzuzetak()
        {
            Predmet predmet = new Predmet("Matematika", -2, "MAT101", 30, 15);
        }


        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void Konstruktor_NegativanBrojPredavanja_BacaIzuzetak()
        {
            Predmet predmet = new Predmet("Matematika", 6, "MAT101", -21, 15);
        }


        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void Konstruktor_NegativanBrojLabova_BacaIzuzetak()
        {
            Predmet predmet = new Predmet("Matematika", 6, "MAT101", 30, -4);
        }


        [TestMethod]
        public void Prikazi_VracaIspravanString()
        {
            string expected = "Predmet: Osnove elektrotehnike, ECTS: 7, Kod: OE541, Broj predavanja: 25, Broj labova: 15\n" +
                              "Termini učenja:\n" +
                              "Ispiti:\n";

            string actual = globalPredmet.Prikazi();

            Assert.AreEqual(expected, actual);
        }


        [TestMethod]
        [DataRow("Algoritmi i strukture podataka", 5, "ASP512", 30, 20, "lagan")]
        [DataRow("Osnove baza podataka", 6, "OBP112", 35, 38, "srednji")]
        [DataRow("Logički dizajn", 4, "LD983", 18, 24, "tezak")]
        [DataRow("Diskretna matematika", 8, "DM662", 50, 40, "težak")]
        public void PreporuciBrojTermina_ValidniUlazi_VracaIspravneVrijednosti(string naziv, int ects, string kod, int brojPredavanja, int brojLabova, string tezinaPredmeta)
        {
            Predmet predmet = new Predmet(naziv, ects, kod, brojPredavanja, brojLabova);

            var (sedmicno, mjesecno, semestralno) = predmet.PreporuciBrojTermina(tezinaPredmeta);

            int faktorTezine = tezinaPredmeta.ToLower() == "lagan" ? 0 :
                               tezinaPredmeta.ToLower() == "srednji" ? 2 : 5;

            float expectedSemestralno = ects * (25 + faktorTezine) - brojPredavanja - brojLabova;
            float expectedMjesecno = expectedSemestralno / 4;
            float expectedSedmicno = expectedSemestralno / 15;

            Assert.AreEqual(expectedSedmicno, sedmicno, 0.0001);
            Assert.AreEqual(expectedMjesecno, mjesecno, 0.0001);
            Assert.AreEqual(expectedSemestralno, semestralno, 0.0001);
        }


        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void PreporuciBrojTermina_NepoznataTezina_BacaIzuzetak()
        {
            globalPredmet.PreporuciBrojTermina("ez");
        }


        internal class XmlTestData
        {
            public List<TerminUcenja> TerminUcenjaList { get; set; }
            public List<Ispit> IspitList { get; set; }
            public List<TerminUcenja> ExpectedTerminUcenjaList { get; set; }
            public List<Ispit> ExpectedIspitList { get; set; }
        }

        internal static class XmlParser
        {
            public static IEnumerable<XmlTestData> GetTestCases(string filePath)
            {
                var doc = XDocument.Load(filePath);

                foreach (var testNode in doc.Descendants("TestCase"))
                {
                    List<TerminUcenja> terminList = ParseTerminList(testNode.Element("TerminUcenjaList"));
                    List<Ispit> ispitList = ParseIspitList(testNode.Element("IspitList"));
                    List<TerminUcenja> expectedTerminList = ParseTerminList(testNode.Element("ExpectedTerminUcenjaList"));
                    List<Ispit> expectedIspitList = ParseIspitList(testNode.Element("ExpectedIspitList"));

                    yield return new XmlTestData
                    {
                        TerminUcenjaList = terminList,
                        IspitList = ispitList,
                        ExpectedTerminUcenjaList = expectedTerminList,
                        ExpectedIspitList = expectedIspitList
                    };
                }
            }

            private static List<TerminUcenja> ParseTerminList(XElement element)
            {
                return element.Elements("TerminUcenja")
                              .Select(t => new TerminUcenja(
                                  t.Element("PredmetNaziv").Value,
                                  DateOnly.Parse(t.Element("Datum").Value),
                                  TimeOnly.Parse(t.Element("Pocetak").Value),
                                  int.Parse(t.Element("TrajanjeMin").Value),
                                  t.Element("Tema").Value,
                                  t.Element("MetodaRaspodjele").Value,
                                  t.Element("Blokovi")
                                             .Elements("Blok")
                                             .Select(b => (int.Parse(b.Element("Index").Value), b.Element("Naziv").Value))
                                             .ToList()
                              )).ToList();
            }

            private static List<Ispit> ParseIspitList(XElement element)
            {
                return element.Elements("Ispit")
                              .Select(i => new Ispit(
                                  i.Element("PredmetNaziv").Value,
                                  DateOnly.Parse(i.Element("Datum").Value),
                                  TimeOnly.Parse(i.Element("Pocetak").Value),
                                  int.Parse(i.Element("TrajanjeMin").Value),
                                  int.Parse(i.Element("BodoviIspita").Value),
                                  i.Element("TehnikaProvjere").Value
                              )).ToList();
            }
        }


        public static IEnumerable<object[]> GetXmlData()
        {
            string fileName = "SortTestData.xml";
            string path = Path.Combine(
                AppContext.BaseDirectory,
                "PredmetTests",
                fileName
            );
            foreach (var testCase in XmlParser.GetTestCases(path))
            {
                yield return new object[]
                {
                    testCase.TerminUcenjaList,
                    testCase.IspitList,
                    testCase.ExpectedTerminUcenjaList,
                    testCase.ExpectedIspitList
                };
            }
        }

        
        [DataTestMethod]
        [DynamicData(nameof(GetXmlData), DynamicDataSourceType.Method)]
        public void Sortiraj_XmlIspravniPodaci_SortiraniTerminiIspiti(
            List<TerminUcenja> termini,
            List<Ispit> ispiti,
            List<TerminUcenja> expectedTermini,
            List<Ispit> expectedIspiti)
        {   
            foreach (var termin in termini)
            {
                globalPredmet.DodajTermin(termin);
            }
            foreach (var ispit in ispiti)
            {
                globalPredmet.DodajIspit(ispit);
            }

            globalPredmet.Sortiraj();

            for (int i = 0; i < expectedTermini.Count; i++)
            {
                var exp = expectedTermini[i];
                var act = globalPredmet.Termini[i];

                Assert.AreEqual(exp.PredmetNaziv, act.PredmetNaziv);
                Assert.AreEqual(exp.Datum, act.Datum);
                Assert.AreEqual(exp.Pocetak, act.Pocetak);
                Assert.AreEqual(exp.TrajanjeMin, act.TrajanjeMin);
                Assert.AreEqual(exp.Tema, act.Tema);
                Assert.AreEqual(exp.MetodaRaspodjele, act.MetodaRaspodjele);
                CollectionAssert.AreEqual(
                    exp.Blokovi.Select(b => b.Item1).ToList(),
                    act.Blokovi.Select(b => b.Item1).ToList());
                CollectionAssert.AreEqual(
                    exp.Blokovi.Select(b => b.Item2).ToList(),
                    act.Blokovi.Select(b => b.Item2).ToList());
            }

            for (int i = 0; i < expectedIspiti.Count; i++)
            {
                var exp = expectedIspiti[i];
                var act = globalPredmet.Ispiti[i];

                Assert.AreEqual(exp.PredmetNaziv, act.PredmetNaziv);
                Assert.AreEqual(exp.Datum, act.Datum);
                Assert.AreEqual(exp.Pocetak, act.Pocetak);
                Assert.AreEqual(exp.TrajanjeMin, act.TrajanjeMin);
                Assert.AreEqual(exp.BodoviIspita, act.BodoviIspita);
                Assert.AreEqual(exp.TehnikaProvjere, act.TehnikaProvjere);
            }
        }
      

        [TestMethod]
        public void DodajTermin_MockObjectValidan_DodajeTermin()
        {
            var mock = new Moq.Mock<ITerminUcenja>();
            mock.SetupGet(t => t.MetodaRaspodjele).Returns("pomodorro");
            mock.SetupGet(t => t.PredmetNaziv).Returns(globalPredmet.Naziv);

            globalPredmet.DodajTermin(mock.Object);

            Assert.AreEqual(1, globalPredmet.Termini.Count);
            Assert.AreEqual("pomodorro", globalPredmet.Termini[0].MetodaRaspodjele);
        }


        [TestMethod]
        public void DodajTermin_RazlicitNazivPredmeta_NeDodajeTerminUcenja()
        {
            var termin = new TerminUcenja("Drugi predmet", DateOnly.FromDateTime(DateTime.Now.AddDays(1)), TimeOnly.FromDateTime(DateTime.Now), 60, "Tema", "Metoda", new List<(int, string)>());
            globalPredmet.DodajTermin(termin);

            Assert.AreEqual(0, globalPredmet.Termini.Count);
        }


        [TestMethod]
        public void DodajIspit_MockObjectValidan_DodajeIspit()
        {
            var mock = new Moq.Mock<IIspit>();
            mock.SetupGet(t => t.BodoviIspita).Returns(40);
            mock.SetupGet(t => t.PredmetNaziv).Returns(globalPredmet.Naziv);

            globalPredmet.DodajIspit(mock.Object);

            Assert.AreEqual(1, globalPredmet.Ispiti.Count);
            Assert.AreEqual(40, globalPredmet.Ispiti[0].BodoviIspita);
        }


        [TestMethod]
        public void DodajIspit_RazlicitNazivPredmeta_NeDodajeIspit()
        {
            var ispit = new Ispit("Drugi predmet", DateOnly.FromDateTime(DateTime.Now.AddDays(2)), TimeOnly.FromDateTime(DateTime.Now), 90, 50, "Usmeni");
            globalPredmet.DodajIspit(ispit);

            Assert.AreEqual(0, globalPredmet.Ispiti.Count);
        }


        [TestMethod]
        public void IzbrisiTermin_PostojeciTermin_BriseTermin()
        {
            var termin = new TerminUcenja(globalPredmet.Naziv, DateOnly.FromDateTime(DateTime.Now.AddDays(1)), TimeOnly.FromDateTime(DateTime.Now), 60, "Tema", "Metoda", new List<(int, string)>());
            globalPredmet.DodajTermin(termin);

            globalPredmet.IzbrisiTermin(termin.Id);

            Assert.AreEqual(0, globalPredmet.Termini.Count);
        }


        [TestMethod]
        public void IzbrisiTermin_NepostojeciTermin_NeBriseTermin()
        {
            var termin = new TerminUcenja(globalPredmet.Naziv, DateOnly.FromDateTime(DateTime.Now.AddDays(1)), TimeOnly.FromDateTime(DateTime.Now), 60, "Tema", "Metoda", new List<(int, string)>());
            globalPredmet.DodajTermin(termin);

            globalPredmet.IzbrisiTermin(termin.Id + 1);

            Assert.AreEqual(1, globalPredmet.Termini.Count);
        }


        [TestMethod]
        public void IzbrisiIspit_PostojeciIspit_BriseIspit()
        {
            var ispit = new Ispit(globalPredmet.Naziv, DateOnly.FromDateTime(DateTime.Now.AddDays(2)), TimeOnly.FromDateTime(DateTime.Now), 90, 50, "Usmeni");
            globalPredmet.DodajIspit(ispit);

            globalPredmet.IzbrisiIspit(ispit.Id);

            Assert.AreEqual(0, globalPredmet.Ispiti.Count);
        }


        [TestMethod]
        public void IzbrisiIspit_NepostojeciIspit_NeBriseIspit()
        {
            var ispit = new Ispit(globalPredmet.Naziv, DateOnly.FromDateTime(DateTime.Now.AddDays(2)), TimeOnly.FromDateTime(DateTime.Now), 90, 50, "Usmeni");
            globalPredmet.DodajIspit(ispit);

            globalPredmet.IzbrisiIspit(ispit.Id + 1);

            Assert.AreEqual(1, globalPredmet.Ispiti.Count);
        }
    }
}
