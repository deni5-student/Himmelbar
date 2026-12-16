using Himmelbar.Models;
using Himmelbar.Services;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Himmelbar.Tests
{
    [TestClass]
    public class CartServiceTests
    {
        [TestMethod]
        public void AddProductAddsItemToCart()
        {
            // Arrange
            var ageService = new AgeVerificationService();
            var cart = new CartService(ageService);

            var product = new Product
            {
                Id = 1,
                Name = "Mojito",
                Price = 95.00m,
                ContainsAlcohol = true
            };

            // Act
            cart.AddProduct(product, true);

            // Assert
            Assert.AreEqual(1, cart.GetItems().Count);
            Assert.AreEqual(1, cart.GetItems()[0].Quantity);
        }
        [TestMethod]
        public void AddSameProductIncreasesQuantity()
        {
            var cart = new CartService(new AgeVerificationService());
            var product = new Product { Id = 1, Price = 95m };

            cart.AddProduct(product, true);
            cart.AddProduct(product, true);

            Assert.AreEqual(1, cart.GetItems().Count);
            Assert.AreEqual(2, cart.GetItems()[0].Quantity);
        }
        [TestMethod]
        public void GetTotalPriceReturnsCorrectAmount()
        {
            var cart = new CartService(new AgeVerificationService());

            var mojito = new Product { Id = 1, Price = 95m };
            var vodka = new Product { Id = 2, Price = 85m };

            cart.AddProduct(mojito, true);
            cart.AddProduct(mojito, true);
            cart.AddProduct(vodka, true);

            Assert.AreEqual(275m, cart.GetTotalPrice());
        }
        [TestMethod]
        public void RemoveProductDecreasesQuantity()
        {
            var cart = new CartService(new AgeVerificationService());
            var product = new Product { Id = 1 };

            cart.AddProduct(product, true);
            cart.AddProduct(product, true);
            cart.RemoveProduct(product);

            Assert.AreEqual(1, cart.GetItems()[0].Quantity);
        }
        [TestMethod]
        public void RemoveProductAtZeroRemovesItem()
        {
            var cart = new CartService(new AgeVerificationService());
            var product = new Product { Id = 1 };

            cart.AddProduct(product, true);
            cart.RemoveProduct(product);

            Assert.AreEqual(0, cart.GetItems().Count);
        }
        [TestMethod]
        public void RemoveProductFromEmptyCart()
        {
            var cart = new CartService(new AgeVerificationService());
            var product = new Product { Id = 1 };

            cart.RemoveProduct(product);

            Assert.AreEqual(0, cart.GetItems().Count);
            Assert.AreEqual(0m, cart.GetTotalPrice());
        }
        [TestMethod]
        public void MinorCannotAddAlcoholToCart()
        {
            var cart = new CartService(new AgeVerificationService());

            var product = new Product
            {
                Id = 1,
                ContainsAlcohol = true
            };

            cart.AddProduct(product, false);

            Assert.AreEqual(0, cart.GetItems().Count);
        }
        [TestMethod]
        public void MinorCanAddNonAlcoholicProduct()
        {
            var cart = new CartService(new AgeVerificationService());

            var product = new Product
            {
                Id = 1,
                ContainsAlcohol = false
            };

            cart.AddProduct(product, false);

            Assert.AreEqual(1, cart.GetItems().Count);
        }
    }
}