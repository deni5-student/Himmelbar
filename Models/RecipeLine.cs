namespace Himmelbar.Models
{
    public class RecipeLine
    {
        public int Id { get; set; }

        public int ProductId { get; set; }

        public int IngredientId { get; set; }

        public decimal Quantity { get; set; }
    }
}