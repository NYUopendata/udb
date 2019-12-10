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
    public partial class FrmSirdUniversityOutsideTeachingStaffPayAndRate : BaseForm, InputDataAction<SirdUniversityOutsideTeachingStaffPayAndRate>
    {
        private string FileName = string.Empty;
        public string DataSource = string.Empty;
        public Dictionary<string, string> DynamicArgList;
        private XSSFWorkbook workbook;
        private ISheet ISheet;

        public FrmSirdUniversityOutsideTeachingStaffPayAndRate()
        {
            InitializeComponent();
        }

        public FrmSirdUniversityOutsideTeachingStaffPayAndRate(string strGet)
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
            List<SirdUniversityOutsideTeachingStaffPayAndRate> requirementList = new List<SirdUniversityOutsideTeachingStaffPayAndRate>();
            while (rows.MoveNext())
            {
                IRow row = (IRow)rows.Current;
                if (row.RowNum.Equals(0))
                    continue;
                if (row.Cells.All(d => d.CellType == CellType.Blank)) break;

                #region Cell填值

                SirdUniversityOutsideTeachingStaffPayAndRate objRequirement = new SirdUniversityOutsideTeachingStaffPayAndRate();
                foreach (ICell cell in row.Cells)
                {
                    if (cell.CellType.Equals(CellType.Blank) && cell.ColumnIndex > row.Cells.Count)
                        break;
                    string cellValue = dataFormatter.FormatCellValue(cell).Trim();

                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("學年度"))
                        objRequirement.Year = cellValue;
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("學校代碼"))
                        objRequirement.UniversityId = cellValue;
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("教授平均支給數額"))
                    {
                        objRequirement.StaffPayAndRateList.Add(new StaffPayAndRate
                        { ContractRank = "教授", SalaryAvg = int.Parse(cellValue) });
                    }
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("教授與公立學校支給數額相較之比率"))
                    {
                        objRequirement.StaffPayAndRateList.Where(x => x.ContractRank.Equals("教授")).SingleOrDefault().CompareRate = decimal.Parse(cellValue);
                    }
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("教授與公立學校支給數額相較之比率*100"))
                    {
                        objRequirement.StaffPayAndRateList.Where(x => x.ContractRank.Equals("教授")).SingleOrDefault().CompareRate = decimal.Parse(cellValue)*100;
                    }
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("副教授平均支給數額"))
                    {
                        objRequirement.StaffPayAndRateList.Add(new StaffPayAndRate
                        { ContractRank = "副教授", SalaryAvg = int.Parse(cellValue) });
                    }
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("副教授與公立學校支給數額相較之比率"))
                    {
                        objRequirement.StaffPayAndRateList.Where(x => x.ContractRank.Equals("副教授")).SingleOrDefault().CompareRate = decimal.Parse(cellValue);
                    }
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("助理教授平均支給數額"))
                    {
                        objRequirement.StaffPayAndRateList.Add(new StaffPayAndRate
                        { ContractRank = "助理教授", SalaryAvg = int.Parse(cellValue) });
                    }
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("助理教授與公立學校支給數額相較之比率"))
                    {
                        objRequirement.StaffPayAndRateList.Where(x => x.ContractRank.Equals("助理教授")).SingleOrDefault().CompareRate = decimal.Parse(cellValue);
                    }
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("講師平均支給數額"))
                    {
                        objRequirement.StaffPayAndRateList.Add(new StaffPayAndRate
                        { ContractRank = "講師", SalaryAvg = int.Parse(cellValue) });
                    }
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("講師與公立學校支給數額相較之比率"))
                    {
                        objRequirement.StaffPayAndRateList.Where(x => x.ContractRank.Equals("講師")).SingleOrDefault().CompareRate = decimal.Parse(cellValue);
                    }
                }

                #endregion Cell填值

                requirementList.Add(objRequirement);
            }
            Execute(requirementList);
            return true;
        }

        public void Execute(IEnumerable<SirdUniversityOutsideTeachingStaffPayAndRate> dataList)
        {
            throw new NotImplementedException();
        }
    }
}