using BL.Contract;
using BL.Dtos;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace BL.Services.Payment
{
    public class PayPalGateway : IPaymentGateway
    {
        private readonly HttpClient _client;
        private readonly IConfiguration _config;
        private readonly ILogger<PayPalGateway> _logger;

        public PayPalGateway(HttpClient client, IConfiguration config, ILogger<PayPalGateway> logger = null)
        {
            _client = client;
            _config = config;
            _logger = logger;
        }

        private async Task<string> GetAccessTokenAsync()
        {
            try
            {
                var clientId = _config["PayPal:ClientId"];
                var secret = _config["PayPal:Secret"];
                var env = _config["PayPal:Environment"];

                if (string.IsNullOrEmpty(clientId) || string.IsNullOrEmpty(secret))
                    throw new Exception("PayPal ClientId or Secret is missing in configuration");

                var url = env == "live"
                    ? "https://api.paypal.com/v1/oauth2/token"
                    : "https://api-m.sandbox.paypal.com/v1/oauth2/token";

                var authHeader = Convert.ToBase64String(Encoding.UTF8.GetBytes($"{clientId}:{secret}"));
                var request = new HttpRequestMessage(HttpMethod.Post, url);
                request.Headers.Authorization = new AuthenticationHeaderValue("Basic", authHeader);
                request.Content = new StringContent("grant_type=client_credentials", Encoding.UTF8, "application/x-www-form-urlencoded");

                var response = await _client.SendAsync(request);
                var content = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                {
                    _logger?.LogError($"Failed to get PayPal access token. Status: {response.StatusCode}, Response: {content}");
                    throw new Exception($"Failed to get access token: {content}");
                }

                var json = JsonSerializer.Deserialize<JsonElement>(content);
                var token = json.GetProperty("access_token").GetString();

                if (string.IsNullOrEmpty(token))
                    throw new Exception("Access token is null or empty");

                return token;
            }
            catch (Exception ex)
            {
                _logger?.LogError(ex, "Error getting PayPal access token");
                throw;
            }
        }

        public async Task<string> GetOrderStatus(string orderId)
        {
            return await GetOrderStatus(orderId, null);
        }

        private async Task<string> GetOrderStatus(string orderId, string existingAccessToken)
        {
            try
            {
                var env = _config["PayPal:Environment"];
                var baseUrl = env == "live"
                    ? "https://api.paypal.com"
                    : "https://api-m.sandbox.paypal.com";

                var url = $"{baseUrl}/v2/checkout/orders/{orderId}";

                var accessToken = existingAccessToken ?? await GetAccessTokenAsync();

                using var req = new HttpRequestMessage(HttpMethod.Get, url);
                req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);

                var response = await _client.SendAsync(req);
                var body = await response.Content.ReadAsStringAsync();

                _logger?.LogInformation($"PayPal Order Status Response for {orderId}: {body}");

                if (!response.IsSuccessStatusCode)
                    return "UNKNOWN";

                var json = JsonSerializer.Deserialize<JsonElement>(body);
                return json.TryGetProperty("status", out var status) ? status.GetString() : "UNKNOWN";
            }
            catch (Exception ex)
            {
                _logger?.LogError(ex, $"Error getting order status for {orderId}");
                return "ERROR";
            }
        }

        public async Task<(string, bool)> CreateOrder(CreatePaymentRequest requestData)
        {
            try
            {
                if (requestData == null || requestData.Items == null || !requestData.Items.Any())
                    return ("Invalid request: No items provided", false);

                var env = _config["PayPal:Environment"];
                var url = env == "live"
                    ? "https://api.paypal.com/v2/checkout/orders"
                    : "https://api-m.sandbox.paypal.com/v2/checkout/orders";

                string accessToken;
                try
                {
                    accessToken = await GetAccessTokenAsync();
                }
                catch (Exception ex)
                {
                    return ($"Failed to get access token: {ex.Message}", false);
                }

                var total = requestData.Amount;

                if (total <= 0)
                    return ("Total amount must be greater than zero", false);

                var items = requestData.Items.Select(item => new
                {
                    name = item.Name ?? "Item",
                    description = item.Description ?? "",
                    unit_amount = new
                    {
                        currency_code = "USD",
                        value = item.Price.ToString("F2", CultureInfo.InvariantCulture)
                    },
                    quantity = item.Quantity.ToString(CultureInfo.InvariantCulture),
                    category = "PHYSICAL_GOODS"
                });

                var returnUrl = _config["PayPal:ReturnUrl"] ?? "https://localhost:7134/api/Payment/success";
                var cancelUrl = _config["PayPal:CancelUrl"] ?? "https://localhost:7134/api/Payment/cancel";

                var body = new
                {
                    intent = "CAPTURE",
                    purchase_units = new[]
                    {
                        new
                        {
                            amount = new
                            {
                                currency_code = "USD",
                                value = total.ToString("F2", CultureInfo.InvariantCulture),
                                breakdown = new
                                {
                                    item_total = new
                                    {
                                        currency_code = "USD",
                                        value = total.ToString("F2", CultureInfo.InvariantCulture)
                                    }
                                }
                            },
                            items = items
                        }
                    },
                    application_context = new
                    {
                        shipping_preference = "NO_SHIPPING",
                        user_action = "PAY_NOW",
                        return_url = returnUrl,
                        cancel_url = cancelUrl
                    }
                };

                var request = new HttpRequestMessage(HttpMethod.Post, url);
                request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);
                request.Content = new StringContent(JsonSerializer.Serialize(body), Encoding.UTF8, "application/json");

                var response = await _client.SendAsync(request);
                var result = await response.Content.ReadAsStringAsync();

                _logger?.LogInformation($"PayPal CreateOrder Response: {result}");

                try
                {
                    var json = JsonSerializer.Deserialize<JsonElement>(result);

                    if (!response.IsSuccessStatusCode)
                    {
                        var errorMessage = json.TryGetProperty("message", out var msg)
                            ? msg.GetString()
                            : result;
                        return ($"PayPal error: {errorMessage}", false);
                    }

                    if (!json.TryGetProperty("id", out var idProperty))
                        return ($"Missing 'id' in response: {result}", false);

                    string orderId = idProperty.GetString();

                    if (string.IsNullOrEmpty(orderId))
                        return ("Order ID is null or empty", false);

                    return (orderId, true);
                }
                catch (JsonException ex)
                {
                    _logger?.LogError(ex, $"Failed to parse PayPal response: {result}");
                    return ($"Failed to parse response: {ex.Message}", false);
                }
            }
            catch (Exception ex)
            {
                _logger?.LogError(ex, "Error creating PayPal order");
                return ($"CreateOrder error: {ex.Message}", false);
            }
        }

        public async Task<(string, bool)> CaptureOrder(string orderId)
        {
            try
            {
                if (string.IsNullOrEmpty(orderId))
                    return ("OrderId is required", false);

                string accessToken;
                try
                {
                    accessToken = await GetAccessTokenAsync();
                }
                catch (Exception ex)
                {
                    return ($"Failed to get access token: {ex.Message}", false);
                }

                var status = await GetOrderStatus(orderId, accessToken);
                _logger?.LogInformation($"Order {orderId} status: {status}");

                if (status == "COMPLETED")
                {
                    return ("Order already captured", true);
                }

                if (status != "APPROVED" && status != "CREATED")
                {
                    return ($"Order cannot be captured. Current status: {status}", false);
                }

                var env = _config["PayPal:Environment"];
                var baseUrl = env == "live"
                    ? "https://api.paypal.com"
                    : "https://api-m.sandbox.paypal.com";

                var url = $"{baseUrl}/v2/checkout/orders/{orderId}/capture";

                using var req = new HttpRequestMessage(HttpMethod.Post, url);
                req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);
                req.Headers.Accept.Clear();
                req.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                req.Content = new StringContent("{}", Encoding.UTF8, "application/json");

                var response = await _client.SendAsync(req);
                var body = await response.Content.ReadAsStringAsync();

                _logger?.LogInformation($"PayPal CaptureOrder Response for {orderId}: {body}");

                if (!response.IsSuccessStatusCode)
                {
                    _logger?.LogError($"PayPal capture FULL error body for order {orderId}: {body}");

                    try
                    {
                        var errorJson = JsonSerializer.Deserialize<JsonElement>(body);
                        var errorMessage = errorJson.TryGetProperty("message", out var msg)
                            ? msg.GetString()
                            : body;

                        var debugId = errorJson.TryGetProperty("debug_id", out var debug)
                            ? debug.GetString()
                            : "N/A";

                        string detailedIssue = "";
                        if (errorJson.TryGetProperty("details", out var details) && details.GetArrayLength() > 0)
                        {
                            var firstDetail = details[0];
                            var issue = firstDetail.TryGetProperty("issue", out var i) ? i.GetString() : "";
                            var description = firstDetail.TryGetProperty("description", out var d) ? d.GetString() : "";
                            detailedIssue = $" | Issue: {issue} - {description}";
                        }

                        return ($"Capture failed: {errorMessage}{detailedIssue} (Debug ID: {debugId})", false);
                    }
                    catch
                    {
                        return ($"Capture failed with status {response.StatusCode}: {body}", false);
                    }
                }

                return (body, true);
            }
            catch (Exception ex)
            {
                _logger?.LogError(ex, $"Error capturing PayPal order {orderId}");
                return ($"CaptureOrder error: {ex.Message}", false);
            }
        }
    }
}