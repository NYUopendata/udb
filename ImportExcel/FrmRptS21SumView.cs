using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using NPOI.XSSF.UserModel;
using System.Collections;
using NPOI.SS.UserModel;
using IP_Web.DataAccess.IP;

namespace ImportExcel
{
    public partial class FrmRptS21SumView : BaseForm, ImportAction
    {
        public string strYear = string.Empty;
        public string strSemester = string.Empty;
        public string strStatus = string.Empty;
        public string UniName = string.Empty;
        public string TempUniName = string.Empty;
        public Dictionary<string, string> DynamicArgList;
        XSSFWorkbook workbook;
        ISheet ISheet;
        public FrmRptS21SumView()
        {
            InitializeComponent();
        }
        public FrmRptS21SumView(string strGet)
        {
            InitializeComponent();
            this.strAuto = strGet;
        }
        private void FrmRptS21SumView_Load(object sender, EventArgs e)
        {

        }

        public bool ProcessSummary()
        {
            string SQL = string.Format("SELECT * FROM SYS_RPT_GRADUATE_STAT_VIEW --WHERE ACTIVE='N' ");
            DataTable Targetdt = Agent_Conn.ActiveucClient.GetDataReader(SQL, "");
            string InsertSql = string.Format(@"SELECT RPT_KEY,RPT_SERIAL_KEY,YEAR,SEMESTER
, UKIND, UNIVERSITY_KIND, UTYPE, UNIVERSITY_TYPE
, UNIVERSITY_ID, UNIVERSITY_NAME, DISCIPLINE_ID, CLASS_ID, DEPARTMENT_ID
, DEPARTMENT_NAME, SYSTEM_ID, SYSTEM_NAME, SYSTEM_SORTING_CODE
, TOTAL_MALE, TOTAL_FEMALE, TOTAL
, ABORIGINAL_MALE, ABORIGINAL_FEMALE, ABORIGINAL_TOTAL
, OVERSEAS_MALE, OVERSEAS_FEMALE, OVERSEAS_TOTAL
, FOREIGN_MALE, FOREIGN_FEMALE, FOREIGN_TOTAL
, CHINA_MALE, CHINA_FEMALE, CHINA_TOTAL
, ACTIVE, TRX_DATE, TRX_USER_KEY, TRX_USER_SERIAL_KEY FROM SYS_RPT_GRADUATE_STAT");
            DataTable Insertdt = Agent_Conn.ActiveucClient.GetDataReader(InsertSql, "");
            List<string> InsertColumns = new List<string>();
            List<string> InsertValues = new List<string>();
            int i = 0;
            foreach (DataColumn Col in Insertdt.Columns)
            {
                InsertColumns.Add(Col.Caption);
                InsertValues.Add("'{" + i + "}'");
                i++;
            }

            List<string> lstsql = new List<string>();
            string[] key = IPEntities.GetsysKey("SEQ_RPT", Targetdt.Rows.Count);
            int j = 0;
            foreach (DataRow dr in Targetdt.Rows)
            {
                try
                {
                    //string key = Agent_Conn.ActiveucClient.GetHexKey(Agent_Conn.ActiveucClient.GetSysKey("SEQ_RPT"));
                    string Sql = string.Format(@"INSERT INTO SYS_RPT_GRADUATE_STAT({0})VALUES({1})"
                        , string.Join(",", InsertColumns.ToArray())
                        , string.Join(",", InsertValues.ToArray()));
                    ArrayList Values = new ArrayList();
                    Values.Add(key[j]);
                    j++;
                    Values.Add(1);
                    foreach (object obj in dr.ItemArray)
                    {
                        Values.Add(obj.ToString().Replace("'", "''"));
                    }
                    Values.Add(DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss"));
                    Values.Add("auto");
                    Values.Add(1);
                    string ExecSql = string.Format(Sql, Values.ToArray());
                    lstsql.Add(ExecSql);
                }
                catch (Exception ex)
                {
                }
            }
            string Error = string.Empty;
            Agent_Conn.ActiveucClient.SQLExec(lstsql.ToArray(), out Error);
            return true;
        }

        public bool StudentImport(ISheet ISheet, ref DataTable dt)
        {
            throw new NotImplementedException();
        }

        public void SqlExecute(DataTable data)
        {
            throw new NotImplementedException();
        }

        public DataTable Data()
        {
            throw new NotImplementedException();
        }
    }
}
