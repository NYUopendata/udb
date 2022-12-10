using ImportExcel.Interface;
using ImportExcel.OpenDataInputModel.Teacher.SirdPartTimeTeacherHourlyFare;
using Infrastructure.Helper.Validation;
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
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ImportExcel.OpenData.Teacher
{
    public partial class FrmSirdPartTimeTeacherHourlyFare :  BaseForm, InputDataAction<PartTimeTeacherHourlyFare>
    {

        public string strYear = string.Empty;
        public string strSemester = string.Empty;
        public string strStatus = string.Empty;
        public string UniName = string.Empty;
        public string TempUniName = string.Empty;
        public string DataSource = string.Empty;
        public Dictionary<string, string> DynamicArgList;
        private XSSFWorkbook workbook;
        private ISheet ISheet;

        public FrmSirdPartTimeTeacherHourlyFare()
        {
            InitializeComponent();
        }

        public FrmSirdPartTimeTeacherHourlyFare(string strGet)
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
            obj.Columns.Add("PartTimeTeacherHourlyFareKey");
            obj.Columns.Add("PartTimeTeacherHourlyFareSerialKey", typeof(int));
            obj.Columns.Add("PeriodKey");
            obj.Columns.Add("DataSource");
            obj.Columns.Add("UniversityKey");
            obj.Columns.Add("Timings");
            obj.Columns.Add("SameAsPublicUniversity");
            obj.Columns.Add("Date");
            obj.Columns.Add("Rank");
            obj.Columns.Add("Salary", typeof(int));
            obj.Columns.Add("HAVE_DATA");
            obj.Columns.Add("ACTIVE");
            obj.Columns.Add("TRX_DATE");
            obj.Columns.Add("TRX_USER_KEY");
            obj.Columns.Add("TRX_USER_SERIAL_KEY", typeof(int));
            return obj;
        }

        public void Execute(IEnumerable<PartTimeTeacherHourlyFare> dataList)
        {
            var periods = dataList.Select(x => new { Year = x.Year, Semester = x.Semester }).Distinct().ToList();
            foreach (var period in periods)
            {
                string Mstkey = Public.GetRptMstKey(period.Year.ToString(), period.Semester);
                dataList.Where(x => x.Year.Equals(period.Year) && x.Semester.Equals(period.Semester)).ToList().ForEach(x => x.PeriodKey = Mstkey);
            }
            dataList.ToList().ForEach(x => x.DataSource = DataSource);
            string[] key = IPEntities.GetsysKey("SEQ_RPT", dataList.Count()*4);
            DataTable insertDataTable = Data();
            insertDataTable.TableName = "SIRD_PART_TIME_TEACHER_HOURLY_FARE";
            int i = 0;
            foreach (var data in dataList)
            {
                foreach(var salary in data.Rows)
                {
                    DataRow dr = insertDataTable.NewRow();
                    dr["PartTimeTeacherHourlyFareKey"] = key[i].Replace('[', ' ').Replace(']', ' ').Trim();
                    dr["PartTimeTeacherHourlyFareSerialKey"] = 1;
                    dr["PeriodKey"] = data.PeriodKey;
                    dr["DataSource"] = data.DataSource;
                    dr["UniversityKey"] = data.UniversityKey;
                    dr["Timings"] = data.Timings;
                    dr["SameAsPublicUniversity"] = data.SameAsPublicUniversity;
                    dr["Date"] = data.Date;
                    dr["Rank"] = salary.Rank;
                    dr["Salary"] = salary.Salary;
                    dr["HAVE_DATA"] = Public.YN.Y.ToString();
                    dr["ACTIVE"] = Public.YN.N.ToString();
                    dr["TRX_DATE"] = IPEntities.GetSysDateTime();
                    dr["TRX_USER_KEY"] = "Robot";
                    dr["TRX_USER_SERIAL_KEY"] = 1;
                    insertDataTable.Rows.Add(dr);
                    i++;
                }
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
            List<PartTimeTeacherHourlyFare> requirementList = new List<PartTimeTeacherHourlyFare>();
            while (rows.MoveNext())
            {
                //DataRow dr = dt.NewRow();
                IRow row = (IRow)rows.Current;
                if (row.RowNum.Equals(0))
                    continue;
                if (row.Cells.All(d => d.CellType == CellType.Blank)) break;

                #region Cell填值

                PartTimeTeacherHourlyFare objRequirement = new PartTimeTeacherHourlyFare();
                foreach (ICell cell in row.Cells)
                {
                    if (cell.CellType.Equals(CellType.Blank) && cell.ColumnIndex > row.Cells.Count)
                        break;
                    string cellValue = dataFormatter.FormatCellValue(cell).Trim();
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("學年度"))
                        objRequirement.Year = cellValue;
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("學期"))
                    {
                        switch (cellValue)
                        {
                            case "上":
                                objRequirement.Semester = "1";
                                break;

                            case "下":
                                objRequirement.Semester = "2";
                                break;

                            default:
                                objRequirement.Semester = cellValue;
                                break;
                        }
                    }
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("學校代碼"))
                    {
                        objRequirement.UniversityId = cellValue;
                        objRequirement.UniversityKey = Public.GetUniversityKey(objRequirement.UniversityId);
                    }
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("學校名稱"))
                        objRequirement.UniversityName = cellValue;
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("授課時間"))
                    {
                        switch (cellValue.Trim())
                        {
                            case "日間":
                                objRequirement.Timings = "Day";
                                break;

                            case "夜間":
                                objRequirement.Timings = "Night";
                                break;

                            default:
                                objRequirement.Timings = cellValue.Trim();
                                break;
                        }
                    }
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("是否與公立大專校院一致"))
                    {
                        switch (cellValue.Trim())
                        {
                            case "是":
                                objRequirement.SameAsPublicUniversity = Public.YN.Y.ToString();
                                break;

                            case "否":
                                objRequirement.SameAsPublicUniversity = Public.YN.N.ToString();
                                break;

                            default:
                                objRequirement.SameAsPublicUniversity = cellValue.Trim();
                                break;
                        }
                    }

                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("現行支給數額規定開始適用之日期"))
                    {
                        string dateValue = string.Empty;
                        if (cellValue.Contains("("))
                            dateValue = cellValue.Split('(')[0];
                        else
                            dateValue = cellValue.ToString();
                        if (MatchAd(dateValue))
                            dateValue = TransferDate(dateValue, YearType.AD, true);
                        if (MatchROC(dateValue))
                            dateValue = TransferDate(dateValue, YearType.ROC, false);
                        objRequirement.Date = dateValue;
                    }
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("教授"))
                    {
                        int.TryParse(cellValue.Trim(), out int count);
                        objRequirement.AddSalaryOfRank("Prof.", count);
                    }
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("副教授"))
                    {
                        int.TryParse(cellValue.Trim(), out int count);
                        objRequirement.AddSalaryOfRank("A.P.", count);
                    }
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("助理教授"))
                    {
                        int.TryParse(cellValue.Trim(), out int count);
                        objRequirement.AddSalaryOfRank("Asst.Prof.", count);
                    }
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("講師"))
                    {
                        int.TryParse(cellValue.Trim(), out int count);
                        objRequirement.AddSalaryOfRank("lecturer", count);
                    }
                }

                #endregion Cell填值
                requirementList.Add(objRequirement);
            }
            Execute(requirementList);
            return true;
        }
        private bool MatchROC(string date)
            =>Regex.IsMatch(date,RegularExpressPattern.ROCDateTimeFormat);
        private bool MatchAd(string date)
            => Regex.IsMatch(date, RegularExpressPattern.AdDateTimeFormat);
        private enum YearType
        {
            None,ROC,AD
        }

        private string TransferDate(string date,YearType type,bool transfer)
        {
            string periodYear, periodMonth, periodDay, adDate = string.Empty;
            var pattern = string.Empty;
            switch (type)
            {
                case YearType.ROC:
                    pattern = RegularExpressPattern.ROCDateTimeFormat;
                    break;
                case YearType.AD:
                    pattern = RegularExpressPattern.AdDateTimeFormat;
                    break;
            }
            if (string.IsNullOrEmpty(pattern))
                throw new ArgumentException(nameof(YearType));
            Regex regex = new Regex(pattern, RegexOptions.IgnoreCase);
            MatchCollection matches = regex.Matches(date);
            if (!transfer)
                return date;
            if (matches.Count > 0)
            {
                foreach (Match match in matches)
                {
                    if (!match.Success) { continue; }
                    periodYear = TransferYear(match.Groups["year"].ToString(),type).ToString();
                    periodMonth = match.Groups["month"].Value;
                    periodDay = match.Groups["date"].Value;
                    adDate = $"{periodYear}/{periodMonth}/{periodDay}";
                }
            }
            return adDate;
        }

        private string TransferYear(string year,YearType type)
        {
            switch(type)
            {
                case YearType.ROC:
                    return (int.Parse(year) + 1911).ToString();
                case YearType.AD:
                    return (int.Parse(year) - 1911).ToString();
                default:
                    return year;
            }
        }
    }
}
