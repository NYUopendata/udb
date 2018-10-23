using HEIP.Web.Api;
using IP_Web.DataAccess.IP;
using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;

namespace ImportExcel
{
    public partial class FrmT1TeachHourSumView : BaseForm, ImportAction
    {
        public string strYear = string.Empty;
        public string strSemester = string.Empty;
        public string strStatus = string.Empty;
        public string UniName = string.Empty;
        public string TempUniName = string.Empty;
        public Dictionary<string, string> DynamicArgList;
        private XSSFWorkbook workbook;
        private ISheet ISheet;

        public FrmT1TeachHourSumView()
        {
            InitializeComponent();
        }

        public FrmT1TeachHourSumView(string strGet)
        {
            InitializeComponent();
            this.strAuto = strGet;
        }

        private void FrmT1TeachHourSumView_Load(object sender, EventArgs e)
        {
        }

        public bool ProcessSummary()
        {
            string SQL = string.Format(@"select * from [「聘書職級」之教師授課時數明細表] WHERE ACTIVE='N' ");
            DataTable Targetdt = Agent_Conn.ActiveucClient.GetDataReader(SQL, "");
            string InsertSql = string.Format("SELECT * FROM SYS_RPT_T1_TEACH_HOUR_SUM_VIEW WHERE ACTIVE='1'");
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
            SysSeq api = new SysSeq();
            string[] key = IPEntities.GetsysKey("SEQ_RPT", Targetdt.Rows.Count);
            int num = 0;
            foreach (DataRow dr in Targetdt.Rows)
            {
                try
                {
                    //string key = Agent_Conn.ActiveucClient.GetHexKey(Agent_Conn.ActiveucClient.GetSysKey("SEQ_RPT"));
                    string Sql = string.Format(@"INSERT INTO SYS_RPT_T1_TEACH_HOUR_SUM_VIEW({0})VALUES({1})"
                        , string.Join(",", InsertColumns.ToArray())
                        , string.Join(",", InsertValues.ToArray()));
                    ArrayList Values = new ArrayList();
                    Values.Add(key[num].Replace('[', ' ').Replace(']', ' ').Trim());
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
                num++;
            }
            string Error = string.Empty;
            Agent_Conn.ActiveucClient.SQLExec(lstsql.ToArray(), out Error);
            return true;
        }

        public bool StudentImport(ISheet Sheet, ref DataTable dt)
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