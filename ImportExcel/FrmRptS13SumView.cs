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
    public partial class FrmRptS13SumView : BaseForm, ImportAction
    {
        public string strYear = string.Empty;
        public string strSemester = string.Empty;
        public string strStatus = string.Empty;
        public string UniName = string.Empty;
        public string TempUniName = string.Empty;
        public Dictionary<string, string> DynamicArgList;
        private XSSFWorkbook workbook;
        private ISheet ISheet;

        public FrmRptS13SumView()
        {
            InitializeComponent();
        }

        public FrmRptS13SumView(string strGet)
        {
            InitializeComponent();
            this.strAuto = strGet;
        }

        private void FrmRptS13SumView_Load(object sender, EventArgs e)
        {
        }

        public bool ProcessSummary()
        {
            //string SQL = string.Format("SELECT * FROM STUDENT13_VIEW --WHERE ACTIVE='N' ");
            string SQL = string.Format("SELECT * FROM STUDENT13_VIEW  WHERE ACTIVE='N'  ");
            DataTable Targetdt = Agent_Conn.ActiveucClient.GetDataReader(SQL, "");
            string InsertSql = string.Format("SELECT * FROM HEIP_SIRD_DROP_OUT_OF_FACTOR_REPORT_VIEW WHERE ACTIVE='1'");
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
            string[] key = IPEntities.GetsysKey("SEQ_RPT", Targetdt.Rows.Count);
            int j = 0;
            List<string> lstsql = new List<string>();
            foreach (DataRow dr in Targetdt.Rows)
            {
                try
                {
                    //string key = Agent_Conn.ActiveucClient.GetHexKey(Agent_Conn.ActiveucClient.GetSysKey("SEQ_RPT"));
                    string Sql = string.Format(@"INSERT INTO HEIP_SIRD_DROP_OUT_OF_FACTOR_REPORT_VIEW({0})VALUES({1})"
                        , string.Join(",", InsertColumns.ToArray())
                        , string.Join(",", InsertValues.ToArray()));
                    ArrayList Values = new ArrayList();
                    Values.Add(key[j]);
                    Values.AddRange(dr.ItemArray);
                    Values.Add(DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss"));
                    Values.Add("auto");
                    Values.Add(1);
                    j++;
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
            DataTable obj = new DataTable();
            obj.Columns.Add("S13_SUM_VIEW_KEY");
            obj.Columns.Add("YEAR");
            obj.Columns.Add("SEMESTER");
            obj.Columns.Add("UNIVERSITY_ID");
            obj.Columns.Add("UKIND");
            obj.Columns.Add("UTYPE");
            obj.Columns.Add("DISCIPLINE_ID");
            obj.Columns.Add("CLASS_ID");
            obj.Columns.Add("DEP_DET_TYPE");
            obj.Columns.Add("HEIP_EDU_SYSTEM");
            obj.Columns.Add("HEIP_EDU_SYSTEM_NAME");
            obj.Columns.Add("GENDER");
            obj.Columns.Add("ISRACE");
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
            obj.Columns.Add("D_19_COUNT");
            obj.Columns.Add("D_20_COUNT");
            obj.Columns.Add("D_21_COUNT");
            obj.Columns.Add("D_22_COUNT");
            obj.Columns.Add("D_23_COUNT");
            obj.Columns.Add("D_24_COUNT");
            obj.Columns.Add("D_25_COUNT");
            obj.Columns.Add("D_26_COUNT");
            obj.Columns.Add("D_27_COUNT");
            obj.Columns.Add("D_28_COUNT");
            obj.Columns.Add("D_29_COUNT");
            obj.Columns.Add("ACTIVE");
            return obj;
        }
    }
}