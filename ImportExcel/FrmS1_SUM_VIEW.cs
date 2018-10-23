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
    public partial class FrmS1_SUM_VIEW : BaseForm, ImportAction
    {
        public string strYear = string.Empty;
        public string strSemester = string.Empty;
        public string strStatus = string.Empty;
        public string UniName = string.Empty;
        public string TempUniName = string.Empty;
        public Dictionary<string, string> DynamicArgList;
        XSSFWorkbook workbook;
        ISheet ISheet;
        public FrmS1_SUM_VIEW()
        {
            InitializeComponent();
        }
        public FrmS1_SUM_VIEW(string strGet)
        {
            InitializeComponent();
            this.strAuto = strGet;
        }
        private void FrmS1_SUM_VIEW_Load(object sender, EventArgs e)
        {
            if (strAuto != "Y") return;
            try
            {

                ProcessSummary();
            }
            catch (Exception ex)
            {
            }
        }

        public bool ProcessSummary()
        {
            //string SQL = string.Format("SELECT * FROM STUDENT1_VIEW  WHERE ACTIVE='N'  AND UTYPE in ('Reg','Rel','Air')");
            string SQL = string.Format("SELECT * FROM STUDENT1_VIEW  WHERE ACTIVE='N'  AND UTYPE ='Tech'");
            DataTable dt = Agent_Conn.ActiveucClient.GetDataReader(SQL,"");
            List<string> lstsql = new List<string>();
            foreach (DataRow dr in dt.Rows)
            {
                try
                {
                    string key = Agent_Conn.ActiveucClient.GetHexKey(Agent_Conn.ActiveucClient.GetSysKey("SEQ_RPT"));
                    string Sql = string.Format(@"INSERT INTO SYS_RPT_S1_SUM_VIEW
(S1_SUM_VIEW_KEY,
YEAR,
SEMESTER,
UNIVERSITY_ID,
UKIND,
UTYPE,
DISCIPLINE_ID,
CLASS_ID,
DEPARTMENT_ID,
GRADE,
DEP_DET_TYPE,
HEIP_EDU_SYSTEM,
HEIP_EDU_SYSTEM_NAME,
D_1_COUNT,
D_2_COUNT,
D_3_COUNT,
D_4_COUNT,
D_5_COUNT,
D_6_COUNT,
D_8_COUNT,
D_9_COUNT,
D_10_COUNT,
ACTIVE
)
VALUES
('{0}','{1}','{2}','{3}','{4}','{5}','{6}','{7}','{8}','{9}','{10}','{11}','{12}','{13}','{14}','{15}','{16}','{17}','{18}','{19}','{20}','{21}','{22}')"
                        , key, dr["YEAR"].ToString()
                        , dr["SEMESTER"].ToString(), dr["UNIVERSITY_ID"].ToString()
                        , dr["UKIND"].ToString(), dr["UTYPE"].ToString()
                        , dr["DID"].ToString(), dr["DID1"].ToString(), dr["DEPARTMENT_ID"].ToString()
                        , dr["GRADE"].ToString(), dr["DEP_DET_TYPE"].ToString()
                        , dr["HEIP_EDU_SYSTEM"].ToString(), dr["HEIP_EDU_SYSTEM_NAME"].ToString()
                         , dr["D_1_COUNT"].ToString(), dr["D_2_COUNT"].ToString()
                          , dr["D_3_COUNT"].ToString(), dr["D_4_COUNT"].ToString()
                           , dr["D_5_COUNT"].ToString(), dr["D_6_COUNT"].ToString()
                           , dr["D_8_COUNT"].ToString(), dr["D_9_COUNT"].ToString()
                           , dr["D_10_COUNT"].ToString(),'N');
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
            obj.Columns.Add("S1_SUM_VIEW_KEY");
            obj.Columns.Add("YEAR");
            obj.Columns.Add("SEMESTER");
            obj.Columns.Add("UNIVERSITY_ID");
            obj.Columns.Add("UKIND");
            obj.Columns.Add("UTYPE");
            obj.Columns.Add("DISCIPLINE_ID");
            obj.Columns.Add("CLASS_ID");
            obj.Columns.Add("GRADE");
            obj.Columns.Add("DEP_DET_TYPE");
            obj.Columns.Add("HEIP_EDU_SYSTEM");
            obj.Columns.Add("HEIP_EDU_SYSTEM_NAME");
            obj.Columns.Add("D_1_COUNT");
            obj.Columns.Add("D_2_COUNT");
            obj.Columns.Add("D_3_COUNT");
            obj.Columns.Add("D_4_COUNT");
            obj.Columns.Add("D_5_COUNT");
            obj.Columns.Add("D_6_COUNT");
            obj.Columns.Add("D_8_COUNT");
            obj.Columns.Add("D_9_COUNT");
            obj.Columns.Add("D_10_COUNT");
            return obj;
        }
    }
}
