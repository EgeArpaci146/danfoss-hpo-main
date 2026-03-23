using System.Data;
using CsvHelper;

namespace HPOLogic
{
    public partial class Program
    {
        public static void Main(String[] args)
        {
            ResultDataManager rdm = new ResultDataManager();
            rdm.SaveResults("pisici", new List<ProductionResult>
            {
                new ProductionResult() 
                { 
                    TimeFrom = new DateTime(2026,11,30),
                    TimeTo = new DateTime(2027,04,04),
                    Id = "1",
                    UsagePercentage = 0.5,
                    HeatProduced = 0.5,
                    ElectricityProduced = 0.5,
                    ProductionCost = 0.5,
                    CO2Produced = 0.5
                },
                new ProductionResult()
                {
                    TimeFrom = new DateTime(2026,11,30),
                    TimeTo = new DateTime(2027,04,04),
                    Id = "2",
                    UsagePercentage = 0.5,
                    HeatProduced = 0.5,
                    ElectricityProduced = 0.5,
                    ProductionCost = 0.5,
                    CO2Produced = 0.5
                }
            });
            rdm.LoadResults("pisici");
        }
    }
}