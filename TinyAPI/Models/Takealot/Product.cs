namespace TinyAPI.Models.Takealot;

public sealed class Product
{
    public int ID {get; set;}

    public required string Title {get; set;}

    public required string Brand {get; set;}

    public decimal StarRating {get; set;}

}

