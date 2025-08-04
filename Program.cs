using System.Net.Http;
using GoogleFinanceCrawler.Services;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

var services = new ServiceCollection()
    .AddLogging(builder =>
    {
        builder.AddConsole();
    })
    .AddHttpClient()
    .AddTransient<IStockService, StockService>()
    .BuildServiceProvider();

var logger = services.GetRequiredService<ILogger<Program>>();
var stockService = services.GetRequiredService<IStockService>();

try
{
    Console.WriteLine("輸入股票代號（例如：2330）：");
    string? symbol = Console.ReadLine();

    if (string.IsNullOrWhiteSpace(symbol))
    {
        logger.LogError("股票代號不能為空");
        return;
    }

    var stockData = await stockService.GetStockDataAsync(symbol!);

    Console.WriteLine($"\n股票資訊 - {stockData.Symbol}");
    Console.WriteLine($"當前價格：{stockData.Price}");
    Console.WriteLine($"漲跌：{stockData.Change}");
    Console.WriteLine($"漲跌百分比：{stockData.ChangePercent}");
}
catch (Exception ex)
{
    logger.LogError(ex, "發生錯誤");
    Console.WriteLine($"發生錯誤：{ex.Message}");
}
