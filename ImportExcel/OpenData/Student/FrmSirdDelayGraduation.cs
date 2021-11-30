using ImportExcel.Interface;
using ImportExcel.OpenDataInputModel;
using ImportExcel.OpenDataInputModel.Student.DelayGraduation;
using ImportExcel.OpenDataInputModel.Student.DelayGraduation.AggregateModel;
using ImportExcel.OpenDataInputModel.Student.DelayGraduation.Command;
using ImportExcel.OpenDataInputModel.Student.DelayGraduation.Entity;
using ImportExcel.Queries;
using IP_Web.DataAccess.IP;
using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace ImportExcel.OpenData
{
    public partial class FrmSirdDelayGraduation : BaseForm, InputDataAction<DelayGraduation>
    {
        private XSSFWorkbook workbook;
        private ISheet ISheet;
        DelayGraduationReport _report;

        public FrmSirdDelayGraduation(IUniversityQueryService university,
            IEduSystemQueryService eduSystem,
            IPeriodQueryService period,
            Agent_Conn agent)
        {
            _report = DelayGraduationReport.CreateNew(
               university
               , eduSystem
               , period
               , agent);
            InitializeComponent();
        }

        public FrmSirdDelayGraduation(string strGet, IUniversityQueryService university,
            IEduSystemQueryService eduSystem,
            IPeriodQueryService period,
            Agent_Conn agent) :this(university
               , eduSystem
               , period, agent)
        {
            this.strAuto = strGet;
        }

        public bool Initial()
        {
            return true;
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
                CreateDelayGraduationCommand create = new CreateDelayGraduationCommand();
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
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("學院名稱"))
                        create.College = cellValue;
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("新制統計處代碼"))
                        create.DepartmentId = cellValue;
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("學系名稱"))
                        create.DepartmentName = cellValue;
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("學制代碼"))
                        create.EduSystemId = cellValue;
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("學制名稱"))
                        create.EduSystemName = cellValue;
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("性別"))
                        create.Gender = cellValue.ToString().Trim();
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("身份類別"))
                        create.Identity = cellValue;
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("延長修業學期數"))
                        create.DelayPeriod = cellValue;
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("因畢業學分未修滿因素"))
                        create.NotEnough = cellValue;
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("因未通過畢業門檻(條件)因素"))
                        create.DoNotPass = cellValue;
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("因修讀雙主修因素"))
                        create.DoubleMajor = cellValue;
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("因修讀輔系因素"))
                        create.Minor = cellValue;
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("因修讀跨校學位因素"))
                        create.CrossSchool = cellValue;
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("因出國學習因素"))
                        create.StudyAbroad = cellValue;
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("其他因素"))
                        create.Other = cellValue;
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("因修讀教育學程(學分學程)因素"))
                        create.TeacherEducationProgram = cellValue;
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("因病因素"))
                        create.Sick = cellValue;
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("因個人因素"))
                        create.Personal = cellValue;
                }
                #endregion Cell填值

                _report.AddDataRow(create);
            }
            var keys = IPEntities.GetsysKey("SEQ_RPT", _report.Rows.Count() * DelayFactor.Capacity);
            _report.BatchInsert(keys);
            return true;
        }

        public void Execute(IEnumerable<DelayGraduation> dataList)
        {
        }
    }
}