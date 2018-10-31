using ImportExcel.Interface;
using ImportExcel.OpenDataInputModel.Teacher;
using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ImportExcel.OpenData.Teacher
{
    public partial class FrmStatUniversityTeacherType : BaseForm, InputDataAction<StatUniversityTeacherType>
    {
        private string FileName = string.Empty;
        public string DataSource = string.Empty;
        public Dictionary<string, string> DynamicArgList;
        private XSSFWorkbook workbook;
        private ISheet ISheet;

        public FrmStatUniversityTeacherType()
        {
            InitializeComponent();
        }

        public FrmStatUniversityTeacherType(string strGet)
        {
            InitializeComponent();
            this.strAuto = strGet;
        }

        public bool Check()
        {
            throw new NotImplementedException();
        }

        public bool Initial()
        {
            if (FileName.Contains("高教"))
                DataSource = "HEDB";
            if (FileName.Contains("技專"))
                DataSource = "TVEDB";
            if (FileName.Contains("統計處"))
                DataSource = "STAT";
            return true;
        }

        public bool ProcessSummary()
        {
            OpenFileDialog openFileDialog = new OpenFileDialog
            {
                InitialDirectory = "c:\\",
                Filter = "txt files (*.txt)|*.txt|All files (*.*)|*.*",
                FilterIndex = 2,
                RestoreDirectory = true
            };
            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                if (!File.Exists(openFileDialog.FileName))
                {
                    return false;
                }
                FileStream fs = File.OpenRead(openFileDialog.FileName);
                FileName = openFileDialog.FileName;
                Initial();
                workbook = new XSSFWorkbook(fs);
                for (int i = 0; i < 1; i++)
                {
                    ISheet = workbook.GetSheetAt(i);
                    if (ISheet == null)
                        continue;
                    try
                    {
                        StudentImport(ISheet);
                    }
                    catch (Exception ex)
                    {
                    }
                }

                workbook = null;
                ISheet = null;
            }
            return true;
        }

        public bool StudentImport(ISheet Sheet)
        {
            DataFormatter dataFormatter = new DataFormatter(CultureInfo.CurrentCulture);
            IRow iheaderRow = ISheet.GetRow(0);
            IEnumerator rows = ISheet.GetRowEnumerator();
            List<StatUniversityTeacherType> requirementList = new List<StatUniversityTeacherType>();
            while (rows.MoveNext())
            {
                IRow row = (IRow)rows.Current;
                if (row.RowNum.Equals(0))
                    continue;
                if (row.Cells.All(d => d.CellType == CellType.Blank)) break;

                #region Cell填值

                StatUniversityTeacherType objRequirement = new StatUniversityTeacherType();
                foreach (ICell cell in row.Cells)
                {
                    if (cell.CellType.Equals(CellType.Blank) && cell.ColumnIndex > row.Cells.Count)
                        break;
                    string cellValue = dataFormatter.FormatCellValue(cell).Trim();

                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("學年度"))
                        objRequirement.Year = cellValue;
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("學期"))
                        objRequirement.Semester = cellValue;
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("學校代碼"))
                        objRequirement.UniversityId = cellValue;
                    //編制內專任教師
                    //    一般教師    專業技術人員 其他教師(含運動教練)
                    //編制外專任教師
                    //    專案教學人員 專業技術人員  專業技術教師 其他教師
                    //兼任教師
                    //    一般教師 專業技術人員

                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("編制內專任教師一般教師"))
                    {
                        objRequirement.TeacherPostionList.Add(new TeacherPostion
                        { Postion = "編制內專任教師", TeacherKind = "一般教師", Count = int.Parse(cellValue) });
                    }

                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("編制內專任教師專業技術人員"))
                    {
                        objRequirement.TeacherPostionList.Add(new TeacherPostion
                        { Postion = "編制內專任教師", TeacherKind = "專業技術人員", Count = int.Parse(cellValue) });
                    }
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("編制內專任教師其他教師(含運動教練)"))
                    {
                        objRequirement.TeacherPostionList.Add(new TeacherPostion
                        { Postion = "編制內專任教師", TeacherKind = "其他教師(含運動教練)", Count = int.Parse(cellValue) });
                    }
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("編制外專任教師專案教學人員"))
                    {
                        objRequirement.TeacherPostionList.Add(new TeacherPostion
                        { Postion = "編制外專任教師", TeacherKind = "專案教學人員", Count = int.Parse(cellValue) });
                    }
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("編制外專任教師專業技術人員"))
                    {
                        objRequirement.TeacherPostionList.Add(new TeacherPostion
                        { Postion = "編制外專任教師", TeacherKind = "專業技術人員", Count = int.Parse(cellValue) });
                    }
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("編制外專任教師專業技術教師"))
                    {
                        objRequirement.TeacherPostionList.Add(new TeacherPostion
                        { Postion = "編制外專任教師", TeacherKind = "專業技術教師", Count = int.Parse(cellValue) });
                    }
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("編制外專任教師其他教師"))
                    {
                        objRequirement.TeacherPostionList.Add(new TeacherPostion
                        { Postion = "編制外專任教師", TeacherKind = "其他教師", Count = int.Parse(cellValue) });
                    }
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("一般教師"))
                    {
                        objRequirement.TeacherPostionList.Add(new TeacherPostion
                        { Postion = "兼任教師", TeacherKind = "一般教師", Count = int.Parse(cellValue) });
                    }
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("專業技術人員"))
                    {
                        objRequirement.TeacherPostionList.Add(new TeacherPostion
                        { Postion = "兼任教師", TeacherKind = "專業技術人員", Count = int.Parse(cellValue) });
                    }
                }

                #endregion Cell填值

                requirementList.Add(objRequirement);
            }
            Execute(requirementList);
            return true;
        }

        public void Execute(IEnumerable<StatUniversityTeacherType> dataList)
        {
            throw new NotImplementedException();
        }
    }
}