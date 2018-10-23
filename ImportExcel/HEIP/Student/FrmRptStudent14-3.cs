using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using NPOI.XSSF.UserModel;
using System.IO;
using NPOI.SS.UserModel;

namespace ImportExcel
{
    public partial class FrmRptStudent14_3 : BaseForm
    {
        public string strYear = string.Empty;
        public string strSemester = string.Empty;
        public string strStatus = string.Empty;
        public Dictionary<string, string> DynamicArgList;
        XSSFWorkbook workbook;
        ISheet ISheet;

        public FrmRptStudent14_3()
        {
            InitializeComponent();
        }

        public FrmRptStudent14_3(string strGet)
        {
            InitializeComponent();
            this.strAuto = strGet;
        }

        private void FrmRptStudent14_1_Load(object sender, EventArgs e)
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

        public DataTable Student14_3()
        {
            DataTable obj = new DataTable();
            obj.Columns.Add("UNIVERSITY_KEY");
            obj.Columns.Add("UNIVERSITY_ID");
            obj.Columns.Add("UNIVERSITY_NAME");
            obj.Columns.Add("DEPARTMENT_KEY");
            obj.Columns.Add("DEPARTMENT_ID");
            obj.Columns.Add("DEPARTMENT_NAME");
            obj.Columns.Add("LEVEL");
            obj.Columns.Add("DNS");
            obj.Columns.Add("STATUS");
            obj.Columns.Add("GENDER");
            obj.Columns.Add("COUNT", typeof(int));
            obj.Columns.Add("ACTIVE");
            return obj;
        }
        public bool ProcessSummary()
        {
            DataTable table = Student14_3();
            string Sql = string.Format(@"SELECT * FROM SYS_RPT_STUDENT4 S4
INNER JOIN SYS_RPT_MST RM ON S4.RPT_MST_KEY=RM.RPT_MST_KEY
WHERE GRADE='G' AND RM.YEAR='{0}' AND RM.SEMESTER='{1}'",this.strYear,this.strSemester);
            DataTable dTsTUDENT4 = Agent_Conn.ActiveucClient.GetDataReader(Sql, "data");
            foreach (DataRow dr in dTsTUDENT4.Rows)
            {
                DataRow[] drold = table.Select(string.Format(@"UNIVERSITY_KEY='{0}' AND DEPARTMENT_ID='{1}' AND
LEVEL='{2}' AND DNS='{3}' AND GENDER='{4}'"
                    , dr["UNIVERSITY_KEY"].ToString(), dr["DEPARTMENT_ID"].ToString(), dr["LEVEL"].ToString()
                    , dr["DNS"].ToString(), dr["GENDER"].ToString()));
                 if (drold.Length > 0)
                     drold[0]["COUNT"] = int.Parse(drold[0]["COUNT"].ToString()) + int.Parse(dr["COUNT"].ToString());
                 else
                 {
                     DataRow drNew = table.NewRow();
                     drNew["UNIVERSITY_KEY"] = dr["UNIVERSITY_KEY"].ToString();
                     drNew["DEPARTMENT_ID"] = dr["DEPARTMENT_ID"].ToString();
                     drNew["DEPARTMENT_NAME"] = dr["DEPARTMENT_NAME"].ToString();
                     drNew["LEVEL"] = dr["LEVEL"].ToString();
                     drNew["DNS"] = dr["DNS"].ToString();
                     drNew["STATUS"] = "Foreign";
                     drNew["GENDER"] = dr["GENDER"].ToString();
                     drNew["COUNT"] = int.Parse(dr["COUNT"].ToString());
                     drNew["ACTIVE"] = dr["ACTIVE"].ToString();
                     table.Rows.Add(drNew);
                 }
                
            }
            SqlExecute(table);
            return true;
        }
        public string UniName = string.Empty;
        public string TempUniName = string.Empty;
        public bool StudentImport(ISheet ISheet, ref DataTable dt)
        {
          
            SqlExecute(dt);
            return true;
        }

        public void SqlExecute(DataTable data)
        {
            string Mstkey = Public.GetRptMstKey((int.Parse(this.strYear)-1).ToString(), this.strSemester);
            List<string> lstsql = new List<string>();
            foreach (DataRow dr in data.Rows)
            {

                string key = Agent_Conn.ActiveucClient.GetHexKey(Agent_Conn.ActiveucClient.GetSysKey("SEQ_RPT"));


                string Sql = string.Format(@"
INSERT INTO SYS_RPT_STUDENT14
(RPT_KEY,RPT_SERIAL_KEY,RPT_MST_KEY
,UNIVERSITY_KEY,DEPARTMENT_ID,DEPARTMENT_NAME
,LEVEL,DNS,STATUS,GENDER,COUNT
,ACTIVE,TRX_DATE,TRX_USER_KEY,TRX_USER_SERIAL_KEY)
VALUES
('{0}','{1}','{2}','{3}','{4}','{5}','{6}','{7}','{8}','{9}','{10}','{11}','{12}','{13}','{14}')"
                    , key, 1, Mstkey, dr["UNIVERSITY_KEY"], dr["DEPARTMENT_ID"], dr["DEPARTMENT_NAME"], dr["LEVEL"]
                    , dr["DNS"], dr["STATUS"], dr["GENDER"], dr["COUNT"]
                    , dr["ACTIVE"], DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss"), "0000001", 1);
                lstsql.Add(Sql);
            }
            string Error = string.Empty;
            Agent_Conn.ActiveucClient.SQLExec(lstsql.ToArray(), out Error);
        }
    }
}
