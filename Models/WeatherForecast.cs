namespace RecipesMVC_MIST450.Models
{
    //Everything we get back from NOAA for one city
    public class WeatherForecast
    {
        public string City { get; set; } = string.Empty;

        public double Latitude { get; set; }

        public double Longitude { get; set; }

        //All forecast periods, in order (first one is "right now")
        public List<WeatherData> Periods { get; set; } = new List<WeatherData>();

        //Active NOAA weather alerts for this location (watches, warnings, advisories)
        public List<WeatherAlert> Alerts { get; set; } = new List<WeatherAlert>();

        public WeatherData Current => Periods.FirstOrDefault() ?? new WeatherData { City = City };
    }

    public class WeatherAlert
    {
        public string Event { get; set; } = string.Empty; //e.g. "Winter Storm Warning"

        public string Headline { get; set; } = string.Empty;

        public string Severity { get; set; } = string.Empty; //Minor, Moderate, Severe, Extreme
    }
}
