using System.Text.Json.Serialization;

namespace AssetManager.Models
{
    public class ProductionUnits
    {
        [JsonPropertyName("id")]
        public string Id { get; set; } = string.Empty;

        [JsonPropertyName("name")]
        public string Name { get; set;} = string.Empty;

        [JsonPropertyName("producedHeatMW")]
        public double ProducedHeatMW { get; set; }

        [JsonPropertyName("electricityMW")]
        public double ElectricityMW { get; set; }

        [JsonPropertyName("productionCostDKK")]
        public double ProductionCostDKK { get; set; }

        [JsonPropertyName("primaryEnergyRatio")]
        public double PrimaryEnergyRatio { get; set; }

        [JsonPropertyName("co2EmissionsKg")]
        public double Co2EmissionsKg { get; set; }

    }
}