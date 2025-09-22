using Moq;
using NUnit.Framework;
using static zad2.Bank;

namespace Zad2.tests
{
    public class KantorTests
    {
        private Mock<Kantor> kantor;

        [SetUp]
        public void Setup()
        {
            kantor = new Mock<Kantor>();
        }

        [Test]
        public void Test1_DollarCurrencyChange_ShouldBe10()
        {
            //Arrange
            kantor.Setup(x => x.getDolar()).Returns(10);

            //Act
            int result = kantor.Object.getDolar();
            
            //Assert
            Assert.AreEqual(10, result);
        }

        [Test]
        public void Test2_FuntCurrencyChange_ShouldBe66()
        {
            //Arrange
            kantor.Setup(x => x.getFunt()).Returns(66);

            //Act
            int result = kantor.Object.getFunt();

            //Assert
            Assert.AreEqual(66, result);
        }

        [Test]
        public void Test3_EuroCurrencyChange_ShouldBe321321()
        {
            //Arrange
            kantor.Setup(x => x.getEuro()).Returns(321321);

            //Act
            int result = kantor.Object.getEuro();

            //Assert
            Assert.AreEqual(321321, result);
        }
    }
}
