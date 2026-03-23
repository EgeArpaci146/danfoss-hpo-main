using System.Text.Json.Serialization;

namespace AssetManager.Models
{
    public class HeatingGrid
    {
        [JsonPropertyName("name")]
        public string Name { get; set; } = string.Empty;

        [JsonPropertyName("city")]
        public string City { get; set; } = string.Empty;

        [JsonPropertyName("arhitecture")]
        public string arhitecture { get; set; } = string.Empty;

        [JsonPropertyName("buildingCount")]
        public int buildingCount { get; set; } 

        [JsonPropertyName("productionUnits")]
        public List<ProductionUnits> ProductionUnits { get; set; }= new ();
    } 
}





















