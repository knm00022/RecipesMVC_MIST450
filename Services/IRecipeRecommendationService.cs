using RecipesMVC_MIST450.Models;

namespace RecipesMVC_MIST450.Services
{
    public interface IRecipeRecommendationService
    {
        //Which recipe categories fit this weather
        List<string> GetRecommendedCategories(WeatherData weather);

        //Plain-English weather warnings that affect cooking/shopping
        List<string> GetWeatherConcerns(WeatherData weather);

        //0-100 score: how good this weather is for grilling / cooking outdoors
        int GetOutdoorCookingScore(WeatherData weather);

        //Products and services to suggest based on the weather (entrepreneurial opportunity)
        List<ProductSuggestion> GetProductSuggestions(WeatherData weather, List<string> categories);
    }
}
