using RecipesMVC_MIST450.Data;
using RecipesMVC_MIST450.Models;
using RecipesMVC_MIST450.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace RecipesMVC_MIST450.Controllers
{
    public class RecommendationController : Controller
    {
        private readonly RecipeDbContext _context;
        private readonly INOAAWeatherService _weatherService;
        private readonly IRecipeRecommendationService _recipeService;

        public RecommendationController(
            RecipeDbContext context,
            INOAAWeatherService weatherService,
            IRecipeRecommendationService recipeService)
        {
            _context = context;
            _weatherService = weatherService;
            _recipeService = recipeService;
        }

        // GET: Recommendation/Index - the form where the user types a city
        public IActionResult Index()
        {
            return View();
        }

        // POST: Recommendation/Results
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Results(string city)
        {
            if (string.IsNullOrWhiteSpace(city))
            {
                ModelState.AddModelError("city", "Please enter a city.");

                return View("Index");
            }

            try
            {
                // Step 1: Retrieve the NOAA forecast (all periods + alerts)
                WeatherForecast forecast = await _weatherService.GetForecastAsync(city);

                WeatherData current = forecast.Current;

                // Step 2: Recommendations for right now
                List<string> categories = _recipeService.GetRecommendedCategories(current);

                // Step 3: Pull all recipes from the database once, then filter in memory
                List<Recipe> allRecipes = await _context.Recipes.ToListAsync();

                List<Recipe> recipesNow = allRecipes
                    .Where(r => categories.Contains(r.Category))
                    .OrderBy(r => r.PrepTime)
                    .ToList();

                // Step 4: Build the 7-day meal plan from the daytime forecast periods
                List<DayPlan> weeklyPlan = BuildWeeklyPlan(forecast, allRecipes);

                // Step 5: Build the ViewModel
                var viewModel = new RecommendationViewModel
                {
                    SelectedCity = forecast.City,
                    Weather = current,
                    Alerts = forecast.Alerts,
                    CurrentConcerns = _recipeService.GetWeatherConcerns(current),
                    RecommendedCategories = categories,
                    RecommendedRecipes = recipesNow,
                    WeeklyPlan = weeklyPlan,
                    Products = _recipeService.GetProductSuggestions(current, categories)
                };

                // Step 6: Display results
                return View(viewModel);
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("city", $"Unable to retrieve recommendations: {ex.Message}");

                return View("Index");
            }
        }

        //Creates one plan per day: weather, best-fit recipe (no repeats), concerns and outdoor score
        private List<DayPlan> BuildWeeklyPlan(WeatherForecast forecast, List<Recipe> allRecipes)
        {
            var plans = new List<DayPlan>();
            var usedRecipes = new List<Recipe>(); //so the same recipe isn't suggested twice in one week

            //NOAA gives a day period and a night period for each day.
            //Keep the daytime ones (plus the first period, in case it is "Tonight").
            var days = new List<WeatherData>();

            for (int i = 0; i < forecast.Periods.Count; i++)
            {
                if (forecast.Periods[i].IsDaytime || i == 0)
                {
                    days.Add(forecast.Periods[i]);
                }
            }

            foreach (var day in days.Take(7))
            {
                var categories = _recipeService.GetRecommendedCategories(day);

                //Go through the categories in order and pick the first recipe we haven't used yet
                Recipe? pick = null;

                foreach (var category in categories)
                {
                    foreach (var recipe in allRecipes)
                    {
                        if (pick == null && recipe.Category == category && !usedRecipes.Contains(recipe))
                        {
                            pick = recipe;
                        }
                    }
                }

                if (pick != null)
                {
                    usedRecipes.Add(pick);
                }

                plans.Add(new DayPlan
                {
                    Day = day,
                    Categories = categories,
                    SuggestedRecipe = pick,
                    Concerns = _recipeService.GetWeatherConcerns(day),
                    OutdoorCookingScore = _recipeService.GetOutdoorCookingScore(day)
                });
            }

            //Flag the best day for grilling / eating outside (only if it's actually decent)
            DayPlan? best = null;

            foreach (var plan in plans)
            {
                if (best == null || plan.OutdoorCookingScore > best.OutdoorCookingScore)
                {
                    best = plan;
                }
            }

            if (best != null && best.OutdoorCookingScore >= 60)
            {
                best.IsBestOutdoorDay = true;
            }

            return plans;
        }
    }
}
