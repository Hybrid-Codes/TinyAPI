using TinyAPI.HttpClients.Takealot;
using TinyAPI.Models.Takealot;

HttpClient http = new()
{
    BaseAddress = new Uri("https://api.takealot.com/rest/v-1-19-0/")
};

http.DefaultRequestHeaders.UserAgent.ParseAdd("TinyAPI/1.0 (personal project)");
TakealotClient takealot = new(http);

List<Product> products = await takealot.SearchAsync("rx 9070xt");

foreach (Product product in products)
{
    Console.WriteLine($"Title: {product.Title} Price: R{product.Price:0.00}");
}


