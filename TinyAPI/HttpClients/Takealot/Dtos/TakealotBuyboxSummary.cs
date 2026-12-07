namespace TinyAPI.HttpClients.Takealot.Dtos;

internal record TakealotBuyboxSummary
{
    public required List<decimal> Prices {get; set;}
}
