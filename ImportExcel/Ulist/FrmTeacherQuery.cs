using IP_Web.DataAccess.IP;
using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;

namespace ImportExcel
{
    public partial class FrmTeacherQuery : BaseForm, ImportAction
    {
        public string strYear = string.Empty;
        public string strSemester = string.Empty;
        public string strStatus = string.Empty;
        public string UniName = string.Empty;
        public string TempUniName = string.Empty;
        public Dictionary<string, string> DynamicArgList;
        private XSSFWorkbook workbook;
        private ISheet ISheet;

        public FrmTeacherQuery()
        {
            InitializeComponent();
        }

        public FrmTeacherQuery(string strGet)
        {
            InitializeComponent();
            this.strAuto = strGet;
        }

        private void FrmTeacherQuery_Load(object sender, EventArgs e)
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
            string HEDB = "('Reg','Rel','Air')";
            string TVEDB = "('Tech')";
            string MIL = "('Mil')";
            string UniversityType = HEDB;
            string operationStage = "FIRST";
            int Year = 108;
            string SQL = string.Format(@"SELECT * FROM (
            SELECT DISTINCT
           RM.YEAR,
U.UNIVERSITY_KIND AS UKIND,
U.UNIVERSITY_TYPE AS UTYPE,
U.UNIVERSITY_ID,
SL1.DATA_NAME AS UNIVERSITY_KIND,
SL2.DATA_NAME AS UNIVERSITY_TYPE,
U.UNIVERSITY_NAME,
SUBSTRING(ISCED_ID, 1, 4) AS DEPARTMENT_ID,
DEPARTMENT_NAME,
SYS_B_TEACHER.TEACHER_KEY,
TEACHER_NAME,
CASE WHEN REGULAR='Full' THEN '專任' WHEN REGULAR='Part' THEN '兼任' END AS REGULAR,
REGULAR AS POSITION,
SYS_B_TEACHER.TRANSFER,
SL3.DATA_ID AS RANKNO,
RANK,
EXPERTISE,
SYS_B_DEPARTMENT.WEB_ADDRESS
,SYS_B_TEACHER.IMPORT_TYPE
FROM SYS_B_UNIVERSITY U
JOIN SYS_B_PERIOD RM ON U.RPT_MST_KEY=RM.PERIOD_KEY
JOIN SSYS_COMBOBOX_LIST SL1 ON SL1.DATA_ID = U.UNIVERSITY_KIND AND SL1.DATA_TYPE = 'BUILD_TYPE'
JOIN SSYS_COMBOBOX_LIST SL2 ON SL2.DATA_ID = U.UNIVERSITY_TYPE AND SL2.DATA_TYPE = 'UNIVERSITY_TYPE'
JOIN SYS_B_COLLEGE ON U.UNIVERSITY_KEY = SYS_B_COLLEGE.UNIVERSITY_KEY
JOIN SYS_B_COLLEGE_GROUP ON SYS_B_COLLEGE.COLLEGE_KEY = SYS_B_COLLEGE_GROUP.COLLEGE_KEY
JOIN SYS_B_DEPARTMENT ON SYS_B_COLLEGE_GROUP.DEPARTMENT_KEY = SYS_B_DEPARTMENT.DEPARTMENT_KEY
JOIN SYS_B_DEP_DET ON SYS_B_DEPARTMENT.DEPARTMENT_KEY = SYS_B_DEP_DET.DEPARTMENT_KEY
JOIN SYS_SYSTEM_DET on SYS_B_DEP_DET.DEP_DET_ID = SYS_SYSTEM_DET.SYSTEM_DET_KEY
JOIN SYS_B_DEP_TEA ON SYS_B_DEP_DET.DEPARTMENT_KEY = SYS_B_DEP_TEA.DEPARTMENT_KEY
JOIN SYS_B_TEACHER ON SYS_B_DEP_TEA.TEACHER_KEY = SYS_B_TEACHER.TEACHER_KEY AND SYS_B_TEACHER.TEACHER_TYPE='Teacher'
LEFT JOIN SSYS_COMBOBOX_LIST SL3 ON SYS_B_TEACHER.RANK = SL3.DATA_NAME AND SL3.DATA_TYPE = 'RANK'
WHERE
SL1.ACTIVE = 'Y' AND SL2.ACTIVE = 'Y'
--AND SYS_B_COLLEGE.ACTIVE = 'Y' AND SYS_B_COLLEGE_GROUP.ACTIVE = 'Y' AND SYS_B_DEPARTMENT.ACTIVE = 'Y'
--AND SYS_B_DEP_DET.ACTIVE = 'Y' AND SYS_SYSTEM_DET.ACTIVE = 'Y' AND SYS_B_DEP_TEA.ACTIVE = 'Y' AND SYS_B_TEACHER.ACTIVE = 'Y'
--AND SL3.ACTIVE = 'Y'
AND U.UNIVERSITY_TYPE IN {1} AND RM.YEAR={0} AND U.IMPORT_TYPE='{2}'

union all

SELECT DISTINCT
RM.YEAR,
U.UNIVERSITY_KIND AS UKIND,
U.UNIVERSITY_TYPE AS UTYPE,
U.UNIVERSITY_ID,
SL1.DATA_NAME AS UNIVERSITY_KIND,
SL2.DATA_NAME AS UNIVERSITY_TYPE,
U.UNIVERSITY_NAME,
'' AS DID,
COLLEGE_NAME,
SYS_B_TEACHER.TEACHER_KEY,
TEACHER_NAME,
CASE WHEN SYS_B_COL_TEA.REGULAR='Full' THEN '專任' WHEN SYS_B_COL_TEA.REGULAR='Part' THEN '兼任' END AS REGULAR,
SYS_B_COL_TEA.REGULAR AS Position,
SYS_B_TEACHER.TRANSFER,
SL3.DATA_ID AS RankNO,
RANK,
EXPERTISE
,U.WEB_ADDRESS
,SYS_B_TEACHER.IMPORT_TYPE
FROM SYS_B_UNIVERSITY U
JOIN SYS_B_PERIOD RM ON U.RPT_MST_KEY=RM.PERIOD_KEY
JOIN SSYS_COMBOBOX_LIST SL1 ON SL1.DATA_ID = U.UNIVERSITY_KIND AND SL1.DATA_TYPE = 'BUILD_TYPE'
JOIN SSYS_COMBOBOX_LIST SL2 ON SL2.DATA_ID = U.UNIVERSITY_TYPE AND SL2.DATA_TYPE = 'UNIVERSITY_TYPE'
JOIN SYS_B_COLLEGE ON U.UNIVERSITY_KEY = SYS_B_COLLEGE.UNIVERSITY_KEY
INNER JOIN SYS_B_COL_TEA  ON  SYS_B_COLLEGE.COLLEGE_KEY=SYS_B_COL_TEA.COLLEGE_KEY
INNER JOIN SYS_B_TEACHER  ON SYS_B_COL_TEA.TEACHER_KEY=SYS_B_TEACHER.TEACHER_KEY AND SYS_B_TEACHER.TEACHER_TYPE='Teacher'
LEFT JOIN SSYS_COMBOBOX_LIST SL3 ON SYS_B_TEACHER.RANK = SL3.DATA_NAME AND SL3.DATA_TYPE = 'RANK'
WHERE
SL1.ACTIVE = 'Y' AND SL2.ACTIVE = 'Y'
--AND SYS_B_COLLEGE.ACTIVE = 'Y'  AND SYS_B_TEACHER.ACTIVE = 'Y'
AND SL3.ACTIVE = 'Y'
AND U.UNIVERSITY_TYPE IN {1} AND RM.YEAR={0} AND U.IMPORT_TYPE='{2}'

UNION ALL
--技專行政聘
SELECT DISTINCT
RM.YEAR,
U.UNIVERSITY_KIND AS UKIND,
U.UNIVERSITY_TYPE AS UTYPE,
U.UNIVERSITY_ID,
SL1.DATA_NAME AS UNIVERSITY_KIND,
SL2.DATA_NAME AS UNIVERSITY_TYPE,
U.UNIVERSITY_NAME,
'' AS DID,
SYS_B_TEACHER.ORGAN,
SYS_B_TEACHER.TEACHER_KEY,
TEACHER_NAME,
CASE WHEN SYS_B_UNI_TEA.REGULAR='Full' THEN '專任' WHEN SYS_B_UNI_TEA.REGULAR='Part' THEN '兼任' END AS REGULAR,
SYS_B_UNI_TEA.REGULAR AS Position,
SYS_B_TEACHER.TRANSFER,
SL3.DATA_ID AS RankNO,
RANK,
EXPERTISE
,U.WEB_ADDRESS
,SYS_B_TEACHER.IMPORT_TYPE
FROM SYS_B_UNIVERSITY U
JOIN SYS_B_PERIOD RM ON U.RPT_MST_KEY=RM.PERIOD_KEY
JOIN SSYS_COMBOBOX_LIST SL1 ON SL1.DATA_ID = U.UNIVERSITY_KIND AND SL1.DATA_TYPE = 'BUILD_TYPE'
JOIN SSYS_COMBOBOX_LIST SL2 ON SL2.DATA_ID = U.UNIVERSITY_TYPE AND SL2.DATA_TYPE = 'UNIVERSITY_TYPE'
JOIN SYS_B_UNI_TEA ON U.UNIVERSITY_KEY = SYS_B_UNI_TEA.UNIVERSITY_KEY
JOIN SYS_B_TEACHER ON SYS_B_UNI_TEA.TEACHER_KEY = SYS_B_TEACHER.TEACHER_KEY AND SYS_B_TEACHER.TEACHER_TYPE='Teacher'
LEFT JOIN SSYS_COMBOBOX_LIST SL3 ON SYS_B_TEACHER.RANK = SL3.DATA_NAME AND SL3.DATA_TYPE = 'RANK'
WHERE
SL1.ACTIVE = 'Y' AND SL2.ACTIVE = 'Y'
--AND SYS_B_TEACHER.ACTIVE = 'Y'
AND SL3.ACTIVE = 'Y'
AND U.UNIVERSITY_TYPE IN {1} AND RM.YEAR={0} AND U.IMPORT_TYPE='{2}'
) A
ORDER BY
UNIVERSITY_ID, UKIND DESC, UTYPE, DEPARTMENT_ID, DEPARTMENT_NAME, REGULAR DESC, TRANSFER, RANKNO, TEACHER_NAME", Year, UniversityType, operationStage);
            string CheckSql = string.Format(@"SELECT A.YEAR,A.UKIND,A.UTYPE,A.UNIVERSITY_ID,A.UNIVERSITY_KIND,A.UNIVERSITY_TYPE,A.UNIVERSITY_NAME
,A.DEPARTMENT_ID,A.DEPARTMENT_NAME
,A.TEACHER_KEY
,A.TEACHER_NAME
,A.REGULAR,A.POSITION,A.TRANSFER
,A.RANKNO,A.RANK,A.EXPERTISE,A.WEB_ADDRESS,A.IMPORT_TYPE
FROM (
SELECT * FROM SYS_RPT_TEACHER_QUERY TQ1
WHERE TQ1.YEAR={0} AND TQ1.IMPORT_TYPE='{1}' AND TQ1.UTYPE IN {0} )A
LEFT JOIN
(SELECT * FROM SYS_RPT_TEACHER_QUERY TQ1
WHERE TQ1.YEAR={3} AND TQ1.IMPORT_TYPE='{4}' AND TQ1.UTYPE IN {5})B ON A.UNIVERSITY_ID=B.UNIVERSITY_ID AND A.DEPARTMENT_ID =B.DEPARTMENT_ID AND A.DEPARTMENT_NAME=B.DEPARTMENT_NAME AND A.TEACHER_NAME=B.TEACHER_NAME AND A.POSITION=B.POSITION
WHERE A.EXPERTISE !=B.EXPERTISE OR B.EXPERTISE IS NULL", 108, "FIRST", UniversityType, 107, "SECOND", UniversityType);
            string LinkSql = string.Format(@"SELECT A.* FROM (
SELECT SL1.DATA_NAME AS UNIVERSITY_KIND,SL.DATA_NAME AS UNIVERSITY_TYPE
,U.UNIVERSITY_ID,U.UNIVERSITY_NAME,C.COLLEGE_NAME,D.DEPARTMENT_KEY,D.DEPARTMENT_ID,D.DEPARTMENT_NAME,D.WEB_ADDRESS
FROM SYS_B_UNIVERSITY U
LEFT JOIN SSYS_COMBOBOX_LIST SL ON SL.DATA_ID =U.UNIVERSITY_TYPE AND SL.DATA_TYPE='UNIVERSITY_TYPE'
LEFT JOIN SSYS_COMBOBOX_LIST SL1 ON SL1.DATA_ID =U.UNIVERSITY_KIND AND SL1.DATA_TYPE='BUILD_TYPE'
LEFT JOIN SYS_RPT_MST RM ON RM.RPT_MST_KEY =U.RPT_MST_KEY
LEFT JOIN SYS_B_COLLEGE C ON U.UNIVERSITY_KEY=C.UNIVERSITY_KEY
LEFT JOIN SYS_B_COLLEGE_GROUP CG ON CG.COLLEGE_KEY=C.COLLEGE_KEY
INNER JOIN SYS_B_DEPARTMENT D ON CG.DEPARTMENT_KEY=D.DEPARTMENT_KEY
WHERE RM.YEAR=105 AND U.IMPORT_TYPE='SECOND' AND U.UNIVERSITY_TYPE IN {0})A

LEFT JOIN (
SELECT SL1.DATA_NAME AS UNIVERSITY_KIND,SL.DATA_NAME AS UNIVERSITY_TYPE
, U.UNIVERSITY_ID,U.UNIVERSITY_NAME,C.COLLEGE_NAME,D.DEPARTMENT_ID,D.DEPARTMENT_NAME,D.WEB_ADDRESS
FROM SYS_B_UNIVERSITY U
LEFT JOIN SSYS_COMBOBOX_LIST SL ON SL.DATA_ID =U.UNIVERSITY_TYPE AND SL.DATA_TYPE='UNIVERSITY_TYPE'
LEFT JOIN SSYS_COMBOBOX_LIST SL1 ON SL1.DATA_ID =U.UNIVERSITY_KIND AND SL1.DATA_TYPE='BUILD_TYPE'
LEFT JOIN SYS_RPT_MST RM ON RM.RPT_MST_KEY =U.RPT_MST_KEY
LEFT JOIN SYS_B_COLLEGE C ON U.UNIVERSITY_KEY=C.UNIVERSITY_KEY
LEFT JOIN SYS_B_COLLEGE_GROUP CG ON CG.COLLEGE_KEY=C.COLLEGE_KEY
INNER JOIN SYS_B_DEPARTMENT D ON CG.DEPARTMENT_KEY=D.DEPARTMENT_KEY
WHERE RM.YEAR=107 AND U.IMPORT_TYPE='FIRST' AND U.UNIVERSITY_TYPE IN {0})B
ON A.UNIVERSITY_ID=B.UNIVERSITY_ID AND A.COLLEGE_NAME =B.COLLEGE_NAME AND A.DEPARTMENT_ID=B.DEPARTMENT_ID AND A.DEPARTMENT_NAME=B.DEPARTMENT_NAME
WHERE A.WEB_ADDRESS !=B.WEB_ADDRESS OR B.WEB_ADDRESS IS NULL", UniversityType);

            string RELATION = string.Format(@"SELECT * FROM QUERY_TEMP.DBO.ORAGAN_RELATION");
            string QuerySystem = string.Format(@"SELECT QUERY_EDU_SYSTEM,QUERY_EDU_SYSTEM_NAME,BASIC_EDU_SYSTEM,SORING_CODE,LEVEL FROM QUERY_TEMP.DBO.SYS_QUERY_EDU_SYSTEM");

            DataTable Targetdt = Agent_Conn.ActiveucClient.GetDataReader(SQL, "");

            string InsertSql = string.Format("SELECT * FROM SYS_RPT_TEACHER_QUERY WHERE ACTIVE='1'");

            DataTable Insertdt = Agent_Conn.ActiveucClient.GetDataReader(InsertSql, "");
            List<string> InsertColumns = new List<string>();
            List<string> InsertValues = new List<string>();
            int i = 0;
            foreach (DataColumn Col in Insertdt.Columns)
            {
                InsertColumns.Add(Col.Caption);
                InsertValues.Add("N'{" + i + "}'");
                i++;
            }
            string[] key = IPEntities.GetsysKey("SEQ_RPT", Targetdt.Rows.Count);
            int keyNumber = 0;
            DataTable insertDataTable = Data();
            insertDataTable.TableName = "SYS_RPT_TEACHER_QUERY";
            foreach (DataRow Inputdr in Targetdt.Rows)
            {
                try
                {
                    DataRow dr = insertDataTable.NewRow();
                    dr["TEACHER_QUERY_KEY"] = key[keyNumber].Replace('[', ' ').Replace(']', ' ').Trim();
                    dr["TEACHER_QUERY_SERIAL_KEY"] = 1;
                    dr["YEAR"] = Inputdr["YEAR"].ToString();
                    dr["UKIND"] = Inputdr["UKIND"].ToString();
                    dr["UTYPE"] = Inputdr["UTYPE"].ToString();
                    dr["UNIVERSITY_ID"] = Inputdr["UNIVERSITY_ID"].ToString();
                    dr["UNIVERSITY_KIND"] = Inputdr["UNIVERSITY_KIND"].ToString();
                    dr["UNIVERSITY_TYPE"] = Inputdr["UNIVERSITY_TYPE"].ToString();
                    dr["UNIVERSITY_NAME"] = Inputdr["UNIVERSITY_NAME"].ToString();
                    dr["DEPARTMENT_ID"] = Inputdr["DEPARTMENT_ID"].ToString();
                    dr["DEPARTMENT_NAME"] = Inputdr["DEPARTMENT_NAME"].ToString();
                    dr["TEACHER_KEY"] = Inputdr["TEACHER_KEY"].ToString();
                    dr["TEACHER_NAME"] = Inputdr["TEACHER_NAME"].ToString();
                    dr["REGULAR"] = Inputdr["REGULAR"].ToString();
                    dr["POSITION"] = Inputdr["POSITION"].ToString();
                    dr["TRANSFER"] = Inputdr["TRANSFER"].ToString();
                    dr["RANKNO"] = Inputdr["RANKNO"].ToString();
                    dr["RANK"] = Inputdr["RANK"].ToString();
                    dr["EXPERTISE"] = Inputdr["EXPERTISE"].ToString();
                    dr["WEB_ADDRESS"] = Inputdr["WEB_ADDRESS"].ToString();
                    dr["IMPORT_TYPE"] = Inputdr["IMPORT_TYPE"].ToString();
                    dr["CHECK_STATUS"] = Public.YN.N.ToString();
                    dr["ACTIVE"] = Public.YN.N.ToString();
                    dr["TRX_DATE"] = IPEntities.GetSysDateTime();
                    dr["TRX_USER_KEY"] = "Robot";
                    dr["TRX_USER_SERIAL_KEY"] = 1;
                    insertDataTable.Rows.Add(dr);
                    keyNumber++;
                    //string key = Agent_Conn.ActiveucClient.GetHexKey(Agent_Conn.ActiveucClient.GetSysKey("SEQ_IMPORT"));
                    //string Sql = string.Format(@"INSERT INTO SYS_RPT_TEACHER_QUERY ({0})VALUES({1})"
                    //    , string.Join(",", InsertColumns.ToArray())
                    //    , string.Join(",", InsertValues.ToArray()));
                    //ArrayList Values = new ArrayList();
                    //Values.Add(key);
                    //Values.Add(1);
                    //foreach (object obj in dr.ItemArray)
                    //{
                    //    Values.Add(obj.ToString().Replace("'", "''"));
                    //}
                    //Values.Add("N");
                    //Values.Add("Y");
                    //Values.Add(DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss"));
                    //Values.Add("Robot");
                    //Values.Add(1);

                    //string ExecSql = string.Format(Sql, Values.ToArray());
                    //lstsql.Add(ExecSql);
                }
                catch (Exception ex)
                {
                }
            }
            string Error = string.Empty;
            Agent_Conn.ActiveucClient.ExecuteSqlBulkInsert(insertDataTable);
            //Agent_Conn.ActiveucClient.SQLExec(lstsql.ToArray(), out Error);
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
            obj.Columns.Add("TEACHER_QUERY_KEY");
            obj.Columns.Add("TEACHER_QUERY_SERIAL_KEY", typeof(int));
            obj.Columns.Add("YEAR", typeof(int));
            obj.Columns.Add("UKIND");
            obj.Columns.Add("UTYPE");
            obj.Columns.Add("UNIVERSITY_ID");
            obj.Columns.Add("UNIVERSITY_KIND");
            obj.Columns.Add("UNIVERSITY_TYPE");
            obj.Columns.Add("UNIVERSITY_NAME");
            obj.Columns.Add("DEPARTMENT_ID");
            obj.Columns.Add("DEPARTMENT_NAME");
            obj.Columns.Add("TEACHER_KEY");
            obj.Columns.Add("TEACHER_NAME");
            obj.Columns.Add("REGULAR");
            obj.Columns.Add("POSITION");
            obj.Columns.Add("TRANSFER");
            obj.Columns.Add("RANKNO");
            obj.Columns.Add("RANK");
            obj.Columns.Add("EXPERTISE");
            obj.Columns.Add("WEB_ADDRESS");
            obj.Columns.Add("IMPORT_TYPE");
            obj.Columns.Add("CHECK_STATUS");
            obj.Columns.Add("ACTIVE");
            obj.Columns.Add("TRX_DATE");
            obj.Columns.Add("TRX_USER_KEY");
            obj.Columns.Add("TRX_USER_SERIAL_KEY", typeof(int));
            return obj;
        }
    }
}