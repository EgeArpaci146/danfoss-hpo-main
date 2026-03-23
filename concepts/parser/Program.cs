using System;
using System.IO;
using System.Globalization;
using ClosedXML.Excel;

namespace parser
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string path = Path.GetFullPath(
                Path.Combine(AppContext.BaseDirectory, @"..\..\..\..\scenario1\data.xlsx"));

            using var stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
            using var workbook = new XLWorkbook(stream);

            var worksheet = workbook.Worksheet(1);

            SourceDataManager manager = new SourceDataManager();
            manager.loadChunks(worksheet);

            Console.WriteLine("Enter from date (dd.MM.yyyy HH.mm for winter)");
            string fromDateWinterInput = Console.ReadLine();

            Console.WriteLine("Enter to date (dd.MM.yyyy HH.mm for winter)");
            string toDateWinterInput = Console.ReadLine();

            DateTime fromDateWinter = DateTime.ParseExact(fromDateWinterInput, "dd.MM.yyyy HH.mm", CultureInfo.InvariantCulture);
            DateTime toDateWinter = DateTime.ParseExact(toDateWinterInput, "dd.MM.yyyy HH.mm", CultureInfo.InvariantCulture);

            manager.servingChunksWinter(fromDateWinter, toDateWinter);

            Console.WriteLine("Enter from date (dd.MM.yyyy HH.mm for summer)");
            string fromDateSummerInput = Console.ReadLine();

            Console.WriteLine("Enter to date (dd.MM.yyyy HH.mm for summer)");
            string toDateSummerInput = Console.ReadLine();

            DateTime fromDateSummer = DateTime.ParseExact(fromDateSummerInput, "dd.MM.yyyy HH.mm", CultureInfo.InvariantCulture);
            DateTime toDateSummer = DateTime.ParseExact(toDateSummerInput, "dd.MM.yyyy HH.mm", CultureInfo.InvariantCulture);

            manager.servingChunksSummer(fromDateSummer, toDateSummer);
        }
    }
}