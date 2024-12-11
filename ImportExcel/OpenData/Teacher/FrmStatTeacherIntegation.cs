using ImportExcel.Interface;
using ImportExcel.OpenDataInputModel.Teacher.StatTeacherDetailStatistics;
using ImportExcel.OpenDataInputModel.Teacher.StatTeacherReportStatistics.AppService;
using ImportExcel.OpenDataInputModel.Teacher.StatTeacherReportStatistics.Models;
using ImportExcel.Queries;
using ImportExcel.Registry;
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
using Unity;

namespace ImportExcel.OpenData.Teacher
{
    public partial class FrmStatTeacherIntegation : BaseForm, InputDataAction<StatTeacherIntegation>
    {
        public string strYear = string.Empty;
        public string strSemester = string.Empty;
        public string strStatus = string.Empty;
        public string UniName = string.Empty;
        public string TempUniName = string.Empty;
        public string DataSource = string.Empty;
        public string StudentStatus = string.Empty;
        public string FileName = string.Empty;
        public Dictionary<string, string> DynamicArgList;
        private XSSFWorkbook workbook;
        private ISheet ISheet;
        private IPeriodQueryService _periodQueryService;
        private IUniversityQueryService _universityQueryService;
        public FrmStatTeacherIntegation()
        {
            _periodQueryService = UnityConfig.Container.Resolve<IPeriodQueryService>();
            _universityQueryService = UnityConfig.Container.Resolve<IUniversityQueryService>();
            InitializeComponent();
        }

        public FrmStatTeacherIntegation(string strGet)
        {
            InitializeComponent();
            this.strAuto = strGet;
            
        }

        public bool Check()
        {
            throw new NotImplementedException();
        }

        public void Execute(IEnumerable<StatTeacherIntegation> dataList)
        {
            string[] key = IPEntities.GetsysKey("SEQ_RPT", dataList.Count());
            DataTable insertDataTable = Data();
            insertDataTable.TableName = "STAT_TEACHER_INTEGATION_STATISTICS";
            int i = 0;
            foreach (var data in dataList)
            {
                DataRow dr = insertDataTable.NewRow();
                dr["STAT_TEACHER_KEY"] = key[i].Replace('[', ' ').Replace(']', ' ').Trim();
                dr["STAT_TEACHER_SERIAL_KEY"] = 1;
                dr["RPT_MST_KEY"] = data.Period.Key;
                dr["DATA_SOURCE"] = DataSource;
                dr["UNIVERSITY_KEY"] = data.University.Key;
                dr["DEPARTMENT_ID"] = data.Department.ISCED;
                dr["DEPARTMENT_NAME"] = data.Department.Name;
                dr["NATION_ID"] = data.Nation.Id;
                dr["OFFICIAL_POST"] = data.Appointment.Type;
                dr["AGE"] = data.Age.Id;
                dr["REGULAR"] = data.Regular.Id;
                dr["EDUCATION"] = data.Education.Id;
                dr["TEACHER_KIND"] = data.TeacherType.Id;
                dr["CONTRACT_RANK"] = data.Rank.Id;
                dr["GENDER"] = data.Gender.Id;
                dr["COUNT"] = data.Count.Value;
                dr["HAVE_DATA"] = Public.YN.Y.ToString();
                dr["ACTIVE"] = Public.YN.N.ToString();
                dr["TRX_DATE"] = IPEntities.GetSysDateTime();
                dr["TRX_USER_KEY"] = "Robot";
                dr["TRX_USER_SERIAL_KEY"] = 1;
                insertDataTable.Rows.Add(dr);
                i++;
            }
            string Error = string.Empty;
            Agent_Conn.ActiveucClient.ExecuteSqlBulkInsert(insertDataTable);
        }

        public DataTable Data()
        {
            DataTable obj = new DataTable();
            DataColumn dc = obj.Columns.Add("RptSeq", typeof(int));
            dc.AutoIncrement = true;
            obj.Columns.Add("STAT_TEACHER_KEY");
            obj.Columns.Add("STAT_TEACHER_SERIAL_KEY", typeof(int));
            obj.Columns.Add("RPT_MST_KEY");
            obj.Columns.Add("DATA_SOURCE");
            obj.Columns.Add("UNIVERSITY_KEY");
            obj.Columns.Add("DEPARTMENT_ID");
            obj.Columns.Add("DEPARTMENT_NAME");
            obj.Columns.Add("NATION_ID");
            obj.Columns.Add("OFFICIAL_POST");
            obj.Columns.Add("AGE");
            obj.Columns.Add("REGULAR");
            obj.Columns.Add("EDUCATION");
            obj.Columns.Add("TEACHER_KIND");
            obj.Columns.Add("CONTRACT_RANK");
            obj.Columns.Add("GENDER");
            obj.Columns.Add("COUNT", typeof(int));
            obj.Columns.Add("HAVE_DATA");
            obj.Columns.Add("ACTIVE");
            obj.Columns.Add("TRX_DATE");
            obj.Columns.Add("TRX_USER_KEY");
            obj.Columns.Add("TRX_USER_SERIAL_KEY", typeof(int));
            return obj;
        }

        public bool Initial()
        {
            if (FileName.Contains("高教"))
                DataSource = "HEDB";
            if (FileName.Contains("技專"))
                DataSource = "TVEDB";
            if (FileName.Contains("統計處"))
                DataSource = "STAT";
            if (FileName.Contains("學基庫"))
                DataSource = "STUDB";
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
                this.FileName = openFileDialog.FileName;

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
            StatTeacherAppService service = new StatTeacherAppService(_periodQueryService, _universityQueryService);
            while (rows.MoveNext())
            {
                IRow row = (IRow)rows.Current;
                if (row.RowNum.Equals(0))
                    continue;
                if (row.Cells.All(d => d.CellType == CellType.Blank)) break;

                #region Cell填值

                StatTeacherIntegationDto dto = new StatTeacherIntegationDto(row.RowNum);
                foreach (ICell cell in row.Cells)
                {
                    if (cell.CellType.Equals(CellType.Blank) && cell.ColumnIndex > row.Cells.Count)
                        break;
                    string cellValue = dataFormatter.FormatCellValue(cell).Trim();
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("學年度"))
                        dto.UpdateYear(cellValue);
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("學校代碼"))
                    {
                        dto.UpdateUniversityId(cellValue);
                    }
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("學校名稱"))
                        dto.UpdateUniversityName(cellValue);
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("科系代號"))
                    {
                        dto.UpdateDepartmentId(cellValue.Trim());
                    }
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("系所名稱"))
                        dto.UpdateDepartmentName(cellValue.Trim());

                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("專兼任"))
                        dto.UpdateRegular(cellValue.Trim());

                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("國籍代碼"))
                    {
                        dto.UpdateNationId(cellValue);
                    }
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("編制內外"))
                    {
                        dto.UpdateOrganization(cellValue);
                    }
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("年齡組"))
                    {
                        dto.UpdateAge(cellValue);
                    }
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("學歷別"))
                    {
                        dto.UpdateEducation(cellValue);
                    }
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("教師類別"))
                    {
                        dto.UpdateTeacherKind(cellValue);
                    }
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("聘書職級"))
                    {
                        dto.UpdateContrackRank(cellValue);
                    }
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("性別"))
                    {
                        dto.UpdateGender(cellValue);
                    }
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("人數"))
                    {
                        dto.UpdateCount(cellValue);
                    }
                }
                service.AddStatTeacherIntegation(dto);
                #endregion Cell填值
            }
            Execute(service.StatTeacherIntegations);
            return true;
        }
    }
}
