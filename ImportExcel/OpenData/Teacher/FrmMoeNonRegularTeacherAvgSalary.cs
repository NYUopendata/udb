using ImportExcel.Interface;
using ImportExcel.OpenDataInputModel.Shared;
using ImportExcel.OpenDataInputModel.Teacher;
using ImportExcel.OpenDataInputModel.Teacher.MoeTeacherAvgSalary.AggregateModel;
using ImportExcel.OpenDataInputModel.Teacher.MoeTeacherAvgSalary.Command;
using ImportExcel.Queries;
using IP_Web.DataAccess.IP;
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
    public partial class FrmMoeNonRegularTeacherAvgSalary : BaseForm, InputDataAction<MoeTeacherAvgSalaryReport>
    {
        private XSSFWorkbook workbook;
        private ISheet ISheet;
        private MoeTeacherAvgSalaryReport _report;

        public FrmMoeNonRegularTeacherAvgSalary(IUniversityQueryService university, Agent_Conn agent)
        {
            _report = MoeTeacherAvgSalaryReport.CreateNew(
           university
           , agent);
            InitializeComponent();
        }

        public FrmMoeNonRegularTeacherAvgSalary(IUniversityQueryService university
            , Agent_Conn agent, string strGet) : this(university, agent)
        {
            InitializeComponent();
            this.strAuto = strGet;
        }

        public bool Check()
        {
            throw new NotImplementedException();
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
                var FileName = openFileDialog.FileName;
                _report.SetDataSource(FileName).SetTrxDate(IPEntities.GetSysDateTime());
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
            while (rows.MoveNext())
            {
                IRow row = (IRow)rows.Current;
                if (row.RowNum.Equals(0))
                    continue;
                if (row.Cells.All(d => d.CellType == CellType.Blank)) break;

                #region Cell填值

                CreateMoeTeacherAvgSalaryCommand create = new CreateMoeTeacherAvgSalaryCommand();
                foreach (ICell cell in row.Cells)
                {
                    if (cell.CellType.Equals(CellType.Blank) && cell.ColumnIndex > row.Cells.Count)
                        break;
                    string cellValue = dataFormatter.FormatCellValue(cell).Trim();
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("學年度"))
                        create.Year = cellValue;
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("學校代碼"))
                        create.UniversityId = cellValue.PadLeft(4, '0');
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("學校名稱"))
                        create.UniversityName = cellValue;
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("編制內/外"))
                        create.Organization = cellValue;
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("教師類別"))
                        create.TeacherType = cellValue;
                    //教師類別
                    //編制外專任教授平均支給數額   編制外專任教授與公立學校支給數額相較之比率
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("專任教授平均支給數額"))
                        create.RegularProSalary = cellValue == "0" ? "無" : cellValue;
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("專任教授與公立學校支給數額相較之比率%"))
                        create.RegularProRatio = Percent.Parse(cellValue, false).Value == 0 ? "無" : Percent.Parse(cellValue, false).Value.ToString();
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("專任教授與公立學校支給數額相較之比率"))
                        create.RegularProRatio = Percent.Parse(cellValue).Value == 0 ? "無" : Percent.Parse(cellValue).Value.ToString();
                    //編制外專任副教授平均支給數額  編制外專任副教授與公立學校支給數額相較之比率
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("專任副教授平均支給數額"))
                        create.RegularApSalary = cellValue == "0" ? "無" : cellValue;
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("專任副教授與公立學校支給數額相較之比率%"))
                        create.RegularApRatio = Percent.Parse(cellValue, false).Value == 0 ? "無" : Percent.Parse(cellValue, false).Value.ToString();
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("專任副教授與公立學校支給數額相較之比率"))
                        create.RegularApRatio = Percent.Parse(cellValue).Value == 0 ? "無" : Percent.Parse(cellValue).Value.ToString();
                    //編制外專任助理教授平均支給數額 編制外專任助理教授與公立學校支給數額相較之比率
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("專任助理教授平均支給數額"))
                        create.RegularAsstProfSalary = cellValue == "0" ? "無" : cellValue;
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("專任助理教授與公立學校支給數額相較之比率%"))
                        create.RegularAsstProRatio = Percent.Parse(cellValue, false).Value == 0 ? "無" : Percent.Parse(cellValue, false).Value.ToString();
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("專任助理教授與公立學校支給數額相較之比率"))
                        create.RegularAsstProRatio = Percent.Parse(cellValue).Value == 0 ? "無" : Percent.Parse(cellValue).Value.ToString();
                    //編制外專任講師平均支給數額   編制外專任講師與公立學校支給數額相較之比率
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("專任講師平均支給數額"))
                        create.RegularInstructorSalary = cellValue == "0" ? "無" : cellValue;
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("專任講師與公立學校支給數額相較之比率%"))
                        create.RegularInstructorRatio = Percent.Parse(cellValue,false).Value == 0 ? "無" : Percent.Parse(cellValue, false).Value.ToString();
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("專任講師與公立學校支給數額相較之比率"))
                        create.RegularInstructorRatio = Percent.Parse(cellValue).Value == 0 ? "無" : Percent.Parse(cellValue).Value.ToString();

                }

                #endregion Cell填值

                _report.AddDataRow(create);
            }
            var keys = IPEntities.GetsysKey("SEQ_RPT", _report.Rows.Count() * _report.Rows.FirstOrDefault().AvgSalaries.Count());
            _report.BatchInsert(keys);
            return true;
        }

        public void Execute(IEnumerable<MoeTeacherAvgSalaryReport> dataList)
        {
        }

        public bool Initial()
        {
            throw new NotImplementedException();
        }
    }
}