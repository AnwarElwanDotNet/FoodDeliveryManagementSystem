using BL.Contract;
using System;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;

namespace BL.Services
{
    public class TranslationService : ITranslationService
    {
        private readonly HttpClient _httpClient;

        public TranslationService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<string> TranslateToEnglishAsync(string text)
        {
            if (string.IsNullOrWhiteSpace(text))
                return text;

            try
            {
                var url = $"https://api.mymemory.translated.net/get?q={Uri.EscapeDataString(text)}&langpair=ar|en";

                using var response = await _httpClient.GetAsync(url);
                var responseBody = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode || string.IsNullOrWhiteSpace(responseBody))
                    return text;

                using var doc = JsonDocument.Parse(responseBody);

                var translated = doc.RootElement
                    .GetProperty("responseData")
                    .GetProperty("translatedText")
                    .GetString();

                if (string.IsNullOrWhiteSpace(translated))
                    return text;

                return translated;
            }
            catch
            {
                return text;
            }
        }
    }
}