using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using NPOI.XSSF.UserModel;
using NPOI.SS.UserModel;
using System.Collections;
using IP_Web.DataAccess.IP;

namespace ImportExcel
{
    public partial class FrmRptForeignStudentStatView :BaseForm, ImportAction
    {
        public string strYear = string.Empty;
        public string strSemester = string.Empty;
        public string strStatus = string.Empty;
        public string UniName = string.Empty;
        public string TempUniName = string.Empty;
        public Dictionary<string, string> DynamicArgList;
        XSSFWorkbook workbook;
        ISheet ISheet;
        public FrmRptForeignStudentStatView()
        {
            InitializeComponent();
        }
        public FrmRptForeignStudentStatView(string strGet)
        {
            InitializeComponent();
            this.strAuto = strGet;
        }
        private void FrmRptS7SumView_Load(object sender, EventArgs e)
        {

        }

        public bool ProcessSummary()
        {
            string SQL = string.Format("SELECT * FROM SYS_RPT_FOREIGN_STUDENT_STAT_VIEW WHERE ACTIVE='N'");
            DataTable Targetdt = Agent_Conn.ActiveucClient.GetDataReader(SQL, "");
            string InsertSql = string.Format("SELECT * FROM SYS_RPT_FOREIGN_STUDENT_STAT WHERE ACTIVE='1'");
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
                    string Sql = string.Format(@"INSERT INTO SYS_RPT_FOREIGN_STUDENT_STAT({0})VALUES({1})"
                        , string.Join(",", InsertColumns.ToArray())
                        , string.Join(",", InsertValues.ToArray()));
                    ArrayList Values = new ArrayList();
                    Values.Add(key[j]);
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
                    j++;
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
            DataTable obj = new DataTable();
            obj.Columns.Add("S7_SUM_VIEW_KEY");
            obj.Columns.Add("YEAR");
            obj.Columns.Add("SEMESTER");
            obj.Columns.Add("UNIVERSITY_ID");
            obj.Columns.Add("UKIND");
            obj.Columns.Add("UTYPE");
            obj.Columns.Add("DISCIPLINE_ID");
            obj.Columns.Add("CLASS_ID");
            obj.Columns.Add("GRADE");
            obj.Columns.Add("STATIC_LV");
            obj.Columns.Add("DEP_DET_TYPE");
            obj.Columns.Add("FILTER");
            obj.Columns.Add("NATION");;
            obj.Columns.Add("D_1_COUNT");
            obj.Columns.Add("D_2_COUNT");
            obj.Columns.Add("D_3_COUNT");
            obj.Columns.Add("D_5_COUNT");
            obj.Columns.Add("D_6_COUNT");
            obj.Columns.Add("D_7_COUNT");
            obj.Columns.Add("D_8_COUNT");
            obj.Columns.Add("D_9_COUNT");
            obj.Columns.Add("D_10_COUNT");
            obj.Columns.Add("D_11_COUNT");
            obj.Columns.Add("D_12_COUNT");
            obj.Columns.Add("D_13_COUNT");
            obj.Columns.Add("D_14_COUNT");
            obj.Columns.Add("D_15_COUNT");
            obj.Columns.Add("D_16_COUNT");
            obj.Columns.Add("D_17_COUNT");
            obj.Columns.Add("D_18_COUNT");
            obj.Columns.Add("ACTIVE");
            return obj;
        }
    }
}
