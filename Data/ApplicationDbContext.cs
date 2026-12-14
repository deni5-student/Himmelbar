using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Himmelbar.Models;

namespace Himmelbar.Data
{
    public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : IdentityDbContext<ApplicationUser>(options)
    {
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderLine> OrderLines { get; set; }
        public DbSet<Ingredient> Ingredients { get; set; }
        public DbSet<RecipeLine> RecipeLines { get; set; }
        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<OrderLine>()
                .Property(line => line.UnitPrice)
                .HasPrecision(18, 2);

            builder.Entity<Order>()
                .HasMany(order => order.OrderLines)
                .WithOne()
                .HasForeignKey(line => line.OrderId);

            builder.Entity<Order>()
                .HasOne<ApplicationUser>()
                .WithMany()
                .HasForeignKey(order => order.GuestId)
                .IsRequired(false);

            builder.Entity<Ingredient>()
                .Property(i => i.StockQuantity)
                .HasPrecision(18, 2)
                .IsConcurrencyToken();

            builder.Entity<RecipeLine>()
                .Property(r => r.Quantity)
                .HasPrecision(18, 2);

            builder.Entity<RecipeLine>()
                .HasOne<Ingredient>()
                .WithMany()
                .HasForeignKey(r => r.IngredientId);

            builder.Entity<Ingredient>().HasData(
    new Ingredient
    {
        Id = 1,
        Name = "Rom",
        StockQuantity = 700,
        Unit = "ml"
    },
    new Ingredient
    {
        Id = 2,
        Name = "Limejuice",
        StockQuantity = 500,
        Unit = "ml"
    },
    new Ingredient
    {
        Id = 3,
        Name = "Mynte",
        StockQuantity = 100,
        Unit = "blade"
    },
    new Ingredient
    {
        Id = 4,
        Name = "Danskvand",
        StockQuantity = 2000,
        Unit = "ml"
    },
    new Ingredient
    {
        Id = 5,
        Name = "Vodka",
        StockQuantity = 700,
        Unit = "ml"
    },
    new Ingredient
    {
        Id = 6,
        Name = "Bitter lemon",
        StockQuantity = 1500,
        Unit = "ml"
    }
);

            builder.Entity<RecipeLine>().HasData(

    // Mojito
    new RecipeLine
    {
        Id = 1,
        ProductId = 1,
        IngredientId = 1,
        Quantity = 40
    },
    new RecipeLine
    {
        Id = 2,
        ProductId = 1,
        IngredientId = 2,
        Quantity = 25
    },
    new RecipeLine
    {
        Id = 3,
        ProductId = 1,
        IngredientId = 3,
        Quantity = 8
    },
    new RecipeLine
    {
        Id = 4,
        ProductId = 1,
        IngredientId = 4,
        Quantity = 100
    },

    // Vodka Lemon
    new RecipeLine
    {
        Id = 5,
        ProductId = 2,
        IngredientId = 5,
        Quantity = 40
    },
    new RecipeLine
    {
        Id = 6,
        ProductId = 2,
        IngredientId = 6,
        Quantity = 120
    },

    // Virgin Mojito
    new RecipeLine
    {
        Id = 7,
        ProductId = 3,
        IngredientId = 2,
        Quantity = 25
    },
    new RecipeLine
    {
        Id = 8,
        ProductId = 3,
        IngredientId = 3,
        Quantity = 8
    },
    new RecipeLine
    {
        Id = 9,
        ProductId = 3,
        IngredientId = 4,
        Quantity = 140
    }
);
        }
    }
}
