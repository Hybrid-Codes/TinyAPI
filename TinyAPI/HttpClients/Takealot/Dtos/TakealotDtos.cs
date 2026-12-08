namespace TinyAPI.HttpClients.Takealot.Dtos;

// Shape of the searches/products response:
// sections → products → results[] → product_views → core + buybox_summary (core + box = separate records)
internal record TakealotSearchResponse(TakealotSections Sections);
internal record TakealotSections(TakealotProductSection Products);
internal record TakealotProductSection(List<TakealotResult> Results);
internal record TakealotResult(TakealotProduct ProductViews);
internal record TakealotProduct(TakealotCore Core, TakealotBuyboxSummary BuyboxSummary);
