namespace BullEMVP.Services
{
    public class WeatherService
    {
        private readonly HttpClient _httpClient;
        private readonly string _apiKey = string.Empty;

        public WeatherService(IConfiguration configuration)
        {
            _httpClient = new HttpClient();
            _apiKey = configuration["OpenWeatherKey"] ?? string.Empty;
        }

        public async Task<(double Temperatura, string Descripcion, double Humedad, string Ciudad)> GetWeatherAsync(double lat, double lon)
        {
            var url = $"https://api.openweathermap.org/data/2.5/weather?lat={lat}&lon={lon}&appid={_apiKey}&units=metric";
            var response = await _httpClient.GetFromJsonAsync<WeatherResponse>(url);

            return (
                response!.Main.Temp,
                response.Weather[0].Description,
                response.Main.Humidity,
                response.Name
            );
        }
    }

    public class WeatherResponse
    {
        public MainData Main { get; set; } = new();
        public WeatherData[] Weather { get; set; } = Array.Empty<WeatherData>();
        public string Name { get; set; } = string.Empty;
    }

    public class MainData
    {
        public double Temp { get; set; }
        public double Humidity { get; set; }
    }

    public class WeatherData
    {
        public string Description { get; set; } = string.Empty;
    }
}