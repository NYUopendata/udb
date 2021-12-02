using ImportExcel.Interface;
using ImportExcel.OpenDataInputModel;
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
using System.IO;
using System.Collections;
using System.Globalization;
using IP_Web.DataAccess.IP;
using ImportExcel.OpenDataInputModel.Student.SirdStudySituation.Service;
using ImportExcel.Queries;
using ImportExcel.OpenDataInputModel.Student.SirdStudySituation.Command;
using ImportExcel.OpenDataInputModel.Student.SirdStudySituation.AggregateModel;

namespace ImportExcel.OpenData
{
    public partial class FrmSirdStudySituationStatistics : BaseForm, InputDataAction<StudySituationReport>
    {
        private XSSFWorkbook workbook;
        private ISheet ISheet;
        private StudySituationAppService _service;

        public FrmSirdStudySituationStatistics(IUniversityQueryService university,
            IEduSystemQueryService eduSystem,
            IPeriodQueryService period,
            Agent_Conn agent)
        {
            _service = new StudySituationAppService(university
             , eduSystem
             , period
             , agent);
            InitializeComponent();
        }

        public FrmSirdStudySituationStatistics(string strGet, IUniversityQueryService university,
          IEduSystemQueryService eduSystem,
          IPeriodQueryService period,
          Agent_Conn agent): this(university
             , eduSystem
             , period, agent)
        {
            InitializeComponent();
            this.strAuto = strGet;
        }

        public bool Check()
        {
            throw new NotImplementedException();
        }

        public void Execute(IEnumerable<StudySituationReport> dataList)
        {
        }

        public bool Initial()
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
                _service.CreateReport(new CreateReportCommand(FileName, IPEntities.GetSysDateTime()));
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
                //DataRow dr = dt.NewRow();
                IRow row = (IRow)rows.Current;
                if (row.RowNum.Equals(0))
                    continue;
                if (row.Cells.All(d => d.CellType == CellType.Blank)) break;

                #region Cell填值

                CreateStudySituationCommand create = new CreateStudySituationCommand();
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
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("新制統計處代碼"))
                        create.DepartmentId = cellValue;
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("學系名稱"))
                        create.DepartmentName = cellValue;
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("學制代碼"))
                        create.EduSystemId = cellValue;
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("學制名稱"))
                        create.EduSystemName =cellValue;
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim() == "性別")
                        create.Gender = cellValue.ToString();
                    //校際選課人次 輔系人次    雙主修人次   學分學程人次
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("校際選課人次"))
                        create.Interscholastic = cellValue;
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("輔系人次"))
                        create.Minor = cellValue;
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("雙主修人次"))
                        create.DoubleMajor = cellValue;
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("學分學程人次"))
                        create.Coures = cellValue;
                }
                #endregion Cell填值
                _service.AddRow(create);
            }
            var keys = IPEntities.GetsysKey("SEQ_RPT", _service.RowCount);
            _service.BatchInsert(keys);
            return true;
        }
    }
}