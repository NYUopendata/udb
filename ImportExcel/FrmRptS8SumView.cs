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

namespace ImportExcel
{
    public partial class FrmRptS8SumView : BaseForm, ImportAction
    {
        public string strYear = string.Empty;
        public string strSemester = string.Empty;
        public string strStatus = string.Empty;
        public string UniName = string.Empty;
        public string TempUniName = string.Empty;
        public Dictionary<string, string> DynamicArgList;
        private XSSFWorkbook workbook;
        private ISheet ISheet;

        public FrmRptS8SumView()
        {
            InitializeComponent();
        }

        public FrmRptS8SumView(string strGet)
        {
            InitializeComponent();
            this.strAuto = strGet;
        }

        private void FrmRptS8SumView_Load(object sender, EventArgs e)
        {
        }

        public bool ProcessSummary()
        {
            //string SQL = string.Format("SELECT * FROM STUDENT8_VIEW WHERE ACTIVE='N' AND UTYPE in ('Reg','Rel','Air')");
            string SQL = string.Format("SELECT * FROM STUDENT8_VIEW  WHERE ACTIVE='N'  AND UTYPE ='Tech'");
            DataTable Targetdt = Agent_Conn.ActiveucClient.GetDataReader(SQL, "");
            List<string> lstsql = new List<string>();
            foreach (DataRow dr in Targetdt.Rows)
            {
                try
                {
                    string key = Agent_Conn.ActiveucClient.GetHexKey(Agent_Conn.ActiveucClient.GetSysKey("SEQ_RPT"));
                    string Sql = string.Format(@"INSERT INTO SYS_RPT_S8_SUM_VIEW
(S8_SUM_VIEW_KEY,
YEAR,
SEMESTER,
UNIVERSITY_ID,
UKIND,
UTYPE,
DISCIPLINE_ID,
CLASS_ID,
DEPARTMENT_ID,
DEP_DET_TYPE,
HEIP_EDU_SYSTEM,
HEIP_EDU_SYSTEM_NAME,
NATION,
DEGREE,
D_1_COUNT,
D_2_COUNT,
D_3_COUNT,
D_4_COUNT,
D_5_COUNT,
D_6_COUNT,
D_7_COUNT,
D_8_COUNT,
D_9_COUNT,
D_10_COUNT,
D_11_COUNT,
D_12_COUNT,
D_13_COUNT,
D_14_COUNT,
D_15_COUNT,
D_16_COUNT,
D_17_COUNT,
D_18_COUNT,
D_19_COUNT,
D_20_COUNT,
D_21_COUNT,
D_22_COUNT,
ACTIVE
)
VALUES
('{0}','{1}','{2}','{3}','{4}','{5}','{6}','{7}','{8}','{9}'
,'{10}','{11}','{12}','{13}','{14}','{15}','{16}','{17}','{18}','{19}'
,'{20}','{21}','{22}','{23}','{24}','{25}','{26}','{27}','{28}','{29}','{30}','{31}','{32}','{33}','{34}','{35}','{36}')"
                        , key, dr["YEAR"].ToString()
                        , dr["SEMESTER"].ToString(), dr["UNIVERSITY_ID"].ToString()
                        , dr["UKIND"].ToString(), dr["UTYPE"].ToString()
                        , dr["DID"].ToString(), dr["DID1"].ToString(), dr["DEPARTMENT_ID"].ToString()
                        , dr["DEP_DET_TYPE"].ToString(), dr["HEIP_EDU_SYSTEM"].ToString()
                        , dr["HEIP_EDU_SYSTEM_NAME"].ToString(), dr["NATION"].ToString()
                        , dr["DEGREE1"].ToString()
                         , dr["D_1_COUNT"].ToString(), dr["D_2_COUNT"].ToString()
                          , dr["D_3_COUNT"].ToString(), dr["D_4_COUNT"].ToString()
                           , dr["D_5_COUNT"].ToString(), dr["D_6_COUNT"].ToString()
                           , dr["D_7_COUNT"].ToString(), dr["D_8_COUNT"].ToString()
                           , dr["D_9_COUNT"].ToString().Replace("'", "''"), dr["D_10_COUNT"].ToString()
                           , dr["D_11_COUNT"].ToString(), dr["D_12_COUNT"].ToString()
                           , dr["D_13_COUNT"].ToString(), dr["D_14_COUNT"].ToString()
                           , dr["D_15_COUNT"].ToString(), dr["D_16_COUNT"].ToString()
                           , dr["D_17_COUNT"].ToString(), dr["D_18_COUNT"].ToString()
                           , dr["D_19_COUNT"].ToString(), dr["D_20_COUNT"].ToString()
                           , dr["D_21_COUNT"].ToString(), dr["D_22_COUNT"].ToString(), dr["ACTIVE"].ToString());
                    lstsql.Add(Sql);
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
            obj.Columns.Add("S8_SUM_VIEW_KEY");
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
            obj.Columns.Add("DEGREE"); ;
            obj.Columns.Add("D_1_COUNT");
            obj.Columns.Add("D_2_COUNT");
            obj.Columns.Add("D_3_COUNT");
            obj.Columns.Add("D_4_COUNT");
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
            return obj;
        }
    }
}