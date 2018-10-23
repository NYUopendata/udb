using GemBox.Spreadsheet;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;
using System.Xml.Linq;

namespace IP_Web.Extension.Print
{
    public class ReportTemplatePrinter<T>
    {
        public GemBox.Spreadsheet.SaveOptions FileType { get; set; }

        public Encoding ContentEncoding
        {
            get;
            set;
        }

        public ExcelFile ExportFile { get; set; }
        public IEnumerable<T> EntityData { get; set; }

        private bool MoveTemplateRow(string strKeyWord, Dictionary<string, string> dicParam, ref ExcelWorksheet TargetSheet, ref int iTRow, ref int iTCell)
        {
            int iStart, iEnd = 0;
            for (int i = 0; i <= TargetSheet.Rows.Count; i++)
            {
                if (TargetSheet.Rows[i].Cells[0] != null && TargetSheet.Rows[i].Cells[0].ToString().ToUpper() == strKeyWord.ToUpper())
                {
                    switch (strKeyWord)
                    {
                        case "R_START":
                            iStart = 0;
                            iEnd = i;

                            if (!MoveRowIntoNewFile(dicParam, iStart, iEnd, ref TargetSheet, ref iTRow, ref iTCell)) return false;
                            break;

                        case "R_BODY":
                            iStart = i;
                            iEnd = iStart;
                            if (!MoveRowIntoNewFile(dicParam, iEnd, iStart, ref TargetSheet, ref iTRow, ref iTCell)) return false;
                            break;

                        case "R_END":
                            iStart = i;
                            iEnd = TargetSheet.Rows.Count;
                            if (!MoveRowIntoNewFile(dicParam, iStart, iEnd, ref TargetSheet, ref iTRow, ref iTCell)) return false;
                            break;
                    }
                }
            }
            return true;
        }

        private bool MoveRowIntoNewFile(Dictionary<string, string> dicParam, int iStart, int iEnd, ref ExcelWorksheet TargetSheet, ref int iTRow, ref int iTCell)
        {
            Dictionary<string, CellRange> dicSourceMerge = new Dictionary<string, CellRange>();
            return true;
        }

        private bool CreateRow(IEnumerable<T> RowData, ref ExcelWorksheet TargetSheet, ExcelRow TargetRow)
        {
            //%% SEQ %% REPORT_NAME %% CHECK_STATUS %% COMMENT %% REPORT_SOURCE

            int RowIndex = TargetRow.Index;
            int DataIndex = 1;
            ExcelRow newRow = TargetRow;
            TargetSheet.Rows.Remove(RowIndex);

            foreach (T tRow in RowData)
            {
                //newRow.Cells.ReplaceText("%%SEQ", DataIndex.ToString());
                //newRow.Cells.ReplaceText("%%REPORT_NAME", tRow.GetType().InvokeMember("REPORT_NAME", BindingFlags.GetProperty, null, tRow, null).ToString());
                //newRow.Cells.ReplaceText("%%CHECK_STATUS", tRow.GetType().InvokeMember("CHECK_STATUS", BindingFlags.GetProperty, null, tRow, null).ToString());
                //newRow.Cells.ReplaceText("%%COMMENT", objcomment == null ? "無" : objcomment.ToString());
                //ExcelCell reportname = newRow.Cells.Where(x => x.Value.Equals("%%REPORT_NAME")).FirstOrDefault();
                //reportname.Value = tRow.GetType().InvokeMember("REPORT_NAME", BindingFlags.GetProperty, null, tRow, null).ToString();
                //ExcelCell checkStatus = newRow.Cells.Where(x => x.Value.Equals("%%CHECK_STATUS")).FirstOrDefault();
                //checkStatus.Value = tRow.GetType().InvokeMember("CHECK_STATUS", BindingFlags.GetProperty, null, tRow, null).ToString();
                //ExcelCell comment = newRow.Cells.Where(x => x.Value.Equals("%%COMMENT")).FirstOrDefault();
                var objcomment = tRow.GetType().InvokeMember("COMMENT", BindingFlags.GetProperty, null, tRow, null);
                //comment.Value = objcomment == null ? "無" : objcomment.ToString();

                newRow.Cells[1].Value = DataIndex.ToString();
                CellRange cells = newRow.Cells[2].MergedRange;
                cells.Value = tRow.GetType().InvokeMember("REPORT_NAME", BindingFlags.GetProperty, null, tRow, null).ToString();
                //newRow.Cells[2].SetValue(tRow.GetType().InvokeMember("REPORT_NAME", BindingFlags.GetProperty, null, tRow, null).ToString());
                newRow.Cells[3].Value = tRow.GetType().InvokeMember("CHECK_STATUS", BindingFlags.GetProperty, null, tRow, null).ToString();
                newRow.Cells[4].Value = objcomment == null ? "無" : objcomment.ToString();

                //TargetRow.Cells.ReplaceText("%% REPORT_SOURCE", tRow.GetType().InvokeMember("REPORT_SOURCE", BindingFlags.GetProperty, null, tRow, null).ToString());
                TargetSheet.Rows.InsertCopy(RowIndex, newRow);
                RowIndex++;
                DataIndex++;
            }
            return true;
        }

        public ExcelFile GenerateExcel(IEnumerable<T> EntityData)
        {
            int iTRow = 0;
            int iTCell = 0;
            int RowCount = 0;
            int SheetCount = 0;
            SpreadsheetInfo.SetLicense("EUZ7-XW8V-BDKD-ROCW");
            ExcelFile ef = ExcelFile.Load(@"C:\Template\Preview.xlsx");
            ExcelWorksheet templateSheet = ef.Worksheets[0];
            RowCount = EntityData.Count();
            ExcelWorksheet TargetSheet = ef.Worksheets.AddCopy("Current", templateSheet);
            bool rowFinish = false;
            foreach (ExcelRow SourceRow in templateSheet.Rows)
            {
                foreach (ExcelCell cell in SourceRow.AllocatedCells)
                {
                    if (cell.ValueType != CellValueType.Null && cell.Value.Equals("%%UNIVERSITY_NAME"))
                    {
                        T Current = EntityData.FirstOrDefault();
                        string newValue = Current.GetType().InvokeMember("UNIVERSITY_NAME", BindingFlags.GetProperty, null, Current, null).ToString();
                        TargetSheet.Cells[SourceRow.Index, cell.Column.Index].ReplaceText("%%UNIVERSIRTY_NAME", newValue);
                        break;
                    }
                    if (cell.ValueType != CellValueType.Null && cell.Value.Equals("%%DEADLINE"))
                    {
                        break;
                    }
                    if (cell.ValueType != CellValueType.Null && cell.Value.Equals("R_BODY") && !rowFinish)
                    {
                        CreateRow(EntityData, ref TargetSheet, SourceRow);
                        rowFinish = true;
                        break;
                    }
                    if (cell.ValueType != CellValueType.Null && cell.Value.Equals("%%REMIND"))
                    {
                        break;
                    }
                }
            }
            //ef.Worksheets[1].Columns.Remove(0);
            //CreateRow(EntityData, "", "", templateSheet, RowCount);
            //int TotalSheet = (int)Math.Ceiling((double)RowCount / (double)MaxSheetRow);
            ef.Worksheets.Remove(0);

            return ef;
        }
    }
}