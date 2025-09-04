using System.Text.Json;

namespace ClientService.Models.Services
{
    public interface IApiService
    {
        Task<List<WeatherDto>> GetValues();
    }
    // if wanna use context must create scope from context
    //public MyApiClient(IHttpClientFactory httpClientFactory, IServiceProvider serviceProvider)
    //{
    //    _httpClientFactory = httpClientFactory;
    //    _serviceProvider = serviceProvider;
    //}

    //    using var scope = _serviceProvider.CreateScope();
    //var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    public class ApiService(HttpClient httpClient) : IApiService
    {

        public async Task<List<WeatherDto>> GetValues()
        {
            var response = await httpClient.GetAsync("/WeatherForecast");
            //if (response.IsSuccessStatusCode)
            //{
            var content = await response.Content.ReadAsStringAsync();
            var result = JsonSerializer.Deserialize<List<WeatherDto>>(content);
            return result;
            //}

        }
    }

    public class WeatherDto
    {
        public string date { get; set; }
        public int temperatureC { get; set; }
        public int temperatureF { get; set; }
        public string summary { get; set; }

    }
}
