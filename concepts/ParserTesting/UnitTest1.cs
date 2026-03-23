using Xunit;
using ClosedXML.Excel;
using ParserLibrary;
using ParserLibrary.Exceptions;

namespace ParserLibrary.Tests
{
    public class UnitTest1
    {
        [Fact]
        public void CheckHeader_PosTest()
        {
            using var workbook = new XLWorkbook();
            var worksheet = workbook.Worksheets.Add("TestSheet");
            var row = worksheet.Row(1);

            row.Cell(2).Value = "Winter";
            row.Cell(7).Value = "Summer";

            var result = Parser.CheckHeader(row);

            Assert.True(result);
        }

        [Fact]
        public void CheckHeader_NegTest()
        {
            using var wb = new XLWorkbook();
            var row = wb.Worksheets.Add("Test").Row(1);
            row.Cell(2).Value = "Winter";
            row.Cell(3).Value = "Interference";
            row.Cell(7).Value = "Summer";
            Assert.False(Parser.CheckHeader(row));
        }

        [Fact]
        public void CheckHeader_EdgeTest()
        {
            using var wb = new XLWorkbook();
            var row = wb.Worksheets.Add("Test").Row(1);
            row.Cell(2).Value = "WINTER";
            row.Cell(7).Value = "summer";
            row.Cell(3).Clear();
            Assert.True(Parser.CheckHeader(row));
        }
    }
}