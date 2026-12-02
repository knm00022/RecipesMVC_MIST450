using System.Globalization;
using System.Text.Json;
using RecipesMVC_MIST450.Models;

namespace RecipesMVC_MIST450.Services
{
    public class NOAAWeatherService : INOAAWeatherService
    {
        private readonly HttpClient _httpClient;

        public NOAAWeatherService(HttpClient httpClient)
        {
            _httpClient = httpClient;

            //NOAA (api.weather.gov) requires a User-Agent header on every request
            _httpClient.DefaultRequestHeaders.UserAgent.ParseAdd(
                "ForecastFeast/1.0 (contact: developer@example.com)");
        }

        public async Task<WeatherForecast> GetForecastAsync(string city)
        {
            // Step 1: Get geographical coordinates for the city
            // The geocoder only understands the city name, so "Washington, DC" becomes "Washington"
            string cityOnly = city.Split(',')[0].Trim();

            string geoUrl =
                $"https://geocoding-api.open-meteo.com/v1/search?name={Uri.EscapeDataString(cityOnly)}&count=1&language=en&format=json&countryCode=US";

            var geoResponse = await _httpClient.GetAsync(geoUrl);

            geoResponse.EnsureSuccessStatusCode();

            using var geoJson = JsonDocument.Parse(
                await geoResponse.Content.ReadAsStringAsync());

            // When nothing matches, the "results" property is missing entirely
            if (!geoJson.RootElement.TryGetProperty("results", out var results) ||
                results.GetArrayLength() == 0)
                throw new Exception("City not found. NOAA only covers U.S. locations.");

            var location = results[0];

            // NOAA wants at most 4 decimal places
            double latitude = Math.Round(location.GetProperty("latitude").GetDouble(), 4);
            double longitude = Math.Round(location.GetProperty("longitude").GetDouble(), 4);

            string cityName = location.GetProperty("name").GetString() ?? city;

            if (location.TryGetProperty("admin1", out var state) && state.ValueKind == JsonValueKind.String)
            {
                cityName += ", " + state.GetString(); //e.g. "Morgantown, West Virginia"
            }

            string latLon = $"{latitude.ToString(CultureInfo.InvariantCulture)},{longitude.ToString(CultureInfo.InvariantCulture)}";

            // Step 2: Ask NOAA which forecast grid covers this point
            var pointsResponse = await _httpClient.GetAsync($"https://api.weather.gov/points/{latLon}");

            pointsResponse.EnsureSuccessStatusCode();

            using var pointsJson = JsonDocument.Parse(
                await pointsResponse.Content.ReadAsStringAsync());

            string forecastUrl = pointsJson.RootElement
                .GetProperty("properties")
                .GetProperty("forecast")
                .GetString()!;

            // Step 3: Retrieve the NOAA 7-day forecast (14 day/night periods)
            var forecastResponse = await _httpClient.GetAsync(forecastUrl);

            forecastResponse.EnsureSuccessStatusCode();

            using var forecastJson = JsonDocument.Parse(
                await forecastResponse.Content.ReadAsStringAsync());

            var periods = forecastJson.RootElement
                .GetProperty("properties")
                .GetProperty("periods");

            var forecast = new WeatherForecast
            {
                City = cityName,
                Latitude = latitude,
                Longitude = longitude
            };

            // Step 4: Convert every NOAA period into our WeatherData model
            foreach (var period in periods.EnumerateArray())
            {
                forecast.Periods.Add(ParsePeriod(period, cityName));
            }

            // Step 5: Active NOAA alerts (watches/warnings/advisories) for this point.
            // Alerts are a bonus, so if this call fails we still show the forecast.
            try
            {
                var alertResponse = await _httpClient.GetAsync($"https://api.weather.gov/alerts/active?point={latLon}");

                if (alertResponse.IsSuccessStatusCode)
                {
                    using var alertJson = JsonDocument.Parse(
                        await alertResponse.Content.ReadAsStringAsync());

                    foreach (var feature in alertJson.RootElement.GetProperty("features").EnumerateArray())
                    {
                        var props = feature.GetProperty("properties");

                        forecast.Alerts.Add(new WeatherAlert
                        {
                            Event = GetString(props, "event"),
                            Headline = GetString(props, "headline"),
                            Severity = GetString(props, "severity")
                        });
                    }
                }
            }
            catch
            {
                // ignore - no alerts shown
            }

            return forecast;
        }

        //Turns one NOAA forecast period (JSON) into a WeatherData object
        private static WeatherData ParsePeriod(JsonElement period, string cityName)
        {
            // windSpeed can look like "10 mph" or "5 to 10 mph" - take the largest number
            string windSpeedText = GetString(period, "windSpeed");
            decimal windSpeed = 0;

            foreach (var part in windSpeedText.Split(' '))
            {
                if (decimal.TryParse(part, NumberStyles.Number, CultureInfo.InvariantCulture, out decimal value))
                {
                    windSpeed = Math.Max(windSpeed, value);
                }
            }

            // Precipitation probability is sometimes null
            decimal? precipitation = null;

            if (period.TryGetProperty("probabilityOfPrecipitation", out var precipitationElement) &&
                precipitationElement.ValueKind == JsonValueKind.Object &&
                precipitationElement.TryGetProperty("value", out var probabilityValue) &&
                probabilityValue.ValueKind == JsonValueKind.Number)
            {
                precipitation = probabilityValue.GetDecimal();
            }

            return new WeatherData
            {
                City = cityName,
                PeriodName = GetString(period, "name"),
                IsDaytime = period.TryGetProperty("isDaytime", out var day) && day.ValueKind == JsonValueKind.True,
                Temperature = period.GetProperty("temperature").GetDecimal(),
                TemperatureUnit = GetString(period, "temperatureUnit", "F"),
                WindSpeed = windSpeed,
                WindSpeedUnit = "mph",
                PrecipitationProbability = precipitation,
                WeatherCondition = GetString(period, "shortForecast", "Unknown"),
                DetailedForecast = GetString(period, "detailedForecast"),
                ForecastDate = period.GetProperty("startTime").GetDateTimeOffset().DateTime
            };
        }

        //Safely reads a string property (returns a default if it's missing or null)
        private static string GetString(JsonElement element, string name, string fallback = "")
        {
            return element.TryGetProperty(name, out var value) && value.ValueKind == JsonValueKind.String
                ? value.GetString() ?? fallback
                : fallback;
        }
    }
}
