namespace RecipesMVC_MIST450.Models
{
    //Small helper used by the views to show fun icons and pick a color theme
    public static class WeatherIcons
    {
        //Emoji for a NOAA short forecast like "Chance Rain Showers"
        public static string ForCondition(string condition)
        {
            string c = (condition ?? "").ToLowerInvariant();

            if (c.Contains("storm") || c.Contains("thunder")) return "⛈️";
            if (c.Contains("snow") || c.Contains("sleet") || c.Contains("ice")) return "❄️";
            if (c.Contains("rain") || c.Contains("shower") || c.Contains("drizzle")) return "🌧️";
            if (c.Contains("fog")) return "🌫️";
            if (c.Contains("partly") || c.Contains("mostly sunny")) return "⛅";
            if (c.Contains("cloud") || c.Contains("overcast")) return "☁️";
            if (c.Contains("clear")) return "🌙";
            if (c.Contains("sun")) return "☀️";
            return "🌡️";
        }

        //CSS class used to color the page header (see site.css)
        public static string Theme(string condition)
        {
            string c = (condition ?? "").ToLowerInvariant();

            if (c.Contains("storm") || c.Contains("thunder")) return "theme-stormy";
            if (c.Contains("snow") || c.Contains("sleet") || c.Contains("ice")) return "theme-snowy";
            if (c.Contains("rain") || c.Contains("shower") || c.Contains("drizzle")) return "theme-rainy";
            if (c.Contains("sun") || c.Contains("clear")) return "theme-sunny";
            return "theme-cloudy";
        }

        //Emoji for a recipe category
        public static string ForCategory(string category)
        {
            switch (category)
            {
                case "Soup": return "🍲";
                case "Stew": return "🥘";
                case "Comfort Food": return "🧀";
                case "Pasta": return "🍝";
                case "Baking": return "🍞";
                case "Grilling": return "🍔";
                case "Salad": return "🥗";
                case "Stir-Fry": return "🥡";
                case "Dessert": return "🍰";
                case "Smoothie": return "🥤";
                default: return "🍽️";
            }
        }
    }
}
