using Himmelbar.Models;
using Himmelbar.Repositories;
using System.Security.Claims;
using System.Text.RegularExpressions;

namespace Himmelbar.Services
{
    public class OrderService
    {
        private readonly OrderRepository orderRepo;
        private readonly TableRepository tableRepo;
        private readonly AgeVerificationService ageService;

        private readonly InventoryService inventoryService;

        public OrderService(
            OrderRepository orderRepo,
            TableRepository tableRepo,
            AgeVerificationService ageService,
            InventoryService inventoryService)
        {
            this.orderRepo = orderRepo;
            this.tableRepo = tableRepo;
            this.ageService = ageService;
            this.inventoryService = inventoryService;
        }

        public async Task<Order> CreateOrderAsync(
            ClaimsPrincipal user,
            int tableId,
            IReadOnlyList<CartItem> items,
            bool? isOver18,
            string? phoneNumber = null)
        {
            string? guestId = user.Identity?.IsAuthenticated == true
            ? user.FindFirstValue(ClaimTypes.NameIdentifier)
            : null;

            phoneNumber = phoneNumber?.Trim();

            if (string.IsNullOrEmpty(phoneNumber) ||
                !Regex.IsMatch(phoneNumber, @"^[0-9]{8}$"))
            {
                throw new InvalidOperationException(
                    "Indtast et gyldigt telefonnummer på 8 cifre.");
            }

            var table = tableRepo.GetById(tableId);

            if (table == null || !table.IsActive)
            {
                throw new InvalidOperationException(
                    "Bordet findes ikke eller er ikke aktivt.");
            }

            if (items.Count == 0)
            {
                throw new InvalidOperationException(
                    "Indkøbskurven er tom.");
            }

            foreach (var item in items)
            {
                if (!ageService.CanOrderProduct(
                    isOver18, item.Product.ContainsAlcohol))
                {
                    throw new InvalidOperationException(
                        "Alderskravet er ikke opfyldt.");
                }
            }

            var order = new Order
            {
                GuestId = guestId,
                PhoneNumber = phoneNumber,
                TableId = tableId,
                OrderLines = items.Select(item => new OrderLine
                {
                    ProductId = item.Product.Id,
                    ProductName = item.Product.Name,
                    Quantity = item.Quantity,
                    UnitPrice = item.Product.Price
                }).ToList()
            };

            await inventoryService.DeductStockAsync(items);

            await orderRepo.AddAsync(order);

            return order;
        }
    }
}