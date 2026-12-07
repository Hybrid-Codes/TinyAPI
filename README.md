# TinyAPI

A small C# console app that searches Takealot and prints each product's title and lowest price.
It's a spike: a quick experiment to learn how to call a real-world JSON API from .NET before building the full price-comparison app.

> **Private learning project.**
>  It calls Takealot's public website API's. 
> It's for personal learning only: it isn't published or hosted live, and it doesn't share any data. Requests are made by hand, one search at a time.

## What it demonstrates

- **`HttpClient` with a base address:** the API root is set once, and requests use relative paths.
- **`async`/`await`:** the HTTP call is awaited, so no thread is blocked while waiting for the response.
- **DTOs vs domain model:** small `internal` records mirror Takealot's nested JSON; the app only ever sees a flat `Product`.
- **`System.Text.Json`:** deserialising with a snake-case naming policy (`star_rating` → `StarRating`).
- **LINQ mapping:** `Select` turns each nested result into a `Product`, taking the lowest of several variant prices with `Min()`.
- **Null safety:** `?.` and `?? []` return an empty list instead of crashing on a null response.
- **Query escaping:** search terms go through `Uri.EscapeDataString`.

## How it works

```
Program.cs
  └─ TakealotClient.SearchAsync("rx 9070 xt")
       ├─ GET searches/products,seo?qsearch=rx%209070%20xt
       ├─ deserialise into the DTOs
       │    sections → products → results[] → product_views → core + buybox_summary
       └─ map each result into a flat Product (Id, Title, Brand, Price, StarRating)
```

## Project structure

```
TinyAPI/
  HttpClients/Takealot/
    TakealotClient.cs     the HTTP call and the mapping
    Dtos/                 records shaped like Takealot's JSON
  Models/
    Product.cs            the flat model the rest of the app uses
  Program.cs              creates the client, runs a search, prints the results
```

## Running it

Requires the .NET 10 SDK.

```bash
dotnet run
```

Sample output:

```
Title: ASRock Radeon RX 9070 XT Taichi 16GB OC GDDR6 Graphics Card   Price: R35999,00
Title: ASUS Prime OC Edition Radeon RX 9070 XT 16GB GDDR6 Graphics Card   Price: R29759,00
Title: Gigabyte Radeon RX 9070 GAMING OC 16GB Graphics Card   Price: R27170,00
```

## What I learned along the way

- **Finding the right endpoint takes digging.** The network tab showed several candidates: `recommendations` ("you may also like"), `search/autocomplete` (suggested phrases only), `sponsored-products` (paid ads only), and finally `searches/…`, the real results.
- **Most query parameters weren't needed.** Stripping the URL down to `qsearch` showed that the session IDs, experiment ID and analytics flags were optional, which also kept my own browser IDs out of the code.
- **403 Forbidden** came from `HttpClient` sending no `User-Agent` header by default. Identifying the app honestly fixed it.
- **Search isn't matching.** A search for one GPU also returns related cards, and marketplace sellers list the same product at different prices.
- **Barcodes are available.** The `seo` section contains schema.org product data with EAN barcodes (`gtin13`) for many products, a better way to match products across shops than names.

## Next steps

This spike feeds into the main project: an ASP.NET Core Web API with a React front end, PostgreSQL and EF Core, comparing prices across several South African retailers behind a common `IPriceSource` interface.
