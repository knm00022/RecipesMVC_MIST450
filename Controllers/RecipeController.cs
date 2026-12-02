using RecipesMVC_MIST450.Models;
using RecipesMVC_MIST450.Data;
using Microsoft.AspNetCore.Mvc;

namespace RecipesMVC_MIST450.Controllers
{
    public class RecipeController : Controller
    {
        private RecipeDbContext _context; //persists throughout the class so every action method can talk to the database

        public RecipeController(RecipeDbContext context) //Dependency Injection - the framework hands us a RecipeDbContext object
        {
            _context = context; //save it as a private field so we can use it in the action methods
        }


        public IActionResult Index(string? searchTerm, string? category, string? cookingMethod, int? maxPrepTime, DateTime? addedAfter, DateTime? addedBefore) //Displays a list of recipes, with search filters
        {
            var recipes = _context.Recipes.AsQueryable(); //Fetches the recipes from the Recipes table

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                recipes = recipes.Where(r => r.RecipeName.Contains(searchTerm) || r.RecipeDescription.Contains(searchTerm)); //keyword in the name or description
            }

            if (!string.IsNullOrWhiteSpace(category))
            {
                recipes = recipes.Where(r => r.Category.Contains(category)); //filter by category
            }

            if (!string.IsNullOrWhiteSpace(cookingMethod))
            {
                recipes = recipes.Where(r => r.CookingMethod == cookingMethod); //filter by cooking method (Oven, Stovetop, Grill, No-Cook)
            }

            if (maxPrepTime.HasValue)
            {
                recipes = recipes.Where(r => r.PrepTime <= maxPrepTime); //recipes that take this many minutes or fewer
            }

            if (addedAfter.HasValue)
            {
                recipes = recipes.Where(r => r.DateAdded >= addedAfter); //added on or after this date
            }

            if (addedBefore.HasValue)
            {
                recipes = recipes.Where(r => r.DateAdded <= addedBefore); //added on or before this date
            }

            //Keep the user input values to be displayed on the page
            ViewData["searchTerm"] = searchTerm;
            ViewData["category"] = category;
            ViewData["cookingMethod"] = cookingMethod;
            ViewData["maxPrepTime"] = maxPrepTime;
            ViewData["AddedAfterSearch"] = addedAfter?.ToString("yyyy-MM-dd"); //format the date to be displayed on the page
            ViewData["AddedBeforeSearch"] = addedBefore?.ToString("yyyy-MM-dd"); //format the date to be displayed on the page

            return View(recipes.ToList());
        }

        [HttpGet]
        public IActionResult Create() //blank form
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(Recipe recipeObj) //form that gets submitted
        {
            _context.Recipes.Add(recipeObj); //Adds the new recipe to the Recipes table
            _context.SaveChanges(); //Saves the changes to the database

            return RedirectToAction("Index");
        }

        public IActionResult Details(int id) //Displays the details of a recipe
        {
            var retrievedRecipe = _context.Recipes.Find(id); //Find the recipe with the ID that was passed in

            return View(retrievedRecipe);
        }

        public IActionResult Edit(int id) //Displays the edit form for a recipe
        {
            var retrievedRecipe = _context.Recipes.Find(id); //fetch the recipe the user would like to edit

            return View(retrievedRecipe);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, [Bind("RecipeId, RecipeName, RecipeDescription, Category, CookingMethod, PrepTime, DateAdded")] Recipe updatedRecipe) //saves the edited recipe
        {
            if (ModelState.IsValid) //check to see if the model is valid
            {
                _context.Recipes.Update(updatedRecipe); //Updates the recipe in the Recipes table
                _context.SaveChanges(); //Saves the changes to the database
            }

            return RedirectToAction("Index");
        }

        public IActionResult Delete(int id) //Displays the delete confirmation page
        {
            var retrievedRecipe = _context.Recipes.Find(id); //fetch the recipe the user would like to delete

            return View(retrievedRecipe);
        }

        [HttpPost, ActionName("Delete")]
        public IActionResult DeletePost(int RecipeId) //RecipeId comes from the hidden field on the Delete form
        {
            var recipe = _context.Recipes.Find(RecipeId); //Find the recipe in the database

            _context.Recipes.Remove(recipe); //Removes the recipe from the Recipes table
            _context.SaveChanges(); //Saves the changes to the database

            return RedirectToAction("Index");
        }
    }
}