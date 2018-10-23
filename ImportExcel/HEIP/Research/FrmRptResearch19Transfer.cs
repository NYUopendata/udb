using IP_Web.DataAccess.IP;
using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ImportExcel.HEIP.Research
{
    public partial class FrmRptResearch19Transfer : BaseForm, ImportAction
    {
        public string strYear = string.Empty;
        public string strSemester = string.Empty;
        public string strStatus = string.Empty;
        public string UniName = string.Empty;
        public string TempUniName = string.Empty;
        public Dictionary<string, string> DynamicArgList;
        XSSFWorkbook workbook;
        ISheet ISheet;

        public FrmRptResearch19Transfer()
        {
            InitializeComponent();
        }

        public FrmRptResearch19Transfer(string strGet)
        {
            InitializeComponent();
            this.strAuto = strGet;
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

        public bool ProcessSummary()
        {
            string SQL = string.Format(@"
	SELECT DISTINCT NAME,UNICODE,RPT_MST_KEY,UNIVERSITY_KEY,UNIT_NAME,UNIT_B_DATE,UNIT_E_DATE
	FROM SYS_RPT_RESEARCH19 WHERE ACTIVE='Y' AND YN_UNIT='Y'
");
            DataTable Targetdt = Agent_Conn.ActiveucClient.GetDataReader(SQL, "");
            List<string> lstsql = new List<string>();
            string[] key = IPEntities.GetsysKey("SEQ_RPT", Targetdt.Rows.Count);
    
            int i = 0;
            foreach (DataRow dr in Targetdt.Rows)
            {

                //   RPT_KEY,
                //   RPT_SERIAL_KEY 
                //RPT_MST_KEY 
                // NAME
                // UNICODE
                //   UNIVERSITY_KEY 
                //   UNIT_NAME 
                //UNIT_B_DATE 
                //UNIT_E_DATE
                //ACTIVE 
                //   TRX_DATE 
                //   TRX_USER_KEY 
                //   TRX_USER_SERIAL_KEY  
                try
                {
                    string Sql = string.Format(@"INSERT INTO SYS_RPT_RESEARCH19_DET
(
                RPT_KEY
                ,RPT_SERIAL_KEY
                ,RPT_MST_KEY
                ,NAME
                ,UNICODE
                ,UNIVERSITY_KEY
                ,UNIT_NAME
                ,UNIT_B_DATE
                ,UNIT_E_DATE
                ,ACTIVE
                ,TRX_DATE
                ,TRX_USER_KEY
                ,TRX_USER_SERIAL_KEY
)
VALUES
('{0}','{1}','{2}','{3}','{4}','{5}','{6}','{7}','{8}','{9}'
,'{10}','{11}','{12}')"
                        , key[i].Replace('[', ' ').Replace(']', ' ').Trim(), 1
                        , dr["RPT_MST_KEY"].ToString(),dr["NAME"].ToString(), dr["UNICODE"].ToString(), dr["UNIVERSITY_KEY"].ToString()
                        , dr["UNIT_NAME"].ToString(), dr["UNIT_B_DATE"].ToString()
                        , dr["UNIT_E_DATE"].ToString()
                        , "Y"
                          , IPEntities.GetSysDateTime(), "Auto"
                           , 1);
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

        public void SqlExecute(DataTable data)
        {
            throw new NotImplementedException();
        }

        public bool StudentImport(ISheet Sheet, ref DataTable dt)
        {
            throw new NotImplementedException();
        }
    }
}
