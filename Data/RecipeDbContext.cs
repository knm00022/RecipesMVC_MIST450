using RecipesMVC_MIST450.Models;
using Microsoft.EntityFrameworkCore;

namespace RecipesMVC_MIST450.Data
{
    public class RecipeDbContext : DbContext //child class of DbContext, which allows us to talk to the database
    {
        public RecipeDbContext(DbContextOptions<RecipeDbContext> options) : base(options)
        {

        }

        public DbSet<Recipe> Recipes { get; set; } //this becomes the Recipes table in the database
    
    
    protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Recipe>().HasData(

                // SOUP
                new Recipe
                {
                    RecipeId = 1,
                    RecipeName = "Chicken Noodle Soup",
                    RecipeDescription = "Classic soup with chicken, egg noodles, carrots and celery in a savory broth.",
                    Category = "Soup",
                    CookingMethod = "Stovetop",
                    PrepTime = 45,
                    DateAdded = new DateTime(2026, 11, 1)
                },
                new Recipe
                {
                    RecipeId = 2,
                    RecipeName = "Tomato Basil Soup",
                    RecipeDescription = "Creamy tomato soup with fresh basil. Pairs well with grilled cheese.",
                    Category = "Soup",
                    CookingMethod = "Stovetop",
                    PrepTime = 30,
                    DateAdded = new DateTime(2026, 11, 2)
                },

                // STEW
                new Recipe
                {
                    RecipeId = 3,
                    RecipeName = "Beef Stew",
                    RecipeDescription = "Slow-simmered beef with potatoes, carrots and onions in a rich gravy.",
                    Category = "Stew",
                    CookingMethod = "Stovetop",
                    PrepTime = 120,
                    DateAdded = new DateTime(2026, 11, 3)
                },
                new Recipe
                {
                    RecipeId = 4,
                    RecipeName = "White Bean Chicken Chili",
                    RecipeDescription = "Hearty chili with white beans, chicken, green chiles and cumin.",
                    Category = "Stew",
                    CookingMethod = "Stovetop",
                    PrepTime = 60,
                    DateAdded = new DateTime(2026, 11, 4)
                },

                // COMFORT FOOD
                new Recipe
                {
                    RecipeId = 5,
                    RecipeName = "Baked Mac and Cheese",
                    RecipeDescription = "Elbow pasta in a three-cheese sauce, topped with breadcrumbs and baked.",
                    Category = "Comfort Food",
                    CookingMethod = "Oven",
                    PrepTime = 50,
                    DateAdded = new DateTime(2026, 11, 5)
                },
                new Recipe
                {
                    RecipeId = 6,
                    RecipeName = "Chicken Pot Pie",
                    RecipeDescription = "Chicken and vegetables in a creamy filling under a flaky crust.",
                    Category = "Comfort Food",
                    CookingMethod = "Oven",
                    PrepTime = 75,
                    DateAdded = new DateTime(2026, 11, 6)
                },

                // PASTA
                new Recipe
                {
                    RecipeId = 7,
                    RecipeName = "Spaghetti Bolognese",
                    RecipeDescription = "Spaghetti with a slow-cooked meat and tomato sauce.",
                    Category = "Pasta",
                    CookingMethod = "Stovetop",
                    PrepTime = 60,
                    DateAdded = new DateTime(2026, 11, 7)
                },
                new Recipe
                {
                    RecipeId = 8,
                    RecipeName = "Fettuccine Alfredo",
                    RecipeDescription = "Fettuccine tossed in a butter, cream and parmesan sauce.",
                    Category = "Pasta",
                    CookingMethod = "Stovetop",
                    PrepTime = 25,
                    DateAdded = new DateTime(2026, 11, 8)
                },

                // BAKING
                new Recipe
                {
                    RecipeId = 9,
                    RecipeName = "Banana Bread",
                    RecipeDescription = "Moist quick bread made with ripe bananas and a hint of cinnamon.",
                    Category = "Baking",
                    CookingMethod = "Oven",
                    PrepTime = 70,
                    DateAdded = new DateTime(2026, 11, 9)
                },
                new Recipe
                {
                    RecipeId = 10,
                    RecipeName = "Chocolate Chip Cookies",
                    RecipeDescription = "Chewy cookies loaded with semi-sweet chocolate chips.",
                    Category = "Baking",
                    CookingMethod = "Oven",
                    PrepTime = 35,
                    DateAdded = new DateTime(2026, 11, 10)
                },

                // GRILLING
                new Recipe
                {
                    RecipeId = 11,
                    RecipeName = "Classic Grilled Burgers",
                    RecipeDescription = "Juicy beef burgers grilled and served with lettuce, tomato and cheese.",
                    Category = "Grilling",
                    CookingMethod = "Grill",
                    PrepTime = 30,
                    DateAdded = new DateTime(2026, 11, 11)
                },
                new Recipe
                {
                    RecipeId = 12,
                    RecipeName = "Grilled Chicken Skewers",
                    RecipeDescription = "Marinated chicken and vegetables threaded on skewers and grilled.",
                    Category = "Grilling",
                    CookingMethod = "Grill",
                    PrepTime = 40,
                    DateAdded = new DateTime(2026, 11, 12)
                },

                // SALAD
                new Recipe
                {
                    RecipeId = 13,
                    RecipeName = "Caprese Salad",
                    RecipeDescription = "Fresh mozzarella, tomatoes and basil drizzled with balsamic glaze.",
                    Category = "Salad",
                    CookingMethod = "No-Cook",
                    PrepTime = 10,
                    DateAdded = new DateTime(2026, 11, 13)
                },
                new Recipe
                {
                    RecipeId = 14,
                    RecipeName = "Greek Salad",
                    RecipeDescription = "Cucumber, tomato, red onion, olives and feta with a lemon-oregano dressing.",
                    Category = "Salad",
                    CookingMethod = "No-Cook",
                    PrepTime = 15,
                    DateAdded = new DateTime(2026, 11, 14)
                },

                // STIR-FRY
                new Recipe
                {
                    RecipeId = 15,
                    RecipeName = "Chicken Stir-Fry",
                    RecipeDescription = "Chicken and crisp vegetables tossed in a soy-ginger sauce.",
                    Category = "Stir-Fry",
                    CookingMethod = "Stovetop",
                    PrepTime = 25,
                    DateAdded = new DateTime(2026, 11, 15)
                },
                new Recipe
                {
                    RecipeId = 16,
                    RecipeName = "Vegetable Fried Rice",
                    RecipeDescription = "Day-old rice fried with eggs, peas, carrots and green onions.",
                    Category = "Stir-Fry",
                    CookingMethod = "Stovetop",
                    PrepTime = 20,
                    DateAdded = new DateTime(2026, 11, 16)
                },

                // DESSERT
                new Recipe
                {
                    RecipeId = 17,
                    RecipeName = "Berry Yogurt Parfait",
                    RecipeDescription = "Layers of Greek yogurt, mixed berries and granola.",
                    Category = "Dessert",
                    CookingMethod = "No-Cook",
                    PrepTime = 10,
                    DateAdded = new DateTime(2026, 11, 17)
                },
                new Recipe
                {
                    RecipeId = 18,
                    RecipeName = "Lemon Bars",
                    RecipeDescription = "Tangy lemon filling on a buttery shortbread crust.",
                    Category = "Dessert",
                    CookingMethod = "Oven",
                    PrepTime = 55,
                    DateAdded = new DateTime(2026, 11, 18)
                },

                // SMOOTHIE
                new Recipe
                {
                    RecipeId = 19,
                    RecipeName = "Mango Smoothie",
                    RecipeDescription = "Frozen mango blended with yogurt, milk and a little honey.",
                    Category = "Smoothie",
                    CookingMethod = "No-Cook",
                    PrepTime = 5,
                    DateAdded = new DateTime(2026, 11, 19)
                },
                new Recipe
                {
                    RecipeId = 20,
                    RecipeName = "Strawberry Banana Smoothie",
                    RecipeDescription = "Strawberries and banana blended with milk and ice.",
                    Category = "Smoothie",
                    CookingMethod = "No-Cook",
                    PrepTime = 5,
                    DateAdded = new DateTime(2026, 11, 20)
                }
            );
        }
    }
    
}