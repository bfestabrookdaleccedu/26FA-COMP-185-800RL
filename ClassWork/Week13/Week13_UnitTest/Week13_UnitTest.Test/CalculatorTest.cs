using Microsoft.CodeCoverage.Core.Reports.Cobertura;

namespace Week13_UnitTest.Test
{
    [TestClass]
    public sealed class Week13_UnitTestTest
    {
        [TestMethod]
        public void Add_TwoPositiveNumbers_ReturnsSum()
        {
            //Arrange
            var calc = new Calculator();
            int num1 = 6;
            int num2 = 7;
            int expectedSum = 13;
            //int sum = num1 + num2;

            //Act
            int result = calc.Add(num1, num2);

            //Assert
            Assert.AreEqual(expectedSum, result);
        }

        [TestMethod]
        public void Divide_ByZero_ThrowsDivideByZeroException()
        {
            //Arrange
            var calc = new Calculator();
            int num1 = 1;
            int num2 = 0;

            //Act/Assert
            Assert.Throws<DivideByZeroException>(() => calc.Divide(num1, num2));
        }
    }
}
