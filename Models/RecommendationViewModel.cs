namespace RecipesMVC_MIST450.Models
{
    public class RecommendationViewModel
    {
        // City selected by the user
        public string SelectedCity { get; set; } = string.Empty;

        // Current weather information (first NOAA forecast period)
        public WeatherData Weather { get; set; } = new WeatherData();

        // Active NOAA alerts for the city
        public List<WeatherAlert> Alerts { get; set; } = new List<WeatherAlert>();

        // Weather concerns for right now
        public List<string> CurrentConcerns { get; set; } = new List<string>();

        // List of recommended recipe categories for right now
        public List<string> RecommendedCategories { get; set; } = new List<string>();

        // Recipes retrieved from the database for right now
        public List<Recipe> RecommendedRecipes { get; set; } = new List<Recipe>();

        // 7-day weather-based meal plan
        public List<DayPlan> WeeklyPlan { get; set; } = new List<DayPlan>();

        // Weather-driven product and service suggestions
        public List<ProductSuggestion> Products { get; set; } = new List<ProductSuggestion>();
    }
}
