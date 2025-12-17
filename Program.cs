using System.Net.ServerSentEvents;
using System.Text.Json;

// Simulate a Hosted Service starting up
Console.WriteLine("Starting Stock Ticker Client...");

using var client = new HttpClient();

// Add Authentication Header
client.DefaultRequestHeaders.Add("X-API-Key", "secret-key-123");

// Connect to the SSE stream
// Note: In a real Hosted Service, you'd handle reconnection logic here.
using var stream = await client.GetStreamAsync("http://localhost:5000/stock-stream-batch");

// Use SseParser to read the stream
var parser = SseParser.Create(stream);

await foreach (var sseItem in parser.EnumerateAsync())
{
    if (sseItem.EventType == "price-update")
    {
        // Deserialize the list of updates
        var update = JsonSerializer.Deserialize<StockUpdate>(sseItem.Data, new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        });

        if (update is not null)
        {
            //foreach(var update in stockUpdates)
            //{
                Console.WriteLine($"Received Update: {update.Symbol} is now ${update.Price} at {update.Timestamp.ToLocalTime()}");
          //  }
        }
    }
}

record StockUpdate(string Symbol, decimal Price, DateTime Timestamp);
