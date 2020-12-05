using ImportExcel.Interface;
using ImportExcel.OpenDataInputModel;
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
    public partial class FrmStatDepartmentRegistrationRateStatistics : BaseForm, InputDataAction<STAT_DEPARTMENT_REGISTRATION_RATE_STATISTICS>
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

        public FrmStatDepartmentRegistrationRateStatistics()
        {
            InitializeComponent();
        }

        public FrmStatDepartmentRegistrationRateStatistics(string strGet)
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
            List<STAT_DEPARTMENT_REGISTRATION_RATE_STATISTICS> requirementList = new List<STAT_DEPARTMENT_REGISTRATION_RATE_STATISTICS>();
            while (rows.MoveNext())
            {
                //DataRow dr = dt.NewRow();
                IRow row = (IRow)rows.Current;
                if (row.RowNum.Equals(0))
                    continue;
                if (row.Cells.All(d => d.CellType == CellType.Blank)) break;

                #region Cell填值

                STAT_DEPARTMENT_REGISTRATION_RATE_STATISTICS objRequirement = new STAT_DEPARTMENT_REGISTRATION_RATE_STATISTICS();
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
                    if (HeaderValue.Trim() == "科系代碼")
                    {
                        objRequirement.DEPARTMENT_ID = cellValue.ToString();
                    }
                    if (HeaderValue.Trim() == "科系名稱")
                    {
                        objRequirement.DEPARTMENT_NAME = cellValue.ToString();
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
                        objRequirement.FEATURES = cellValue.ToString().HtmlDecodeGenerateCorrectWord().Replace("'","''");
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
                    if (HeaderValue.Trim() == "境外新生實際註冊人數")
                    {
                        objRequirement.FOREIGN_REGISTER_COUNT = int.Parse(cellValue.ToString());
                    }
                    if (HeaderValue.Trim() == "新生註冊率")
                    {
                        //objRequirement.REGISTER_PERCENT = Math.Round(decimal.Parse(cellValue.ToString()), 4, MidpointRounding.AwayFromZero);
                        objRequirement.REGISTER_PERCENT = decimal.Parse(cellValue.ToString());
                    }
                }

                #endregion Cell填值

                requirementList.Add(objRequirement);
            }
            Execute(requirementList);
            return true;
        }

        public string CreateSql(STAT_DEPARTMENT_REGISTRATION_RATE_STATISTICS obj, string key)
        {
            string ExecuteSql = $@"INSERT INTO STAT_DEPARTMENT_REGISTRATION_RATE_STATISTICS
            (
            DEPARTMENT_REGISTRATION_KEY
            ,DEPARTMENT_REGISTRATION_SERIAL_KEY
            ,RPT_MST_KEY
            ,DATA_SOURCE
            ,UNIVERSITY_KEY
            ,DEPARTMENT_ID
 ,DEPARTMENT_NAME
 ,LEVEL
 ,DNS
 ,FEATURES
 ,WEB_SITE
 ,NEW_STUDENT_ALLOWED_COUNT
,KEEP_QUALIFICATION_COUNT
,FOREIGN_REGISTER_COUNT
 ,REGISTER_COUNT
 ,REGISTER_PERCENT
            ,HAVE_DATA
            ,ACTIVE
            ,TRX_DATE
            ,TRX_USER_KEY
            ,TRX_USER_SERIAL_KEY)
            VALUES
            ('{key}','{1}','{obj.RPT_MST_KEY}','{ obj.DATA_SOURCE}'
            ,'{ obj.UNIVERSITY_KEY}',N'{ obj.DEPARTMENT_ID}','{obj.DEPARTMENT_NAME}','{obj.LEVEL}','{(obj.DNS == string.Empty ? "N" : obj.DNS)}'
            ,N'{obj.FEATURES}',N'{obj.WEB_SITE}'
,'{obj.NEW_STUDENT_ALLOWED_COUNT}','{obj.KEEP_QUALIFICATION_COUNT}','{obj.FOREIGN_REGISTER_COUNT}'
,'{ obj.REGISTER_COUNT}','{ obj.REGISTER_PERCENT}'
            ,'{'Y'}','{'N'}','{DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss")}'
            ,'{"Robot"}','{1}')";
            return ExecuteSql;
        } 

        public void Execute(IEnumerable<STAT_DEPARTMENT_REGISTRATION_RATE_STATISTICS> dataList)
        {
            string Mstkey = Public.GetRptMstKey(dataList.FirstOrDefault().YEAR, dataList.FirstOrDefault().SEMESTER);
            dataList.ToList().ForEach(x => x.RPT_MST_KEY = Mstkey);
            dataList.ToList().ForEach(x => x.DATA_SOURCE = DataSource);
            List<string> lstsql = new List<string>();
            //SysSeq api = new SysSeq();
            //int.Parse(dataList.Select(x => new { Count = x.DetialStudentList.Count() }).SingleOrDefault().ToString());
            string[] key = IPEntities.GetsysKey("SEQ_RPT", dataList.Count());
            int i = 0;
            foreach (var data in dataList)
            {
                lstsql.Add(CreateSql(data, key[i].Replace('[', ' ').Replace(']', ' ').Trim()));
                i++;
            }
            string Error = string.Empty;
            Agent_Conn.ActiveucClient.SQLExec(lstsql.ToArray(), out Error);
        }
    }
}