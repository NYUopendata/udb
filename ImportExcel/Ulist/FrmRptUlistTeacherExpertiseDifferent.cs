using IP_Web.DataAccess.IP;
using IP_Web.DataAccess.Repository.DbContextFactory;
using IP_Web.Domain.ReportVerification.Interface;
using IP_Web.Service.ReportVerification;
using IP_Web.Service.ReportVerification.ViewModel;
using IP_Web.Service.System;
using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ImportExcel
{
    public partial class FrmRptUlistTeacherExpertiseDifferent : BaseForm, ImportAction
    {
        public string strYear = string.Empty;
        public string strSemester = string.Empty;
        public string strStatus = string.Empty;
        public string UniName = string.Empty;
        public string TempUniName = string.Empty;
        public Dictionary<string, string> DynamicArgList;
        private XSSFWorkbook workbook;
        private ISheet ISheet;
        private SysSequenceService Seq = new SysSequenceService();

        public FrmRptUlistTeacherExpertiseDifferent()
        {
            InitializeComponent();
        }

        public bool ProcessSummary()
        {
            string[] readyPrarmeter = { "FIRST", "109", "2", "Teacher", "('Reg','Rel','Air')" };
            string[] verifyPrarmeter = { "SECOND", "108", "2", "Teacher", "('Reg','Rel','Air')" };
            string readyToGoCheckingUniTeacherExpertise = string.Format(@"
SELECT P.PERIOD_KEY,P.YEAR,P.SEMESTER,U.UNIVERSITY_KEY,U.UNIVERSITY_ID,U.UNIVERSITY_NAME,ORGAN AS 'UNIT',T.TEACHER_KEY,T.TEACHER_NAME,T.EXPERTISE
FROM SYS_B_TEACHER T
INNER JOIN SYS_B_UNI_TEA UT ON UT.TEACHER_KEY=T.TEACHER_KEY
INNER JOIN SYS_B_UNIVERSITY U ON U.UNIVERSITY_KEY=UT.UNIVERSITY_KEY
INNER JOIN SYS_B_PERIOD P ON U.RPT_MST_KEY=P.PERIOD_KEY
WHERE U.ACTIVE='N' AND T.ACTIVE='N' AND T.IMPORT_TYPE='{0}' AND P.YEAR='{1}'  AND P.SEMESTER='{2}'  AND T.TEACHER_TYPE='{3}' AND U.UNIVERSITY_TYPE IN {4}
AND T.TEACHER_KEY NOT IN (SELECT TEACHER_KEY FROM QC_TEACHER_EXPERTISE)", readyPrarmeter.ToArray());
            string verifyUniTeacherExpertise = string.Format(@"
	SELECT P.PERIOD_KEY,P.YEAR,P.SEMESTER
,U.UNIVERSITY_KEY,U.UNIVERSITY_ID
,U.UNIVERSITY_NAME,OFFICE AS 'UNIT',T.TEACHER_NAME,T.EXPERTISE
	FROM SYS_B_TEACHER T
	INNER JOIN SYS_B_UNI_TEA UT ON UT.TEACHER_KEY=T.TEACHER_KEY
	INNER JOIN SYS_B_UNIVERSITY U ON U.UNIVERSITY_KEY=UT.UNIVERSITY_KEY
	INNER JOIN SYS_B_PERIOD P ON U.RPT_MST_KEY=P.PERIOD_KEY
	WHERE U.ACTIVE='Y'AND T.ACTIVE='Y' AND T.IMPORT_TYPE='{0}' AND P.YEAR={1} AND P.SEMESTER={2} AND T.TEACHER_TYPE='{3}' AND U.UNIVERSITY_TYPE IN {4}", verifyPrarmeter.ToArray());

            string uniTeacherConbine = string.Format(@"
SELECT A.PERIOD_KEY,A.YEAR,A.SEMESTER,A.UNIVERSITY_KEY,A.UNIVERSITY_NAME,A.UNIT,A.TEACHER_KEY,A.TEACHER_NAME,A.EXPERTISE,B.EXPERTISE AS HIS_EXPERTISE
FROM (
				{0})A
	LEFT OUTER JOIN ({1})B ON A.UNIVERSITY_ID=B.UNIVERSITY_ID AND A.TEACHER_NAME=B.TEACHER_NAME
WHERE A.EXPERTISE != B.EXPERTISE OR  B.EXPERTISE IS NULL", readyToGoCheckingUniTeacherExpertise, verifyUniTeacherExpertise);

            string readyToGoCheckingColTeacherExpertise = string.Format(@"SELECT P.PERIOD_KEY,P.YEAR,P.SEMESTER,U.UNIVERSITY_KEY,U.UNIVERSITY_ID,U.UNIVERSITY_NAME,C.COLLEGE_NAME AS 'UNIT',T.TEACHER_KEY,T.TEACHER_NAME,T.EXPERTISE
FROM SYS_B_TEACHER T
INNER JOIN SYS_B_COL_TEA CT ON CT.TEACHER_KEY=T.TEACHER_KEY
INNER JOIN SYS_B_COLLEGE C ON CT.COLLEGE_KEY =C.COLLEGE_KEY
INNER JOIN SYS_B_UNIVERSITY U ON U.UNIVERSITY_KEY=C.UNIVERSITY_KEY
INNER JOIN SYS_B_PERIOD P ON U.RPT_MST_KEY=P.PERIOD_KEY
WHERE U.ACTIVE='N' AND T.ACTIVE='N' AND T.IMPORT_TYPE='{0}' AND P.YEAR='{1}' AND P.SEMESTER='{2}'  AND T.TEACHER_TYPE='{3}' AND U.UNIVERSITY_TYPE IN {4}
AND T.TEACHER_KEY NOT IN (SELECT TEACHER_KEY FROM QC_TEACHER_EXPERTISE)", readyPrarmeter.ToArray());
            string VerifyColTeacherExpertise = string.Format(@"
SELECT P.PERIOD_KEY,P.YEAR,P.SEMESTER,U.UNIVERSITY_KEY,U.UNIVERSITY_ID,U.UNIVERSITY_NAME,C.COLLEGE_NAME AS 'UNIT',T.TEACHER_NAME,T.EXPERTISE
	FROM SYS_B_TEACHER T
	INNER JOIN SYS_B_COL_TEA CT ON CT.TEACHER_KEY = T.TEACHER_KEY
	INNER JOIN SYS_B_COLLEGE C ON CT.COLLEGE_KEY = C.COLLEGE_KEY
	INNER JOIN SYS_B_UNIVERSITY U ON U.UNIVERSITY_KEY = C.UNIVERSITY_KEY
	INNER JOIN SYS_B_PERIOD P ON U.RPT_MST_KEY = P.PERIOD_KEY
	WHERE U.ACTIVE = 'Y'AND T.ACTIVE = 'Y' AND T.IMPORT_TYPE = '{0}' AND P.YEAR = '{1}' AND P.SEMESTER = '{2}' AND T.TEACHER_TYPE = '{3}' AND U.UNIVERSITY_TYPE IN {4}", verifyPrarmeter.ToArray());
            string colTeacherConbine = string.Format(@"
SELECT A.PERIOD_KEY,A.YEAR,A.SEMESTER,A.UNIVERSITY_KEY,A.UNIVERSITY_NAME,A.UNIT,A.TEACHER_KEY,A.TEACHER_NAME,A.EXPERTISE,B.EXPERTISE AS HIS_EXPERTISE
FROM ({0})A
LEFT OUTER JOIN ({1})B ON A.UNIVERSITY_ID=B.UNIVERSITY_ID AND A.UNIT=B.UNIT AND A.TEACHER_NAME=B.TEACHER_NAME
WHERE A.EXPERTISE != B.EXPERTISE OR  B.EXPERTISE IS NULL", readyToGoCheckingColTeacherExpertise, VerifyColTeacherExpertise);

            string readyToGoCheckingDepTeacherExpertise = string.Format(@"
SELECT P.PERIOD_KEY,P.YEAR,P.SEMESTER,U.UNIVERSITY_KEY,U.UNIVERSITY_ID,U.UNIVERSITY_NAME,D.DEPARTMENT_NAME AS 'UNIT',T.TEACHER_KEY,T.TEACHER_NAME,T.EXPERTISE
FROM SYS_B_TEACHER T
INNER JOIN SYS_B_DEP_TEA DT ON DT.TEACHER_KEY=T.TEACHER_KEY
INNER JOIN SYS_B_DEPARTMENT D ON D.DEPARTMENT_KEY=DT.DEPARTMENT_KEY
INNER JOIN SYS_B_COLLEGE_GROUP CG ON CG.DEPARTMENT_KEY=D.DEPARTMENT_KEY
INNER JOIN SYS_B_COLLEGE C ON CG.COLLEGE_KEY =C.COLLEGE_KEY
INNER JOIN SYS_B_UNIVERSITY U ON U.UNIVERSITY_KEY=C.UNIVERSITY_KEY
INNER JOIN SYS_B_PERIOD P ON U.RPT_MST_KEY=P.PERIOD_KEY
WHERE U.ACTIVE='N' AND T.ACTIVE='N' AND T.IMPORT_TYPE='{0}' AND T.ACTIVE='N' AND P.YEAR='{1}' AND P.SEMESTER='{2}' AND T.TEACHER_TYPE='{3}' AND U.UNIVERSITY_TYPE IN {4}
AND T.TEACHER_KEY NOT IN (SELECT TEACHER_KEY FROM QC_TEACHER_EXPERTISE)", readyPrarmeter.ToArray());
            string VerifyDepTeacherExpertise = string.Format(@"
	SELECT P.PERIOD_KEY,P.YEAR,P.SEMESTER,U.UNIVERSITY_KEY,U.UNIVERSITY_ID,U.UNIVERSITY_NAME,D.DEPARTMENT_NAME AS 'UNIT',T.TEACHER_KEY,T.TEACHER_NAME,T.EXPERTISE
	FROM SYS_B_TEACHER T
	INNER JOIN SYS_B_DEP_TEA DT ON DT.TEACHER_KEY=T.TEACHER_KEY
	INNER JOIN SYS_B_DEPARTMENT D ON D.DEPARTMENT_KEY=DT.DEPARTMENT_KEY
	INNER JOIN SYS_B_COLLEGE_GROUP CG ON CG.DEPARTMENT_KEY=D.DEPARTMENT_KEY
	INNER JOIN SYS_B_COLLEGE C ON CG.COLLEGE_KEY =C.COLLEGE_KEY
	INNER JOIN SYS_B_UNIVERSITY U ON U.UNIVERSITY_KEY=C.UNIVERSITY_KEY
	INNER JOIN SYS_B_PERIOD P ON U.RPT_MST_KEY=P.PERIOD_KEY
	WHERE U.ACTIVE='Y'AND T.ACTIVE='Y' AND T.IMPORT_TYPE='{0}' AND P.YEAR='{1}' AND P.SEMESTER='{2}' AND T.TEACHER_TYPE='{3}' AND U.UNIVERSITY_TYPE IN {4}", verifyPrarmeter.ToArray());
            string depTeacherConbine = string.Format(@"
SELECT A.PERIOD_KEY,A.YEAR,A.SEMESTER,A.UNIVERSITY_KEY,A.UNIVERSITY_NAME,A.UNIT,A.TEACHER_KEY,A.TEACHER_NAME,A.EXPERTISE,B.EXPERTISE AS HIS_EXPERTISE
FROM ({0})A
LEFT OUTER JOIN ({1})B ON A.UNIVERSITY_ID=B.UNIVERSITY_ID AND A.UNIT=B.UNIT AND A.TEACHER_NAME=B.TEACHER_NAME
WHERE A.EXPERTISE != B.EXPERTISE OR  B.EXPERTISE IS NULL", readyToGoCheckingDepTeacherExpertise, VerifyDepTeacherExpertise);
            DataTable InsertUniTeacherData = Agent_Conn.ActiveucClient.GetDataReader(uniTeacherConbine, "");
            DataTable InsertColTeacherData = Agent_Conn.ActiveucClient.GetDataReader(colTeacherConbine, "");
            DataTable InsertDepTeacherData = Agent_Conn.ActiveucClient.GetDataReader(depTeacherConbine, "");
            QcTeacherExpertiseService service = new QcTeacherExpertiseService();
            List<QcTeacherExpertiseViewModel> objList = new List<QcTeacherExpertiseViewModel>();

            SqlExecute(InsertUniTeacherData, "SYS_B_TEACHER");
            SqlExecute(InsertColTeacherData, "SYS_B_TEACHER");
            SqlExecute(InsertDepTeacherData, "SYS_B_TEACHER");
            //foreach (DataRow dr in InsertUniTeacherData.Rows)
            //{
            //    QcTeacherExpertiseViewModel obj = new QcTeacherExpertiseViewModel();
            //    obj.QC_TEACHER_KEY = Seq.GetsysKey("SEQ_RPT");
            //    obj.QC_TEACHER_SERIAL_KEY = 1;
            //    obj.PERIOD_KEY = dr["PERIOD_KEY"].ToString();
            //    obj.UNIVERSITY_KEY = dr["UNIVERSITY_KEY"].ToString();
            //    obj.UNIT_NAME = dr["UNIT"].ToString();
            //    obj.TEACHER_KEY = dr["TEACHER_KEY"].ToString();
            //    obj.HIS_EXPERTISE = dr["HIS_EXPERTISE"].ToString();
            //    obj.CHECK_STATUS = "N";
            //    obj.DATA_SOURCE = "SYS_B_TEACHER";
            //    obj.ACTIVE = "Y";
            //    obj.TRX_DATE = Seq.GetSysDateTime(); ;
            //    obj.TRX_USER_KEY = "Robot";
            //    obj.TRX_USER_SERIAL_KEY = 1;
            //    obj.TRX_MODE = "AddNew";
            //    obj.LOCAL_HOST_IP = FrmRptQueryImport.GetLocalIPAddress(); ;
            //    obj.LOCAL_HOST_NAME = Dns.GetHostName();
            //    service.Add(obj);
            //}

            //foreach (DataRow dr in InsertColTeacherData.Rows)
            //{
            //    QcTeacherExpertiseViewModel obj = new QcTeacherExpertiseViewModel();
            //    obj.QC_TEACHER_KEY = Seq.GetsysKey("SEQ_RPT");
            //    obj.QC_TEACHER_SERIAL_KEY = 1;
            //    obj.PERIOD_KEY = dr["PERIOD_KEY"].ToString();
            //    obj.UNIVERSITY_KEY = dr["UNIVERSITY_KEY"].ToString();
            //    obj.UNIT_NAME = dr["UNIT"].ToString();
            //    obj.TEACHER_KEY = dr["TEACHER_KEY"].ToString();
            //    obj.HIS_EXPERTISE = dr["HIS_EXPERTISE"].ToString();
            //    obj.CHECK_STATUS = "N";
            //    obj.DATA_SOURCE = "SYS_B_TEACHER";
            //    obj.ACTIVE = "Y";
            //    obj.TRX_DATE = Seq.GetSysDateTime(); ;
            //    obj.TRX_USER_KEY = "Robot";
            //    obj.TRX_USER_SERIAL_KEY = 1;
            //    obj.TRX_MODE = "AddNew";
            //    obj.LOCAL_HOST_IP = FrmRptQueryImport.GetLocalIPAddress(); ;
            //    obj.LOCAL_HOST_NAME = Dns.GetHostName();
            //    service.Add(obj);
            //}
            //foreach (DataRow dr in InsertDepTeacherData.Rows)
            //{
            //    QcTeacherExpertiseViewModel obj = new QcTeacherExpertiseViewModel();
            //    obj.QC_TEACHER_KEY = Seq.GetsysKey("SEQ_RPT");
            //    obj.QC_TEACHER_SERIAL_KEY = 1;
            //    obj.PERIOD_KEY = dr["PERIOD_KEY"].ToString();
            //    obj.UNIVERSITY_KEY = dr["UNIVERSITY_KEY"].ToString();
            //    obj.UNIT_NAME = dr["UNIT"].ToString();
            //    obj.TEACHER_KEY = dr["TEACHER_KEY"].ToString();
            //    obj.HIS_EXPERTISE = dr["HIS_EXPERTISE"].ToString();
            //    obj.CHECK_STATUS = "N";
            //    obj.DATA_SOURCE = "SYS_B_TEACHER";
            //    obj.ACTIVE = "Y";
            //    obj.TRX_DATE = Seq.GetSysDateTime(); ;
            //    obj.TRX_USER_KEY = "Robot";
            //    obj.TRX_USER_SERIAL_KEY = 1;
            //    obj.TRX_MODE = "AddNew";
            //    obj.LOCAL_HOST_IP = FrmRptQueryImport.GetLocalIPAddress(); ;
            //    obj.LOCAL_HOST_NAME = Dns.GetHostName();
            //    service.Add(obj);
            //}

            string dataSource = "HEDB";
            string trxDate = "2020/11/01";
            string stage = "SECOND";
            string Year = "108";
            string Semester = "2";
            string teacherType = "Teacher";
            string universityType = "('Reg','Rel','Air')";
            string ErrorTeacherSql = string.Format($@"SELECT DISTINCT
A.PERIOD_KEY,A.YEAR,A.SEMESTER,A.UNIVERSITY_KEY,A.UNIVERSITY_NAME,A.UNIT,A.TEACHER_KEY,A.TEACHER_NAME,A.EXPERTISE,B.EXPERTISE AS HIS_EXPERTISE
FROM (

SELECT
A2.PERIOD_KEY
,A2.YEAR
,A2.SEMESTER
,A2.UNIVERSITY_KEY
,A2.UNIVERSITY_ID
,A2.UNIVERSITY_NAME
,A2.UNIT
,A2.TEACHER_KEY
,A2.TEACHER_NAME
,A2.EXPERTISE
FROM (
SELECT
A1.PERIOD_KEY
,A1.YEAR
,A1.SEMESTER
,A1.UNIVERSITY_KEY
,A1.UNIVERSITY_ID
,A1.UNIVERSITY_NAME
,ISNULL(A1.UNIT,A1.COLLEGE_NAME) AS UNIT
,A1.TEACHER_KEY
,A1.TEACHER_NAME
,A1.EXPERTISE
FROM (
SELECT
RM.PERIOD_KEY
,RM.YEAR,RM.SEMESTER
,U.UNIVERSITY_KEY
,U.UNIVERSITY_ID
,U.UNIVERSITY_NAME
,CASE WHEN TW.CUSTOMIEZ_DEPARTMENT_NAME IS NULL THEN TW.CUSTOMIEZ_DEPARTMENT_ID ELSE TW.CUSTOMIEZ_DEPARTMENT_NAME END AS 'UNIT'
,COLLEGE_NAME
,TW.TEACHER_WRONG_KEY AS TEACHER_KEY
,TW.TEACHER_NAME
,TW.EXPERTISE
--,tw.trx_date
FROM
SYS_B_TEACHER_WRONG TW
JOIN SYS_B_PERIOD RM ON RM.PERIOD_KEY = TW.RPT_MST_KEY
JOIN SYS_B_UNIVERSITY U ON TW.CUSTOMIEZ_UNIVERSITY_ID = U.CUSTOMIEZ_UNIVERSITY_ID AND U.ACTIVE = 'N'
LEFT JOIN SYS_B_COLLEGE ON TW.CUSTOMIEZ_COLLEGE_ID = SYS_B_COLLEGE.CUSTOMIEZ_COLLEGE_ID
LEFT JOIN SYS_B_DEPARTMENT D ON TW.CUSTOMIEZ_DEPARTMENT_ID = D.CUSTOMIEZ_DEPARTMENT_ID
--LEFT JOIN HEIP.dbo.Table_2 T2 ON T2.A =D.CUSTOMIEZ_DEPARTMENT_ID
WHERE TEACHER_TYPE = 'Teacher' AND TW.TRX_DATE>'{trxDate}' AND TW.DATA_SOURCE='{dataSource}' AND U.UNIVERSITY_TYPE IN {universityType}
AND TEACHER_WRONG_KEY NOT IN (SELECT TEACHER_KEY FROM QC_TEACHER_EXPERTISE WHERE ACTIVE='Y')

)A1)A2
)A
LEFT OUTER JOIN
(
SELECT P.RPT_MST_KEY,P.YEAR,P.SEMESTER,U.UNIVERSITY_KEY,U.UNIVERSITY_ID,U.UNIVERSITY_NAME,D.DEPARTMENT_NAME AS 'UNIT',T.TEACHER_KEY,T.TEACHER_NAME,T.EXPERTISE
	FROM SYS_B_TEACHER T
	INNER JOIN SYS_B_DEP_TEA DT ON DT.TEACHER_KEY=T.TEACHER_KEY
	INNER JOIN SYS_B_DEPARTMENT D ON D.DEPARTMENT_KEY=DT.DEPARTMENT_KEY
	INNER JOIN SYS_B_COLLEGE_GROUP CG ON CG.DEPARTMENT_KEY=D.DEPARTMENT_KEY
	INNER JOIN SYS_B_COLLEGE C ON CG.COLLEGE_KEY =C.COLLEGE_KEY
	INNER JOIN SYS_B_UNIVERSITY U ON U.UNIVERSITY_KEY=C.UNIVERSITY_KEY
	INNER JOIN SYS_RPT_MST P ON U.RPT_MST_KEY=P.RPT_MST_KEY
	WHERE U.ACTIVE='Y'AND T.ACTIVE='Y' AND T.IMPORT_TYPE='{stage}' AND P.YEAR='{Year}' AND P.SEMESTER='{Semester}' AND T.TEACHER_TYPE='{teacherType}'
)
B ON A.UNIVERSITY_ID=B.UNIVERSITY_ID AND A.UNIT=B.UNIT AND A.TEACHER_NAME=B.TEACHER_NAME
WHERE A.EXPERTISE != B.EXPERTISE OR  B.EXPERTISE IS NULL
ORDER BY A.PERIOD_KEY,A.YEAR,A.SEMESTER,A.UNIVERSITY_KEY,A.UNIVERSITY_NAME,A.UNIT,A.TEACHER_KEY,A.TEACHER_NAME,A.EXPERTISE,B.EXPERTISE");
            DataTable InsertErrorTeacherData = Agent_Conn.ActiveucClient.GetDataReader(ErrorTeacherSql, "");

            SqlExecute(InsertErrorTeacherData, "SYS_B_TEACHER_WRONG");

            //foreach (DataRow dr in InsertErrorTeacherData.Rows)
            //{
            //    QcTeacherExpertiseViewModel obj = new QcTeacherExpertiseViewModel
            //    {
            //        QC_TEACHER_KEY = Seq.GetsysKey("SEQ_RPT"),
            //        QC_TEACHER_SERIAL_KEY = 1,
            //        PERIOD_KEY = dr["PERIOD_KEY"].ToString(),
            //        UNIVERSITY_KEY = dr["UNIVERSITY_KEY"].ToString(),
            //        UNIT_NAME = dr["UNIT"].ToString(),
            //        TEACHER_KEY = dr["TEACHER_KEY"].ToString(),
            //        HIS_EXPERTISE = dr["HIS_EXPERTISE"].ToString(),
            //        CHECK_STATUS = "N",
            //        DATA_SOURCE = "SYS_B_TEACHER_WRONG",
            //        ACTIVE = "Y",
            //        TRX_DATE = Seq.GetSysDateTime()
            //    };
            //    ;
            //    obj.TRX_USER_KEY = "Robot";
            //    obj.TRX_USER_SERIAL_KEY = 1;
            //    obj.TRX_MODE = "AddNew";
            //    obj.LOCAL_HOST_IP = FrmRptQueryImport.GetLocalIPAddress(); ;
            //    obj.LOCAL_HOST_NAME = Dns.GetHostName();
            //    service.Add(obj);
            //}
            return true;
        }

        public bool StudentImport(ISheet Sheet, ref DataTable dt)
        {
            throw new NotImplementedException();
        }

        public void SqlExecute(DataTable data, string dataSourceName)
        {
            DataTable targetData = Data();
            string[] uniTeacherKey = Seq.GetsysKey("SEQ_RPT", data.Rows.Count);
            int uniTeacherKeyIndex = 0;
            foreach (DataRow dr in data.Rows)
            {
                DataRow drNew = targetData.NewRow();
                drNew["QC_TEACHER_KEY"] = uniTeacherKey[uniTeacherKeyIndex].ToString();
                drNew["QC_TEACHER_SERIAL_KEY"] = 1;
                drNew["PERIOD_KEY"] = dr["PERIOD_KEY"].ToString();
                drNew["UNIVERSITY_KEY"] = dr["UNIVERSITY_KEY"].ToString();
                drNew["UNIT_NAME"] = dr["UNIT"].ToString();
                drNew["TEACHER_KEY"] = dr["TEACHER_KEY"].ToString();
                drNew["HIS_EXPERTISE"] = dr["HIS_EXPERTISE"].ToString();
                drNew["CHECK_STATUS"] = "N";
                drNew["DATA_SOURCE"] = dataSourceName;
                drNew["ACTIVE"] = "Y";
                drNew["TRX_DATE"] = Seq.GetSysDateTime();
                drNew["TRX_USER_KEY"] = "Robot";
                drNew["TRX_USER_SERIAL_KEY"] = 1;
                targetData.Rows.Add(drNew);
                uniTeacherKeyIndex++;
            }
            Agent_Conn.ActiveucClient.ExecuteSqlBulkInsert(targetData);
        }

        public DataTable Data()
        {
            DataTable obj = new DataTable();
            obj.TableName = "QC_TEACHER_EXPERTISE";
            DataColumn dc = obj.Columns.Add("RPT_SEQ", typeof(int));
            dc.AutoIncrement = true;
            obj.Columns.Add("QC_TEACHER_KEY");
            obj.Columns.Add("QC_TEACHER_SERIAL_KEY", typeof(int));
            obj.Columns.Add("PERIOD_KEY");
            obj.Columns.Add("UNIVERSITY_KEY");
            obj.Columns.Add("UNIT_NAME");
            obj.Columns.Add("TEACHER_KEY");
            obj.Columns.Add("HIS_EXPERTISE");
            obj.Columns.Add("CHECK_STATUS");
            obj.Columns.Add("ACTIVE");
            obj.Columns.Add("TRX_DATE");
            obj.Columns.Add("TRX_USER_KEY");
            obj.Columns.Add("TRX_USER_SERIAL_KEY", typeof(int));
            obj.Columns.Add("DATA_SOURCE");
            return obj;
        }

        public void SqlExecute(DataTable data)
        {
            throw new NotImplementedException();
        }
    }
}