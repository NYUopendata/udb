using GemBox.Spreadsheet;
using IP_Web.Domain.ViewModel;
using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Web;

namespace OpenData.Models.CustomResult
{
    public class GenerateExcel<TViewModel>
    {

        private IEnumerable<TViewModel> _exportDatas { get; set; }

        public IEnumerable<TViewModel> DataList => _exportDatas;

        private IEnumerable<IFlattenValue> FlattenData { get; set; }

        public string FormName { get; }

        public int TotalRowCount { get; }

        public bool HasFlattenType { get; }

        public string moneyUnit { get; }

        private bool useFlattenGenerateValue { get; }

        private ExcelWorksheet workSheet { get; set; }

        public GenerateExcel(IEnumerable<TViewModel> data, string formName)
        {
            SetLicense();
            _exportDatas = data;
            FormName = formName;
            TotalRowCount = _exportDatas.Count();
       
            HasFlattenType = typeof(IFlattenValue).IsAssignableFrom(typeof(TViewModel));
            if (TotalRowCount == 0)
                HasFlattenType = false;
            if (HasFlattenType)
            {
                FlattenData = data as IEnumerable<IFlattenValue>;
                useFlattenGenerateValue = FlattenData.First().UseGenerateValues;
            }

        }

        public void SetLicense()
        {
            SpreadsheetInfo.SetLicense("EUZ7-XW8V-BDKD-ROCW");
        }

        public ExcelFile EntityToExcel(string[] headers, string[] columns, string[] definitions, string filetype,string moneyUnit)
        {
            if (headers == null || headers.Length == 0)
                throw new ArgumentNullException(nameof(headers));
            if (columns == null || columns.Length == 0)
                throw new ArgumentNullException(nameof(columns));
            if (definitions == null || definitions.Length == 0)
                throw new ArgumentNullException(nameof(definitions));

            int iStats_Row, currentRow;
            int totalRowCount = _exportDatas.Count();
            int DataInitialRow = 0;


            ExcelFile obj_Exel = new ExcelFile();

           

            obj_Exel.AutomaticFormulaUpdate = false;
            workSheet = obj_Exel.Worksheets.Add("Current");
            if (filetype != "csv")
            {
                CellRange trange = workSheet.Cells.GetSubrangeAbsolute(0, 0, 0, columns.Length - 1);
                trange.Value = headers[0];
                trange.Merged = true;
                trange.Style.Borders.SetBorders(MultipleBorders.Outside, Color.Black, GemBox.Spreadsheet.LineStyle.Thin);
               

                workSheet.Cells[1, columns.Length - 1].Value = moneyUnit;               
                currentRow = 3;
                DataInitialRow = currentRow;
            }
            else
            {
                currentRow = 1;
            }

          

            List<int> propertyIndices = new List<int>();
           
            for (int i = 1; i < headers.Length; i++)
            {
                workSheet.Cells[currentRow - 1, i - 1].Value = headers[i];

                ///標題列顏色
                workSheet.Cells[currentRow - 1, i - 1].Style.FillPattern.SetSolid(SpreadsheetColor.FromArgb(194, 230, 153));
                workSheet.Cells[currentRow - 1, i - 1].Style.Borders.SetBorders(MultipleBorders.Outside, Color.Black, GemBox.Spreadsheet.LineStyle.Thin);
                propertyIndices.Add(i - 1);
            }
          

            //因csv 取消表頭第一行，資料改為由第一行開始處理 坐標0,0
            ///凍結窗格 x,y 變更儲存格位置需更改
            workSheet.Panes = new WorksheetPanes(PanesState.Frozen, 0, 3, "A4", PanePosition.BottomLeft);
            ///標題列顏色
            //obj_Worksheet.Rows[1].Style.FillPattern.SetSolid(SpreadsheetColor.FromArgb(194, 230, 153));


            Stopwatch s = new Stopwatch();
            s.Start();

            #region 資料列
            if (HasFlattenType && useFlattenGenerateValue)
            {
                QuickCreateRow(currentRow, headers, columns);
            }
            else
                workSheet = CreateRow(currentRow, headers, columns);


            #endregion 資料列
            s.Stop();
            var e = $"{headers[0]} Worksheet create row It takes {s.Elapsed},Total created {totalRowCount} rows";
            Trace.WriteLine(e);
            s.Reset();

            iStats_Row = totalRowCount + DataInitialRow;
            if (iStats_Row == DataInitialRow)
            {
                int iEnds_Colum = columns.Length - 1;
                workSheet.Rows[iStats_Row].Cells[0].Value = "無相關統計資料";
                CellRange range = workSheet.Cells.GetSubrangeAbsolute(iStats_Row, 0, iStats_Row, iEnds_Colum);
                range.Merged = true;
                iStats_Row = DataInitialRow + 1;
            }         


            if (filetype != "csv")
            {
                #region 統計說明
                CreateDefinition(definitions, iStats_Row, columns.Length);
                #endregion 統計說明
            }


            return obj_Exel;
        }

        public ExcelWorksheet CreateRow(int currentRow, string[] headers, string[] columns)
        {
            foreach (TViewModel tRow in _exportDatas)
            {
                int currentColumn = 0;
                try
                {
                    foreach (string column in columns)
                    {

                        workSheet.Rows[currentRow].Cells[currentColumn].Value = tRow.GetType().InvokeMember(column, BindingFlags.GetProperty, null, tRow, null);
                        //外框 xlRow從[1,0] 開始因有表冊名與表頭欄位
                        workSheet.Cells[currentRow, currentColumn].Style.Borders.SetBorders(MultipleBorders.Outside, Color.Black, GemBox.Spreadsheet.LineStyle.Thin);

                        Int64 cellValue;
                        decimal dotcellValue;
                        var cell = "";//20180427 加入改判斷cellvalue 值，因null異常

                        if (workSheet.Cells[currentRow, currentColumn].Value is null)
                        {
                            cell = "";
                        }
                        else
                        {
                            cell = workSheet.Cells[currentRow, currentColumn].Value.ToString();

                            //若為燈號欄位將cell值轉換顏色
                            if (column.IndexOf("LIGHT") > 0)
                            {
                                var color = cell; //ex:color = "blue";
                                workSheet.Cells[currentRow, currentColumn].Value = "●";
                                workSheet.Cells[currentRow, currentColumn].Style.Font.Color = Color.FromName(color);
                            }
                        }

                        ////自動欄寬
                        //strLength = cell.Length;
                        //if (strLength > 80)
                        //{
                        //	obj_Worksheet.Columns[currentColumn].AutoFit(strLength, obj_Worksheet.Rows[currentRow], obj_Worksheet.Rows[obj_Worksheet.Rows.Count]);
                        //}

                        if (Int64.TryParse(cell, out cellValue))
                            workSheet.Cells[currentRow, currentColumn].Style.NumberFormat = "#,##0";
                        //處理千分位
                        else
                        {
                            if (decimal.TryParse(cell, out dotcellValue))
                            {
                                if (headers[currentColumn + 1].Contains("千元"))
                                {
                                    workSheet.Cells[currentRow, currentColumn].Style.NumberFormat = "#,##0.000#####";
                                }
                                else if (headers[0].Contains("國立學校財務相關比率") /*|| headers[0].Contains("私立學校財務相關比率")*/)
                                {
                                    if (headers[currentColumn + 1].Contains("比率"))
                                    {
                                        workSheet.Cells[currentRow, currentColumn].Style.NumberFormat = "#,##0.00###";
                                        workSheet.Cells[currentRow, currentColumn].Value = workSheet.Cells[currentRow, currentColumn].Value;
                                    }
                                }
                                else if (headers[0].Contains("註冊率"))
                                {
                                    workSheet.Cells[currentRow, currentColumn].Style.NumberFormat = "#,##0.00###";
                                }
                                else
                                {
                                    if (dotcellValue.ToString().Contains(".00"))
                                    {
                                        workSheet.Rows[currentRow].Cells[currentColumn].Value = Convert.ToInt32(dotcellValue);
                                        workSheet.Cells[currentRow, currentColumn].Style.NumberFormat = "#,##0";
                                    }
                                    else
                                        workSheet.Cells[currentRow, currentColumn].Style.NumberFormat = "#,##0.#####";

                                    // var xxs =obj_Worksheet.Cells[currentRow, currentColumn].Value.ToString();
                                }
                            }
                        }
                        //偶數行換色與積數行換色
                        //if (currentRow % 2 == 0)
                        //{
                        //    workSheet.Cells[currentRow, currentColumn].Style.FillPattern.SetSolid(SpreadsheetColor.FromArgb(255, 255, 204));
                        //}
                        //else
                        //{
                        //    workSheet.Cells[currentRow, currentColumn].Style.FillPattern.SetSolid(SpreadsheetColor.FromArgb(255, 255, 255));
                        //}
                        //固定欄寬
                        int iColText = workSheet.Columns[currentColumn].Width;
                        int iColSize = 35 * 256;
                        int iColLSize = 110 * 256;

                        if (iColText > iColLSize)
                        {
                            workSheet.Columns[currentColumn].Width = 110 * 256;
                            workSheet.Columns[currentColumn].Style.WrapText = true;
                        }
                        else if (iColText > iColSize && iColText < iColLSize)
                        {
                            workSheet.Columns[currentColumn].Width = 35 * 256;
                            workSheet.Columns[currentColumn].Style.WrapText = true;
                        }

                        currentColumn++;
                    }
                }
                catch (Exception ex)
                {
                    var result = ex.Message.ToString();
                }

                currentRow++;
            }
            return workSheet;
        }

        public ExcelWorksheet QuickCreateRow(int currentRow, string[] headers, string[] columns)
        {
            if (columns == null || columns.Length == 0)
                throw new ArgumentNullException(nameof(columns));
            if (headers == null || headers.Length == 0)
                throw new ArgumentNullException(nameof(headers));

            int rowIndex = currentRow;
            bool[] columnValuesCheck = new bool[columns.Length];
            bool lightData = columns.Any(x=>x.IndexOf("LIGHT") > 0) ;
            int row=0;
            foreach (var dataRow in _exportDatas)
            {
                var rowValues = (dataRow as IFlattenValue).AutoFlattenValue(columns);
                int column = 0;
                foreach (var value in rowValues)
                {
                    workSheet.Rows[rowIndex].AllocatedCells[column].Value = value ?? "";
                    //SetRowPattern(rowIndex, column);
                    SetBorders(rowIndex, column);
                    if (lightData)
                        SetColorCell(value, rowIndex, column);
                    if (row == 0)
                    {
                        if (CheckValueIsDecimal(value))
                        {
                            if (!columnValuesCheck[column])
                                columnValuesCheck[column] = true;
                            SetCellFormat(value, headers, rowIndex, column);
                        }
                    }
                    else
                    {
                        if (CheckValueIsDecimal(value) && columnValuesCheck[column])
                        {
                            SetCellFormat(value, headers, rowIndex, column);
                        }
                    }
                    column++;
                }
                rowIndex++;
            }
            SetColumnWidth(columns.Length);
            return workSheet;
        }
        
        public ExcelWorksheet CreateDataTable(int currentRow, string[] headers, string[] columns)
        {
            if (columns == null || columns.Length == 0)
                throw new ArgumentNullException(nameof(columns));
            if (headers == null || headers.Length == 0)
                throw new ArgumentNullException(nameof(headers));

            //var totalRow = _exportDatas.ToArray();
            int rowIndex = currentRow;
            bool haveLightData = columns.Any(x => x.Contains("LIGHT"));
            DataTable dataTable = new DataTable(FormName);
            dataTable.Columns.AddRange(CreateDataColumn(headers).ToArray());
            foreach (var dataRow in _exportDatas)
            {
                var values =(dataRow as IFlattenValue).ManualFlattenValue().ToArray();
                dataTable.Rows.Add(values);
                rowIndex++;
            }  
            workSheet.InsertDataTable(dataTable,
            new InsertDataTableOptions()
            {
                ColumnHeaders = false,
                StartRow = currentRow,
            });
            return workSheet;
        }

        public IEnumerable<DataColumn> CreateDataColumn(string[] headers)
        {
            foreach (string col in headers)
            {
                yield return new DataColumn{ColumnName = col};
            }
        }

        public IEnumerable<string> CreateDataRow(int rowIndex,TViewModel row,string[] headers,string[] columns,bool haveLightData)
        {
            var values =(row as IFlattenValue).ManualFlattenValue().ToArray();
            int column=0;
            foreach (var value in values)
            {
                yield return value.ToString();
                SetBorders(rowIndex, column);
                //SetRowPattern(rowIndex,column);
                if(haveLightData)
                    SetColorCell(value.ToString(), rowIndex, column);
                column++;

            }
        }
        
        private void SetBorders(int rowIndex,int columnIndex)
        {
             workSheet.Rows[rowIndex].AllocatedCells[columnIndex].Style.Borders.SetBorders(MultipleBorders.Outside, Color.Black, GemBox.Spreadsheet.LineStyle.Thin);
        }

        private void SetColorCell(string value,int rowIndex,int columnIndex)
        {
            var color = value; //ex:color = "blue";
            workSheet.Rows[rowIndex].AllocatedCells[columnIndex].Value = "●";
            workSheet.Rows[rowIndex].AllocatedCells[columnIndex].Style.Font.Color = Color.FromName(color);
        }

        private bool CheckValueIsDecimal(string value) => DecimalPattern(value).Success;

        private GroupCollection MatchInfomation;

        private Match DecimalPattern (string value)
        {
            string pattern = @"^-?\d+(,\d+)*(\.\d+(e\d+)?)?$";
            Match match = Regex.Match(value, pattern);
            MatchInfomation = match.Groups;
            return match;
        }

        private void SetCellFormat(string value,string[] headers,int rowIndex,int columnIndex)
        {
            if(headers[columnIndex + 1].Contains("千元"))
            {
                workSheet.Rows[rowIndex].AllocatedCells[columnIndex].Style.NumberFormat = "#,##0.000#####";
                return;
            }
            if(FormName.Contains("國立學校財務相關比率") && headers[columnIndex + 1].Contains("比率"))
            {
                workSheet.Rows[rowIndex].AllocatedCells[columnIndex].Style.NumberFormat = "#,##0.00###";
                return;
            }
            if (headers[0].Contains("註冊率"))
            {
                workSheet.Rows[rowIndex].AllocatedCells[columnIndex].Style.NumberFormat = "#,##0.00###";
                return;
            }
            if(MatchInfomation.Count>1 && MatchInfomation[1].Value.Contains(".00"))
            {
                workSheet.Rows[rowIndex].AllocatedCells[columnIndex].Value = Convert.ToInt32(value);
                workSheet.Rows[rowIndex].AllocatedCells[columnIndex].Style.NumberFormat = "#,##0";
                return;
            }
            else
            {
                workSheet.Rows[rowIndex].AllocatedCells[columnIndex].Style.NumberFormat = "#,##0.#####";
                return;
            }
        }

        private void SetRowPattern(int rowIndex,int columnIndex)
        {
            bool changeRowColor = rowIndex % 2 == 0;
            //偶數行換色與積數行換色
            if (changeRowColor)
                workSheet.Rows[rowIndex].AllocatedCells[columnIndex].Style.FillPattern.SetSolid(SpreadsheetColor.FromArgb(255, 255, 204));
            else
                workSheet.Rows[rowIndex].AllocatedCells[columnIndex].Style.FillPattern.SetSolid(SpreadsheetColor.FromArgb(255, 255, 255));
        }

        private void SetColumnWidth(int totalColumnCount)
        {
            int iColSize = 35 * 256;
            int iColLSize = 110 * 256;
            for (int columnIndex = 0; columnIndex < totalColumnCount; columnIndex++)
            {
                //固定欄寬
                int iColText = workSheet.Columns[columnIndex].Width;
                if (iColText > iColLSize)
                {
                    workSheet.Columns[columnIndex].Width = 110 * 256;
                    workSheet.Columns[columnIndex].Style.WrapText = true;
                }
                else if (iColText > iColSize && iColText < iColLSize)
                {
                    workSheet.Columns[columnIndex].Width = 35 * 256;
                    workSheet.Columns[columnIndex].Style.WrapText = true;
                }
            }
        }

        private void  CreateDefinition(string[] definitions,int startRowIndex,int endColumnIndex)
        {
            for (int i = 0; i < definitions.Length; i++)
            {
                //合併儲存格
                CellRange range = workSheet.Cells.GetSubrangeAbsolute(startRowIndex, 0, startRowIndex, endColumnIndex-1);

                range.Value = definitions[i].Replace("&", "");
                range.Merged = true;

                //邊線
                range.Style.Borders.SetBorders(MultipleBorders.Outside, Color.Black, GemBox.Spreadsheet.LineStyle.Thin);
                range.Style.WrapText = true;
                //列是變動值
                startRowIndex++;
            }
        }
    }
}