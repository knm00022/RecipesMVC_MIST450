using RecipesMVC_MIST450.Models;

namespace RecipesMVC_MIST450.Services
{
    public interface INOAAWeatherService
    {
        //Returns the full NOAA 7-day forecast (all periods) plus any active alerts for the city
        Task<WeatherForecast> GetForecastAsync(string city);
    }
}