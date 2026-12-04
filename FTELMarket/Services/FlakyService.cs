using System.Net.Http.Json;
using FTELMarket.Models;

namespace FTELMarket.Services;

public class FlakyService(HttpClient client, ILogger<FlakyService> logger)
{
    private readonly HttpClient _client = client;
    private readonly ILogger<FlakyService> _logger = logger;

    public async Task<string> CheckHealthAsync()
    {
        var response = await _client.GetAsync("/health");
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadAsStringAsync();
    }

    public async Task<List<FlakyCustomerDto>> GetCustomersAsync()
    {
        var allCustomers = new List<FlakyCustomerDto>();
        int page = 1;
        int total = int.MaxValue;

        while (allCustomers.Count < total)
        {
            _logger.LogInformation("Appel de flaky-api (page {Page}) pour récupérer les clients...", page);
            var result = await _client.GetFromJsonAsync<FlakyCustomerPageDto>($"/api/customers?page={page}&pageSize=500");

            if (result is null || result.Items.Count == 0)
                break;

            total = result.Total;
            allCustomers.AddRange(result.Items);
            page++;
        }

        return allCustomers;
    }

    public async Task<List<FlakyProductDto>> GetProductsAsync()
    {
        var allProducts = new List<FlakyProductDto>();
        int page = 1;
        int total = int.MaxValue;

        while (allProducts.Count < total)
        {
            _logger.LogInformation("Appel de flaky-api (page {Page}) pour récupérer les produits...", page);
            var result = await _client.GetFromJsonAsync<FlakyProductPageDto>($"/api/products?page={page}&pageSize=500");

            if (result is null || result.Items.Count == 0)
                break;

            total = result.Total;
            allProducts.AddRange(result.Items);
            page++;
        }

        return allProducts;
    }

    public async Task<List<FlakyOrderDto>> GetOrdersAsync()
    {
        var allOrders = new List<FlakyOrderDto>();
        int page = 1;
        int total = int.MaxValue;

        while (allOrders.Count < total)
        {
            _logger.LogInformation("Appel de flaky-api (page {Page}) pour récupérer les commandes...", page);
            var result = await _client.GetFromJsonAsync<FlakyOrderPageDto>($"/api/orders?page={page}&pageSize=500");

            if (result is null || result.Items.Count == 0)
                break;

            total = result.Total;
            allOrders.AddRange(result.Items);
            page++;
        }

        return allOrders;
    }
}