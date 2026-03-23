using System;
using CsvHelper;
using CsvHelper.Configuration.Attributes;

namespace HPOLogic
{
    public class ProductionResult
    {
        [Name("From")]
        public DateTime TimeFrom { get; set; }
        [Name("To")]
        public DateTime TimeTo { get; set; }
        [Name("Id")]
        public string Id { get; set; }
        [Name("Usage")]
        public double UsagePercentage { get; set; }
        [Name("Heat")]
        public double HeatProduced { get; set; }
        [Name("Elec")]
        public double ElectricityProduced { get; set; }
        [Name("Cost")]
        public double ProductionCost { get; set; }
        [Name("CO2")]
        public double CO2Produced { get; set; }
    }
}