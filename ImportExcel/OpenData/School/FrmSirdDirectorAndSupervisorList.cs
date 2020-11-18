using ImportExcel.Interface;
using ImportExcel.OpenDataInputModel.School;
using Infrastructure.Helper.Validation;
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
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace ImportExcel.OpenData.School
{
    public partial class FrmSirdDirectorAndSupervisorList : BaseForm, InputDataAction<SirdDirectorAndSupervisorList>
    {
        public string DataSource = string.Empty;
        public string FileName = string.Empty;
        public string Regular = string.Empty;
        public Dictionary<string, string> DynamicArgList;
        private XSSFWorkbook workbook;
        private ISheet ISheet;

        public FrmSirdDirectorAndSupervisorList()
        {
            InitializeComponent();
        }

        public FrmSirdDirectorAndSupervisorList(string strGet)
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
            if (FileName.Contains("專任"))
                Regular = Public.RegularTeacher.Full.ToString();
            if (FileName.Contains("兼任"))
                Regular = Public.RegularTeacher.Part.ToString();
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
            List<SirdDirectorAndSupervisorList> requirementList = new List<SirdDirectorAndSupervisorList>();
            while (rows.MoveNext())
            {
                //DataRow dr = dt.NewRow();
                IRow row = (IRow)rows.Current;
                if (row.RowNum.Equals(0))
                    continue;
                if (row.Cells.All(d => d.CellType == CellType.Blank)) break;

                #region Cell填值

                SirdDirectorAndSupervisorList objRequirement = new SirdDirectorAndSupervisorList();
                string PromoionType = string.Empty;
                foreach (ICell cell in row.Cells)
                {
                    if (cell.CellType.Equals(CellType.Blank) && cell.ColumnIndex > row.Cells.Count)
                        break;
                    string cellValue = dataFormatter.FormatCellValue(cell).Trim();
                    string HeaderValue = iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim();
                    //學年度 學校代碼   學校名稱 學校財團法人名稱    類別 性別  姓名 本屆屆數    本屆任期起日 本屆任期迄日

                    if (HeaderValue == "學年度")
                    {
                        objRequirement.Year = cellValue.ToString();
                    }
                    if (HeaderValue.Trim() == "學校代碼")
                    {
                        objRequirement.UniversityId = cellValue.ToString().PadLeft(4, '0');
                        objRequirement.UniversityKey = Public.GetUniversityKey(objRequirement.UniversityId.ToString());
                    }
                    if (HeaderValue == "學校名稱")
                    {
                        objRequirement.UniversityName = cellValue.ToString();
                    }
                    if (HeaderValue.Trim() == "學校財團法人名稱")
                    {
                        objRequirement.CorporateName = cellValue.ToString();
                    }
                    if (HeaderValue.Trim() == "類別")
                    {
                        //董事：Director
                        //監察人：Controller
                        //公益監察人：PublicController
                        objRequirement.JobTitle = cellValue.ToString();
                        switch (cellValue)
                        {
                            case "董事長":
                                objRequirement.Status = "Chairman";
                                break;

                            case "董事":
                                objRequirement.Status = "Director";
                                break;

                            case "監察人":
                                objRequirement.Status = "Controller";
                                break;

                            case "公益監察人":
                                objRequirement.Status = "PublicController";
                                break;

                            default:
                                objRequirement.Status = cellValue.ToString();
                                break;
                        }
                    }
                    if (HeaderValue.Trim() == "性別")
                    {
                        switch (cellValue)
                        {
                            case "男":
                                objRequirement.Gender = Public.Gender.Male.ToString();
                                break;

                            case "女":
                                objRequirement.Gender = Public.Gender.Female.ToString();
                                break;

                            default:
                                objRequirement.Gender = cellValue.ToString();
                                break;
                        }
                    }
                    if (HeaderValue.Trim() == "姓名")
                    {
                        objRequirement.Name = cellValue.ToString();
                    }
                    if (HeaderValue.Trim() == "本屆屆數")
                    {
                        if (string.IsNullOrEmpty(cellValue))
                            objRequirement.Period = "-";
                        else
                            objRequirement.Period = cellValue;
                    }
                    string PeriodYear, PeriodMonth, PeriodDay = string.Empty;
                    if (HeaderValue.Trim() == "本屆任期起日")
                    {
                        if (!string.IsNullOrEmpty(cellValue.ToString()) && Regex.IsMatch(cellValue, RegularExpressPattern.DateTimeNumberFormat))
                        {
                            DateTime BeginDate = DateTime.FromOADate(double.Parse(cellValue.ToString()));
                            objRequirement.BeginDate = BeginDate.ToString("yyyy/MM/dd");
                        }
                        if (Regex.IsMatch(cellValue, RegularExpressPattern.AdDateTimeFormat))
                            objRequirement.BeginDate = cellValue;
                        if (Regex.IsMatch(cellValue, RegularExpressPattern.ROCDateTimeFormat))
                        {
                            PeriodYear = (int.Parse(cellValue.Substring(0, 3)) + 1911).ToString();
                            PeriodMonth = cellValue.Substring(3, 2);
                            PeriodDay = cellValue.Substring(5, 2);
                            objRequirement.BeginDate = $"{PeriodYear}/{PeriodMonth}/{PeriodDay}";
                        }
                    }
                    if (HeaderValue.Trim() == "本屆任期迄日")
                    {
                        if (!string.IsNullOrEmpty(cellValue.ToString()) && Regex.IsMatch(cellValue, RegularExpressPattern.DateTimeNumberFormat))
                        {
                            DateTime EndDate = DateTime.FromOADate(double.Parse(cellValue.ToString()));
                            objRequirement.EndDate = EndDate.ToString("yyyy/MM/dd");
                        }
                        if (Regex.IsMatch(cellValue, RegularExpressPattern.AdDateTimeFormat))
                            objRequirement.EndDate = cellValue;
                        if (Regex.IsMatch(cellValue, RegularExpressPattern.ROCDateTimeFormat))
                        {
                            PeriodYear = (int.Parse(cellValue.Substring(0, 3)) + 1911).ToString();
                            PeriodMonth = cellValue.Substring(3, 2);
                            PeriodDay = cellValue.Substring(5, 2);
                            objRequirement.EndDate = $"{PeriodYear}/{PeriodMonth}/{PeriodDay}";
                        }
                    }
                }

                #endregion Cell填值
                DateTime validateTime = DateTime.Parse($"{int.Parse(objRequirement.Year)+1911}/10/15");
                if (string.IsNullOrEmpty(objRequirement.CorporateName))
                    Console.WriteLine($"姓名：{objRequirement.Name},類別：{objRequirement.JobTitle},學校代碼：{objRequirement.UniversityId},學校名稱:{objRequirement.UniversityName},學校財團法人名稱：{ "空白"}");
                if (string.IsNullOrEmpty(objRequirement.Gender))
                    Console.WriteLine($"姓名：{objRequirement.Name},類別：{objRequirement.JobTitle},學校代碼：{objRequirement.UniversityId},學校名稱:{objRequirement.UniversityName},性別：{ "空白"}");
                if (string.IsNullOrEmpty(objRequirement.BeginDate) || string.IsNullOrEmpty(objRequirement.EndDate))
                    Console.WriteLine($"姓名：{objRequirement.Name},類別：{objRequirement.JobTitle},學校代碼：{objRequirement.UniversityId},學校名稱:{objRequirement.UniversityName},本屆任期起日{objRequirement.BeginDate}," +
                        $"本屆任期迄日：{objRequirement.EndDate}，本屆任期起日或本屆任期迄日：{ "空白"}");
                else
                {
                    if (DateTime.Parse(objRequirement.EndDate.ToString()) < DateTime.Parse(objRequirement.BeginDate.ToString()))
                        Console.WriteLine($"姓名：{objRequirement.Name},類別：{objRequirement.JobTitle},學校代碼：{objRequirement.UniversityId},學校名稱:{objRequirement.UniversityName},本屆任期起日{objRequirement.BeginDate}," +
                            $"本屆任期迄日：{objRequirement.EndDate}，本屆任期迄日<本屆任期起日");
                    if (DateTime.Parse(objRequirement.BeginDate.ToString()) < validateTime.AddYears(-4))
                        Console.WriteLine($"姓名：{objRequirement.Name},類別：{objRequirement.JobTitle},學校代碼：{objRequirement.UniversityId},學校名稱:{objRequirement.UniversityName},本屆任期起日{objRequirement.BeginDate}," +
                            $"本屆任期迄日：{objRequirement.EndDate},本屆任期起日超過現在日期4年前以上");

                    if (DateTime.Parse(objRequirement.EndDate.ToString()) > validateTime.AddYears(4))
                        Console.WriteLine($"姓名：{objRequirement.Name},類別：{objRequirement.JobTitle},學校代碼：{objRequirement.UniversityId},學校名稱:{objRequirement.UniversityName},本屆任期起日{objRequirement.BeginDate}," +
                            $"本屆任期迄日：{objRequirement.EndDate},本屆任期迄日超過現在日期4年後以上");
                    bool TodayIsBetweenBeginDateAndEndDate = false;
                    if (validateTime > DateTime.Parse(objRequirement.BeginDate.ToString()))
                        if (validateTime < DateTime.Parse(objRequirement.EndDate.ToString()))
                            TodayIsBetweenBeginDateAndEndDate = true;
                    if (!TodayIsBetweenBeginDateAndEndDate)
                        Console.WriteLine($"姓名：{objRequirement.Name},類別：{objRequirement.JobTitle},學校代碼：{objRequirement.UniversityId},學校名稱:{objRequirement.UniversityName},本屆任期起日{objRequirement.BeginDate}," +
                            $"本屆任期迄日：{objRequirement.EndDate},本屆任期起迄日未包含現在日期");
                }
                //if (objRequirement.Status.Equals("Controller") || objRequirement.Status.Equals("PublicController"))
                //    objRequirement.Period = "...";

                if (requirementList.Any(x => x.UniversityId.Equals(objRequirement.UniversityId) && x.Name.Equals(objRequirement.Name)
                && x.Status.Equals(objRequirement.Status) && x.Gender.Equals(objRequirement.Gender) && x.Period.Equals(objRequirement.Period)))
                {
                    string ErrorMsg = $"資料行：{row.RowNum + 1}行重覆,姓名：{objRequirement.Name},類別：{objRequirement.JobTitle},學校代碼：{objRequirement.UniversityId},學校名稱:{objRequirement.UniversityName},本屆任期起日{objRequirement.BeginDate},本屆任期迄日：{objRequirement.EndDate},本屆任期迄日超過現在日期4年後以上";
                    Console.WriteLine(ErrorMsg);
                    Agent_Conn.ActiveucClient.SetErrMsg(ErrorMsg);
                    Agent_Conn.ActiveucClient.WriteLog();
                }
                else
                {
                    if (objRequirement.Status.Equals("Chairman"))
                        requirementList.Add(objRequirement);
                    if (objRequirement.Status.Equals("Director"))
                        requirementList.Add(objRequirement);
                    if (objRequirement.Status.Contains("Controller"))
                        requirementList.Add(objRequirement);
                }
            }
            Execute(requirementList);
            return true;
        }

        public void Execute(IEnumerable<SirdDirectorAndSupervisorList> dataList)
        {
            dataList.ToList().ForEach(x => x.DataSource = DataSource);
            List<string> lstsql = new List<string>();
            string[] key = IPEntities.GetsysKey("SEQ_RPT", dataList.Count());
            int i = 0;
            DataTable insertDataTable = Data();
            insertDataTable.TableName = "SIRD_DIRECTOR_AND_SUPERVISOR_LIST";
            foreach (var data in dataList)
            {
                DataRow dr = insertDataTable.NewRow();
                dr["DIRECTOR_AND_SUPERVISOR_KEY"] = key[i].Replace('[', ' ').Replace(']', ' ').Trim();
                dr["DIRECTOR_AND_SUPERVISOR_SERIAL_KEY"] = 1;
                dr["YEAR"] = data.Year;
                dr["DATA_SOURCE"] = data.DataSource;
                dr["UNIVERSITY_KEY"] = data.UniversityKey;
                dr["CORPORATE_NAME"] = data.CorporateName;
                dr["STATUS"] = data.Status;
                dr["GENDER"] = data.Gender;
                dr["NAME"] = data.Name;
                dr["PERIOD"] = data.Period;
                dr["BEGIN_DATE"] = data.BeginDate??"-";
                dr["END_DATE"] = data.EndDate ?? "-";
                dr["HAVE_DATA"] = Public.YN.Y.ToString();
                dr["ACTIVE"] = Public.YN.N.ToString();
                dr["TRX_DATE"] = IPEntities.GetSysDateTime();
                dr["TRX_USER_KEY"] = "Robot";
                dr["TRX_USER_SERIAL_KEY"] = 1;
                insertDataTable.Rows.Add(dr);
                i++;
            }
            Agent_Conn.ActiveucClient.ExecuteSqlBulkInsert(insertDataTable);
        }

        public DataTable Data()
        {
            DataTable obj = new DataTable();
            DataColumn dc = obj.Columns.Add("RPT_SEQ", typeof(int));
            dc.AutoIncrement = true;
            obj.Columns.Add("DIRECTOR_AND_SUPERVISOR_KEY");
            obj.Columns.Add("DIRECTOR_AND_SUPERVISOR_SERIAL_KEY", typeof(int));
            obj.Columns.Add("YEAR", typeof(int));
            obj.Columns.Add("DATA_SOURCE");
            obj.Columns.Add("UNIVERSITY_KEY");
            obj.Columns.Add("CORPORATE_NAME");
            obj.Columns.Add("STATUS");
            obj.Columns.Add("GENDER");
            obj.Columns.Add("NAME", typeof(string));
            obj.Columns.Add("PERIOD");
            obj.Columns.Add("BEGIN_DATE");
            obj.Columns.Add("END_DATE");
            obj.Columns.Add("HAVE_DATA");
            obj.Columns.Add("ACTIVE");
            obj.Columns.Add("TRX_DATE");
            obj.Columns.Add("TRX_USER_KEY");
            obj.Columns.Add("TRX_USER_SERIAL_KEY", typeof(int));
            return obj;
        }
    }
}