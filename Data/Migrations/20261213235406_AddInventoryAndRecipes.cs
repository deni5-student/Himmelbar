using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Himmelbar.Migrations
{
    /// <inheritdoc />
    public partial class AddInventoryAndRecipes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Ingredients",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    StockQuantity = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    Unit = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Ingredients", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "RecipeLines",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ProductId = table.Column<int>(type: "int", nullable: false),
                    IngredientId = table.Column<int>(type: "int", nullable: false),
                    Quantity = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RecipeLines", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RecipeLines_Ingredients_IngredientId",
                        column: x => x.IngredientId,
                        principalTable: "Ingredients",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Ingredients",
                columns: new[] { "Id", "Name", "StockQuantity", "Unit" },
                values: new object[,]
                {
                    { 1, "Rom", 700m, "ml" },
                    { 2, "Limejuice", 500m, "ml" },
                    { 3, "Mynte", 100m, "blade" },
                    { 4, "Danskvand", 2000m, "ml" },
                    { 5, "Vodka", 700m, "ml" },
                    { 6, "Bitter lemon", 1500m, "ml" }
                });

            migrationBuilder.InsertData(
                table: "RecipeLines",
                columns: new[] { "Id", "IngredientId", "ProductId", "Quantity" },
                values: new object[,]
                {
                    { 1, 1, 1, 40m },
                    { 2, 2, 1, 25m },
                    { 3, 3, 1, 8m },
                    { 4, 4, 1, 100m },
                    { 5, 5, 2, 40m },
                    { 6, 6, 2, 120m },
                    { 7, 2, 3, 25m },
                    { 8, 3, 3, 8m },
                    { 9, 4, 3, 140m }
                });

            migrationBuilder.CreateIndex(
                name: "IX_RecipeLines_IngredientId",
                table: "RecipeLines",
                column: "IngredientId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "RecipeLines");

            migrationBuilder.DropTable(
                name: "Ingredients");
        }
    }
}
