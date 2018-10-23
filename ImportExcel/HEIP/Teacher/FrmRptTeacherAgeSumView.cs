using NPOI.XSSF.UserModel;
using NPOI.SS.UserModel;
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using IP_Web.DataAccess.IP;

namespace ImportExcel
{
    public partial class FrmRptTeacherAgeSumView : BaseForm, ImportAction
    {
        public string strYear = string.Empty;
        public string strSemester = string.Empty;
        public string strStatus = string.Empty;
        public string UniName = string.Empty;
        public string TempUniName = string.Empty;
        public Dictionary<string, string> DynamicArgList;
        private XSSFWorkbook workbook;
        private ISheet ISheet;

        public FrmRptTeacherAgeSumView()
        {
            InitializeComponent();
        }

        public FrmRptTeacherAgeSumView(string strGet)
        {
            InitializeComponent();
            this.strAuto = strGet;
        }

        private void FrmRptTeacherAgeSumView_Load(object sender, EventArgs e)
        {
        }

        public bool ProcessSummary()
        {
            List<string> YearList = new List<string>();
            YearList.Add("106");

            List<string> Condition = new List<string>();
            Condition.Add("<30");
            for (int a = 30; a <= 70; a++)
            {
                Condition.Add(string.Format("={0}", a.ToString()));
            }
            Condition.Add(">70");
            foreach (string Year in YearList)
            {
                foreach (string age in Condition)
                {
                    string SQL = string.Format(@"SELECT B.YEAR,B.SEMESTER,B.UKIND,B.UNIVERSITY_KIND,B.UTYPE,B.UNIVERSITY_TYPE
,B.KIND,B.AREA_ID,B.AREA_NAME,B.DISCIPLINE_ID,B.DISCIPLINE_NAME, '{2}' AS CONDITION,SUM(COUNT) AS COUNT FROM (
SELECT A.YEAR,A.SEMESTER,A.UKIND,A.UNIVERSITY_KIND,A.UNIVERSITY_TYPE,A.UTYPE
,CODE.KIND,CODE.AREA_ID,CODE.AREA_NAME,CODE.DISCIPLINE_ID,CODE.DISCIPLINE_NAME
--,SUBSTRING(A.DEPARTMENT_ID,1,2)
,COUNT(*) AS COUNT
FROM (
SELECT RM.YEAR,RM.SEMESTER,U.UNIVERSITY_KIND AS UKIND,SL3.DATA_NAME AS UNIVERSITY_KIND,SL4.DATA_NAME AS UNIVERSITY_TYPE,U.UNIVERSITY_TYPE AS UTYPE
,CASE WHEN T1.HOST_HIRES_ID ='' THEN '999999' ELSE T1.HOST_HIRES_ID END DEPARTMENT_ID
,T1.NAME,(1911+ {1}) - SUBSTRING(T1.BIRTH_DATE,1,4) AS AGE
 FROM SYS_RPT_TEACHER1 T1
INNER JOIN SYS_RPT_MST RM ON RM.RPT_MST_KEY =T1.RPT_MST_KEY
INNER JOIN SYS_B_UNIVERSITY AS U ON T1.UNIVERSITY_KEY = U.UNIVERSITY_KEY
INNER JOIN SSYS_COMBOBOX_LIST AS SL3 ON UPPER(U.UNIVERSITY_KIND) = SL3.DATA_ID AND SL3.DATA_TYPE = 'BUILD_TYPE'
INNER JOIN SSYS_COMBOBOX_LIST AS SL4 ON U.UNIVERSITY_TYPE = SL4.DATA_ID AND SL4.DATA_TYPE = 'UNIVERSITY_TYPE'
WHERE RM.YEAR={1} AND RM.SEMESTER=1 AND T1.POSITION='Full' AND U.UNIVERSITY_TYPE NOT IN ('Air','Mil'))A
INNER JOIN   (SELECT DISTINCT DC.KIND,DC.AREA_ID,DC.AREA_NAME,DC.DISCIPLINE_ID,DC.DISCIPLINE_NAME
   FROM SYS_DEP_CODE_DET DCD
  INNER JOIN SYS_DEP_CODE DC ON DCD.DEP_CODE_KEY=DC.DEP_CODE_KEY
  WHERE DC.CLASS_ID NOT IN ('9999')
  ) CODE ON CODE.DISCIPLINE_ID=SUBSTRING(A.DEPARTMENT_ID,1,2)
WHERE A.AGE{0}
GROUP BY A.YEAR,A.SEMESTER,A.UNIVERSITY_KIND,UKIND,A.UNIVERSITY_TYPE,UTYPE
,CODE.KIND,CODE.AREA_ID,CODE.AREA_NAME,CODE.DISCIPLINE_ID,CODE.DISCIPLINE_NAME)B
--,A.DEPARTMENT_ID
GROUP BY B.YEAR,B.SEMESTER,B.UKIND,B.UNIVERSITY_KIND,B.UNIVERSITY_TYPE,B.UTYPE
,B.KIND,B.AREA_ID,B.AREA_NAME,B.DISCIPLINE_ID,B.DISCIPLINE_NAME
ORDER BY B.DISCIPLINE_ID", age, Year, age.Replace("=", ""));
                    DataTable Targetdt = Agent_Conn.ActiveucClient.GetDataReader(SQL, "");
                    string InsertSql = string.Format("SELECT * FROM SYS_RPT_T1_AGE_SUM_VIEW WHERE ACTIVE='1'");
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
                            string Sql = string.Format(@"INSERT INTO SYS_RPT_T1_AGE_SUM_VIEW({0})VALUES({1})"
                                , string.Join(",", InsertColumns.ToArray())
                                , string.Join(",", InsertValues.ToArray()));
                            ArrayList Values = new ArrayList();
                            Values.Add(key[j]);
                            j++;
                            foreach (object obj in dr.ItemArray)
                            {
                                Values.Add(obj.ToString().Replace("'", "''"));
                            }
                            Values.Add('N');
                            Values.Add(DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss"));
                            Values.Add("auto");
                            Values.Add(1);
                            string ExecSql = string.Format(Sql, Values.ToArray());
                            lstsql.Add(ExecSql);
                        }
                        catch (Exception ex)
                        {
                        }
                    }
                    string Error = string.Empty;
                    Agent_Conn.ActiveucClient.SQLExec(lstsql.ToArray(), out Error);
                }
            }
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
            throw new NotImplementedException();
        }
    }
}