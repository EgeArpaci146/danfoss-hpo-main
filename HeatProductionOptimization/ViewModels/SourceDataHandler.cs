using System;
using System.Collections.Generic;
using System.IO;
using System.Globalization;


namespace HeatProductionOptimization.ViewModels
{
    public class SourceDataHandler
    {
        public List<HeatData> WinterData = new List<HeatData>();
        public List<HeatData> SummerData = new List<HeatData>();

        public void LoadData(string path)
        {
            var lines = File.ReadAllLines(path);

            for (int i = 3; i < lines.Length; i++)
            {
                var parts = lines[i].Split(',');

                if (!string.IsNullOrWhiteSpace(parts[0]))
                {
                    HeatData winter = new HeatData
                    {
                        TimeFrom = DateTime.Parse(parts[0]),
                        TimeTo = DateTime.Parse(parts[1]),
                        HeatDemand = double.Parse(parts[2]),
                        ElectricityPrice = double.Parse(parts[3])
                    };

                    WinterData.Add(winter);
                }

                if (parts.Length > 7 && !string.IsNullOrWhiteSpace(parts[5]))
                {
                    HeatData summer = new HeatData
                    {
                        TimeFrom = DateTime.Parse(parts[5]),
                        TimeTo = DateTime.Parse(parts[6]),
                        HeatDemand = double.Parse(parts[7]),
                        ElectricityPrice = double.Parse(parts[8])
                    };

                    SummerData.Add(summer);
                }
            }
        }
    }
}