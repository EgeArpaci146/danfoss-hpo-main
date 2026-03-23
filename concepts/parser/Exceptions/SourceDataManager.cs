using ClosedXML.Excel;
using parser.Enums;
using parser.Exceptions;


namespace parser
{
    public class SourceDataManager
    {
        const int winterOffset = 2;
        const int summerOffset = 7;
        const int verticalOffset = 3;

        private List<HourlyChunk> winterChunks = [] ;
        private List<HourlyChunk> summerChunks = [];


        public void loadWinterChunks(IXLWorksheet worksheet)
        {
            int firstRow = worksheet.FirstRowUsed().RowNumber() + verticalOffset;
            int lastRow = worksheet.LastRowUsed().RowNumber();

            var dataRows = worksheet.Rows(firstRow, lastRow);


            foreach(var row in dataRows)
            {
                var startCell = row.Cell(winterOffset);
                var endCell = startCell.CellRight();
                var demandCell = endCell.CellRight();
                var priceCell = demandCell.CellRight();
            

            winterChunks.Add(new HourlyChunk
            {
                Start =  startCell.GetDateTime(),
                End = endCell.GetDateTime(),
                Demand = demandCell.GetDouble(),
                Price = priceCell.GetDouble()


            });
            }
        }

             public void loadSummerChunks(IXLWorksheet worksheet)
        {
            int firstRow = worksheet.FirstRowUsed().RowNumber() + verticalOffset;
            int lastRow = worksheet.LastRowUsed().RowNumber();

            var dataRows = worksheet.Rows(firstRow, lastRow);
            foreach (var row in dataRows)
            {
                var startCell = row.Cell(summerOffset);
                var endCell = startCell.CellRight();
                var demandCell = endCell.CellRight();
                var priceCell = demandCell.CellRight();
                summerChunks.Add(new HourlyChunk
                {
                    Start = startCell.GetDateTime(),
                    End = endCell.GetDateTime(),
                    Demand = demandCell.GetDouble(),
                    Price = priceCell.GetDouble()
                });
            }
        }
        public void loadChunks(IXLWorksheet worksheet)
        {
            loadWinterChunks(worksheet);
            loadSummerChunks(worksheet);
        }

        public void printChunks()
        {
            Console.WriteLine("Winter Chunks:");
            foreach (var chunk in winterChunks)
            {
                Console.WriteLine($"Start: {chunk.Start}, End: {chunk.End}, Demand: {chunk.Demand}, Price: {chunk.Price}");
            }

            Console.WriteLine("-----------------------------");

            Console.WriteLine("Summer Chunks:");
            foreach (var chunk in summerChunks)
            {
                Console.WriteLine($"Start: {chunk.Start}, End: {chunk.End}, Demand: {chunk.Demand}, Price: {chunk.Price}");
            }  
        }


        public void servingChunksWinter(DateTime fromDateWinter, DateTime toDateWinter)
        {
            if (fromDateWinter > toDateWinter)
            {
                Console.WriteLine("Give a valid date range");
            }
            bool Found = false;
            Console.WriteLine("Winter Chunks:");
            foreach (var chunk in winterChunks)
            {
                DateTime chunkDate = chunk.Start;
                if (chunkDate >= fromDateWinter && chunkDate <= toDateWinter)
                {
                    Console.WriteLine($"Start: {chunk.Start}, End: {chunk.End}, Demand: {chunk.Demand}, Price: {chunk.Price}");
                    Found = true;
                }
            }
        }

            public void servingChunksSummer(DateTime fromDateSummer, DateTime toDateSummer)
            {
                if (fromDateSummer > toDateSummer)
                {
                    Console.WriteLine("Give a valid date range");
                }
                bool Found = false;
                Console.WriteLine("Summer Chunks:");
                foreach (var chunk in summerChunks)
                {
                    DateTime chunkDate = chunk.Start;
                    if (chunkDate >= fromDateSummer && chunkDate <= toDateSummer)
                    {
                        Console.WriteLine($"Start: {chunk.Start}, End: {chunk.End}, Demand: {chunk.Demand}, Price: {chunk.Price}");
                        Found = true;
                    }
                }
            }
        
    }
}