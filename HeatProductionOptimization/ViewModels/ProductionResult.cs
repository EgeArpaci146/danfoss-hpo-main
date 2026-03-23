using System;
using CsvHelper;

namespace HeatProductionOptimization.ViewModels
{
    public class ProductionResult
    {
        public DateTime TimeFrom { get; set; }
        public DateTime TimeTo { get; set; }
        public string Id { get; set; }
        public double UsagePercentage { get; set; }

        public double HeatProduced { get; set; }
        public double ElectricityProduced { get; set; }

        public double ProductionCost { get; set; }
        public double PrimaryEnergyUsed { get; set; }

        public double CO2Produced { get; set; }
    }
}