using GemBox.Spreadsheet;
using IP_Web.Domain.Report;
using IP_Web.Domain.ViewModel;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Web;
using System.Web.Mvc;

namespace OpenData.Models.CustomResult
{
    public class ExportResult<T> : ActionResult
    {
        public string SheetName { get; set; }
        public string FileName { get; set; }

        public SaveOptions FileType { get; set; }

        public string fileType { get; set; }

        public string[] Header { get; set; }
        public string[] Columns { get; set; }
        public string[] StatisticalDefinition { get; set; }
        public DataTable ExportData { get; set; }

        public IEnumerable<T> EntityData { get; set; }

        public ExcelFile ExportFile { get; set; }

        public string moneyUnit { get; set; }

        public ExportResult()
        {
        }

        public void DataTabletoExcel(System.Data.DataTable dt, string path, string Table_Name, string[] headers, string[] Statistical, string Export_Type)
        {
            var ExcelField = headers;
            int iStats_Row = 0, iStart_Row = 0, iEnds_Row = 0;

            GemBox.Spreadsheet.SpreadsheetInfo.SetLicense("E7OS-F3X9-PM5N-QB5W");
            ExcelFile obj_Exel = new ExcelFile();

            //設定[工作表名稱]
            ExcelWorksheet obj_Worksheet = obj_Exel.Worksheets.Add("Current");

            //設定[工作表名稱]
            //obj_Worksheet = obj_Exel.Worksheets.Add(ExcelField[0]);//陣列第一項為工作表名 ex.{ "學1-1.正式學籍在學學生數", "x", "x", "ss" };

            //設定表頭欄位名稱
            for (int i = 1; i < ExcelField.Length; i++)
            {
                obj_Worksheet.Cells[1, i - 1].Value = ExcelField[i];
            }
            //凍結窗格Freeze or Split Panes
            obj_Worksheet.Panes = new WorksheetPanes(PanesState.Frozen, 0, 2, "A3", PanePosition.BottomLeft);

            //表冊詳細名稱[0,欄位數量]
            CellRange trange = obj_Worksheet.Cells.GetSubrangeAbsolute(0, 0, 0, dt.Columns.Count - 1);
            trange.Value = ExcelField[0];
            trange.Merged = true;
            trange.Style.Borders.SetBorders(MultipleBorders.Outside, Color.Black, GemBox.Spreadsheet.LineStyle.Thin);

            ////設定欄位名稱
            //for (int i = 0; i < ExcelField.Length; i++)
            //{
            //    obj_Worksheet.Cells[0, i].Value = ExcelField[i];
            //    iEnd_Row = i;
            //}

            // datatable寫入obj_Worksheet
            obj_Worksheet.InsertDataTable(dt, new InsertDataTableOptions()
            {
                ColumnHeaders = false,
                StartRow = 2
            });

            //插入一列空白列 (無效)
            //obj_Worksheet.Rows[iEnd_Row + 1].InsertEmpty(1);

            //統計說明開始行 表總數+2行
            iStats_Row = dt.Rows.Count + 2;
            iEnds_Row = dt.Rows.Count + 2;

            //for (int i = 0; i < Statistical.Length; i++)
            //{
            //    //列是變動值
            //    iStart_Row = iStats_Row + i;
            //    obj_Worksheet.Cells[iStart_Row, 0].Value = Statistical[i];
            //}

            //丟Fun_Statistical 函式取得該表統計說明 ex.sSheet_Field[0]=學1-1
            //arStats_Items = Fun_Statistical(sSheet_Field[0]);
            string[] arStats_Items = Statistical;
            for (int i = 0; i < arStats_Items.Length; i++)
            {
                //列是變動值
                iStart_Row = iStats_Row + i;
                int iEnds_Colum = dt.Columns.Count - 1;

                //合併儲存格
                CellRange range = obj_Worksheet.Cells.GetSubrangeAbsolute(iStart_Row, 0, iStart_Row, iEnds_Colum);
                range.Value = arStats_Items[i];
                range.Merged = true;

                //邊線
                range.Style.Borders.SetBorders(MultipleBorders.Outside, Color.Black, GemBox.Spreadsheet.LineStyle.Thin);
                range.Style.WrapText = true;

                ////表頭首欄儲存格
                //CellRange headrange = obj_Worksheet.Cells.GetSubrangeAbsolute(0, 0, 0, dt.Columns.Count);
                //headrange.Value = ExcelField[1];
                //headrange.Merged = true;

                //自動欄寬
                int columnCount = obj_Worksheet.CalculateMaxUsedColumns();
                for (int columnIndex = 0; columnIndex < columnCount; ++columnIndex)
                    obj_Worksheet.Columns[columnIndex].AutoFit();

                //style
                //CellRange cr = obj_Worksheet.Cells.GetSubrangeAbsolute(0, 0, 0, iEnds_Row - 2);
                //cr = obj_Worksheet.Cells.GetSubrange("I2", "L8");

                //cr = obj_Exel.Worksheets[0].Cells.GetSubrange("F10:J16");

                for (int xlCol = 0; xlCol < dt.Columns.Count; xlCol++)
                {
                    for (int xlRow = 0; xlRow < dt.Rows.Count + 1; xlRow++)
                    {
                        //外框 xlRow從[1,0] 開始因有表冊名與表頭欄位
                        obj_Worksheet.Cells[xlRow + 1, xlCol].Style.Borders.SetBorders(MultipleBorders.Outside, Color.Black, GemBox.Spreadsheet.LineStyle.Thin);

                        //偶數行換色
                        if (xlRow > 1 && xlRow % 2 == 0)
                        {
                            //obj_Worksheet.Cells[xlRow + 1, xlCol].Style.FillPattern.SetGradient(GradientShadingStyle.HorizontalHigh, SpreadsheetColor.FromName(ColorName.Blue), SpreadsheetColor.FromName(ColorName.Yellow));
                            obj_Worksheet.Cells[xlRow + 1, xlCol].Style.FillPattern.SetSolid(SpreadsheetColor.FromArgb(255, 255, 204));
                        }

                        //積數行換色
                        else if (xlRow > 1 && xlRow % 2 != 0)
                        {
                            obj_Worksheet.Cells[xlRow + 1, xlCol].Style.FillPattern.SetSolid(SpreadsheetColor.FromArgb(255, 255, 255));
                        }
                        else if (xlRow == 1)
                        {
                            obj_Worksheet.Cells[xlRow, xlCol].Style.FillPattern.SetSolid(SpreadsheetColor.FromArgb(194, 230, 153));
                        }
                    }

                    //obj_Worksheet.Columns.Where(x=>x.Cells.Value!=null).ToList().ForEach(
                    //    x => x.Width = 110 * 256
                    //    ,x.Style.WrapText= true
                    //    );
                    //固定欄寬
                    int iColText = obj_Worksheet.Columns[xlCol].Width;
                    int iColSize = 35 * 256;
                    int iColLSize = 110 * 256;

                    if (iColText > iColLSize)
                    {
                        obj_Worksheet.Columns[xlCol].Width = 110 * 256;
                        obj_Worksheet.Columns[xlCol].Style.WrapText = true;
                    }
                    else if (iColText > iColSize && iColText < iColLSize)
                    {
                        obj_Worksheet.Columns[xlCol].Width = 35 * 256;
                        obj_Worksheet.Columns[xlCol].Style.WrapText = true;
                    }
                }
            }
            ExportFile = obj_Exel;
        }

        public override void ExecuteResult(ControllerContext context)
        {
            if (EntityData.Equals(null) && ExportData.Equals(null))
            {
                throw new InvalidDataException("ExportData");
            }
            if (string.IsNullOrWhiteSpace(this.SheetName))
            {
                this.SheetName = "Sheet1";
            }
            if (string.IsNullOrWhiteSpace(this.FileName))
            {
                this.FileName = string.Concat(
                    "ExportData_",
                    DateTime.Now.ToString("yyyyMMddHHmmss"),
                    ".xlsx");
            }

            this.ExportExcelEventHandler(context);
        }

        /// <summary>
        /// Exports the excel event handler.
        /// </summary>
        /// <param name="context">The context.</param>
        private void ExportExcelEventHandler(ControllerContext context)
        {
            try
            {
                //var workbook = new XLWorkbook();

                if (!EntityData.Equals(null) || !ExportData.Equals(null))
                {
                    context.HttpContext.Response.Buffer = true;
                    context.HttpContext.Response.Clear();

                    // 編碼
                    context.HttpContext.Response.ContentEncoding = Encoding.UTF8;

                    // 設定網頁ContentType
                    context.HttpContext.Response.ContentType =
                        "application/application/vnd.ms-excel";

                    // 匯出檔名
                    var browser = context.HttpContext.Request.Browser.Browser;
                    var exportFileName = browser.Equals("Firefox", StringComparison.OrdinalIgnoreCase)
                        ? this.FileName
                        : HttpUtility.UrlEncode(this.FileName, Encoding.UTF8);

                    context.HttpContext.Response.AddHeader(
                        "Content-Disposition",
                        string.Format("attachment;filename={0}", exportFileName));
                    //開始計時
                    Stopwatch s = new Stopwatch();
                    s.Start();
                    //DataTabletoExcel(ExportData, "", SheetName, Header, StatisticalDefinition, "");
                    GenerateExcel<T> exportData = new GenerateExcel<T>(EntityData, Header[0]);
                    ExcelFile ExportFile = exportData.EntityToExcel(Header, Columns, StatisticalDefinition, fileType,moneyUnit);
                    s.Stop();
                    var e = string.Format("EntityToExcel It takes {0}", s.Elapsed.ToString());
                    Trace.WriteLine(e);
                    s.Reset();

                    // Add all DataTables in the DataSet as a worksheets
                    using (var memoryStream = new MemoryStream())
                    {
                        ExportFile.Save(memoryStream, FileType);

                        string handle = Guid.NewGuid().ToString();
                        HttpContext.Current.Session[handle] = memoryStream.ToArray();

                        //workbook.SaveAs(memoryStream);
                        //memoryStream.WriteTo(context.HttpContext.Response.OutputStream);
                        //context.HttpContext.Response.BinaryWrite(memoryStream.ToArray());
                        memoryStream.Close();
                    }

                    context.HttpContext.Response.Flush();
                    context.HttpContext.Response.End();
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }
    }

    public class ExportExcekResult<T> : FileResult
    {
        public string SheetName { get; set; }
        public string FileName { get; set; }

        public SaveOptions FileType { get; set; }

        public string Filetype { get; set; }

        public string[] Header { get; set; }
        public string[] Columns { get; set; }
        public string[] StatisticalDefinition { get; set; }

        public string moneyUnit { get; set; }
        public DataTable ExportData { get; set; }

        public IEnumerable<T> EntityData { get; set; }

        public ExcelFile ExportFile { get; set; }

        public ExportExcekResult(string contentType) : base(contentType)
        {
        }

        public Encoding ContentEncoding
        {
            get;
            set;
        }

        protected override void WriteFile(HttpResponseBase response)
        {
            Stream outputStream = response.OutputStream;
            if (this.ContentEncoding != null)
            {
                response.ContentEncoding = this.ContentEncoding;
            }
            GenerateExcel<T> exportData = new GenerateExcel<T>(EntityData, Header[0]);
            ExcelFile ExportFile = exportData.EntityToExcel(Header, Columns, StatisticalDefinition, Filetype,moneyUnit);
            using (var memoryStream = new MemoryStream())
            {
                ExportFile.Save(memoryStream, FileType);

                string handle = Guid.NewGuid().ToString();
                HttpContext.Current.Session[handle] = memoryStream.ToArray();
                response.Write(memoryStream);
                //workbook.SaveAs(memoryStream);
                //memoryStream.WriteTo(context.HttpContext.Response.OutputStream);
                //context.HttpContext.Response.BinaryWrite(memoryStream.ToArray());
                memoryStream.Close();
            }
            //do your stuff here
        }
    }


}