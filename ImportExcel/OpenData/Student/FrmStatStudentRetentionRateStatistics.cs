using ImportExcel.Interface;
using ImportExcel.OpenDataInputModel.Student;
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

namespace ImportExcel.OpenData.Student
{
    public partial class FrmStatStudentRetentionRateStatistics : BaseForm, InputDataAction<StatStudentRetentionRate>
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

        public FrmStatStudentRetentionRateStatistics()
        {
            InitializeComponent();
        }

        public FrmStatStudentRetentionRateStatistics(string strGet)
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
            if (FileName.Contains("學生資料庫"))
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
            List<StatStudentRetentionRate> requirementList = new List<StatStudentRetentionRate>();
            while (rows.MoveNext())
            {
                IRow row = (IRow)rows.Current;
                if (row.RowNum.Equals(0))
                    continue;
                if (row.Cells.All(d => d.CellType == CellType.Blank)) break;

                #region Cell填值

                StatStudentRetentionRate objRequirement = new StatStudentRetentionRate();
                foreach (ICell cell in row.Cells)
                {
                    if (cell.CellType.Equals(CellType.Blank) && cell.ColumnIndex > row.Cells.Count)
                        break;
                    string cellValue = dataFormatter.FormatCellValue(cell).Trim();
                    string HeaderValue = iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim();
                    if (HeaderValue == "學年度")
                        objRequirement.YEAR = int.Parse(cellValue);
                    if (HeaderValue == "學期")
                        objRequirement.SEMESTER = cellValue.ToString();
                    if (HeaderValue.Trim() == "學校代碼")
                    {
                        objRequirement.UNIVERSITY_ID = cellValue.ToString().PadLeft(4, '0');
                        objRequirement.UNIVERSITY_KEY = Public.GetUniversityKey(objRequirement.UNIVERSITY_ID.ToString());
                    }

                    ///身份、性別、年級、人數
                    if (HeaderValue.Trim() == "前一學年度就學穩定率學士班(日間)")
                    {
                        decimal rRate;
                        decimal.TryParse(cellValue, out rRate);
                        if (!objRequirement.StudentRetentionInfoList.Any(x => x.DNS.Equals("D") && x.LEVEL.Equals("B")))
                            objRequirement.StudentRetentionInfoList.Add(new StudentRetentionInfo
                            { DNS = "D", LEVEL = "B", SYSTEM_ID = "4R", EX_RETENTION_RATE = Math.Round(decimal.Parse(rRate.ToString()) * 100, 2, MidpointRounding.AwayFromZero) });
                    }

                    if (HeaderValue.Trim() == "前一學年度就學穩定率學士班(進修)")
                    {
                        decimal rRate;
                        decimal.TryParse(cellValue, out rRate);
                        if (!objRequirement.StudentRetentionInfoList.Any(x => x.DNS.Equals("N") && x.LEVEL.Equals("B")))
                            objRequirement.StudentRetentionInfoList.Add(new StudentRetentionInfo
                            { DNS = "N", LEVEL = "B", SYSTEM_ID = "4T", EX_RETENTION_RATE = Math.Round(decimal.Parse(rRate.ToString()) * 100, 2, MidpointRounding.AwayFromZero) });
                    }

                    if (HeaderValue.Trim() == "前一學年度就學穩定率二專(日間)")
                    {
                        decimal d2Rate;
                        decimal.TryParse(cellValue, out d2Rate);
                        if (!objRequirement.StudentRetentionInfoList.Any(x => x.DNS.Equals("D") && x.LEVEL.Equals("2")))
                            objRequirement.StudentRetentionInfoList.Add(new StudentRetentionInfo
                            { DNS = "D", LEVEL = "2", SYSTEM_ID = "2R", EX_RETENTION_RATE = Math.Round(decimal.Parse(d2Rate.ToString()) * 100, 2, MidpointRounding.AwayFromZero) });
                    }

                    //前一學年度就學穩定率二專(進修)
                    if (HeaderValue.Trim() == "前一學年度就學穩定率二專(進修)")
                    {
                        decimal d2Rate;
                        decimal.TryParse(cellValue, out d2Rate);
                        if (!objRequirement.StudentRetentionInfoList.Any(x => x.DNS.Equals("N") && x.LEVEL.Equals("2")))
                            objRequirement.StudentRetentionInfoList.Add(new StudentRetentionInfo
                            { DNS = "N", LEVEL = "2", SYSTEM_ID = "2T", EX_RETENTION_RATE = Math.Round(decimal.Parse(d2Rate.ToString()) * 100, 2, MidpointRounding.AwayFromZero) });
                    }
                    if (HeaderValue.Trim() == "前一學年度就學穩定率五專(含7)")
                    {
                        decimal d5Rate;
                        decimal.TryParse(cellValue, out d5Rate);
                        if (!objRequirement.StudentRetentionInfoList.Any(x => x.DNS.Equals("D") && x.LEVEL.Equals("5")))
                            objRequirement.StudentRetentionInfoList.Add(new StudentRetentionInfo
                            { DNS = "D", LEVEL = "5", SYSTEM_ID = "5", EX_RETENTION_RATE = Math.Round(decimal.Parse(d5Rate.ToString()) * 100, 2, MidpointRounding.AwayFromZero) });
                    }

                    if (HeaderValue.Trim() == $"{objRequirement.YEAR-1}學年度在學1年級學生人數學士班(日間)")
                    {
                        if (objRequirement.StudentRetentionInfoList.Any(x => x.DNS.Equals("D") && x.LEVEL.Equals("B")))
                            objRequirement.StudentRetentionInfoList.Where(x => x.DNS.Equals("D") && x.LEVEL.Equals("B")).FirstOrDefault().EX_FRESHMAN = int.Parse(cellValue);
                    }
                    if (HeaderValue.Trim() == $"{objRequirement.YEAR-1}學年度在學1年級學生人數學士班(進修)")
                    {
                        if (objRequirement.StudentRetentionInfoList.Any(x => x.DNS.Equals("N") && x.LEVEL.Equals("B")))
                            objRequirement.StudentRetentionInfoList.Where(x => x.DNS.Equals("N") && x.LEVEL.Equals("B")).FirstOrDefault().EX_FRESHMAN = int.Parse(cellValue);
                    }
                    if (HeaderValue.Trim() == $"{objRequirement.YEAR-1}學年度在學1年級學生人數二專(日間)")
                    {
                        if (objRequirement.StudentRetentionInfoList.Any(x => x.DNS.Equals("D") && x.LEVEL.Equals("2")))
                            objRequirement.StudentRetentionInfoList.Where(x => x.DNS.Equals("D") && x.LEVEL.Equals("2")).FirstOrDefault().EX_FRESHMAN = int.Parse(cellValue);
                    }
                    if (HeaderValue.Trim() == $"{objRequirement.YEAR - 1}學年度在學1年級學生人數二專(進修)")
                    {
                        if (objRequirement.StudentRetentionInfoList.Any(x => x.DNS.Equals("N") && x.LEVEL.Equals("2")))
                            objRequirement.StudentRetentionInfoList.Where(x => x.DNS.Equals("N") && x.LEVEL.Equals("2")).FirstOrDefault().EX_FRESHMAN = int.Parse(cellValue);
                    }
                    if (HeaderValue.Trim() == $"{objRequirement.YEAR-1}學年度在學1年級學生人數五專(含7)")
                    {
                        if (objRequirement.StudentRetentionInfoList.Any(x => x.DNS.Equals("D") && x.LEVEL.Equals("5")))
                            objRequirement.StudentRetentionInfoList.Where(x => x.DNS.Equals("D") && x.LEVEL.Equals("5")).FirstOrDefault().EX_FRESHMAN = int.Parse(cellValue);
                    }

                    if (HeaderValue.Trim() ==$"{objRequirement.YEAR}學年度在學2年級學生人數學士班(日間)")
                    {
                        if (objRequirement.StudentRetentionInfoList.Any(x => x.DNS.Equals("D") && x.LEVEL.Equals("B")))
                            objRequirement.StudentRetentionInfoList.Where(x => x.DNS.Equals("D") && x.LEVEL.Equals("B")).FirstOrDefault().CURRENT_SOPHOMORE = int.Parse(cellValue);
                    }
                    if (HeaderValue.Trim() ==$"{objRequirement.YEAR}學年度在學2年級學生人數學士班(進修)")
                    {
                        if (objRequirement.StudentRetentionInfoList.Any(x => x.DNS.Equals("N") && x.LEVEL.Equals("B")))
                            objRequirement.StudentRetentionInfoList.Where(x => x.DNS.Equals("N") && x.LEVEL.Equals("B")).FirstOrDefault().CURRENT_SOPHOMORE = int.Parse(cellValue);
                    }
                    if (HeaderValue.Trim() == $"{objRequirement.YEAR}學年度在學2年級學生人數二專(日間)")
                    {
                        if (objRequirement.StudentRetentionInfoList.Any(x => x.DNS.Equals("D") && x.LEVEL.Equals("2")))
                            objRequirement.StudentRetentionInfoList.Where(x => x.DNS.Equals("D") && x.LEVEL.Equals("2")).FirstOrDefault().CURRENT_SOPHOMORE = int.Parse(cellValue);
                    }
                    if (HeaderValue.Trim() == $"{objRequirement.YEAR}學年度在學2年級學生人數二專(進修)")
                    {
                        if (objRequirement.StudentRetentionInfoList.Any(x => x.DNS.Equals("N") && x.LEVEL.Equals("2")))
                            objRequirement.StudentRetentionInfoList.Where(x => x.DNS.Equals("N") && x.LEVEL.Equals("2")).FirstOrDefault().CURRENT_SOPHOMORE = int.Parse(cellValue);
                    }
                    if (HeaderValue.Trim() == $"{objRequirement.YEAR}學年度在學2年級學生人數五專(含7)")
                    {
                        if (objRequirement.StudentRetentionInfoList.Any(x => x.DNS.Equals("D") && x.LEVEL.Equals("5")))
                            objRequirement.StudentRetentionInfoList.Where(x => x.DNS.Equals("D") && x.LEVEL.Equals("5")).FirstOrDefault().CURRENT_SOPHOMORE = int.Parse(cellValue);
                    }
                }

                #endregion Cell填值

                requirementList.Add(objRequirement);
            }
            Execute(requirementList);
            return true;
        }

        public void Execute(IEnumerable<StatStudentRetentionRate> dataList)
        {
            string Mstkey = Public.GetRptMstKey(dataList.FirstOrDefault().YEAR.ToString(), dataList.FirstOrDefault().SEMESTER);
            dataList.ToList().ForEach(x => x.RPT_MST_KEY = Mstkey);
            dataList.ToList().ForEach(x => x.DATA_SOURCE = DataSource);
            List<string> lstsql = new List<string>();
            int dataRowCount = dataList.FirstOrDefault().StudentRetentionInfoList.Count();
            string[] key = IPEntities.GetsysKey("SEQ_RPT", dataList.Count() * dataRowCount);
            int i = 0;
            DataTable insertDataTable = Data();
            insertDataTable.TableName = "STAT_STUDENT_RETENTION_RATE_STATISTICS";
            foreach (var data in dataList)
            {
                foreach (var student in data.StudentRetentionInfoList)
                {
                    DataRow dr = insertDataTable.NewRow();
                    dr["STUDENT_RETENTION_RATE_KEY"] = key[i].Replace('[', ' ').Replace(']', ' ').Trim();
                    dr["STUDENT_RETENTION_RATE_SERIAL_KEY"] = 1;
                    dr["RPT_MST_KEY"] = data.RPT_MST_KEY;
                    dr["DATA_SOURCE"] = data.DATA_SOURCE;
                    dr["UNIVERSITY_KEY"] = data.UNIVERSITY_KEY;
                    dr["LEVEL"] = student.LEVEL;
                    dr["DNS"] = student.DNS;
                    dr["SYSTEM_ID"] = student.SYSTEM_ID;
                    dr["EX_FRESHMAN"] = student.EX_FRESHMAN;
                    dr["CURRENT_SOPHOMORE"] = student.CURRENT_SOPHOMORE;
                    dr["EX_RETENTION_RATE"] = student.EX_RETENTION_RATE;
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
            //Agent_Conn.ActiveucClient.SQLExec(lstsql.ToArray(), out Error);
            Agent_Conn.ActiveucClient.ExecuteSqlBulkInsert(insertDataTable);
        }

        public DataTable Data()
        {
            DataTable obj = new DataTable();
            DataColumn dc = obj.Columns.Add("RPT_SEQ", typeof(int));
            dc.AutoIncrement = true;
            obj.Columns.Add("STUDENT_RETENTION_RATE_KEY");
            obj.Columns.Add("STUDENT_RETENTION_RATE_SERIAL_KEY", typeof(int));
            obj.Columns.Add("RPT_MST_KEY");
            obj.Columns.Add("DATA_SOURCE");
            obj.Columns.Add("UNIVERSITY_KEY");
            obj.Columns.Add("DNS");
            obj.Columns.Add("LEVEL");
            obj.Columns.Add("SYSTEM_ID");
            obj.Columns.Add("EX_FRESHMAN", typeof(int));
            obj.Columns.Add("CURRENT_SOPHOMORE", typeof(int));
            obj.Columns.Add("EX_RETENTION_RATE", typeof(decimal));
            obj.Columns.Add("HAVE_DATA");
            obj.Columns.Add("ACTIVE");
            obj.Columns.Add("TRX_DATE");
            obj.Columns.Add("TRX_USER_KEY");
            obj.Columns.Add("TRX_USER_SERIAL_KEY", typeof(int));
            return obj;
        }
    }
}