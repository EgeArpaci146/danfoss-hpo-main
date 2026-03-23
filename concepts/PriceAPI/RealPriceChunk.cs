using System.Globalization;
using System.Text.Json.Serialization;

namespace PriceAPI;

public class RealPriceChunk
{
    public DateTimeOffset Time { get; private set; }

    [JsonPropertyName("TimeUTC")]
    public string RawTime
    {
        init => Time = DateTimeOffset.ParseExact(
                value,
                "yyyy-MM-dd'T'HH:mm:ss",
                CultureInfo.InvariantCulture,
                DateTimeStyles.AssumeUniversal | DateTimeStyles.AdjustToUniversal
                );
    }

    [JsonPropertyName("PriceArea")]
    public string Area { get; set; }

    [JsonPropertyName("DayAheadPriceDKK")]
    public double PriceDKK { get; set; }

    [JsonPropertyName("DayAheadPriceEUR")]
    public double PriceEuro { get; set; }

}