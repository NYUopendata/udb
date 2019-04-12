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
    public partial class FrmRptS10SumView : BaseForm, ImportAction
    {
        public string strYear = string.Empty;
        public string strSemester = string.Empty;
        public string strStatus = string.Empty;
        public string UniName = string.Empty;
        public string TempUniName = string.Empty;
        public Dictionary<string, string> DynamicArgList;
        private XSSFWorkbook workbook;
        private ISheet ISheet;

        public FrmRptS10SumView()
        {
            InitializeComponent();
        }

        public FrmRptS10SumView(string strGet)
        {
            InitializeComponent();
            this.strAuto = strGet;
        }

        private void FrmRptS10SumView_Load(object sender, EventArgs e)
        {
        }

        public bool ProcessSummary()
        {
            //            string SQL = string.Format("SELECT * FROM STUDENT10_VIEW WHERE ACTIVE='N'");
            //            DataTable Targetdt = Agent_Conn.ActiveucClient.GetDataReader(SQL, "");
            //            List<string> lstsql = new List<string>();
            //            foreach (DataRow dr in Targetdt.Rows)
            //            {
            //                try
            //                {
            //                    string key = Agent_Conn.ActiveucClient.GetHexKey(Agent_Conn.ActiveucClient.GetSysKey("SEQ_RPT"));
            //                    string Sql = string.Format(@"INSERT INTO SYS_RPT_S10_SUM_VIEW
            //(S10_SUM_VIEW_KEY,
            //YEAR,
            //SEMESTER,
            //UNIVERSITY_ID,
            //UKIND,
            //UTYPE,
            //DISCIPLINE_ID,
            //CLASS_ID,
            //DEP_DET_TYPE,
            //HEIP_EDU_SYSTEM,
            //HEIP_EDU_SYSTEM_NAME,
            //NATION,
            //DateType,
            //D_1_COUNT,
            //D_2_COUNT,
            //D_3_COUNT,
            //D_5_COUNT,
            //D_6_COUNT,
            //D_7_COUNT,
            //D_8_COUNT,
            //D_9_COUNT,
            //D_10_COUNT,
            //D_11_COUNT,
            //D_12_COUNT,
            //D_13_COUNT,
            //ACTIVE
            //)
            //VALUES
            //('{0}','{1}','{2}','{3}','{4}','{5}','{6}','{7}','{8}','{9}'
            //,'{10}','{11}','{12}','{13}','{14}','{15}','{16}','{17}','{18}','{19}','{20}'
            //,'{20}','{21}','{22}','{23}','{24}','{25}')"
            //                        , key, dr["YEAR"].ToString()
            //                        , dr["SEMESTER"].ToString(), dr["UNIVERSITY_ID"].ToString()
            //                        , dr["UKIND"].ToString(), dr["UTYPE"].ToString()
            //                        , dr["DID"].ToString(), dr["DID1"].ToString()
            //                        , dr["DEP_DET_TYPE"].ToString(), dr["HEIP_EDU_SYSTEM"].ToString()
            //                        , dr["HEIP_EDU_SYSTEM_NAME"].ToString(), dr["NATION"].ToString()
            //                        , dr["DateType"].ToString()
            //                         , dr["D_1_COUNT"].ToString(), dr["D_2_COUNT"].ToString()
            //                          , dr["D_3_COUNT"].ToString()
            //                           , dr["D_5_COUNT"].ToString(), dr["D_6_COUNT"].ToString()
            //                           , dr["D_7_COUNT"].ToString(), dr["D_8_COUNT"].ToString().Replace("'", "''")
            //                           , dr["D_9_COUNT"].ToString().Replace("'", "''"), dr["D_10_COUNT"].ToString()
            //                           , dr["D_11_COUNT"].ToString(), dr["D_12_COUNT"].ToString()
            //                           , dr["D_13_COUNT"].ToString(), dr["ACTIVE"].ToString());
            //                    lstsql.Add(Sql);
            //                }
            //                catch (Exception ex)
            //                {
            //                }

            //            }
            //            string Error = string.Empty;
            //            Agent_Conn.ActiveucClient.SQLExec(lstsql.ToArray(), out Error);
            //            return true;
            //string SQL = string.Format("SELECT * FROM STUDENT10_VIEW WHERE ACTIVE='N' AND UTYPE in ('Reg','Rel','Air')");
            string SQL = string.Format("SELECT * FROM STUDENT10_VIEW  WHERE ACTIVE='N'  ");
            DataTable Targetdt = Agent_Conn.ActiveucClient.GetDataReader(SQL, "");
            string InsertSql = string.Format("SELECT * FROM SYS_RPT_S10_SUM_VIEW WHERE ACTIVE='1'");
            DataTable Insertdt = Agent_Conn.ActiveucClient.GetDataReader(InsertSql, "");
            List<string> InsertColumns = new List<string>();
            List<string> InsertValues = new List<string>();
            int i = 0;
            foreach (DataColumn Col in Insertdt.Columns)
            {
                InsertColumns.Add(Col.Caption);
                if (Col.Caption == "D_8_COUNT")
                    InsertValues.Add("N'{" + i + "}'");
                else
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
                    string Sql = string.Format(@"INSERT INTO SYS_RPT_S10_SUM_VIEW({0})VALUES({1})"
                        , string.Join(",", InsertColumns.ToArray())
                        , string.Join(",", InsertValues.ToArray()));
                    ArrayList Values = new ArrayList();
                    Values.Add(key[j]);
                    j++;
                    //Values.AddRange(dr.ItemArray);
                    foreach (object ColValue in dr.ItemArray)
                    {
                        string Value = ColValue.ToString();
                        Values.Add(Value.Replace("'", "''").Trim());
                    }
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
            obj.Columns.Add("S9_SUM_VIEW_KEY");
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
            obj.Columns.Add("NATION");
            obj.Columns.Add("DateType"); ;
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
            obj.Columns.Add("ACTIVE");

            return obj;
        }
    }
}