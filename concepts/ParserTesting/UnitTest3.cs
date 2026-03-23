using Xunit;
using ClosedXML.Excel;
using ParserLibrary;
using ParserLibrary.Exceptions;

namespace ParserLibrary.Tests
{
    public class UnitTest3
    {
        [Fact]
        public void ExtractChunks_PosTest()
        {
            using var wb = new XLWorkbook();
            var ws = wb.Worksheets.Add("Data");
            ws.Cell(1, 2).Value = "Winter";
            ws.Cell(1, 7).Value = "Summer";
            ws.Cell(4, 1).Value = DateTime.Now;
            ws.Cell(4, 2).Value = DateTime.Now;
            ws.Cell(4, 3).Value = 100;
            ws.Cell(4, 4).Value = 50;

            var result = Parser.ExtractChunks(ws, 0);
            Assert.Single(result);
        }

        [Fact]
        public void ExtractChunks_NegTest()
        {
            using var wb = new XLWorkbook();
            var ws = wb.Worksheets.Add("Data");
            ws.Cell(1, 2).Value = "Winter";
            ws.Cell(1, 7).Value = "Summer";
            ws.Cell(4, 1).Value = DateTime.Now;
            ws.Cell(4, 2).Value = DateTime.Now;
            ws.Cell(4, 3).Value = "High";
            ws.Cell(4, 4).Value = 50;

            Assert.Throws<MalformedFileException>(() => Parser.ExtractChunks(ws, 0));
        }

        [Fact]
        public void ExtractChunks_EdgeTest()
        {
            using var wb = new XLWorkbook();
            var ws = wb.Worksheets.Add("Data");

            ws.Cell(1, 2).Value = "Winter";
            ws.Cell(1, 7).Value = "Summer";
            int startCol = 7;
            int dataRow = 4;

            ws.Cell(dataRow, startCol).Value = DateTime.Now;         
            ws.Cell(dataRow, startCol + 1).Value = DateTime.Now;      
            ws.Cell(dataRow, startCol + 2).Value = 100.0;           
            ws.Cell(dataRow, startCol + 3).Value = 50.0;   

            var result = Parser.ExtractChunks(ws, 1);
            Assert.Single(result);
            Assert.Equal(100.0, result[0].Demand);
        }
    }
}