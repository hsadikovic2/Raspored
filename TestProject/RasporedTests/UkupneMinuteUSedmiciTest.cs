using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using Raspored.Interfaces;
using System;

namespace RasporedTests
{
    [TestClass]
    public class UkupneMinuteUSedmiciTest
    {
        private Raspored.Raspored raspored;

        [TestInitialize]
        public void Setup()
        {
            raspored = new Raspored.Raspored();
        }

        private ITerminUcenja CreateMockTermin(DateOnly date, int minutes)
        {
            var m = new Mock<ITerminUcenja>();
            m.Setup(t => t.Datum).Returns(date);
            m.Setup(t => t.TrajanjeMin).Returns(minutes);
            return m.Object;
        }

        // ───────────────────────────────────────────────
        [TestMethod]
        public void UkupneMinuteUSedmici_EmptyWeek_ReturnsZero()
        {
            int result = raspored.IzracunajUkupneMinuteUSedmici(2025, 10);
            Assert.AreEqual(0, result);
        }

        // ───────────────────────────────────────────────
        [TestMethod]
        public void UkupneMinuteUSedmici_SingleTerminInWeek_SumsCorrectly()
        {
            raspored.Termini.Add(CreateMockTermin(new DateOnly(2025, 3, 4), 90));
            int result = raspored.IzracunajUkupneMinuteUSedmici(2025, 10);
            Assert.AreEqual(90, result);
        }

        // ───────────────────────────────────────────────
        [TestMethod]
        public void UkupneMinuteUSedmici_MultipleTerminSameWeek_SumsAll()
        {
            raspored.Termini.Add(CreateMockTermin(new DateOnly(2025, 3, 3), 60));
            raspored.Termini.Add(CreateMockTermin(new DateOnly(2025, 3, 5), 120));
            raspored.Termini.Add(CreateMockTermin(new DateOnly(2025, 3, 9), 30));

            int result = raspored.IzracunajUkupneMinuteUSedmici(2025, 10);

            Assert.AreEqual(210, result); // 60 + 120 + 30
        }

        // ───────────────────────────────────────────────
        [TestMethod]
        public void UkupneMinuteUSedmici_TerminOutsideWeek_IsIgnored()
        {
            raspored.Termini.Add(CreateMockTermin(new DateOnly(2025, 3, 4), 60));   // week 10
            raspored.Termini.Add(CreateMockTermin(new DateOnly(2025, 3, 25), 90));  // week 13, ignore

            int result = raspored.IzracunajUkupneMinuteUSedmici(2025, 10);

            Assert.AreEqual(60, result);
        }
    }
}
