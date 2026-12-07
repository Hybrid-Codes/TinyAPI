namespace TinyAPI.HttpClients.Takealot.Dtos.Takealot;

internal record TakealotBuyboxSummary
{
    public required List<decimal> Prices {get; set;}
}
