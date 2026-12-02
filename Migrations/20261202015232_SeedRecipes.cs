using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace RecipesMVC_MIST450.Migrations
{
    /// <inheritdoc />
    public partial class SeedRecipes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Recipes",
                columns: new[] { "RecipeId", "Category", "CookingMethod", "DateAdded", "PrepTime", "RecipeDescription", "RecipeName" },
                values: new object[,]
                {
                    { 1, "Soup", "Stovetop", new DateTime(2026, 11, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 45, "Classic soup with chicken, egg noodles, carrots and celery in a savory broth.", "Chicken Noodle Soup" },
                    { 2, "Soup", "Stovetop", new DateTime(2026, 11, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), 30, "Creamy tomato soup with fresh basil. Pairs well with grilled cheese.", "Tomato Basil Soup" },
                    { 3, "Stew", "Stovetop", new DateTime(2026, 11, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), 120, "Slow-simmered beef with potatoes, carrots and onions in a rich gravy.", "Beef Stew" },
                    { 4, "Stew", "Stovetop", new DateTime(2026, 11, 4, 0, 0, 0, 0, DateTimeKind.Unspecified), 60, "Hearty chili with white beans, chicken, green chiles and cumin.", "White Bean Chicken Chili" },
                    { 5, "Comfort Food", "Oven", new DateTime(2026, 11, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), 50, "Elbow pasta in a three-cheese sauce, topped with breadcrumbs and baked.", "Baked Mac and Cheese" },
                    { 6, "Comfort Food", "Oven", new DateTime(2026, 11, 6, 0, 0, 0, 0, DateTimeKind.Unspecified), 75, "Chicken and vegetables in a creamy filling under a flaky crust.", "Chicken Pot Pie" },
                    { 7, "Pasta", "Stovetop", new DateTime(2026, 11, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 60, "Spaghetti with a slow-cooked meat and tomato sauce.", "Spaghetti Bolognese" },
                    { 8, "Pasta", "Stovetop", new DateTime(2026, 11, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), 25, "Fettuccine tossed in a butter, cream and parmesan sauce.", "Fettuccine Alfredo" },
                    { 9, "Baking", "Oven", new DateTime(2026, 11, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 70, "Moist quick bread made with ripe bananas and a hint of cinnamon.", "Banana Bread" },
                    { 10, "Baking", "Oven", new DateTime(2026, 11, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), 35, "Chewy cookies loaded with semi-sweet chocolate chips.", "Chocolate Chip Cookies" },
                    { 11, "Grilling", "Grill", new DateTime(2026, 11, 11, 0, 0, 0, 0, DateTimeKind.Unspecified), 30, "Juicy beef burgers grilled and served with lettuce, tomato and cheese.", "Classic Grilled Burgers" },
                    { 12, "Grilling", "Grill", new DateTime(2026, 11, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), 40, "Marinated chicken and vegetables threaded on skewers and grilled.", "Grilled Chicken Skewers" },
                    { 13, "Salad", "No-Cook", new DateTime(2026, 11, 13, 0, 0, 0, 0, DateTimeKind.Unspecified), 10, "Fresh mozzarella, tomatoes and basil drizzled with balsamic glaze.", "Caprese Salad" },
                    { 14, "Salad", "No-Cook", new DateTime(2026, 11, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), 15, "Cucumber, tomato, red onion, olives and feta with a lemon-oregano dressing.", "Greek Salad" },
                    { 15, "Stir-Fry", "Stovetop", new DateTime(2026, 11, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), 25, "Chicken and crisp vegetables tossed in a soy-ginger sauce.", "Chicken Stir-Fry" },
                    { 16, "Stir-Fry", "Stovetop", new DateTime(2026, 11, 16, 0, 0, 0, 0, DateTimeKind.Unspecified), 20, "Day-old rice fried with eggs, peas, carrots and green onions.", "Vegetable Fried Rice" },
                    { 17, "Dessert", "No-Cook", new DateTime(2026, 11, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), 10, "Layers of Greek yogurt, mixed berries and granola.", "Berry Yogurt Parfait" },
                    { 18, "Dessert", "Oven", new DateTime(2026, 11, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), 55, "Tangy lemon filling on a buttery shortbread crust.", "Lemon Bars" },
                    { 19, "Smoothie", "No-Cook", new DateTime(2026, 11, 19, 0, 0, 0, 0, DateTimeKind.Unspecified), 5, "Frozen mango blended with yogurt, milk and a little honey.", "Mango Smoothie" },
                    { 20, "Smoothie", "No-Cook", new DateTime(2026, 11, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), 5, "Strawberries and banana blended with milk and ice.", "Strawberry Banana Smoothie" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Recipes",
                keyColumn: "RecipeId",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Recipes",
                keyColumn: "RecipeId",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Recipes",
                keyColumn: "RecipeId",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Recipes",
                keyColumn: "RecipeId",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Recipes",
                keyColumn: "RecipeId",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Recipes",
                keyColumn: "RecipeId",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Recipes",
                keyColumn: "RecipeId",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Recipes",
                keyColumn: "RecipeId",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Recipes",
                keyColumn: "RecipeId",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Recipes",
                keyColumn: "RecipeId",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Recipes",
                keyColumn: "RecipeId",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Recipes",
                keyColumn: "RecipeId",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "Recipes",
                keyColumn: "RecipeId",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "Recipes",
                keyColumn: "RecipeId",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "Recipes",
                keyColumn: "RecipeId",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "Recipes",
                keyColumn: "RecipeId",
                keyValue: 16);

            migrationBuilder.DeleteData(
                table: "Recipes",
                keyColumn: "RecipeId",
                keyValue: 17);

            migrationBuilder.DeleteData(
                table: "Recipes",
                keyColumn: "RecipeId",
                keyValue: 18);

            migrationBuilder.DeleteData(
                table: "Recipes",
                keyColumn: "RecipeId",
                keyValue: 19);

            migrationBuilder.DeleteData(
                table: "Recipes",
                keyColumn: "RecipeId",
                keyValue: 20);
        }
    }
}
