using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;
using HEIP.Web.Api;

namespace ImportExcel
{
    public partial class FrmRptResearchImport : BaseForm, ImportAction
    {
        public string strYear = string.Empty;
        public string strSemester = string.Empty;
        public string strStatus = string.Empty;
        public string UniName = string.Empty;
        public string TempUniName = string.Empty;
        public Dictionary<string, string> DynamicArgList;
        XSSFWorkbook workbook;
        ISheet ISheet;

        public FrmRptResearchImport()
        {
            InitializeComponent();
        }

        public FrmRptResearchImport(string strGet)
        {
            InitializeComponent();
            this.strAuto = strGet;
        }

        private void FrmRptResearchImport_Load(object sender, EventArgs e)
        {

        }

        public bool ProcessSummary()
        {
            string SQL = string.Format(@"
SELECT RPT_KEY,RPT_SERIAL_KEY,RPT_MST_KEY
, UNIVERSITY_KEY
, 'ROC' AS INVESTIGATE
, 'TOTAL' AS TYPE
, T_COUNT AS COUNT
, ACTIVE
, TRX_DATE
, TRX_USER_KEY
, TRX_USER_SERIAL_KEY
FROM SYS_RPT_RESEARCH9
UNION
SELECT RPT_KEY, RPT_SERIAL_KEY, RPT_MST_KEY
, UNIVERSITY_KEY
, 'US' AS INVESTIGATE
, 'TOTAL' AS TYPE
, A_COUNT AS COUNT
, ACTIVE
, TRX_DATE
, TRX_USER_KEY
, TRX_USER_SERIAL_KEY
FROM SYS_RPT_RESEARCH9
UNION
SELECT RPT_KEY, RPT_SERIAL_KEY, RPT_MST_KEY
, UNIVERSITY_KEY
, 'OTHER' AS INVESTIGATE
, 'TOTAL' AS TYPE
, O_COUNT AS COUNT
, ACTIVE
, TRX_DATE
, TRX_USER_KEY
, TRX_USER_SERIAL_KEY
FROM SYS_RPT_RESEARCH9
UNION
SELECT RPT_KEY, RPT_SERIAL_KEY, RPT_MST_KEY
, UNIVERSITY_KEY
, 'AUTHORISED' AS INVESTIGATE
, 'TOTAL' AS TYPE
, TOTAL AS COUNT
, ACTIVE
, TRX_DATE
, TRX_USER_KEY
, TRX_USER_SERIAL_KEY
FROM SYS_RPT_RESEARCH9");
            DataTable Targetdt = Agent_Conn.ActiveucClient.GetDataReader(SQL, "");
            List<string> lstsql = new List<string>();
            SysSeq api = new SysSeq();
            string[] key = api.GetSysKey("SEQ_RPT", Targetdt.Rows.Count);
            int i = 0;
            foreach (DataRow dr in Targetdt.Rows)
            {
                //RPT_KEY
                //RPT_SERIAL_KEY
                //RPT_MST_KEY
                //UNIVERSITY_KEY
                //INVESTIGATE
                //TYPE
                //COUNT
                //ACTIVE
                //TRX_DATE
                //TRX_USER_KEY
                //TRX_USER_SERIAL_KEY



                try
                {
                    //string key = Agent_Conn.ActiveucClient.GetHexKey(Agent_Conn.ActiveucClient.GetSysKey("SEQ_RPT"));
                    string Sql = string.Format(@"INSERT INTO SYS_RPT_RESEARCH_AUTHORIZATION
(
                RPT_KEY
                ,RPT_SERIAL_KEY
                ,RPT_MST_KEY
                ,UNIVERSITY_KEY
                ,INVESTIGATE
                ,TYPE
                ,COUNT
                ,ACTIVE
                ,TRX_DATE
                ,TRX_USER_KEY
                ,TRX_USER_SERIAL_KEY
)
VALUES
('{0}','{1}','{2}','{3}','{4}','{5}','{6}','{7}','{8}','{9}'
,'{10}')"
                        , key[i].Replace('[', ' ').Replace(']', ' ').Trim(), dr["RPT_SERIAL_KEY"].ToString()
                        , dr["RPT_MST_KEY"].ToString(), dr["UNIVERSITY_KEY"].ToString()
                        , dr["INVESTIGATE"].ToString(), dr["TYPE"].ToString()
                        , dr["COUNT"].ToString()
                        , dr["ACTIVE"].ToString()
                          , dr["TRX_DATE"].ToString(), dr["TRX_USER_KEY"].ToString()
                           , dr["TRX_USER_SERIAL_KEY"].ToString());
                    lstsql.Add(Sql);
                    i++;
                }
                catch (Exception ex)
                {
                }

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
            DataTable obj = new DataTable();
            obj.Columns.Add("RPT_MST_KEY");
            obj.Columns.Add("UNIVERSITY_KEY");
            obj.Columns.Add("DEPARTMENT_ID");
            obj.Columns.Add("DEPARTMENT_NAME");
            obj.Columns.Add("DIRECTOR_TYPE");
            obj.Columns.Add("DIRECTOR");
            obj.Columns.Add("PROJECT_ID");
            obj.Columns.Add("PROJECT_NAME");
            obj.Columns.Add("SPONSOR");
            obj.Columns.Add("DOLLAR");
            return obj;
        }
    }
}
