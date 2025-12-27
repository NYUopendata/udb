using ImportExcel.Kernal;
using ImportExcel.OpenDataInputModel;
using ImportExcel.OpenDataInputModel.Shared;
using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.Tool
{
    public  class ExportService<TImportModel>
    {
        public IEnumerable<ErrorRow<TImportModel>> Errors { get; private set; }
        public ExportService(IEnumerable<ErrorRow<TImportModel>> errors)
        {
            Errors = errors;
        }

        public static void ExportError(IEnumerable<ErrorRow<TImportModel>> errors, string fileName, string sheetName, string[] headers)
            => new ExportService<TImportModel>(errors).CreateExcelFile(fileName, sheetName, headers);

        public  void CreateExcelFile(string fileName, string sheetName, string[] headers)
        {
            ////建立Excel 2007檔案
            IWorkbook wb = new XSSFWorkbook();
            ISheet ws = wb.CreateSheet(sheetName);
            ws.CreateRow(0);
            int headerColumnIndex = 0;
            foreach (var header in headers)
            {
                ws.GetRow(0).CreateCell(headerColumnIndex).SetCellValue(header);
                headerColumnIndex++;
            }
            int dataRowIndex = 1;
            foreach (var entity in Errors)
            {
                ws.CreateRow(dataRowIndex);
                int dataColumnIndex = 0;
                var values = (entity.Data as ValueObject).GetAtomicValues();
                foreach (var value in values)
                {

                    ws.GetRow(dataRowIndex).CreateCell(dataColumnIndex).SetCellValue(value==null?" ":value.ToString());
                    dataColumnIndex++;
                }
                string message = entity.Errors.Select(x => x.Description).Aggregate((current, next) => $"{current}，{next}");
                ws.GetRow(dataRowIndex).CreateCell(dataColumnIndex).SetCellValue(message);
                dataRowIndex++;
            }
            FileStream file = new FileStream($@"D:\e\{fileName}.xlsx", FileMode.Create);//產生檔案
            wb.Write(file);
            file.Close();
        }
    }
}
