using ClosedXML.Excel;
using ParserLibrary.Enums;
using ParserLibrary.Exceptions;

namespace ParserLibrary
{
    public class Parser
    {
        const int WINTEROFFSET = 2;
        const int SUMMEROFFSET = 7;
        const int VERTICALOFFSET = 3;

        public static bool CheckHeader(IXLRow row)
        {
            bool checkName(int offset, string which)
            {
                IXLCell refCell = row.Cell(offset);
                IXLCells blanks = row.Cells(offset + 1, offset + 3);
                if (refCell.DataType != XLDataType.Text || !refCell.GetString().Contains(which, StringComparison.CurrentCultureIgnoreCase)) return false;
                return blanks.All(cell => cell.DataType == XLDataType.Blank);
            }
            return checkName(SUMMEROFFSET, "summer") && checkName(WINTEROFFSET, "winter");
        }

        public static bool ValidateRow(params IXLCell[] cells)
        {
            for (int i = 0; i < cells.Length; i++)
            {
                if (cells[i].DataType != ((i > 1) ? XLDataType.Number : XLDataType.DateTime)) return false;
            }
            return true;
        }

        public static IXLWorksheet? GetWorksheet(string filePath)
        {
            XLWorkbook workbook = new ($"./{filePath}");
            return workbook.Worksheet(1);
        }

        public static List<Chunk> ExtractChunks(IXLWorksheet worksheet, int type)
        {
            IXLRow? typeRow = worksheet.FirstRowUsed() ?? throw new MalformedFileException(FileErrorType.Row);
            bool passed = CheckHeader(typeRow);
            if (!passed) throw new MalformedFileException(FileErrorType.Header);

            int HORIZONTALOFFSET = worksheet.FirstColumnUsed()!.ColumnNumber() + type * 5;

            int firstRow = worksheet.FirstRowUsed()!.RowNumber() + VERTICALOFFSET;
            int lastRow = worksheet.LastRowUsed()!.RowNumber();
            IXLRows dataRows = worksheet.Rows(firstRow, lastRow);
            List<Chunk> Chunks = [];
            foreach (IXLRow row in dataRows)
            {
                IXLCell startCell = row.Cell(HORIZONTALOFFSET);
                IXLCell endCell = startCell.CellRight();
                IXLCell demandCell = endCell.CellRight();
                IXLCell priceCell = demandCell.CellRight();

                if (!ValidateRow(startCell, endCell, demandCell, priceCell)) throw new MalformedFileException(FileErrorType.Data);

                Chunks.Add(new Chunk
                {
                    Start = startCell.GetDateTime(),
                    End = endCell.GetDateTime(),
                    Demand = demandCell.GetDouble(),
                    Price = priceCell.GetDouble()
                });
            }

            return Chunks;
        }
    }
}