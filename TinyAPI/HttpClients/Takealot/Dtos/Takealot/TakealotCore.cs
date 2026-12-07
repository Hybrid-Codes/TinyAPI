namespace TinyAPI.HttpClients.Takealot.Dtos.Takealot;

internal record TakealotCore()
{
    public int Id {get; set;}

    public required string Title {get; set;}

    public string? Brand {get; set;}

    public decimal StarRating {get; set;}

}

