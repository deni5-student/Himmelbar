using Himmelbar.Models;
using Himmelbar.Repositories;

namespace Himmelbar.Services
{
    public class InventoryService
    {
        private readonly InventoryRepository inventoryRepo;

        public InventoryService(InventoryRepository inventoryRepo)
        {
            this.inventoryRepo = inventoryRepo;
        }

        public async Task DeductStockAsync(
            IReadOnlyList<CartItem> items)
        {
            var requiredIngredients = new Dictionary<int, decimal>();

            foreach (var item in items)
            {
                var recipe = await inventoryRepo
                    .GetRecipeAsync(item.Product.Id);

                if (recipe.Count == 0)
                {
                    throw new InvalidOperationException(
                        $"Der mangler en opskrift til {item.Product.Name}.");
                }

                foreach (var line in recipe)
                {
                    decimal requiredQuantity =
                        line.Quantity * item.Quantity;

                    if (requiredIngredients.ContainsKey(line.IngredientId))
                    {
                        requiredIngredients[line.IngredientId] +=
                            requiredQuantity;
                    }
                    else
                    {
                        requiredIngredients.Add(
                            line.IngredientId, requiredQuantity);
                    }
                }
            }

            var ingredients =
                await inventoryRepo.GetAllIngredientsAsync();

            // Kontrollér lagerbeholdningen
            foreach (var required in requiredIngredients)
            {
                var ingredient = ingredients.FirstOrDefault(
                    i => i.Id == required.Key);

                if (ingredient == null)
                {
                    throw new InvalidOperationException(
                        "Ingrediensen findes ikke.");
                }

                if (ingredient.StockQuantity < required.Value)
                {
                    throw new InvalidOperationException(
                        $"Ikke nok {ingredient.Name} på lager.");
                }
            }

            // Reducér lagerbeholdningen
            foreach (var required in requiredIngredients)
            {
                var ingredient = ingredients.First(
                    i => i.Id == required.Key);

                ingredient.StockQuantity -= required.Value;
            }
        }
    }
}