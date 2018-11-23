using ImportExcel.Interface;
using ImportExcel.OpenDataInputModel;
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
    public partial class FrmStatSystemRegistrationRateStatistics : BaseForm, InputDataAction<STAT_SYSTEM_REGISTRATION_RATE_STATISTICS>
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

        public FrmStatSystemRegistrationRateStatistics()
        {
            InitializeComponent();
        }

        public FrmStatSystemRegistrationRateStatistics(string strGet)
        {
            InitializeComponent();
            this.strAuto = strGet;
        }

        public bool Initial()
        {
            if (FileName.Contains("高教"))
                DataSource = "HEDB";
            if (FileName.Contains("技專"))
                DataSource = "TVEDB";
            if (FileName.Contains("統計處"))
                DataSource = "STAT";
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
            List<STAT_SYSTEM_REGISTRATION_RATE_STATISTICS> requirementList = new List<STAT_SYSTEM_REGISTRATION_RATE_STATISTICS>();
            while (rows.MoveNext())
            {
                //DataRow dr = dt.NewRow();
                IRow row = (IRow)rows.Current;
                if (row.RowNum.Equals(0))
                    continue;
                if (row.Cells.All(d => d.CellType == CellType.Blank)) break;

                #region Cell填值

                STAT_SYSTEM_REGISTRATION_RATE_STATISTICS objRequirement = new STAT_SYSTEM_REGISTRATION_RATE_STATISTICS();
                foreach (ICell cell in row.Cells)
                {
                    if (cell.CellType.Equals(CellType.Blank) && cell.ColumnIndex > row.Cells.Count)
                        break;
                    string cellValue = dataFormatter.FormatCellValue(cell).Trim();
                    string HeaderValue = iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim();
                    if (HeaderValue == "學年度")
                    {
                        objRequirement.YEAR = cellValue.ToString();
                    }
                    if (HeaderValue == "學期")
                    {
                        objRequirement.SEMESTER = cellValue.ToString();
                    }
                    if (HeaderValue.Trim() == "學校代碼")
                    {
                        objRequirement.UNIVERSITY_ID = cellValue.ToString().PadLeft(4, '0');
                        objRequirement.UNIVERSITY_KEY = Public.GetUniversityKey(objRequirement.UNIVERSITY_ID.ToString());
                    }
                    if (HeaderValue.Trim() == "日夜別")
                    {
                        objRequirement.DNS = cellValue.ToString();
                    }
                    if (HeaderValue.Trim() == "等級別")
                    {
                        objRequirement.LEVEL = cellValue.ToString();
                    }
                    if (HeaderValue.Trim() == "系所招生特色說明")
                    {
                        objRequirement.FEATURES = cellValue.ToString();
                    }
                    if (HeaderValue.Trim() == "招生特色說明資訊網")
                    {
                        objRequirement.WEB_SITE = cellValue.ToString();
                    }
                    if (HeaderValue.Trim() == "核定總量招生名額")
                    {
                        objRequirement.NEW_STUDENT_ALLOWED_COUNT = int.Parse(cellValue.ToString());
                    }
                    if (HeaderValue.Trim() == "新生保留入學資格人數")
                    {
                        objRequirement.KEEP_QUALIFICATION_COUNT = int.Parse(cellValue.ToString());
                    }
                    if (HeaderValue.Trim() == "實際註冊人數")
                    {
                        objRequirement.REGISTER_COUNT = int.Parse(cellValue.ToString());
                    }

                    if (HeaderValue.Trim() == "新生註冊率")
                    {
                        objRequirement.REGISTER_PERCENT = Math.Round(decimal.Parse(cellValue.ToString()), 4, MidpointRounding.AwayFromZero);
                    }
                }

                #endregion Cell填值

                requirementList.Add(objRequirement);
            }
            Execute(requirementList);
            return true;
        }

        public string CreateSql(STAT_SYSTEM_REGISTRATION_RATE_STATISTICS obj, string key)
        {
            string ExecuteSql = string.Format(@"INSERT INTO STAT_SYSTEM_REGISTRATION_RATE_STATISTICS
            (
            SYSTEM_REGISTRATION_KEY
            ,SYSTEM_REGISTRATION_SERIAL_KEY
            ,RPT_MST_KEY
            ,DATA_SOURCE
            ,UNIVERSITY_KEY
 ,LEVEL
 ,DNS
 ,FEATURES
 ,WEB_SITE
 ,NEW_STUDENT_ALLOWED_COUNT
,KEEP_QUALIFICATION_COUNT
 ,REGISTER_COUNT
 ,REGISTER_PERCENT
            ,HAVE_DATA
            ,ACTIVE
            ,TRX_DATE
            ,TRX_USER_KEY
            ,TRX_USER_SERIAL_KEY)
            VALUES
            ('{0}','{1}','{2}','{3}'
            ,'{4}',N'{5}','{6}','{7}','{8}'
            ,N'{9}',N'{10}','{11}','{12}','{13}','{14}'
            ,'{15}','{16}','{17}')",
key
, 1
, obj.RPT_MST_KEY
, obj.DATA_SOURCE
, obj.UNIVERSITY_KEY
, obj.LEVEL
, obj.DNS == string.Empty ? "N" : obj.DNS
, obj.FEATURES
, obj.WEB_SITE
, obj.NEW_STUDENT_ALLOWED_COUNT
, obj.KEEP_QUALIFICATION_COUNT
, obj.REGISTER_COUNT
, obj.REGISTER_PERCENT
, 'Y'
, 'N', DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss"), "Robot", 1);
            return ExecuteSql;
        }

        public void Execute(IEnumerable<STAT_SYSTEM_REGISTRATION_RATE_STATISTICS> dataList)
        {
            string Mstkey = Public.GetRptMstKey(dataList.FirstOrDefault().YEAR, dataList.FirstOrDefault().SEMESTER);
            dataList.ToList().ForEach(x => x.RPT_MST_KEY = Mstkey);
            dataList.ToList().ForEach(x => x.DATA_SOURCE = DataSource);
            List<string> lstsql = new List<string>();
            //SysSeq api = new SysSeq();
            //int.Parse(dataList.Select(x => new { Count = x.DetialStudentList.Count() }).SingleOrDefault().ToString());
            string[] key = IPEntities.GetsysKey("SEQ_RPT", dataList.Count());
            int i = 0;
            DataTable insertDataTable = Data();
            foreach (var data in dataList)
            {
                DataRow dr = insertDataTable.NewRow();
                dr["SYSTEM_REGISTRATION_KEY"] = key[i].Trim();
                dr["SYSTEM_REGISTRATION_SERIAL_KEY"] = 1;
                dr["RPT_MST_KEY"] = data.RPT_MST_KEY;
                dr["DATA_SOURCE"] = data.DATA_SOURCE;
                dr["UNIVERSITY_KEY"] = data.UNIVERSITY_KEY;
                dr["LEVEL"] = data.LEVEL;
                dr["DNS"] = data.DNS;
                dr["FEATURES"] = data.FEATURES;
                dr["WEB_SITE"] = data.WEB_SITE;
                dr["NEW_STUDENT_ALLOWED_COUNT"] = data.NEW_STUDENT_ALLOWED_COUNT;
                dr["KEEP_QUALIFICATION_COUNT"] = data.KEEP_QUALIFICATION_COUNT;
                dr["REGISTER_COUNT"] = data.REGISTER_COUNT;
                dr["REGISTER_PERCENT"] = data.REGISTER_PERCENT;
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
            obj.TableName = "STAT_SYSTEM_REGISTRATION_RATE_STATISTICS";
            DataColumn dc = obj.Columns.Add("RPT_SEQ", typeof(int));
            dc.AutoIncrement = true;
            obj.Columns.Add("SYSTEM_REGISTRATION_KEY");
            obj.Columns.Add("SYSTEM_REGISTRATION_SERIAL_KEY", typeof(int));
            obj.Columns.Add("RPT_MST_KEY");
            obj.Columns.Add("DATA_SOURCE");
            obj.Columns.Add("UNIVERSITY_KEY");
            obj.Columns.Add("LEVEL");
            obj.Columns.Add("DNS");
            obj.Columns.Add("FEATURES");
            obj.Columns.Add("WEB_SITE");
            obj.Columns.Add("NEW_STUDENT_ALLOWED_COUNT", typeof(int));
            obj.Columns.Add("KEEP_QUALIFICATION_COUNT", typeof(int));
            obj.Columns.Add("REGISTER_COUNT", typeof(int));
            obj.Columns.Add("REGISTER_PERCENT", typeof(decimal));
            obj.Columns.Add("HAVE_DATA");
            obj.Columns.Add("ACTIVE");
            obj.Columns.Add("TRX_DATE");
            obj.Columns.Add("TRX_USER_KEY");
            obj.Columns.Add("TRX_USER_SERIAL_KEY", typeof(int));
            return obj;
        }
    }
}