using Newtonsoft.Json;
using System.Text;

namespace FoodDeliverySystem.Services
{
    public class GenericApiClient
    {
        private readonly HttpClient _httpClient;

        public GenericApiClient(IHttpClientFactory httpClientFactory, IConfiguration configuration)
        {
            _httpClient = httpClientFactory.CreateClient("ApiClient");

            var baseUrl = configuration["ApiSettings:BaseUrl"];

            if (string.IsNullOrWhiteSpace(baseUrl))
                throw new ArgumentNullException("ApiSettings:BaseUrl is missing in configuration");

            _httpClient.BaseAddress = new Uri(baseUrl);
        }

        public async Task<T?> GetAsync<T>(string endpoint)
        {
            var response = await _httpClient.GetAsync(endpoint);

            return await HandleResponse<T>(response);
        }

        public async Task<T?> PostAsync<T>(string endpoint, object data)
        {
            var content = CreateJsonContent(data);

            var response = await _httpClient.PostAsync(endpoint, content);

            return await HandleResponse<T>(response);
        }

        public async Task<T?> PutAsync<T>(string endpoint, object data)
        {
            var content = CreateJsonContent(data);

            var response = await _httpClient.PutAsync(endpoint, content);

            return await HandleResponse<T>(response);
        }

        public async Task DeleteAsync(string endpoint)
        {
            var response = await _httpClient.DeleteAsync(endpoint);

            if (!response.IsSuccessStatusCode)
            {
                var error = await response.Content.ReadAsStringAsync();
                throw new HttpRequestException($"DELETE failed: {response.StatusCode}, {error}");
            }
        }

        private StringContent CreateJsonContent(object data)
        {
            return new StringContent(
                JsonConvert.SerializeObject(data),
                Encoding.UTF8,
                "application/json"
            );
        }

        private async Task<T?> HandleResponse<T>(HttpResponseMessage response)
        {
            var responseData = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
            {
                throw new HttpRequestException(
                    $"Request failed: {response.StatusCode}, {responseData}"
                );
            }

            return JsonConvert.DeserializeObject<T>(responseData);
        }
    }
}