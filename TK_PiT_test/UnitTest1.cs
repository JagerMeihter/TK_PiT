using Microsoft.VisualStudio.TestTools.UnitTesting;
using TK_PIT;

namespace TK_PIT_test
{
    [TestClass]
    public class DepositCalculatorTests
    {
        private readonly DepositCalculatorService _service = new DepositCalculatorService();

        [TestMethod]
        public void CalculateSimpleInterest_ValidData_ReturnsCorrectResult()
        {
            double result = _service.CalculateSimpleInterest(100000, 12, 24);
            Assert.AreEqual(24000.00, result, 0.01);
        }

        [TestMethod]
        public void CalculateSimpleInterest_OneMonth_ReturnsCorrectResult()
        {
            double result = _service.CalculateSimpleInterest(100000, 12, 1);
            Assert.AreEqual(1000.00, result, 0.01);
        }

        [TestMethod]
        public void CalculateCompoundInterest_ValidData_ReturnsCorrectResult()
        {
            double result = _service.CalculateCompoundInterest(100000, 12, 24);
            Assert.AreEqual(26973.46, result, 1.0);   // допускаем погрешность ±1 рубль
        }

        [TestMethod]
        public void CalculateCompoundInterest_OneMonth_ReturnsCorrectResult()
        {
            double result = _service.CalculateCompoundInterest(100000, 12, 1);
            Assert.AreEqual(995.02, result, 0.01);
        }

        [TestMethod]
        public void CalculateInterest_ZeroPrincipal_ReturnsZero()
        {
            Assert.AreEqual(0, _service.CalculateSimpleInterest(0, 12, 12), 0.01);
            Assert.AreEqual(0, _service.CalculateCompoundInterest(0, 12, 12), 0.01);
        }
    }
}