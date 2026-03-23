using System.Text.Json;
using AssetManager.Models;

namespace AssetManager
{
    class AssetManager
    {
        private readonly HeatingGrid _grid;

        public AssetManager(string dataFilePath = "Models/assets.json")
        {
            if(!File.Exists(dataFilePath))
                throw new FileNotFoundException($"Asset data file not found!!!{dataFilePath}");

            string json = File.ReadAllText(dataFilePath);
            _grid = JsonSerializer.Deserialize<HeatingGrid>(json) ?? throw new InvalidDataException("failed to deserialize data");
        }

        public List<ProductionUnits> GetUnits() => _grid.ProductionUnits; 

    }
        
}

