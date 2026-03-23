using CsvHelper;
using System.Globalization;

namespace HPOLogic
{
    public class ResultDataManager
    {
        public void SaveResults(string path, List<ProductionResult> results)
        {
            List<string> lines = new List<string>();

            lines.Add("From,To,Id,Usage,Heat,Elec,Cost,CO2");

            foreach (var r in results)
            {
                string line =
                    $"{r.TimeFrom}," +
                    $"{r.TimeTo}," +
                    $"{r.Id}," +
                    $"{r.UsagePercentage}," +
                    $"{r.HeatProduced.ToString()}," +
                    $"{r.ElectricityProduced.ToString()}," +
                    $"{r.ProductionCost.ToString()}," +
                    $"{r.CO2Produced.ToString()}";

                lines.Add(line);
            }

            File.WriteAllLines(path, lines);
        }

        public List<ProductionResult> LoadResults(string path)
        {
            if (!File.Exists(path))
                return [];

            using (var reader = new StreamReader(path))
            using (var csv = new CsvReader(reader, CultureInfo.InvariantCulture))
            {
                var records = csv.GetRecords<ProductionResult>() ?? [];

                foreach (var r in records)
                {
                    Console.WriteLine($"From: {r.TimeFrom}\nTo: {r.TimeTo}\nId: {r.Id}\nUsage: {r.UsagePercentage}");
                }

                return records!.ToList();
            }

            return [];
        }
    }
}