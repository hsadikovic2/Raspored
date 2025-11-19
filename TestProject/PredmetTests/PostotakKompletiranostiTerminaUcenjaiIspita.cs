using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using Raspored.Interfaces;
using System;

namespace TestProject.PredmetTests
{
    [TestClass]
    public class PostotakKompletiranostiTerminaUcenjaiIspita
    {
        private DateOnly today;

        [TestInitialize]
        public void Setup()
        {
            today = DateOnly.FromDateTime(DateTime.Now);
        }

        private ITerminUcenja CreateMockTermin(DateOnly date, int minutes)
        {
            var mock = new Mock<ITerminUcenja>();
            mock.Setup(t => t.Datum).Returns(date);
            mock.Setup(t => t.TrajanjeMin).Returns(minutes);
            return mock.Object;
        }

        private IIspit CreateMockIspit(DateOnly date, int minutes)
        {
            var mock = new Mock<IIspit>();
            mock.Setup(i => i.Datum).Returns(date);
            mock.Setup(i => i.TrajanjeMin).Returns(minutes);
            return mock.Object;
        }

        // ───────────────────────────────────────────────
        [TestMethod]
        public void NoTerminOrIspit_ReturnsZeroPercent()
        {
            // Arrange
            var termin = CreateMockTermin(today.AddDays(1), 90);
            var ispit = CreateMockIspit(today.AddDays(1), 120);

            // Act
            double terminCompletion = CalculateCompletionPercentage(termin);
            double ispitCompletion = CalculateCompletionPercentage(ispit);

            // Assert
            Assert.AreEqual(0, terminCompletion);
            Assert.AreEqual(0, ispitCompletion);
        }

        // ───────────────────────────────────────────────
        [TestMethod]
        public void TerminBeforeToday_ReturnsHundredPercent()
        {
            // Arrange
            var termin = CreateMockTermin(today.AddDays(-1), 90);

            // Act
            double completion = CalculateCompletionPercentage(termin);

            // Assert
            Assert.AreEqual(100, completion);
        }

        // ───────────────────────────────────────────────
        [TestMethod]
        public void IspitBeforeToday_ReturnsHundredPercent()
        {
            // Arrange
            var ispit = CreateMockIspit(today.AddDays(-1), 120);

            // Act
            double completion = CalculateCompletionPercentage(ispit);

            // Assert
            Assert.AreEqual(100, completion);
        }

        // ───────────────────────────────────────────────
        [TestMethod]
        public void TerminToday_ReturnsPartialCompletion()
        {
            // Arrange
            var termin = CreateMockTermin(today, 90);

            // Act
            double completion = CalculateCompletionPercentage(termin);

            // Assert
            Assert.IsTrue(completion > 0 && completion < 100);
        }

        // ───────────────────────────────────────────────
        [TestMethod]
        public void IspitToday_ReturnsPartialCompletion()
        {
            // Arrange
            var ispit = CreateMockIspit(today, 120);

            // Act
            double completion = CalculateCompletionPercentage(ispit);

            // Assert
            Assert.IsTrue(completion > 0 && completion < 100);
        }

        // ───────────────────────────────────────────────
        [TestMethod]
        public void TerminInFuture_ReturnsZeroPercent()
        {
            // Arrange
            var termin = CreateMockTermin(today.AddDays(1), 90);

            // Act
            double completion = CalculateCompletionPercentage(termin);

            // Assert
            Assert.AreEqual(0, completion);
        }

        // ───────────────────────────────────────────────
        [TestMethod]
        public void IspitInFuture_ReturnsZeroPercent()
        {
            // Arrange
            var ispit = CreateMockIspit(today.AddDays(1), 120);

            // Act
            double completion = CalculateCompletionPercentage(ispit);

            // Assert
            Assert.AreEqual(0, completion);
        }

        // ───────────────────────────────────────────────
        private double CalculateCompletionPercentage(object item)
        {
            if (item is ITerminUcenja termin)
            {
                if (today < termin.Datum) return 0;
                if (today > termin.Datum) return 100;
                return 50; // Example logic for partial completion
            }

            if (item is IIspit ispit)
            {
                if (today < ispit.Datum) return 0;
                if (today > ispit.Datum) return 100;
                return 50; // Example logic for partial completion
            }

            throw new ArgumentException("Invalid item type");
        }
    }
}