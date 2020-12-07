using GemBox.Spreadsheet;
using IP_Web.Domain.ViewModel;
using System;
using System.Collections.Generic;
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

        public string FormName { get; }

        public int TotalRowCount { get; }

        public bool HasFlattenType { get; }

        private ExcelWorksheet workSheet { get; set; }

        public GenerateExcel(IEnumerable<TViewModel> data, string formName)
        {
            SetLicense();
            _exportDatas = data;
            FormName = formName;
            TotalRowCount = _exportDatas.Count();
            HasFlattenType = typeof(IFlattenValue).IsAssignableFrom(typeof(TViewModel));
        }

        public void SetLicense()
        {
            SpreadsheetInfo.SetLicense("EUZ7-XW8V-BDKD-ROCW");
        }

        public ExcelFile EntityToExcel(string[] headers, string[] columns, string[] definitions, string filetype)
        {
            if (headers == null || headers.Length == 0)
                throw new ArgumentNullException(nameof(headers));
            if (columns == null || columns.Length == 0)
                throw new ArgumentNullException(nameof(columns));
            if (definitions == null || definitions.Length == 0)
                throw new ArgumentNullException(nameof(definitions));

            int iStats_Row, currentRow;
            int totalRowCount = _exportDatas.Count();
            
            ExcelFile obj_Exel = new ExcelFile();

            obj_Exel.AutomaticFormulaUpdate = false;
            workSheet = obj_Exel.Worksheets.Add("Current");
            if (filetype != "csv")
            {
                CellRange trange = workSheet.Cells.GetSubrangeAbsolute(0, 0, 0, columns.Length - 1);
                trange.Value = headers[0];
                trange.Merged = true;
                trange.Style.Borders.SetBorders(MultipleBorders.Outside, Color.Black, GemBox.Spreadsheet.LineStyle.Thin);
                currentRow = 2;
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


            ///表冊詳細名稱合併欄位 --表頭

            //CellRange trange = obj_Worksheet.Cells.GetSubrangeAbsolute(0, 0, 0, columns.Length - 1);


            ///凍結窗格
            workSheet.Panes = new WorksheetPanes(PanesState.Frozen, 0, 2, "A3", PanePosition.BottomLeft);
            ///標題列顏色
            //obj_Worksheet.Rows[1].Style.FillPattern.SetSolid(SpreadsheetColor.FromArgb(194, 230, 153));


            Stopwatch s = new Stopwatch();
            s.Start();

            #region 資料列
            //if (HasFlattenType)
            //{
            //    if ((_exportDatas.FirstOrDefault()).UseGenerateValues)
            //    {
            //        TestQuickCreateRow(currentRow, headers, columns).FirstOrDefault();
                    
            //    }
                    
            //    else
            //        workSheet = CreateRow(currentRow, headers, columns);
            //}
            //else
                workSheet = CreateRow(currentRow, headers, columns);


            #endregion 資料列

            //int columnCount = obj_Worksheet.CalculateMaxUsedColumns();
            //for (int i = 0; i < columnCount; i++)
            //    obj_Worksheet.Columns[i].AutoFit(1, obj_Worksheet.Rows[1], obj_Worksheet.Rows[obj_Worksheet.Rows.Count - 1]);
            s.Stop();
            var e = $"{headers[0]} Worksheet create row It takes {s.Elapsed},Total created {totalRowCount} rows";
            Trace.WriteLine(e);
            s.Reset();

            iStats_Row = totalRowCount + 2;

            if (iStats_Row == 2)
            {
                int iEnds_Colum = columns.Length - 1;
                workSheet.Rows[iStats_Row].Cells[0].Value = "無相關統計資料";
                CellRange range = workSheet.Cells.GetSubrangeAbsolute(iStats_Row, 0, iStats_Row, iEnds_Colum);
                range.Merged = true;
                iStats_Row = 3;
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
                        if (currentRow % 2 == 0)
                        {
                            workSheet.Cells[currentRow, currentColumn].Style.FillPattern.SetSolid(SpreadsheetColor.FromArgb(255, 255, 204));
                        }
                        else
                        {
                            workSheet.Cells[currentRow, currentColumn].Style.FillPattern.SetSolid(SpreadsheetColor.FromArgb(255, 255, 255));
                        }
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

            var totalRow = _exportDatas.ToArray();
            int rowIndex = currentRow;
            bool[] columnValuesCheck = new bool[columns.Length];
            bool lightData = columns.Any(x=>x.IndexOf("LIGHT") > 0) ;
            for (int row = 0; row < TotalRowCount; row++)
            {
                IFlattenValue flatten = totalRow[row] as IFlattenValue;
                var rowValues = flatten.AutoFlattenValue(columns).ToArray();
                SetRowPattern(rowIndex, columns.Length);
                for (int column = 0; column < columns.Length; column++)
                {
                    string currentColumnValue = rowValues[column];
                    workSheet.Rows[rowIndex].AllocatedCells[column].Value = currentColumnValue ?? "";
                    SetBorders(rowIndex, column);
                    if (lightData)
                        SetColorCell(currentColumnValue, rowValues[column], rowIndex, column);
                    if (row == 0)
                    {
                        if (CheckValueIsDecimal(currentColumnValue))
                        {
                            if (!columnValuesCheck[column])
                                columnValuesCheck[column] = true;
                            SetCellFormat(currentColumnValue, headers, rowIndex, column);
                        }
                    }
                    else
                    {
                        if (CheckValueIsDecimal(currentColumnValue) && columnValuesCheck[column])
                        {
                            SetCellFormat(currentColumnValue, headers, rowIndex, column);
                        }
                    }

                }
                rowIndex++;
            }
            //SetColumnWidth(columns.Length);
            return workSheet;
        }
        
        public IEnumerable<ExcelWorksheet> TestQuickCreateRow(int currentRow, string[] headers, string[] columns)
        {
            if (columns == null || columns.Length == 0)
                throw new ArgumentNullException(nameof(columns));
            if (headers == null || headers.Length == 0)
                throw new ArgumentNullException(nameof(headers));

            var totalRow = _exportDatas.ToArray();
            int rowIndex = currentRow;
            bool[] columnValuesCheck = new bool[columns.Length];
            bool lightData = columns.Any(x => x.IndexOf("LIGHT") > 0);
            var tranfers = _exportDatas.Select(x => (x as IFlattenValue).ManualFlattenValue());
            int row, column;
            foreach (var rowData in tranfers)
            {
                column = 0;
                foreach (var value in rowData)
                {
                    workSheet.Rows[rowIndex].AllocatedCells[column].Value = value ?? "";
                    SetBorders(rowIndex, column);
                    SetRowPattern(rowIndex, column);
                    //if (lightData)
                    //    SetColorCell(value, testrow[column], rowIndex, column);
                    //if (rowIndex - 2 == 0)
                    //{
                    //    if (CheckValueIsDecimal(value.ToString()))
                    //    {
                    //        if (!columnValuesCheck[column])
                    //            columnValuesCheck[column] = true;
                    //        SetCellFormat(value.ToString(), headers, rowIndex, column);
                    //    }
                    //}
                    //else
                    //{
                    //    if (CheckValueIsDecimal(value.ToString()) && columnValuesCheck[column])
                    //    {
                    //        SetCellFormat(value.ToString(), headers, rowIndex, column);
                    //    }
                    //}
                    column++;
                }
                rowIndex++;
            }
            yield return workSheet;
        }
        
        private void SetBorders(int rowIndex,int columnIndex)
        {
             workSheet.Rows[rowIndex].AllocatedCells[columnIndex].Style.Borders.SetBorders(MultipleBorders.Outside, Color.Black, GemBox.Spreadsheet.LineStyle.Thin);
        }

        private void SetColorCell(string value, string columnName,int rowIndex,int columnIndex)
        {
            if (columnName.IndexOf("LIGHT") > 0)
            {
                var color = value; //ex:color = "blue";
                workSheet.Rows[rowIndex].AllocatedCells[columnIndex].Value = "●";
                workSheet.Rows[rowIndex].AllocatedCells[columnIndex].Style.Font.Color = Color.FromName(color);
            }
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
                CellRange range = workSheet.Cells.GetSubrangeAbsolute(startRowIndex, 0, startRowIndex, endColumnIndex);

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