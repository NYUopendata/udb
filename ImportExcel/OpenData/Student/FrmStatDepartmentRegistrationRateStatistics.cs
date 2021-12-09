using ImportExcel.Interface;
using ImportExcel.OpenDataInputModel;
using ImportExcel.OpenDataInputModel.Student.SataDepartmentRegistrationRate.AppService;
using ImportExcel.OpenDataInputModel.Student.SataDepartmentRegistrationRate.Command;
using ImportExcel.Queries;
using Infrastructure.Helper.Extension;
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

namespace ImportExcel.OpenData
{
    public partial class FrmStatDepartmentRegistrationRateStatistics : BaseForm, InputDataAction<DepartmentRegistrationRateAppService>
    {
        private XSSFWorkbook workbook;
        private ISheet ISheet;
        private DepartmentRegistrationRateAppService _service;
        public FrmStatDepartmentRegistrationRateStatistics(
            IUniversityQueryService university
            , IPeriodQueryService period
            , Agent_Conn agentRepository)
        {
            _service = new DepartmentRegistrationRateAppService(university
             , period
             , agentRepository);
            InitializeComponent();
        }

        public FrmStatDepartmentRegistrationRateStatistics(
            string strGet
            , IUniversityQueryService university
            , IPeriodQueryService period
            , Agent_Conn agentRepository) : this(university, period, agentRepository)
        {
            InitializeComponent();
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
                _service.CreateReport(new CreateReportCommand(FileName, IPEntities.GetSysDateTime()));
                workbook = new XSSFWorkbook(fs);
                for (int i = 0; i < 1; i++)
                {
                    ISheet = workbook.GetSheetAt(i);
                    if (ISheet == null)
                        continue;
                    try
                    {
                        Initial();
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

                CreateRowCommand create = new CreateRowCommand();
                foreach (ICell cell in row.Cells)
                {
                    if (cell.CellType.Equals(CellType.Blank) && cell.ColumnIndex > row.Cells.Count)
                        break;
                    string cellValue = dataFormatter.FormatCellValue(cell).Trim();
                    string HeaderValue = iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim();
                    if (HeaderValue == "學年度")
                        create.Year = cellValue.ToString();
                    if (HeaderValue == "學期")
                        create.Semester = cellValue.ToString();
                    if (HeaderValue.Trim() == "學校代碼")
                        create.UniversityId = cellValue.ToString().PadLeft(4, '0');
                    if (HeaderValue.Trim() == "學校名稱")
                        create.UniversityName = cellValue;
                    if (HeaderValue.Trim() == "科系代碼")
                        create.DepartmentId = cellValue.ToString();
                    if (HeaderValue.Trim() == "科系名稱")
                        create.DepartmentName= cellValue.ToString();
                    if (HeaderValue.Trim() == "日夜別")
                        create.Dns = cellValue.ToString();
                    if (HeaderValue.Trim() == "等級別")
                        create.Level= cellValue.ToString();
                    if (HeaderValue.Trim() == "系所招生特色說明")
                        create.Comment = cellValue.ToString().HtmlDecodeGenerateCorrectWord().Replace("'","''");
                    if (HeaderValue.Trim() == "招生特色說明資訊網")
                        create.Url = cellValue.ToString();
                    if (HeaderValue.Trim() == "是否公布註冊率(1:公布 2:不公布)")
                        create.Published = cellValue.ToString();
                    if (HeaderValue.Trim() == "核定總量招生名額")
                        create.AllowedStudent= cellValue.ToString();
                    if (HeaderValue.Trim() == "新生保留入學資格人數")
                        create.KeepQualification =cellValue.ToString();
                    if (HeaderValue.Trim() == "實際註冊人數")
                        create.Register = cellValue.ToString();
                    if (HeaderValue.Trim() == "境外新生實際註冊人數")
                        create.ForeignRegister = cellValue.ToString();
                    if (HeaderValue.Trim() == "新生註冊率")
                        create.RegisterPercent = cellValue.ToString();
                }

                #endregion Cell填值
                if(create.Published=="1")
                    _service.AddRow(create);
            }
            var keys = IPEntities.GetsysKey("SEQ_RPT", _service.RowCount.Value);
            _service.BatchInsert(keys);
            return true;
        }
        public void Execute(IEnumerable<DepartmentRegistrationRateAppService> dataList)
        {

        }
    }
}