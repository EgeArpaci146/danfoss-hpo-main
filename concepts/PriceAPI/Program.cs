using System.Collections.Specialized;
using ParserLibrary;
using System.Net.Http;
using System.Reflection.Metadata.Ecma335;
using System.Security.Cryptography;
using System.Web;
using System.Text.Json;
using System.Text.Json.Serialization.Metadata;
using ClosedXML.Excel;
using PriceAPI;

var baseLink = new UriBuilder("https://api.energidataservice.dk/dataset/DayAheadPrices");

var queries = HttpUtility.ParseQueryString(baseLink.Query);

queries["offset"] = "0";
queries["start"] = "2026-01-05T01:00";
queries["end"] = "2026-01-05T02:05";
queries["filter"] = "{\"PriceArea\":[\"DK1\",\"DK2\"]}";
queries["sort"] = "TimeUTC DESC";

baseLink.Query = queries.ToString();
Console.WriteLine((baseLink.Query));
using HttpClient client = new();
using HttpResponseMessage response = await client.GetAsync(baseLink.Uri);

if (!response.IsSuccessStatusCode)
{
    throw new Exception("failed req");
}

var jsonResponse = await response.Content.ReadAsStringAsync();
Console.WriteLine(jsonResponse);
using var doc = JsonDocument.Parse(jsonResponse);
var records = doc.RootElement.GetProperty("records");

List<RealPriceChunk?> chunks = [];
foreach (var chunk in records.EnumerateArray())
{
    Console.WriteLine(chunk.ToString());
    chunks.Add(JsonSerializer.Deserialize<RealPriceChunk>(chunk.ToString()));
}

foreach (var chunk in chunks)
{
    Console.WriteLine($"Time: {chunk.Time} | Area: {chunk.Area} | Price: {chunk.PriceDKK}");
}

/*IXLWorksheet? worksheet = Parser.GetWorksheet("data.xlsx");
Console.WriteLine("passed worksheet load");
var RealChunks = Parser.ExtractChunks(worksheet, 0);
Console.WriteLine("passed extraction");
*/