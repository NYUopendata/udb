using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;
using ImportExcel.Interface;
using ImportExcel.OpenDataInputModel;
using System.IO;
using System.Globalization;
using System.Collections;
using IP_Web.DataAccess.IP;
using Infrastructure.Helper.Validation;
using System.Text.RegularExpressions;
using Infrastructure.Helper.Extension;
using ImportExcel.OpenDataInputModel.Student.SirdJointDualDegreeStudentsStatistics;
using ImportExcel.Queries;
using ImportExcel.OpenDataInputModel.Student.SirdJointDualDegreeStudentsStatistics.AggregateModel;
using ImportExcel.OpenDataInputModel.Student.SirdJointDualDegreeStudentsStatistics.Command;

namespace ImportExcel
{
    public partial class FrmSirdJointDualDegreeStudentsStatistics : BaseForm, InputDataAction<JointDualDegreeStudent>
    {
        private XSSFWorkbook workbook;
        private ISheet ISheet;
        private JointDualDegreeStudentReport _report;
        public FrmSirdJointDualDegreeStudentsStatistics(IUniversityQueryService university,
            IEduSystemQueryService eduSystem,
            IPeriodQueryService period,
            Agent_Conn agent)
        {
            _report = JointDualDegreeStudentReport.CreateNew(
             university
             , eduSystem
             , period
             , agent);
            InitializeComponent();
        }

        public FrmSirdJointDualDegreeStudentsStatistics(string strGet, IUniversityQueryService university,
          IEduSystemQueryService eduSystem,
          IPeriodQueryService period,
          Agent_Conn agent) : this(university
             , eduSystem
             , period, agent)
        {
            this.strAuto = strGet;
        }

        public bool Initial()
        {
            throw new NotImplementedException();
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
                CreateJointDualDegreeStudentCommand create = new CreateJointDualDegreeStudentCommand();
                foreach (ICell cell in row.Cells)
                {
                    if (cell.CellType.Equals(CellType.Blank) && cell.ColumnIndex > row.Cells.Count)
                        break;
                    string cellValue = dataFormatter.FormatCellValue(cell).Trim();
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("學年度"))
                        create.Year = cellValue;
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("學期"))
                        create.Semester = cellValue;
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("學校代碼"))
                        create.UniversityId = cellValue;
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("學校名稱"))
                        create.UniversityName = cellValue;
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("學院名稱"))
                        create.College = cellValue;
                    //if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("舊制統計處代碼"))
                    //    create.DEPARTMENT_ID = cellValue;
                    //if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("資料庫學系識別碼"))
                    //    objRequirement.EXTERNAL_DEPARTMENT_ID = cellValue;
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("新制統計處代碼"))
                        create.DepartmentId = cellValue;
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("學系名稱"))
                        create.DepartmentName = cellValue;
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("學制代碼"))
                        create.EduSystemId = cellValue;
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("學制名稱"))
                        create.EduSystemName = cellValue;
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("授予學位名稱"))
                        create.DegreeName = cellValue;
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("授予學位代碼"))
                        create.DegreeId = cellValue;
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("合作學校中文名稱"))
                        create.CooperationChtName = cellValue;
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("合作學校英文名稱"))
                        create.CopperationEngName = cellValue.ToString().Replace("'", "''").Trim();
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("合作學校國別代碼"))
                        create.NationId = cellValue;
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("修讀學生數本國學生男"))
                        create.MaleOfNativeStudent =cellValue;
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("修讀學生數本國學生女"))
                        create.FemaleOfNativeStudent = cellValue;
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("修讀學生數對方學校學生男"))
                        create.MaleOfOppositeStudent =cellValue;
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("修讀學生數對方學校學生女"))
                        create.FemaleOfOppositeStudent = cellValue;
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("已取得學位之累計學生數本國學生男"))
                        create.MaleOfNativeStudentEarend = cellValue;
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("已取得學位之累計學生數本國學生女"))
                        create.FemaleOfNatioveStudentEarend = cellValue;
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("已取得學位之累計學生數對方學校學生男"))
                        create.MaleOfOppositeStudentEarend = cellValue;
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("已取得學位之累計學生數對方學校學生女"))
                        create.FemaleOfOppositeStudentEarend = cellValue;
                }

                #endregion Cell填值
                _report.AddDataRow(create);
                if (!Regex.IsMatch(create.CopperationEngName, RegularExpressPattern.EnglishEduationOrganizeName))
                {
                    Console.WriteLine($"學校代碼：{create.UniversityId}；對方英文學校名稱{create.CopperationEngName}；原因：英文學校名稱含有其他字元");
                }
                if (!string.IsNullOrEmpty(create.CooperationChtName))
                    if (!create.CooperationChtName.IsChinese())
                        Console.WriteLine($"學校代碼：{create.UniversityId}；對方中文學校名稱：{create.CooperationChtName}；原因：對方中文學校名稱含有其他字元");

            }
            var keys = IPEntities.GetsysKey("SEQ_RPT", _report.Rows.Count() * 2);
            _report.BatchInsert(keys);
            return true;
        }
        public void Execute(IEnumerable<JointDualDegreeStudent> dataList)
        {
        
        }
    }
}