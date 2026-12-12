using Himmelbar.Models;

namespace Himmelbar.Repositories
{
    public class ProductRepository
    {
        private List<Product> products = new List<Product>()
        {
            new Product
            {
                Id = 1,
                Name = "Mojito",
                Description = "Rom, lime, mynte og danskvand",
                Price = 95.00m,
                ContainsAlcohol = true
            },
            new Product
            {
                Id = 2,
                Name = "Vodka Lemon",
                Description = "Vodka og bitter lemon",
                Price = 85.00m,
                ContainsAlcohol = true
            },
            new Product
            {
                Id = 3,
                Name = "Virgin Mojito",
                Description = "Lime, mynte og danskvand",
                Price = 65.00m,
                ContainsAlcohol = false
            }
        };

        public List<Product> GetAll()
        {
            return products;
        }
    }
}