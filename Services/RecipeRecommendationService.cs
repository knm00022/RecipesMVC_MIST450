using RecipesMVC_MIST450.Models;

namespace RecipesMVC_MIST450.Services
{
    public class RecipeRecommendationService : IRecipeRecommendationService
    {
        // ################ WHICH RECIPE CATEGORIES FIT THE WEATHER ################
        public List<string> GetRecommendedCategories(WeatherData weather)
        {
            var categories = new List<string>();

            string condition = (weather.WeatherCondition ?? "").ToLowerInvariant();

            // Stormy weather - checked first because NOAA often says "Showers And Thunderstorms"
            if (condition.Contains("storm") ||
                condition.Contains("thunder"))
            {
                categories.AddRange(new[] { "Comfort Food", "Pasta", "Baking" });
            }
            // Rainy weather
            else if (condition.Contains("rain") ||
                     condition.Contains("shower") ||
                     condition.Contains("drizzle"))
            {
                categories.AddRange(new[] { "Soup", "Comfort Food", "Pasta" });
            }
            // Snowy / icy weather
            else if (condition.Contains("snow") ||
                     condition.Contains("sleet") ||
                     condition.Contains("ice") ||
                     condition.Contains("freezing"))
            {
                categories.AddRange(new[] { "Stew", "Baking", "Comfort Food" });
            }
            // Sunny or clear weather
            else if (condition.Contains("sun") ||
                     condition.Contains("clear"))
            {
                categories.AddRange(new[] { "Grilling", "Salad", "Dessert" });
            }
            // Cloudy weather
            else if (condition.Contains("cloud") ||
                     condition.Contains("overcast"))
            {
                categories.AddRange(new[] { "Pasta", "Stir-Fry", "Soup" });
            }
            // Default recommendation
            else
            {
                categories.AddRange(new[] { "Pasta", "Stir-Fry", "Salad" });
            }

            // Additional temperature-based recommendation
            if (weather.Temperature >= 85)
            {
                categories.Add("Salad");
                categories.Add("Smoothie");
            }
            else if (weather.Temperature <= 32)
            {
                categories.Add("Soup");
                categories.Add("Stew");
            }

            return categories.Distinct().ToList();
        }

        // ################ WEATHER CONCERNS ################
        public List<string> GetWeatherConcerns(WeatherData weather)
        {
            var concerns = new List<string>();

            string condition = (weather.WeatherCondition ?? "").ToLowerInvariant();

            if (condition.Contains("storm") || condition.Contains("thunder"))
                concerns.Add("Thunderstorms possible - keep the grill off and cook indoors.");

            if (weather.PrecipitationProbability >= 50)
                concerns.Add($"{weather.PrecipitationProbability}% chance of precipitation - shop early or order groceries for delivery.");

            if (condition.Contains("snow") || condition.Contains("sleet") || condition.Contains("ice") || condition.Contains("freezing"))
                concerns.Add("Snow or ice in the forecast - roads may be slick, stock up on pantry staples.");

            if (weather.Temperature >= 90)
                concerns.Add($"Heat ({weather.Temperature}°{weather.TemperatureUnit}) - avoid using the oven; choose no-cook meals and stay hydrated.");
            else if (weather.Temperature <= 32)
                concerns.Add($"Freezing temperatures ({weather.Temperature}°{weather.TemperatureUnit}) - a good day for slow-cooked, warm meals.");

            if (weather.WindSpeed >= 20)
                concerns.Add($"Wind up to {weather.WindSpeed} mph - not safe for grilling outdoors.");

            return concerns;
        }

        // ################ OUTDOOR COOKING SCORE (0-100) ################
        public int GetOutdoorCookingScore(WeatherData weather)
        {
            double score = 100;

            string condition = (weather.WeatherCondition ?? "").ToLowerInvariant();

            // Rain chance takes points off
            score -= (double)(weather.PrecipitationProbability ?? 0) * 0.6;

            // Ideal grilling temperature is 60-85 F
            double temp = (double)weather.Temperature;
            if (temp < 60) score -= (60 - temp) * 1.5;
            if (temp > 85) score -= (temp - 85) * 2;

            // Wind
            if (weather.WindSpeed >= 25) score -= 40;
            else if (weather.WindSpeed >= 15) score -= 20;

            // Bad conditions
            if (condition.Contains("storm") || condition.Contains("thunder")) score -= 50;
            if (condition.Contains("snow") || condition.Contains("sleet") || condition.Contains("ice")) score -= 40;
            if (condition.Contains("rain") || condition.Contains("shower")) score -= 15;

            // Nights are not great for grilling
            if (!weather.IsDaytime) score -= 20;

            return (int)Math.Clamp(Math.Round(score), 0, 100);
        }

        // ################ PRODUCT & SERVICE SUGGESTIONS (ENTREPRENEURIAL OPPORTUNITY) ################
        public List<ProductSuggestion> GetProductSuggestions(WeatherData weather, List<string> categories)
        {
            var suggestions = new List<ProductSuggestion>();

            string condition = (weather.WeatherCondition ?? "").ToLowerInvariant();

            bool wetOrIcy = weather.PrecipitationProbability >= 50 ||
                            condition.Contains("rain") || condition.Contains("snow") ||
                            condition.Contains("storm") || condition.Contains("ice");

            // Services triggered by the weather itself
            if (wetOrIcy)
            {
                suggestions.Add(new ProductSuggestion
                {
                    Name = "Grocery Delivery",
                    Type = "Service",
                    Reason = "Bad weather is coming - get this week's ingredients delivered instead of driving to the store.",
                    RevenueModel = "Referral fee from a grocery delivery partner"
                });
            }

            if (weather.Temperature >= 85)
            {
                suggestions.Add(new ProductSuggestion
                {
                    Name = "Cold Drinks & Ice Bundle",
                    Type = "Product",
                    Reason = "Hot day ahead - keep drinks and smoothie ingredients cold.",
                    RevenueModel = "Affiliate commission"
                });
            }

            if (weather.Temperature <= 32)
            {
                suggestions.Add(new ProductSuggestion
                {
                    Name = "Meal-Kit Subscription",
                    Type = "Service",
                    Reason = "Freezing weather - skip the trip out with pre-portioned meal kits.",
                    RevenueModel = "Subscription referral bonus"
                });
            }

            // Products tied to the recommended recipe categories
            var categoryProducts = new Dictionary<string, ProductSuggestion>
            {
                ["Grilling"] = new ProductSuggestion { Name = "Grill Tools & Charcoal", Reason = "Great grilling weather in the forecast.", RevenueModel = "Affiliate commission" },
                ["Soup"] = new ProductSuggestion { Name = "Dutch Oven / Soup Pot", Reason = "Soup weather - a heavy pot makes big batches easy.", RevenueModel = "Affiliate commission" },
                ["Stew"] = new ProductSuggestion { Name = "Slow Cooker", Reason = "Cold days are perfect for set-it-and-forget-it stews.", RevenueModel = "Affiliate commission" },
                ["Baking"] = new ProductSuggestion { Name = "Baking Starter Set", Reason = "Stuck inside? Baking is the perfect indoor project.", RevenueModel = "Affiliate commission" },
                ["Smoothie"] = new ProductSuggestion { Name = "Blender", Reason = "Hot weather calls for cold smoothies.", RevenueModel = "Affiliate commission" },
                ["Salad"] = new ProductSuggestion { Name = "Fresh Produce Box", Reason = "Light, no-cook meals for warm days.", RevenueModel = "Local farm partnership" },
                ["Comfort Food"] = new ProductSuggestion { Name = "Restaurant Delivery Deals", Type = "Service", Reason = "Not in the mood to cook in this weather? Order in.", RevenueModel = "Sponsored placement for local restaurants" },
                ["Dessert"] = new ProductSuggestion { Name = "Picnic Basket Set", Reason = "Nice weather for eating outside.", RevenueModel = "Affiliate commission" }
            };

            foreach (var category in categories)
            {
                if (categoryProducts.TryGetValue(category, out var product))
                {
                    suggestions.Add(product);
                }
            }

            return suggestions;
        }
    }
}
