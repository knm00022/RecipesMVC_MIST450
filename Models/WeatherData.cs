namespace RecipesMVC_MIST450.Models
{
    //One NOAA forecast period (NOAA splits the 7-day forecast into 14 day/night periods)
    public class WeatherData
    {
        public string City { get; set; } = string.Empty;

        public string PeriodName { get; set; } = string.Empty; //e.g. "Tonight", "Wednesday", "Wednesday Night"

        public bool IsDaytime { get; set; }

        public decimal Temperature { get; set; }

        public string TemperatureUnit { get; set; } = "F";

        public decimal? PrecipitationProbability { get; set; }

        public decimal WindSpeed { get; set; }

        public string WindSpeedUnit { get; set; } = "mph";

        public string WeatherCondition { get; set; } = string.Empty; //NOAA "shortForecast", e.g. "Chance Rain Showers"

        public string DetailedForecast { get; set; } = string.Empty; //NOAA "detailedForecast" sentence

        public DateTime ForecastDate { get; set; }
    }
}
