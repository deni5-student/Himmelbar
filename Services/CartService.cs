using Himmelbar.Models;

namespace Himmelbar.Services
{
    public class CartService
    {
        private List<CartItem> items = new();

        private readonly AgeVerificationService ageService;

        public CartService(AgeVerificationService ageService)
        {
            this.ageService = ageService;
        }

        public IReadOnlyList<CartItem> GetItems()
        {
            return items.AsReadOnly();
        }

        public void AddProduct(Product product, bool? isOver18)
        {
            if (!ageService.CanOrderProduct(isOver18, product.ContainsAlcohol))
            {
                return;
            }

            var item = items.FirstOrDefault(
                i => i.Product.Id == product.Id);

            if (item != null)
            {
                item.Quantity++;
            }
            else
            {
                items.Add(new CartItem
                {
                    Product = product,
                    Quantity = 1
                });
            }
        }

        public void RemoveProduct(Product product)
        {
            var item = items.FirstOrDefault(
                i => i.Product.Id == product.Id);

            if (item != null)
            {
                item.Quantity--;

                if (item.Quantity <= 0)
                {
                    items.Remove(item);
                }
            }
        }

        public decimal GetTotalPrice()
        {
            return items.Sum(i => i.TotalPrice);
        }
        public void Clear()
        {
            items.Clear();
        }
    }
}