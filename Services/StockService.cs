using System.Net.Http;
using HtmlAgilityPack;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace GoogleFinanceCrawler.Services;

public interface IStockService
{
    Task<StockData> GetStockDataAsync(string symbol);
}

public class StockService : IStockService
{
    private readonly HttpClient _httpClient;

    public StockService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<StockData> GetStockDataAsync(string symbol)
    {
        try
        {
            var url = $"https://www.google.com/finance/quote/{symbol}:TPE";
            var response = await _httpClient.GetAsync(url);
            var content = await response.Content.ReadAsStringAsync();

            var doc = new HtmlDocument();
            doc.LoadHtml(content);

            var priceNode = doc.DocumentNode.SelectSingleNode("//div[contains(@class, 'YMlKec')]");
            var changeNode = doc.DocumentNode.SelectSingleNode("//div[contains(@class, 'P2Luy')]");
            var changePercentNode = doc.DocumentNode.SelectSingleNode("//div[contains(@class, 'P2Luy')]/span[2]");

            var price = priceNode?.InnerText?.Trim() ?? "N/A";
            var change = changeNode?.InnerText?.Trim() ?? "N/A";
            var changePercent = changePercentNode?.InnerText?.Trim() ?? "N/A";

            return new StockData
            {
                Symbol = symbol,
                Price = price,
                Change = change,
                ChangePercent = changePercent
            };
        }
        catch (Exception ex)
        {
            return new StockData
            {
                Symbol = symbol,
                Error = ex.Message
            };
        }
    }
}

public class StockData
{
    public string? Symbol { get; set; }
    public string? Price { get; set; }
    public string? Change { get; set; }
    public string? ChangePercent { get; set; }
    public string? Error { get; set; }
}
