using Himmelbar.Data;
using Himmelbar.Models;
using Microsoft.EntityFrameworkCore;

namespace Himmelbar.Repositories
{
    public class InventoryRepository
    {
        private readonly ApplicationDbContext context;

        public InventoryRepository(ApplicationDbContext context)
        {
            this.context = context;
        }

        public async Task<List<Ingredient>> GetAllIngredientsAsync()
        {
            return await context.Ingredients.ToListAsync();
        }

        public async Task<List<RecipeLine>> GetRecipeAsync(int productId)
        {
            return await context.RecipeLines
                .Where(r => r.ProductId == productId)
                .ToListAsync();
        }
    }
}