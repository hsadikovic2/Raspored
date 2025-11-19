using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using Raspored;
using Raspored.Interfaces;
using System;
using System.Runtime.Intrinsics.Arm;

namespace TestProject.PredmetTests
{
    [TestClass]
    public class PostotakKompletiranostiTerminaUcenjaiIspita
    {
        private Predmet predmet;
        private DateOnly today = DateOnly.FromDateTime(DateTime.Now);
        private static double epsilon = 0.0001;

        [TestInitialize]
        public void Setup()
        {
            predmet = new Predmet("Matematika", 5, "Mat101", 40, 30);
        }

        private ITerminUcenja CreateMockTermin(DateOnly date, int minutes)
        {
            var mock = new Mock<ITerminUcenja>();
            mock.Setup(t => t.Datum).Returns(date);
            mock.Setup(t => t.TrajanjeMin).Returns(minutes);
            mock.Setup(t => t.PredmetNaziv).Returns("Matematika");
            return mock.Object;
        }

        private IIspit CreateMockIspit(DateOnly date, int minutes)
        {
            var mock = new Mock<IIspit>();
            mock.Setup(i => i.Datum).Returns(date);
            mock.Setup(i => i.TrajanjeMin).Returns(minutes);
            mock.Setup(t => t.PredmetNaziv).Returns("Matematika");
            return mock.Object;
        }

        // ───────────────────────────────────────────────
        [TestMethod]
        public void IzracunajPostotakKompletiranosti_SviTerminiIspitiUBuducnosti_Vraca0()
        {
            // Arrange
            var termin1 = CreateMockTermin(today.AddDays(1), 90);
            var termin2 = CreateMockTermin(today.AddDays(3), 90);
            var ispit = CreateMockIspit(today.AddDays(1), 120);

            predmet.DodajTermin(termin1);
            predmet.DodajTermin(termin2);
            predmet.DodajIspit(ispit);

            double postotak = predmet.IzracunajPostotakKompletiranosti();

            // Assert
            Assert.AreEqual(0.0, postotak, epsilon);
        }

        // ───────────────────────────────────────────────
        [TestMethod]
        public void IzracunajPostotakKompletiranosti_TerminPrijeDanas_Vraca100()
        {
            // Arrange
            var termin = CreateMockTermin(today.AddDays(-1), 90);

            predmet.DodajTermin(termin);

            // Act
            double postotak = predmet.IzracunajPostotakKompletiranosti();

            // Assert
            Assert.AreEqual(100.0, postotak, epsilon);
        }

        // ───────────────────────────────────────────────
        [TestMethod]
        public void IzracunajPostotakKompletiranosti_IspitPrijeDanas_Vraca100()
        {
            // Arrange
            var ispit = CreateMockIspit(today.AddDays(-1), 120);

            predmet.DodajIspit(ispit);

            // Act
            double postotak = predmet.IzracunajPostotakKompletiranosti();

            // Assert
            Assert.AreEqual(100, postotak, epsilon);
        }

        // ───────────────────────────────────────────────
        [TestMethod]
        public void IzracunajPostotakKompletiranosti_PolovinaTerminaIspitaUProslosti_Vraca50()
        {
            // Arrange
            var termin1 = CreateMockTermin(today.AddDays(1), 90);
            var termin2 = CreateMockTermin(today.AddDays(-3), 90);
            var ispit1 = CreateMockIspit(today.AddDays(5), 120);
            var ispit2 = CreateMockIspit(today.AddDays(-2), 120);

            predmet.DodajTermin(termin1);
            predmet.DodajTermin(termin2);
            predmet.DodajIspit(ispit1);
            predmet.DodajIspit(ispit2);

            double postotak = predmet.IzracunajPostotakKompletiranosti();

            // Assert
            Assert.AreEqual(50.0, postotak, epsilon);
        }

        // ───────────────────────────────────────────────
        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void IzracunajPostotakKompletiranosti_TerminiIIspitiPrazni_BacaIzuzetak()
        {
            predmet.IzracunajPostotakKompletiranosti();
        }
    }
}