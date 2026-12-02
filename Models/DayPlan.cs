namespace RecipesMVC_MIST450.Models
{
    //One day of the weather-based meal plan
    public class DayPlan
    {
        public WeatherData Day { get; set; } = new WeatherData();

        public List<string> Categories { get; set; } = new List<string>();

        public Recipe? SuggestedRecipe { get; set; }

        public List<string> Concerns { get; set; } = new List<string>();

        //0-100: how good the weather is for grilling / cooking outdoors
        public int OutdoorCookingScore { get; set; }

        public bool IsBestOutdoorDay { get; set; }
    }

    //A product or service suggested because of the weather (the entrepreneurial piece)
    public class ProductSuggestion
    {
        public string Name { get; set; } = string.Empty;

        public string Type { get; set; } = "Product"; //Product or Service

        public string Reason { get; set; } = string.Empty;

        public string RevenueModel { get; set; } = string.Empty; //how the business would earn money from it
    }
}
