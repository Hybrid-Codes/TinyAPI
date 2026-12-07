using System.Text.Json;
using TinyAPI.HttpClients.Takealot.Dtos;
using TinyAPI.Models.Takealot;

namespace TinyAPI.HttpClients.Takealot;

public class TakealotClient(HttpClient http)
{

    private static readonly JsonSerializerOptions Options = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower
    };

    public async Task<List<Product>> SearchAsync(string query)
    {
        string json = await http.GetStringAsync($"searches/products,seo?qsearch={Uri.EscapeDataString(query)}");

        TakealotSearchResponse? response = JsonSerializer.Deserialize<TakealotSearchResponse>(json, Options);

        return response?.Sections.Products.Results.Select(item => new Product
        {
            Id = item.ProductViews.Core.Id,
            Title = item.ProductViews.Core.Title,
            Price = item.ProductViews.BuyboxSummary.Prices.Min(),
            Brand = item.ProductViews.Core.Brand,
            StarRating = item.ProductViews.Core.StarRating
        }).ToList() ?? [];
    }
}
