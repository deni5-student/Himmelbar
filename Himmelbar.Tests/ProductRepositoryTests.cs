using Himmelbar.Repositories;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Himmelbar.Tests
{
    [TestClass]
    public class ProductRepositoryTests
    {
        [TestMethod]
        public void GetAllReturnsProducts()
        {
            // Arrange
            var repository = new ProductRepository();

            // Act
            var products = repository.GetAll();

            // Assert
            Assert.IsTrue(products.Count > 0);
        }
        [TestMethod]
        public void AllProductsHaveValidPrice()
        {
            var repository = new ProductRepository();

            var products = repository.GetAll();

            Assert.IsTrue(products.All(p => p.Price > 0));
        }

        [TestMethod]
        public void AllProductsHaveUniqueIds()
        {
            var repository = new ProductRepository();

            var products = repository.GetAll();

            Assert.AreEqual(
                products.Count,
                products.Select(p => p.Id).Distinct().Count());
        }
    }
}