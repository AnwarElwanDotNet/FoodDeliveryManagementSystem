using Microsoft.AspNetCore.Http;
using Newtonsoft.Json;
using System.Net;
using System.Net.Http.Headers;
using System.Text;
using WebApi.Models;


namespace Ui.Services
{
    public class GenericApiClient
    {
        private readonly HttpClient _httpClient;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public GenericApiClient(
            IHttpClientFactory httpClientFactory,
            IConfiguration configuration,
            IHttpContextAccessor httpContextAccessor)
        {
            _httpClient = httpClientFactory.CreateClient("ApiClient");
            _httpContextAccessor = httpContextAccessor;

            var baseUrl = configuration["ApiSettings:BaseUrl"];

            if (string.IsNullOrWhiteSpace(baseUrl))
                throw new Exception("ApiSettings:BaseUrl is missing in appsettings.json");

            _httpClient.BaseAddress = new Uri(baseUrl);
        }

        // ================= GET =================
        public async Task<T?> GetAsync<T>(string endpoint)
        {
            var request = CreateRequest(HttpMethod.Get, endpoint, null);
            var response = await _httpClient.SendAsync(request);
            return await HandleResponse<T>(response);
        }

        // ================= POST =================
        public async Task<T?> PostAsync<T>(string endpoint, object data)
        {
            var request = CreateRequest(HttpMethod.Post, endpoint, data);
            var response = await _httpClient.SendAsync(request);
            return await HandleResponse<T>(response);
        }

        // ================= PUT =================
        public async Task<T?> PutAsync<T>(string endpoint, object data)
        {
            var request = CreateRequest(HttpMethod.Put, endpoint, data);
            var response = await _httpClient.SendAsync(request);
            return await HandleResponse<T>(response);
        }

        // ================= DELETE =================
        public async Task<bool> DeleteAsync(string endpoint)
        {
            var request = CreateRequest(HttpMethod.Delete, endpoint, null);
            var response = await _httpClient.SendAsync(request);

            return response.IsSuccessStatusCode;
        }

        // ================= REQUEST =================
        private HttpRequestMessage CreateRequest(HttpMethod method, string endpoint, object? data)
        {
            var request = new HttpRequestMessage(method, endpoint);

            AttachToken(request);

            if (data != null)
            {
                request.Content = new StringContent(
                    JsonConvert.SerializeObject(data),
                    Encoding.UTF8,
                    "application/json");
            }

            return request;
        }

        // ================= TOKEN (FIX IMPORTANT 🔥) =================
        private void AttachToken(HttpRequestMessage request)
        {
            var httpContext = _httpContextAccessor.HttpContext;

            if (httpContext == null)
                return;

            string? token = null;

            // 1️⃣ Cookie (primary)
            token = httpContext.Request.Cookies["AccessToken"];

            // 2️⃣ fallback (Items)
            if (string.IsNullOrWhiteSpace(token))
                token = httpContext.Items["AccessToken"]?.ToString();

            // 3️⃣ fallback (Authorization header لو موجود)
            if (string.IsNullOrWhiteSpace(token) &&
                httpContext.Request.Headers.ContainsKey("Authorization"))
            {
                var header = httpContext.Request.Headers["Authorization"].ToString();
                if (header.StartsWith("Bearer "))
                    token = header["Bearer ".Length..];
            }

            if (string.IsNullOrWhiteSpace(token))
                return;

            request.Headers.Authorization =
                new AuthenticationHeaderValue("Bearer", token);
        }

        // ================= RESPONSE =================
        private async Task<T?> HandleResponse<T>(HttpResponseMessage response)
        {
            var content = await response.Content.ReadAsStringAsync();

            if (response.StatusCode == HttpStatusCode.Unauthorized)
                return default;

            if (!response.IsSuccessStatusCode)
                throw new HttpRequestException(content);

            try
            {
                var wrapped = JsonConvert.DeserializeObject<ApiResponse<T>>(content);

                if (wrapped != null)
                {
                    if (!wrapped.Success)
                        throw new Exception(wrapped.Message);

                    return wrapped.Data;
                }
            }
            catch
            {
                return JsonConvert.DeserializeObject<T>(content);
            }

            return default;
        }
    }
}