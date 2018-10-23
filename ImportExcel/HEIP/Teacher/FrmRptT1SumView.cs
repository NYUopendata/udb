using NPOI.XSSF.UserModel;
using NPOI.SS.UserModel;
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using IP_Web.DataAccess.IP;

namespace ImportExcel
{
    public partial class FrmRptT1SumView : BaseForm, ImportAction
    {
        public string strYear = string.Empty;
        public string strSemester = string.Empty;
        public string strStatus = string.Empty;
        public string UniName = string.Empty;
        public string TempUniName = string.Empty;
        public Dictionary<string, string> DynamicArgList;
        private XSSFWorkbook workbook;
        private ISheet ISheet;

        public FrmRptT1SumView()
        {
            InitializeComponent();
        }

        public FrmRptT1SumView(string strGet)
        {
            InitializeComponent();
            this.strAuto = strGet;
        }

        private void FrmRptT1SumView_Load(object sender, EventArgs e)
        {
        }

        public bool ProcessSummary()
        {
            //            string select = @"SELECT *  FROM SYS_RPT_TEACHER1 T1
            //LEFT JOIN SYS_RPT_MST RM ON T1.RPT_MST_KEY=RM.RPT_MST_KEY
            //LEFT JOIN SYS_B_UNIVERSITY U ON T1.UNIVERSITY_KEY =U.UNIVERSITY_KEY
            //WHERE RM.YEAR =102 AND RM.SEMESTER=2 AND U.UNIVERSITY_TYPE ='Tech'";
            //            DataTable dt = Agent_Conn.ActiveucClient.GetDataReader(select, "");
            //            foreach(DataRow dr in dt.Rows)
            //            {
            //                string[] bir = dr["BIRTH_DATE"].ToString().Split('/');
            //                string update = string.Format(@"UPDATE SYS_RPT_TEACHER1
            //SET BIRTH_DATE='{0}'
            //WHERE
            //RPT_KEY ='{1}'",1900+int.Parse(bir[2].ToString())+"/"+bir[0]+"/"+bir[1],dr["RPT_KEY"].ToString());
            //                string Error = string.Empty;
            //                Agent_Conn.ActiveucClient.SQLExec(update,1, out Error);
            //            }
            string SQL = string.Format("SELECT * FROM TEACHER1_VIEW WHERE ACTIVE='N' ");
            DataTable Targetdt = Agent_Conn.ActiveucClient.GetDataReader(SQL, "");
            string InsertSql = string.Format("SELECT * FROM SYS_RPT_T1_SUM_VIEW WHERE ACTIVE='1'");
            DataTable Insertdt = Agent_Conn.ActiveucClient.GetDataReader(InsertSql, "");
            List<string> InsertColumns = new List<string>();
            List<string> InsertValues = new List<string>();
            int i= 0;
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
                   
                    string Sql = string.Format(@"INSERT INTO SYS_RPT_T1_SUM_VIEW({0})VALUES({1})"
                        , string.Join(",", InsertColumns.ToArray())
                        , string.Join(",", InsertValues.ToArray()));
                    ArrayList Values = new ArrayList();
                    Values.Add(key[j]);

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
            throw new NotImplementedException();
        }
    }
}