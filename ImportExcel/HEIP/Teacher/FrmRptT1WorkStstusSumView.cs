using NPOI.XSSF.UserModel;
using NPOI.SS.UserModel;
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using IP_Web.DataAccess.IP;

namespace ImportExcel
{
    public partial class FrmRptT1WorkStstusSumView : BaseForm, ImportAction
    {
        public string strYear = string.Empty;
        public string strSemester = string.Empty;
        public string strStatus = string.Empty;
        public string UniName = string.Empty;
        public string TempUniName = string.Empty;
        public Dictionary<string, string> DynamicArgList;
        private XSSFWorkbook workbook;
        private ISheet ISheet;

        public FrmRptT1WorkStstusSumView()
        {
            InitializeComponent();
        }

        public FrmRptT1WorkStstusSumView(string strGet)
        {
            InitializeComponent();
            this.strAuto = strGet;
        }

        private void FrmRptT1WorkStstusSumView_Load(object sender, EventArgs e)
        {
        }

        public bool ProcessSummary()
        {
            string SQL = string.Format("SELECT * FROM [「聘書職級」之專任講師以上教師任職狀態統計表] WHERE ACTIVE='N' ");
            DataTable Targetdt = Agent_Conn.ActiveucClient.GetDataReader(SQL, "");
            string InsertSql = string.Format("SELECT * FROM SYS_RPT_WORK_STATUS_SUM WHERE ACTIVE='1'");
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
                    string Sql = string.Format(@"INSERT INTO SYS_RPT_WORK_STATUS_SUM({0})VALUES({1})"
                        , string.Join(",", InsertColumns.ToArray())
                        , string.Join(",", InsertValues.ToArray()));
                    ArrayList Values = new ArrayList();
                    Values.Add(key[j]);
                    j++;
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

        public bool StudentImport(NPOI.SS.UserModel.ISheet Sheet, ref DataTable dt)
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