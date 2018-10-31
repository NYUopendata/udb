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
    public partial class FrmSirdUniversityOutsideTeacherAndRate : BaseForm, InputDataAction<SirdUniversityOutsideTeacherAndRate>
    {
        private string FileName = string.Empty;
        public string DataSource = string.Empty;
        public Dictionary<string, string> DynamicArgList;
        private XSSFWorkbook workbook;
        private ISheet ISheet;

        public FrmSirdUniversityOutsideTeacherAndRate()
        {
            InitializeComponent();
        }

        public FrmSirdUniversityOutsideTeacherAndRate(string strGet)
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
            List<SirdUniversityOutsideTeacherAndRate> requirementList = new List<SirdUniversityOutsideTeacherAndRate>();
            while (rows.MoveNext())
            {
                IRow row = (IRow)rows.Current;
                if (row.RowNum.Equals(0))
                    continue;
                if (row.Cells.All(d => d.CellType == CellType.Blank)) break;

                #region Cell填值

                SirdUniversityOutsideTeacherAndRate objRequirement = new SirdUniversityOutsideTeacherAndRate();
                foreach (ICell cell in row.Cells)
                {
                    if (cell.CellType.Equals(CellType.Blank) && cell.ColumnIndex > row.Cells.Count)
                        break;
                    string cellValue = dataFormatter.FormatCellValue(cell).Trim();

                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("學年度"))
                        objRequirement.Year = cellValue;
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("學校代碼"))
                        objRequirement.UniversityId = cellValue;
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("專任教師數"))
                    {
                        objRequirement.TeacherCountList.Add(new TeacherCount
                        { TeacherType = "專任教師", ContractRank = "-", Count = int.Parse(cellValue) });
                    }

                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("編制外專任教師數教授"))
                    {
                        objRequirement.TeacherCountList.Add(new TeacherCount
                        { TeacherType = "編制外專任教師", ContractRank = "教授", Count = int.Parse(cellValue) });
                    }
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("編制外專任教師數副教授"))
                    {
                        objRequirement.TeacherCountList.Add(new TeacherCount
                        { TeacherType = "編制外專任教師", ContractRank = "副教授", Count = int.Parse(cellValue) });
                    }
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("編制外專任教師數助理教授"))
                    {
                        objRequirement.TeacherCountList.Add(new TeacherCount
                        { TeacherType = "編制外專任教師", ContractRank = "助理教授", Count = int.Parse(cellValue) });
                    }
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("編制外專任教師數講師"))
                    {
                        objRequirement.TeacherCountList.Add(new TeacherCount
                        { TeacherType = "編制外專任教師", ContractRank = "講師", Count = int.Parse(cellValue) });
                    }
                }

                #endregion Cell填值

                requirementList.Add(objRequirement);
            }
            Execute(requirementList);
            return true;
        }

        public void Execute(IEnumerable<SirdUniversityOutsideTeacherAndRate> dataList)
        {
            throw new NotImplementedException();
        }
    }
}