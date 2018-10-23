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
using System.Collections;
using HEIP.Web.Api;

namespace ImportExcel
{
    public partial class FrmRptStudentIdentityStatImport : BaseForm, ImportAction
    {
        public string strYear = string.Empty;
        public string strSemester = string.Empty;
        public string strStatus = string.Empty;
        public string UniName = string.Empty;
        public string TempUniName = string.Empty;
        public Dictionary<string, string> DynamicArgList;
        XSSFWorkbook workbook;
        ISheet ISheet;
        public FrmRptStudentIdentityStatImport()
        {
            InitializeComponent();
        }

        public FrmRptStudentIdentityStatImport(string strGet)
        {
            InitializeComponent();
            this.strAuto = strGet;
        }

        public DataTable Data()
        {
            throw new NotImplementedException();
        }

        public bool ProcessSummary()
        {
            return UpdateDepartmentId();
            //string SQL = string.Format(@"SELECT * FROM SYS_B_UNIVERSITY WHERE IS_OLD='N' AND UNIVERSITY_TYPE !='Mil'");
            //DataTable Targetdt = Agent_Conn.ActiveucClient.GetDataReader(SQL, "");
            //string InsertSql = string.Format("SELECT * FROM SYS_RPT_UNIVERSITY_HISTORY WHERE ACTIVE='1'");
            //DataTable Insertdt = Agent_Conn.ActiveucClient.GetDataReader(InsertSql, "");
            //List<string> InsertColumns = new List<string>();
            //List<string> InsertValues = new List<string>();
            //int i = 0;
            //foreach (DataColumn Col in Insertdt.Columns)
            //{
            //    InsertColumns.Add(Col.Caption);
            //    InsertValues.Add("'{" + i + "}'");
            //    i++;
            //}
            //List<string> lstsql = new List<string>();
            //SysSeq api = new SysSeq();
            //string[] key = api.GetSysKey("SEQ_RPT", Targetdt.Rows.Count);
            //int datacount = 0;
            //foreach (DataRow dr in Targetdt.Rows)
            //{
            //    try
            //    {
                    
            //        string Sql = string.Format(@"INSERT INTO SYS_RPT_STUDENT_IDENTITY_STAT({0})VALUES({1})"
            //            , string.Join(",", InsertColumns.ToArray())
            //            , string.Join(",", InsertValues.ToArray()));
            //        ArrayList Values = new ArrayList();
            //        Values.Add(key[datacount].Replace('[', ' ').Replace(']', ' ').Trim());
            //        Values.Add(1);
            //        foreach (object obj in dr.ItemArray)
            //        {
            //            Values.Add(obj.ToString().Replace("'", "''"));
            //        }
            //        Values.Add(DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss"));
            //        Values.Add("auto");
            //        Values.Add(1);
            //        string ExecSql = string.Format(Sql, Values.ToArray());
            //        lstsql.Add(ExecSql);
            //    }
            //    catch (Exception ex)
            //    {
            //    }
            //    datacount++;
            //}
            //string Error = string.Empty;
            //Agent_Conn.ActiveucClient.SQLExec(lstsql.ToArray(), out Error);
            //return true;
        }

        public bool UpdateDepartmentId()
        {
            string SQL = string.Format(@"SELECT DISTINCT  T.UNIVERSITY_KEY,T.ISCED_ID,T.DEPARTMENT_KEY,S.DEPARTMENT_ID  
  FROM SYS_RPT_STUDENT1 T
          INNER JOIN (
          SELECT UNIVERSITY_KEY,DEPARTMENT_KEY,ISCED_ID,DEPARTMENT_ID FROM SYS_RPT_STUDENT1 
          WHERE ACTIVE='N' AND DEPARTMENT_ID NOT IN ('','0')
          GROUP BY UNIVERSITY_KEY,DEPARTMENT_KEY,ISCED_ID,DEPARTMENT_ID
         ) S
      ON T.UNIVERSITY_KEY=S.UNIVERSITY_KEY AND S.DEPARTMENT_KEY=T.DEPARTMENT_KEY AND S.ISCED_ID=T.ISCED_ID AND T.DEPARTMENT_ID='' AND T.ACTIVE='N'");

            string SQL2 = string.Format(

           @"SELECT DISTINCT DEPARTMENT_KEY,ISCED_ID,DEPARTMENT_ID FROM SYS_RPT_STUDENT1 WHERE ACTIVE = 'N' AND DEPARTMENT_ID NOT IN('','0')");
            DataTable Targetdt = Agent_Conn.ActiveucClient.GetDataReader(SQL2, "");
            List<string> lstsql = new List<string>();
            foreach (DataRow dr in Targetdt.Rows)
            {
                string UpdateSql = string.Format(@"UPDATE SYS_RPT_STUDENT1 SET DEPARTMENT_ID='{0}' 
WHERE 
--UNIVERSITY_KEY='{1} AND 
--DEPARTMENT_KEY='{2}' AND
 ISCED_ID='{3}' 
AND ACTIVE='N' 
AND DEPARTMENT_ID=''", dr["DEPARTMENT_ID"], dr["DEPARTMENT_KEY"], dr["DEPARTMENT_KEY"], dr["ISCED_ID"]);
                lstsql.Add(UpdateSql);
               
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
