using NPOI.HSSF.UserModel;
using NPOI.SS.UserModel;
using NPOI.SS.Util;
using NPOI.XSSF.UserModel;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;

namespace IP_Web.Models
{
    public class FileExport
    {
        private HSSFWorkbook WorkBook;
        private ISheet Sheet;
        private ISheet TargetSheet;
        private static ICellStyle _intCellStyle = null;
        public static MemoryStream Ms;
        public const int MaxSheetRow = 65000;

        public static void Generate(BrowseViewModels Model, string Path, string FileName, string Inputpath, string RptName)
        {
            FileExport Export = new FileExport();
            Ms = new MemoryStream();
            
            Export.GenerateExcel(Model, Path, FileName, Inputpath, RptName);
            
        }

        private bool MoveTemplateRow(string strKeyWord, Dictionary<string, string> dicParam, ISheet Sheet, ref  ISheet TargetSheet, ref int iTRow, ref int iTCell)
        {
            int iStart, iEnd = 0;
            //string strKey = strKeyWord == "R_HEADER" ? "R_START" : strKeyWord;
            for (int i = 0; i <= Sheet.LastRowNum; i++)
            {
                if (Sheet.GetRow(i).GetCell(0) != null &&
                    Sheet.GetRow(i).GetCell(0).ToString().ToUpper() == strKeyWord.ToUpper())
                {
                    // 取得開始級結束row
                    if (strKeyWord == "R_START")
                    {
                        iStart = 0;
                        iEnd = i;
                        if (!MoveRowIntoNewFile(dicParam, iStart, iEnd, Sheet, ref TargetSheet, ref  iTRow, ref iTCell)) return false;
                    }
                    else if (strKeyWord == "R_END")
                    {
                        iStart = i;
                        iEnd = Sheet.LastRowNum;
                        if (!MoveRowIntoNewFile(dicParam, iStart, iEnd, Sheet, ref TargetSheet, ref  iTRow, ref iTCell)) return false;
                    }
                    else if (strKeyWord == "R_BODY")
                    {
                        iStart = i;
                        iEnd = iStart;

                        if (!MoveRowIntoNewFile(dicParam, iEnd, iStart, Sheet, ref TargetSheet, ref  iTRow, ref iTCell)) return false;
                    }

                    return true;
                }
            }
            return true;
        }

        private bool MoveRowIntoNewFile(Dictionary<string, string> dicParam, int iStart, int iEnd, ISheet Sheet, ref ISheet TargetSheet, ref int iTRow, ref int iTCell)
        {
            Dictionary<string, CellRangeAddress> dicSourceMerge = new Dictionary<string, CellRangeAddress>();
            // 取得目前sheet所有的Merge欄位
            for (int i = 1; i <= Sheet.NumMergedRegions; i++)
            {
                CellRangeAddress cra = Sheet.GetMergedRegion(i - 1);
                dicSourceMerge.Add(cra.FirstRow.ToString() + "," + cra.FirstColumn.ToString(), cra);
            }

            for (int i = iStart; i <= iEnd; i++)
            {
                if (Sheet.GetRow(i) == null)
                    Sheet.CreateRow(i);

                #region

                iTCell = 0;
                for (int j = 0; j < Sheet.GetRow(i).LastCellNum; j++)
                {
                    // 取得目前的cell
                    bool bExist = false;
                    HSSFCell cell = (Sheet.GetRow(i).GetCell(j) == null ? Sheet.GetRow(i).CreateCell(j) : Sheet.GetRow(i).GetCell(j)) as HSSFCell;
                    string strValue = cell == null ? "" : cell.ToString();
                    // 將參數取代
                    if (strValue.Length > 2 && strValue.Substring(0, 2) == "%%")
                    {
                        if (dicParam.ContainsKey(strValue.Substring(2, strValue.Length - 2)))
                            strValue = dicParam[strValue.Substring(2, strValue.Length - 2)];
                    }
                    //找不到參數則清空
                    if (strValue.Length > 2 && !bExist && strValue.Substring(0, 2) == "%%")
                        strValue = "";
                    // 移除第一個cell的識別參數
                    if (j == 0) strValue = "";
                    // 於target sheet中merge
                    if (dicSourceMerge.ContainsKey(i.ToString() + "," + j.ToString()))
                    {
                        CellRangeAddress cra = dicSourceMerge[i.ToString() + "," + j.ToString()];
                        CellRangeAddress rgn = new CellRangeAddress(iTRow, iTRow + (cra.LastRow - cra.FirstRow), cra.FirstColumn, cra.LastColumn);
                        TargetSheet.AddMergedRegion(rgn);
                    }
                    // 將值填入cell中
                    HSSFDataFormat df = WorkBook.CreateDataFormat() as HSSFDataFormat;
                    double number = 0;
                    if (TargetSheet.GetRow(iTRow) != null)
                    {
                        if (double.TryParse(strValue, out number))
                        {
                            TargetSheet.GetRow(iTRow).CreateCell(iTCell).SetCellValue(strValue);
                            cell.CellStyle.DataFormat = df.GetFormat("#,##0.##");
                        }
                        else
                            TargetSheet.GetRow(iTRow).CreateCell(iTCell).SetCellValue(strValue);
                    }
                    else
                    {
                        if (double.TryParse(strValue, out number))
                        {
                            TargetSheet.GetRow(iTRow).CreateCell(iTCell).SetCellValue(strValue);
                            cell.CellStyle.DataFormat = df.GetFormat("#,##0.##");
                        }
                        else
                            TargetSheet.CreateRow(iTRow).CreateCell(iTCell).SetCellValue(strValue);
                    }

                    TargetSheet.GetRow(iTRow).GetCell(iTCell).CellStyle = cell.CellStyle;
                    TargetSheet.SetColumnWidth(j, (Sheet.GetColumnWidth(j)));
                    TargetSheet.GetRow(iTRow).Height = Sheet.GetRow(i).Height;
                    // 指定cell寬度
                    TargetSheet.SetColumnWidth(j, 15 * 256);
                    //TargetSheet.set
                    // 將source cell style給target cell
                    if (cell != null)
                    {
                        TargetSheet.GetRow(iTRow).GetCell(iTCell).CellStyle = cell.CellStyle;
                    }
                    iTCell++;
                }
                #endregion
                iTRow++;
            }
            return true;
        }

        private bool GenerateExcel(BrowseViewModels model, string Path, string FileName, string Inputpath, string RptName)
        {
            int iTRow = 0;
            int iTCell = 0;
            int RowCount = 0;
            int SheetCount = 0;
            using (FileStream startfile = new FileStream(Inputpath, FileMode.Open, FileAccess.ReadWrite))
            {
                    WorkBook = new HSSFWorkbook(startfile);
            }
            Sheet = WorkBook.GetSheetAt(0);
            DataTable ExcelDataSource;
            if (model.Form == null)
                ExcelDataSource = model.FilterDataTable;
            else
                ExcelDataSource = model.Form.FilterDataTable;

            RowCount = ExcelDataSource.Rows.Count;
            int TotalSheet = (int)Math.Ceiling((double)RowCount / (double)MaxSheetRow);
            for (int sheets = 1; sheets <= TotalSheet; sheets++)
            {
                DataTable TempDt = ExcelDataSource.AsEnumerable().Skip((sheets - 1) * MaxSheetRow).Take(MaxSheetRow).CopyToDataTable();
                CreateRow(model, RptName, sheets.ToString(), Sheet, RowCount, TempDt);
            }
            
            WorkBook.RemoveSheetAt(0);
            FileStream file = new FileStream(Path + FileName, FileMode.Create);
            WorkBook.Write(FileExport.Ms);
            WorkBook.Write(file);
            file.Close();
            //FileExport.Ms.Dispose();
            WorkBook = null;
            file = null;
            return true;
        }

        private bool CreateRow(BrowseViewModels model, string RptName, string sheetname, ISheet SourceSheet, int RowCount, DataTable CopyData)
        {
            int iTRow = 0;
            int iTCell = 0;
            ISheet NewSheet = WorkBook.CreateSheet(sheetname);
            Dictionary<string, string> dicParam = new Dictionary<string, string>();
            dicParam.Add("RptName", RptName);
            dicParam.Add("PrintDate", DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss"));
            //dicParam.Add("Cnt", model.Form.FilterDataTable.Rows.Count.ToString());
            DataTable ExcelDataSource;
            if (model.Form == null)
                ExcelDataSource = model.FilterDataTable;
            else
                ExcelDataSource = model.Form.FilterDataTable;
            dicParam.Add("Cnt", ExcelDataSource.Rows.Count.ToString());
            if (!MoveTemplateRow("R_START", dicParam, SourceSheet, ref NewSheet, ref  iTRow, ref iTCell)) return false;

            for (int i = 0; i < CopyData.Rows.Count; i++)
            {
                dicParam.Clear();
                //foreach (DataColumn Columns in model.Form.FilterDataTable.Columns)
                foreach (DataColumn Columns in ExcelDataSource.Columns)
                {
                    dicParam.Add(Columns.Caption, CopyData.Rows[i][Columns.Caption].ToString());
                }
                if (!MoveTemplateRow("R_BODY", dicParam, SourceSheet, ref NewSheet, ref  iTRow, ref iTCell)) return false;
            }
            if (!MoveTemplateRow("R_END", dicParam, SourceSheet, ref NewSheet, ref  iTRow, ref iTCell)) return false;
            return true;
        }

        public static void GenerateCombineExport()
        {
            HSSFWorkbook hssfworkbook = new HSSFWorkbook();
        }

        #region Excel2003

        /// <summary>
        /// 將Excel文件中的資料寫到DataTable中(xls)
        /// </summary>
        /// <param name="file"></param>
        /// <returns></returns>
        public static DataTable ExcelToTableForXLS(string file)
        {
            DataTable dt = new DataTable();
            using (FileStream fs = new FileStream(file, FileMode.Open, FileAccess.Read))
            {
                HSSFWorkbook hssfworkbook = new HSSFWorkbook(fs);
                ISheet sheet = hssfworkbook.GetSheetAt(0);

                //表头
                IRow header = sheet.GetRow(sheet.FirstRowNum);
                List<int> columns = new List<int>();
                for (int i = 0; i < header.LastCellNum; i++)
                {
                    object obj = GetValueTypeForXLS(header.GetCell(i) as HSSFCell);
                    if (obj == null || obj.ToString() == string.Empty)
                    {
                        dt.Columns.Add(new DataColumn("Columns" + i.ToString()));
                        //continue;
                    }
                    else
                        dt.Columns.Add(new DataColumn(obj.ToString()));
                    columns.Add(i);
                }
                //数据
                for (int i = sheet.FirstRowNum + 1; i <= sheet.LastRowNum; i++)
                {
                    DataRow dr = dt.NewRow();
                    bool hasValue = false;
                    foreach (int j in columns)
                    {
                        dr[j] = GetValueTypeForXLS(sheet.GetRow(i).GetCell(j) as HSSFCell);
                        if (dr[j] != null && dr[j].ToString() != string.Empty)
                        {
                            hasValue = true;
                        }
                    }
                    if (hasValue)
                    {
                        dt.Rows.Add(dr);
                    }
                }
            }
            return dt;
        }

        /// <summary>
        /// 將DataTable寫入至Excel文件中(xls)
        /// </summary>
        /// <param name="dt"></param>
        /// <param name="file"></param>
        public static void TableToExcelForXLS(DataTable dt, ArrayList HeaderList, string FileName)
        {
            HSSFWorkbook hssfworkbook = new HSSFWorkbook();
            int RowCount = dt.Rows.Count;
            int TotalSheet = (int)Math.Ceiling((double)RowCount / (double)MaxSheetRow);
            for (int sheets = 1; sheets <= TotalSheet; sheets++)
            {
                DataTable TempDt = dt.AsEnumerable().Skip((sheets - 1) * MaxSheetRow).Take(MaxSheetRow).CopyToDataTable();
                CreateRow(hssfworkbook, string.Format("{0}", sheets.ToString()), TempDt, HeaderList);
            }
            //保存Excel文件
            FileStream file = new FileStream(@"C:\Temp\" + string.Format("{0}.xls", FileName), FileMode.Create);
            //寫入MemoryStream

            hssfworkbook.Write(FileExport.Ms);
            hssfworkbook.Write(file);
            file.Close();
            hssfworkbook = null;
            file = null;
        }

        private static void CreateRow(HSSFWorkbook hssfworkbook, string SheetName, DataTable CopyData, ArrayList HeaderList)
        {
            ISheet sheet = hssfworkbook.CreateSheet(SheetName);

            //Header
            IRow row = sheet.CreateRow(0);
            foreach (DynamicExportHeader header in HeaderList)
            {
            }
            for (int i = 0; i < HeaderList.Count; i++)
            {
                ICell cell = row.CreateCell(i);
                DynamicExportHeader header = HeaderList[i] as DynamicExportHeader;
                cell.SetCellValue(header.headerText);
                cell.CellStyle.Alignment = HorizontalAlignment.Center;
            }
            _intCellStyle = null;
            if (_intCellStyle == null)
            {
                _intCellStyle = hssfworkbook.CreateCellStyle();
                _intCellStyle.DataFormat = hssfworkbook.CreateDataFormat().GetFormat("#,##0");
            }
            //Data
            for (int i = 0; i < CopyData.Rows.Count; i++)
            {
                IRow row1 = sheet.CreateRow(i + 1);
                for (int j = 0; j < CopyData.Columns.Count; j++)
                {
                    ICell cell = row1.CreateCell(j);
                    string Agliment = (HeaderList[j] as DynamicExportHeader).textAlignment;
                    switch (Agliment)
                    {
                        case "right":
                            cell.CellStyle.Alignment = HorizontalAlignment.Right;
                            break;

                        case "center":
                            cell.CellStyle.Alignment = HorizontalAlignment.Center;
                            break;

                        case "left":
                            cell.CellStyle.Alignment = HorizontalAlignment.Left;
                            break;
                    }
                    if (CopyData.Columns[j].ToString().Contains("COUNT"))
                    {
                        int result;
                        if (int.TryParse(CopyData.Rows[i][j].ToString(), out result))
                        {
                            cell.SetCellValue(int.Parse(CopyData.Rows[i][j].ToString()));
                            cell.CellStyle.DataFormat = hssfworkbook.CreateDataFormat().GetFormat("#,##0");
                        }
                    }
                    else
                        cell.SetCellValue(CopyData.Rows[i][j].ToString());
                }
            }
        }

        /// <summary>
        /// 獲取單元格類型(xls)
        /// </summary>
        /// <param name="cell"></param>
        /// <returns></returns>
        private static object GetValueTypeForXLS(HSSFCell cell)
        {
            if (cell == null)
                return null;
            switch (cell.CellType)
            {
                case CellType.Blank: //BLANK:
                    return null;

                case CellType.Boolean: //BOOLEAN:
                    return cell.BooleanCellValue;

                case CellType.Numeric: //NUMERIC:
                    return cell.NumericCellValue;

                case CellType.String: //STRING:
                    return cell.StringCellValue;

                case CellType.Error: //ERROR:
                    return cell.ErrorCellValue;

                case CellType.Formula: //FORMULA:
                default:
                    return "=" + cell.CellFormula;
            }
        }

        #endregion

        #region Excel2007

        public static DataTable ExcelToTableForXLSX(string file)
        {
            DataTable dt = new DataTable();
            using (FileStream fs = new FileStream(file, FileMode.Open, FileAccess.Read))
            {
                XSSFWorkbook xssfworkbook = new XSSFWorkbook(fs);
                ISheet sheet = xssfworkbook.GetSheetAt(0);

                //Header
                IRow header = sheet.GetRow(sheet.FirstRowNum);
                List<int> columns = new List<int>();
                for (int i = 0; i < header.LastCellNum; i++)
                {
                    object obj = GetValueTypeForXLSX(header.GetCell(i) as XSSFCell);
                    if (obj == null || obj.ToString() == string.Empty)
                    {
                        dt.Columns.Add(new DataColumn("Columns" + i.ToString()));
                        //continue;
                    }
                    else
                        dt.Columns.Add(new DataColumn(obj.ToString()));
                    columns.Add(i);
                }
                //Data
                for (int i = sheet.FirstRowNum + 1; i <= sheet.LastRowNum; i++)
                {
                    DataRow dr = dt.NewRow();
                    bool hasValue = false;
                    foreach (int j in columns)
                    {
                        dr[j] = GetValueTypeForXLSX(sheet.GetRow(i).GetCell(j) as XSSFCell);
                        if (dr[j] != null && dr[j].ToString() != string.Empty)
                        {
                            hasValue = true;
                        }
                    }
                    if (hasValue)
                    {
                        dt.Rows.Add(dr);
                    }
                }
            }
            return dt;
        }

        /// <summary>
        /// 將DataTable寫入Excel文件中(xlsx)
        /// </summary>
        /// <param name="dt"></param>
        /// <param name="file"></param>
        public static void TableToExcelForXLSX(DataTable dt, string FileName)
        {
            XSSFWorkbook xssfworkbook = new XSSFWorkbook();
            ISheet sheet = xssfworkbook.CreateSheet("Test");

            //填寫Header
            IRow row = sheet.CreateRow(0);
            for (int i = 0; i < dt.Columns.Count; i++)
            {
                ICell cell = row.CreateCell(i);
                cell.SetCellValue(dt.Columns[i].ColumnName);
            }

            //填寫Data
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                IRow row1 = sheet.CreateRow(i + 1);
                for (int j = 0; j < dt.Columns.Count; j++)
                {
                    ICell cell = row1.CreateCell(j);
                    cell.SetCellValue(dt.Rows[i][j].ToString());
                }
            }

            //保存Excel文件
            FileStream file = new FileStream(@"C:\Temp\" + FileName, FileMode.Create);
            //寫入MemoryStream
            MemoryStream stream = new MemoryStream();
            xssfworkbook.Write(stream);
            var buf = stream.ToArray();

            xssfworkbook.Write(FileExport.Ms);
            xssfworkbook.Write(file);
            file.Close();
            xssfworkbook = null;
            file = null;
        }

        /// <summary>
        /// 獲取單元格類型(xlsx)
        /// </summary>
        /// <param name="cell"></param>
        /// <returns></returns>
        private static object GetValueTypeForXLSX(XSSFCell cell)
        {
            if (cell == null)
                return null;
            switch (cell.CellType)
            {
                case CellType.Blank: //BLANK:
                    return null;

                case CellType.Boolean: //BOOLEAN:
                    return cell.BooleanCellValue;

                case CellType.Numeric: //NUMERIC:
                    return cell.NumericCellValue;

                case CellType.String: //STRING:
                    return cell.StringCellValue;

                case CellType.Error: //ERROR:
                    return cell.ErrorCellValue;

                case CellType.Formula: //FORMULA:
                default:
                    return "=" + cell.CellFormula;
            }
        }

        #endregion
    }

    public class Bands
    {
        public string headerText;
        public Array columns;
    }

    public class DynamicExportHeader
    {
        public string dataKey { set; get; }
        public string headerText { set; get; }
        public string dataType { set; get; }
        public string dataFormatString { get; set; }
        public string textAlignment { get; set; }
        public int width { get; set; }
        public string ensurePxWidth { get; set; }

        public DynamicExportHeader()
        {
        }

        public DynamicExportHeader(string dataKey, string headerText, string dataType)
        {
            this.dataKey = dataKey;
            this.headerText = headerText;
            this.dataType = dataType;
        }

        public DynamicExportHeader(string dataKey, string headerText, string dataType, string dataFormatString)
        {
            this.dataKey = dataKey;
            this.headerText = headerText;
            this.dataType = dataType;
            this.dataFormatString = dataFormatString;
        }

        public DynamicExportHeader(string dataKey, string headerText, string dataType, string dataFormatString, int width, string textAlignment)
        {
            this.dataKey = dataKey;
            this.headerText = headerText;
            this.dataType = dataType;
            this.dataFormatString = dataFormatString;
            this.width = width;
            this.textAlignment = textAlignment;
        }

        public DynamicExportHeader(string dataKey, string headerText, string dataType, string dataFormatString, int width, string textAlignment, string ensurePxWidth)
        {
            this.dataKey = dataKey;
            this.headerText = headerText;
            this.dataType = dataType;
            this.dataFormatString = dataFormatString;
            this.width = width;
            this.textAlignment = textAlignment;
            this.ensurePxWidth = true.ToString();
        }
    }

    public class DynamicExportModel
    {
        public object header;
        public object Predata;
        public object Totaldata;
        public int TotalPage;
        public string TotalResultCount;
    }
}