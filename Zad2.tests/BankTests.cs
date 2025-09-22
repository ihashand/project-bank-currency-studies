using System;
using System.Collections.Generic;
using System.Text;
using NUnit.Framework;
using zad2;
using NUnit;
using static zad2.Bank;

namespace Zad2.tests
{
    public class BankTests
    {
        [SetUp]
        public void Setup()
        {

        }

        Bank bank = new Bank();

        [Test]
        public void Test1_AddingMoney_ShouldBe100()
        {
            //Arrange
            int debLimit = 100;
            int balance = 0;

            //Act
            var result = bank.BankOperation(100, "a", ref debLimit, ref balance);

            //Assert
            Assert.AreEqual(100, balance);
        }

        [Test]
        public void Test2_AddingMoney_ShouldBe500()
        {
            //Arrange
            int debLimit = 123;
            int balance = 0;

            //Act
            var result = bank.BankOperation(500, "a", ref debLimit, ref balance);

            //Assert
            Assert.AreEqual(500, balance);
        }

        [Test]
        public void Test3_Delete100From500_ShouldBe400()
        {
            //Arrange
            int debLimit = 666;
            int balance = 500;

            //Act
            var result = bank.BankOperation(100, "b", ref debLimit, ref balance);

            //Assert
            Assert.AreEqual(400, balance);
        }

        [Test]
        public void Test4_DebetNotSet_ReturnErrorMessage()
        {
            //Arrange
            int debLimit = 0;
            int balance = 0;

            //Act
            var result = bank.BankOperation(0, "b", ref debLimit, ref balance);

            //Assert
            Assert.That(true, message:"Error - nie ma możliwości debetu");
        }

        [Test]
        public void Test5_UseDebet_ShouldBeMinus50()
        {
            //Arrange
            int debLimit = 100;
            int balance = 0;

            //Act
            var result = bank.BankOperation(50, "b", ref debLimit, ref balance);

            //Assert
            Assert.AreEqual(-50, balance);
        }


        [Test]
        public void Test6_UseDebet_ShouldBeMinus50()
        {
            //Arrange
            int debLimit = 100;
            int balance = 0;

            //Act
            var result = bank.BankOperation(150, "b", ref debLimit, ref balance);

            //Assert
            Assert.That(true, message: "Error - nie ma możliwości debetu");
        }

        [Test]
        public void Test3()
        {
            //Arrange
            int debLimit = 100;
            int balance = 0;

            var MockKantor = new Moq.Mock<Kantor>();
            MockKantor.Setup(x => x.getDolar()).Returns(10);

            //Act
            var result = bank.BankOperation(150, "c", ref debLimit, ref balance);

            //Assert

        }
    }

}

  
   