using ImportExcel.Interface;
using ImportExcel.OpenDataInputModel;
using ImportExcel.OpenDataInputModel.Teacher.SirdEmpoymentCounselor.Command;
using ImportExcel.OpenDataInputModel.Teacher.SirdEmpoymentCounselor.Service;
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

namespace ImportExcel.OpenData
{
    public partial class FrmSirdEmployMentCounselor : BaseForm, InputDataAction<EmploymentCounselorAppService>
    {
        private XSSFWorkbook workbook;
        private ISheet ISheet;
        private EmploymentCounselorAppService _service;

        public FrmSirdEmployMentCounselor(IUniversityQueryService university
            , IPeriodQueryService period
            , Agent_Conn agentRepository)
        {
            _service = new EmploymentCounselorAppService(university
             , period
             , agentRepository);
            InitializeComponent();
        }

        public FrmSirdEmployMentCounselor(string strGet
            ,IUniversityQueryService university
            ,IPeriodQueryService period
            ,Agent_Conn agent) : this(university, period, agent)
        {
            InitializeComponent();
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

        public void Execute(IEnumerable<EmploymentCounselorAppService> dataList)
        {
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

                CreateRowCommand create = new CreateRowCommand();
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
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("專兼任"))
                        create.ServiceKind= cellValue.Trim();
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("是否具有專業證照"))
                        create.HaveLicense = cellValue.Trim();
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("輔導人員數"))
                        create.Counselor=cellValue;
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("就業輔導人員數"))
                        create.EmploymentCounselor = cellValue;
                }

                #endregion Cell填值
                _service.AddRow(create);
            }
            var keys = IPEntities.GetsysKey("SEQ_RPT", _service.RowCount.Value);
            _service.BatchInsert(keys);
            return true;
        }
    }
}