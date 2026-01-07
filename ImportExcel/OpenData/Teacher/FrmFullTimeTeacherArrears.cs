using ImportExcel.Interface;
using ImportExcel.OpenDataInputModel.Shared;
using ImportExcel.OpenDataInputModel.Teacher.SirdFullTimeTeacherArrears;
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
    public partial class FrmFullTimeTeacherArrears :  BaseForm, InputDataAction<FullTimeTeacherArrears>
    {
        public string strStatus = string.Empty;
        public string UniName = string.Empty;
        public string TempUniName = string.Empty;
        public string DataSource = string.Empty;
        public Dictionary<string, string> DynamicArgList;
        private XSSFWorkbook workbook;
        private ISheet ISheet;
        private readonly IPeriodQueryService _periodQueryService = new LegacyPeriodQueryService();
        private readonly IUniversityQueryService _universityQueryService = new LegacyUniversityQueryService();
        public FrmFullTimeTeacherArrears()
        {
            InitializeComponent();
        }

        public FrmFullTimeTeacherArrears(string strGet)
        {
            InitializeComponent();
            this.strAuto = strGet;
        }

        public bool Check()
        {
            throw new NotImplementedException();
        }

        public DataTable Data()
        {
            DataTable obj = new DataTable();
            DataColumn dc = obj.Columns.Add("RptSeq", typeof(int));
            dc.AutoIncrement = true;
            obj.Columns.Add("FullTeacherArrearsKey");
            obj.Columns.Add("FullTeacherArrearsSerialKey", typeof(int));
            obj.Columns.Add("PeriodKey");
            obj.Columns.Add("DataSource");
            obj.Columns.Add("UniversityKey");
            obj.Columns.Add("DepartmentId");
            obj.Columns.Add("DepartmentName");
            obj.Columns.Add("Name");
            obj.Columns.Add("HasBackPay");
            obj.Columns.Add("Date");
            obj.Columns.Add("Reason");
            obj.Columns.Add("HAVE_DATA");
            obj.Columns.Add("ACTIVE");
            obj.Columns.Add("TRX_DATE");
            obj.Columns.Add("TRX_USER_KEY");
            obj.Columns.Add("TRX_USER_SERIAL_KEY", typeof(int));
            return obj;
        }

        public void Execute(IEnumerable<FullTimeTeacherArrears> dataList)
        {
            dataList.ToList().ForEach(x => x.DataSource = DataSource);
            string[] key = IPEntities.GetsysKey("SEQ_RPT", dataList.Count());
            DataTable insertDataTable = Data();
            insertDataTable.TableName = "SIRD_FULL_TEACHER_ARREARS";
            int i = 0;
            foreach (var data in dataList)
            {
                DataRow dr = insertDataTable.NewRow();
                dr["FullTeacherArrearsKey"] = key[i].Replace('[', ' ').Replace(']', ' ').Trim();
                dr["FullTeacherArrearsSerialKey"] = 1;
                dr["PeriodKey"] = data.Period?.Key;
                dr["DataSource"] = data.DataSource;
                dr["UniversityKey"] = data.University?.Key;
                dr["DepartmentId"] = data.Department?.ISCED;
                dr["DepartmentName"] = data.Department?.Name;
                dr["Name"] = data.Name;
                dr["HasBackPay"] = data.HasBackPay?.Value;
                dr["Date"] = FullTimeTeacherArrears.NormalizeNullableField(data.Date);
                dr["Reason"] = FullTimeTeacherArrears.NormalizeNullableField(data.Reason);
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
                if (openFileDialog.FileName.Contains("高教"))
                    DataSource = "HEDB";
                if (openFileDialog.FileName.Contains("技專"))
                    DataSource = "TVEDB";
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
            List<FullTimeTeacherArrears> requirementList = new List<FullTimeTeacherArrears>();
            while (rows.MoveNext())
            {
                IRow row = (IRow)rows.Current;
                if (row.RowNum.Equals(0))
                    continue;
                if (row.Cells.All(d => d.CellType == CellType.Blank)) break;

                #region Cell填值

                string year = null;
                string semester = null;
                string universityId = null;
                string universityName = null;
                string departmentId = null;
                string departmentName = null;
                string name = null;
                string hasBackPay = null;
                string date = null;
                string reason = null;
                foreach (ICell cell in row.Cells)
                {
                    if (cell.CellType.Equals(CellType.Blank) && cell.ColumnIndex > row.Cells.Count)
                        break;
                    string cellValue = dataFormatter.FormatCellValue(cell).Trim();
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("學年度"))
                        year = cellValue;
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("學期"))
                    {
                        semester = cellValue;
                    }
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("學校代碼"))
                    {
                        universityId = cellValue;
                    }
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("學校名稱"))
                        universityName = cellValue;
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("單位代碼"))
                    {
                        departmentId = cellValue.Trim();
                    }
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("單位名稱"))
                    {
                        departmentName = cellValue.Trim();
                    }

                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("教師姓名"))
                    {
                        name = cellValue.Trim();
                    }
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("是否有積欠專任教師薪資情形"))
                    {
                        hasBackPay = cellValue.Trim();
                    }
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("積欠年度月份"))
                    {
                        date = cellValue.ToString();
                    }
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("積欠原因"))
                    {
                        reason = cellValue.ToString();
                    }
                }

                #endregion Cell填值
                var objRequirement = new FullTimeTeacherArrears
                {
                    Period = CreatePeriod(year, semester),
                    University = CreateUniversity(universityId, universityName),
                    Department = CreateDepartment(departmentId, departmentName),
                    Name = name,
                    HasBackPay = string.IsNullOrWhiteSpace(hasBackPay) ? YesOrNo.NoValue() : YesOrNo.FromString(hasBackPay),
                    Date = date,
                    Reason = reason
                };
                requirementList.Add(objRequirement);
            }
            Execute(requirementList);
            return true;
        }

        private Period CreatePeriod(string year, string semester)
        {
            if (string.IsNullOrWhiteSpace(year) || string.IsNullOrWhiteSpace(semester))
            {
                return Period.NoPeriod();
            }
            return Period.FromString(year, semester, _periodQueryService);
        }

        private UniversityInfo CreateUniversity(string universityId, string universityName)
        {
            if (string.IsNullOrWhiteSpace(universityId))
            {
                return UniversityInfo.NoUniversity();
            }
            var university = UniversityInfo.FromString(universityId, _universityQueryService);
            if (!string.IsNullOrWhiteSpace(universityName))
            {
                university.UpdateName(universityName);
            }
            return university;
        }

        private AcademicDepartment CreateDepartment(string departmentId, string departmentName)
        {
            if (string.IsNullOrWhiteSpace(departmentId) && string.IsNullOrWhiteSpace(departmentName))
            {
                return AcademicDepartment.NoDepartment();
            }
            return AcademicDepartment.FromString(departmentId, departmentName);
        }

        private sealed class LegacyPeriodQueryService : IPeriodQueryService
        {
            private readonly Dictionary<string, PeriodViewModel> _cache =
                new Dictionary<string, PeriodViewModel>(StringComparer.OrdinalIgnoreCase);

            public PeriodViewModel Find(string year, string semester)
            {
                var key = $"{year}|{semester}";
                if (_cache.TryGetValue(key, out var cached))
                {
                    return cached;
                }
                var periodKey = Public.GetRptMstKey(year, semester);
                var viewModel = new PeriodViewModel(periodKey, year, semester);
                _cache[key] = viewModel;
                return viewModel;
            }
        }

        private sealed class LegacyUniversityQueryService : IUniversityQueryService
        {
            private readonly Dictionary<string, UniversityViewModel> _cache =
                new Dictionary<string, UniversityViewModel>(StringComparer.OrdinalIgnoreCase);

            public IEnumerable<UniversityViewModel> UniversityList => _cache.Values;

            public UniversityViewModel Find(string id, bool IsCurrent = true)
            {
                if (string.IsNullOrWhiteSpace(id))
                {
                    return null;
                }
                var normalizedId = id.PadLeft(4, '0');
                if (_cache.TryGetValue(normalizedId, out var cached))
                {
                    return cached;
                }
                var info = Public.GetUniversityInfo(normalizedId);
                if (info == null)
                {
                    return null;
                }
                var viewModel = new UniversityViewModel(
                    info.BuildType,
                    info.UniversityType,
                    info.UniversityKey,
                    info.UniversityId,
                    info.UniversityName,
                    info.Old ? "Y" : "N",
                    string.Empty);
                _cache[normalizedId] = viewModel;
                return viewModel;
            }
        }
    }
}
