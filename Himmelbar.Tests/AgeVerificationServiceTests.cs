using Himmelbar.Services;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Himmelbar.Tests
{
    [TestClass]
    public class AgeVerificationServiceTests
    {
        [TestMethod]
        public void AdultCanOrderAlcohol()
        {
            // Arrange
            var service = new AgeVerificationService();

            // Act
            bool result = service.CanOrderProduct(true, true);

            // Assert
            Assert.IsTrue(result);
        }

        [TestMethod]
        public void AdultCanOrderNonAlcoholicProduct()
        {
            var service = new AgeVerificationService();

            bool result = service.CanOrderProduct(true, false);

            Assert.IsTrue(result);
        }

        [TestMethod]
        public void MinorCannotOrderAlcohol()
        {
            var service = new AgeVerificationService();

            bool result = service.CanOrderProduct(false, true);

            Assert.IsFalse(result);
        }

        [TestMethod]
        public void MinorCanOrderNonAlcoholicProduct()
        {
            var service = new AgeVerificationService();

            bool result = service.CanOrderProduct(false, false);

            Assert.IsTrue(result);
        }

        [TestMethod]
        public void UnverifiedGuestCannotOrderAlcohol()
        {
            var service = new AgeVerificationService();

            bool result = service.CanOrderProduct(null, true);

            Assert.IsFalse(result);
        }

        [TestMethod]
        public void UnverifiedGuestCannotOrderNonAlcoholicProduct()
        {
            var service = new AgeVerificationService();

            bool result = service.CanOrderProduct(null, false);

            Assert.IsFalse(result);
        }
    }
}