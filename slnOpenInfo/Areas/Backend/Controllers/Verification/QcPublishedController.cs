using IP_Web.DataAccess.IP;
using IP_Web.Extension.Pagination;
using IP_Web.ReportBase.ActionFilter;
using IP_Web.ReportBase.DataRequest;
using IP_Web.ReportBase.FormModel;
using OpenData.ActionFilter;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Data.SqlClient;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace OpenData.Areas.Backend.Controllers.Verification
{
    [Authorize]
    [SessionExpireFilter]
    [CreateMenu]
    public class QcPublishedController : Controller
    {
        private IPEntities db = new IPEntities();

        public FormModel<SYS_B_UNIVERSITY> FormModel { get; }

        private const int PageSize = 10;

        public QcPublishedController()
        {
            FormModel = new FormModel<SYS_B_UNIVERSITY>();
            FormModel.ControllerName = "QcPublished";
            FormModel.DisplayForm = "_PublishedList";
            FormModel.AddNewForm = "";
            FormModel.EditForm = "PublishedEdit";
            FormModel.DeleteForm = "";
            FormModel.FormName = "出版品檢核";
            FormModel.IsDetialEditForm = false;
        }

        public static SelectList PageSizeSelectList()
        {
            var pageSizes = new List<string> { "10", "50", "100" };
            return new SelectList(pageSizes, "Value");
        }

        // GET: Paper
        public ActionResult Index()
        {
            int Page = 1;
            string UNIVERSITY_ID = string.Empty;
            //IPPager customPager = new IPPager();
            var UniversityList = db.SYS_B_UNIVERSITY.Where(U => U.IMPORT_TYPE == "FIRST" && U.ACTIVE.Equals("N") && U.TRX_DATE.Contains("2018")).AsNoTracking().ToList();

            //        var UniversityList = db.SYS_B_UNIVERSITY.Join(db.SYS_B_PERIOD
            //, u => u.RPT_MST_KEY,//主表要join的值
            //    p => p.PERIOD_KEY,//次表要join的值
            //    (u, p) => new SYS_B_UNIVERSITY
            //    {
            //        UNIVERSITY_KEY = u.UNIVERSITY_KEY,
            //        UNIVERSITY_ID = u.UNIVERSITY_ID,
            //        UNIVERSITY_KIND = u.UNIVERSITY_KIND,
            //        UNIVERSITY_TYPE = u.UNIVERSITY_TYPE,
            //        UNIVERSITY_NAME = u.UNIVERSITY_NAME,
            //    }).Where(U => U.IMPORT_TYPE == "FIRST" && U.ACTIVE.Equals("N")).AsNoTracking().ToList();

            if (string.IsNullOrEmpty(UNIVERSITY_ID))
            {
                //customPager = new IPPager { PageIndex = Page, PageSize = PageSize, ItemTotalCount = UniversityList.AsQueryable().Count() };
                FormModel.DataList = UniversityList.AsParallel().OrderBy(p => p.UNIVERSITY_ID).AsPagination(Page);
                //UniversityList = UniversityList.AsParallel().OrderBy(p => p.UNIVERSITY_ID).Skip((Page - 1) * PageSize).Take(PageSize).ToList();
            }
            else
            {
                //customPager = new IPPager { PageIndex = Page, PageSize = PageSize, ItemTotalCount = UniversityList.Where(p => p.UNIVERSITY_ID == UNIVERSITY_ID).AsQueryable().Count() };
                FormModel.DataList = UniversityList.AsParallel().OrderBy(p => p.UNIVERSITY_ID).AsPagination(Page);
            }

            //ViewData["customPager"] = customPager;
            ViewData["Page"] = Page;
            ViewData["PageSize"] = PageSize;
            ViewData["ddlUniversity"] = UNIVERSITY_ID;
            return View(FormModel);
        }

        [PagingAttribute]
        public async Task<ActionResult> Read(FormDataRequest Parameter)
        {
            var UniversityList = await db.SYS_B_UNIVERSITY.Where(U => U.IMPORT_TYPE == "FIRST" && U.ACTIVE.Equals("N") && U.TRX_DATE.Contains("2018")).AsNoTracking().ToListAsync();
            FormModel.DataList = UniversityList.AsParallel().OrderBy(p => p.UNIVERSITY_ID).AsPagination(Parameter.PageNumber);
            ViewData["Page"] = Parameter.PageNumber;
            ViewData["PageSize"] = PageSize;
            return PartialView(FormModel.DisplayForm, FormModel);
        }

        public async Task<ActionResult> Edit(FormDataRequest Parameter)
        {
            if (Parameter.PrimaryKey == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            var UniversityList = await db.SYS_B_UNIVERSITY
                        //.Include(p => p.PaperList)
                        .Where(p => p.UNIVERSITY_KEY == Parameter.PrimaryKey)
                        .SingleAsync();
            ViewData["DATE"] = SelectDetail(UniversityList.UNIVERSITY_KEY);
            ViewData["AREA"] = SelectArea(UniversityList.UNIVERSITY_KEY);
            ViewData["UniManager"] = SelectUniManager(UniversityList.UNIVERSITY_KEY);
            ViewData["COL"] = SelectCollege(UniversityList.UNIVERSITY_KEY);
            ViewData["UNIDET"] = SelectUnitDetail(UniversityList.UNIVERSITY_KEY);

            if (UniversityList == null)
            {
                return HttpNotFound();
            }
            return View(FormModel.EditForm, UniversityList);
        }

        public async Task<ActionResult> AjaxCheck(string UNIVERSITY_ID, int Page, string TYPE)
        {
            switch (TYPE)
            {
                case "BEGIN":
                    var BeginList = db.SYS_RPT_TEACHER_QUERY_TEMP.Where(T => T.UNIVERSITY_ID == UNIVERSITY_ID).Where(T => T.CHECK_STATUS == "N").ToList();

                    string Sql = string.Format(@"INSERT INTO SYS_RPT_TEACHER_QUERY_TEMP
(
[TEACHER_QUERY_KEY]
      ,[TEACHER_QUERY_SERIAL_KEY]
      ,[UKIND]
      ,[UTYPE]
      ,[UNIVERSITY_ID]
      ,[UNIVERSITY_KIND]
      ,[UNIVERSITY_TYPE]
      ,[UNIVERSITY_NAME]
      ,[DEPARTMENT_ID]
      ,[DEPARTMENT_NAME]
      ,[REGULAR]
      ,[POSITION]
      ,[TRANSFER]
      ,[RANKNO]
      ,[RANK]
      ,[TEACHER_NAME]
      ,[EXPERTISE]
      ,[WEB_ADDRESS]
      ,[ACTIVE]
      ,[TRX_DATE]
      ,[TRX_USER_KEY]
      ,[TRX_USER_SERIAL_KEY]
      ,[CHECK_STATUS]
)
SELECT [TEACHER_QUERY_KEY]
      ,[TEACHER_QUERY_SERIAL_KEY]
      ,[UKIND]
      ,[UTYPE]
      ,[UNIVERSITY_ID]
      ,[UNIVERSITY_KIND]
      ,[UNIVERSITY_TYPE]
      ,[UNIVERSITY_NAME]
      ,[DEPARTMENT_ID]
      ,[DEPARTMENT_NAME]
      ,[REGULAR]
      ,[POSITION]
      ,[TRANSFER]
      ,[RANKNO]
      ,[RANK]
      ,[TEACHER_NAME]
      ,[EXPERTISE]
      ,[WEB_ADDRESS]
      ,[ACTIVE]
      ,[TRX_DATE]
      ,[TRX_USER_KEY]
      ,[TRX_USER_SERIAL_KEY]
      ,[CHECK_STATUS] FROM SYS_RPT_TEACHER_QUERY WHERE CHECK_STATUS='N' AND
       UNIVERSITY_ID
      IN ('{0}')", UNIVERSITY_ID);
                    string msg = string.Empty;
                    db.Database.ExecuteSqlCommand(Sql, null);
                    //Agent_Conn.ActiveucClient.SQLExec(Sql, 1, out msg);
                    break;

                case "COMPLETE":
                    var CompleteList = db.SYS_RPT_TEACHER_QUERY_TEMP.Where(T => T.UNIVERSITY_ID == UNIVERSITY_ID).Where(T => T.CHECK_STATUS == "Y").ToList();
                    foreach (SYS_RPT_TEACHER_QUERY_TEMP t in CompleteList)
                    {
                        SYS_RPT_TEACHER_QUERY OriTeacher = db.SYS_RPT_TEACHER_QUERY.Find(t.TEACHER_QUERY_KEY);
                        OriTeacher.CHECK_STATUS = "Y";
                        db.Entry(OriTeacher).State = EntityState.Modified;
                        db.SYS_RPT_TEACHER_QUERY_TEMP.Remove(t);
                        await db.SaveChangesAsync();
                    }
                    break;
            }
            db.SaveChanges();
            return Json(new { isok = true, Page = Page });
        }

        private string SelectDetail(string UNIID)
        {
            DataTable dt = new DataTable();
            string sql = string.Format(@"SELECT UD.* FROM SYS_B_UNIVERSITY U
 INNER JOIN SYS_B_UNIVERSITY_DETAIL UD ON U.UNIVERSITY_KEY=UD.UNIVERSITY_KEY
 WHERE U.UNIVERSITY_KEY ='{0}'
 ORDER BY UD.DATE ", UNIID);
            var cmd = db.Database.Connection.CreateCommand();
            cmd.CommandText = sql;
            cmd.Connection.Open();
            dt.Load(cmd.ExecuteReader());
            cmd.Connection.Close();
            var names = from DataRow row in dt.Rows
                        select (string)row["DATE"];
            string[] arr = names.ToArray();
            string str = string.Join("、", arr);
            return str;
        }

        private DataTable SelectArea(string UNIID)
        {
            DataTable dt = new DataTable();
            string sql = string.Format(@"  SELECT A.*  FROM SYS_B_UNIVERSITY U
 INNER JOIN SYS_B_UNIVERSITY_AREA A ON U.UNIVERSITY_KEY=A.UNIVERSITY_KEY
 WHERE U.UNIVERSITY_KEY='{0}'
 ORDER BY A.UNIVERSITY_TYPE ", UNIID);
            var cmd = db.Database.Connection.CreateCommand();
            cmd.CommandText = sql;
            cmd.Connection.Open();
            dt.Load(cmd.ExecuteReader());
            cmd.Connection.Close();
            //dt = db.Database.SqlQuery<DataTable>(sql, new SqlParameter("UNIVERSITY_KEY", UNIID)).FirstOrDefault();
            //dt = Agent_Conn.ActiveucClient.GetDataReader(sql, "SYS_B_UNIVERSITY_AREA");
            return dt;
        }

        private DataTable SelectUniManager(string UNIID)
        {
            DataTable dt = new DataTable();
            string sql = string.Format(@"

SELECT A.G_ORGAN,A.TEACHER_NAME,A.PHONE,A.EXTENSION,A.FAX,A.EMAIL FROM (
SELECT A.G_ORGAN,A.TEACHER_NAME,A.EMAIL,A.PHONE,A.EXTENSION,A.FAX,A.SEQ FROM (

SELECT DISTINCT RRA.UNIVERSITY_KEY,RRA.UNIVERSITY_ID,RRA.UNIVERSITY_TYPE,RRA.UNIVERSITY_NAME,RRA.JOB_TITLE,RRA.ORGAN,RE.ORGANE AS R_ORGAN,RRA.SEQ,RE.ORGAN_SEQ,RRA.COUNT
,RRA.G_ORGAN,RRA.TEACHER_NAME,RRA.EMAIL,RRA.PHONE,RRA.EXTENSION,RRA.FAX
 FROM ORAGAN_RELATION RE

 LEFT JOIN (

SELECT U.UNIVERSITY_KEY,U.UNIVERSITY_ID,U.UNIVERSITY_TYPE,UNIVERSITY_NAME,T.JOB_TITLE,T.ORGAN,RE.ORGANE AS R_ORGAN,
CASE WHEN T.JOB_TITLE LIKE '%副%' THEN  RE.SEQ+1 ELSE RE.SEQ END AS SEQ
,COUNT(*) AS COUNT
,T.ORGAN+T.JOB_TITLE AS G_ORGAN,T.TEACHER_NAME,T.EMAIL,T.AREA_PHONE_NUMBER+'-'+T.PHONE AS PHONE,T.EXTENSION,T.AREA_FAX_NUMBER+'-'+T.FAX AS FAX
FROM ORAGAN_RELATION RE
LEFT OUTER JOIN SYS_B_TEACHER T ON RE.R_ORGAN=T.ORGAN
INNER JOIN SYS_B_UNI_TEA UT ON T.TEACHER_KEY=UT.TEACHER_KEY
INNER JOIN SYS_B_UNIVERSITY U ON UT.UNIVERSITY_KEY=U.UNIVERSITY_KEY
WHERE T.TEACHER_TYPE='Manager' AND U.IMPORT_TYPE='FIRST'
GROUP BY U.UNIVERSITY_KEY,U.UNIVERSITY_ID,U.UNIVERSITY_TYPE,UNIVERSITY_NAME,T.JOB_TITLE,T.ORGAN,RE.ORGANE,RE.SEQ,T.TEACHER_NAME,T.EMAIL,T.AREA_PHONE_NUMBER,T.PHONE,T.EXTENSION,T.AREA_FAX_NUMBER,T.FAX
 HAVING COUNT(*) > 0) RRA ON RE.ORGANE =RRA.R_ORGAN

UNION ALL

SELECT A.UNIVERSITY_KEY,A.UNIVERSITY_ID,A.UNIVERSITY_TYPE,A.UNIVERSITY_NAME,A.JOB_TITLE,A.ORGAN,'校長' AS R_ORGAN,0 AS SEQ,0 AS ORGAN_SEQ,A.COUNT
,A.G_ORGAN,A.TEACHER_NAME,A.EMAIL,A.PHONE,A.EXTENSION,A.FAX
FROM (
SELECT U.UNIVERSITY_KEY,U.UNIVERSITY_ID,U.UNIVERSITY_TYPE,UNIVERSITY_NAME,T.JOB_TITLE,T.ORGAN,COUNT(*) AS COUNT
,T.JOB_TITLE AS G_ORGAN,T.TEACHER_NAME,T.EMAIL,T.AREA_PHONE_NUMBER+'-'+T.PHONE AS PHONE,T.EXTENSION,T.AREA_FAX_NUMBER+'-'+T.FAX AS FAX
FROM SYS_B_UNIVERSITY U
INNER JOIN SYS_B_UNI_TEA UT ON U.UNIVERSITY_KEY=UT.UNIVERSITY_KEY
INNER JOIN SYS_B_TEACHER T ON T.TEACHER_KEY=UT.TEACHER_KEY
WHERE T.TEACHER_TYPE='President' AND U.IMPORT_TYPE='FIRST'
GROUP BY U.UNIVERSITY_KEY,U.UNIVERSITY_ID,U.UNIVERSITY_TYPE,UNIVERSITY_NAME,T.JOB_TITLE,T.ORGAN
,T.TEACHER_NAME,T.EMAIL,T.AREA_PHONE_NUMBER,T.PHONE,T.EXTENSION,T.AREA_FAX_NUMBER,T.FAX
 HAVING COUNT(*) > 0) A

UNION ALL

SELECT B.UNIVERSITY_KEY,B.UNIVERSITY_ID,B.UNIVERSITY_TYPE,B.UNIVERSITY_NAME,B.JOB_TITLE,B.ORGAN,'副校長' AS R_ORGAN,1 AS SEQ,1 AS ORGAN_SEQ,B.COUNT
,B.G_ORGAN,B.TEACHER_NAME,B.EMAIL,B.PHONE,B.EXTENSION,B.FAX
FROM (
SELECT U.UNIVERSITY_KEY,U.UNIVERSITY_ID,U.UNIVERSITY_TYPE,UNIVERSITY_NAME,T.JOB_TITLE,T.ORGAN,COUNT(*) AS COUNT
,T.JOB_TITLE AS G_ORGAN,T.TEACHER_NAME,T.EMAIL,T.AREA_PHONE_NUMBER+'-'+T.PHONE AS PHONE,T.EXTENSION,T.AREA_FAX_NUMBER+'-'+T.FAX AS FAX
FROM SYS_B_UNIVERSITY U
INNER JOIN SYS_B_UNI_TEA UT ON U.UNIVERSITY_KEY=UT.UNIVERSITY_KEY
INNER JOIN SYS_B_TEACHER T ON T.TEACHER_KEY=UT.TEACHER_KEY
WHERE T.TEACHER_TYPE='V_President'  AND U.IMPORT_TYPE='FIRST'
GROUP BY U.UNIVERSITY_KEY,U.UNIVERSITY_ID,U.UNIVERSITY_TYPE,UNIVERSITY_NAME,T.JOB_TITLE,T.ORGAN
,T.TEACHER_NAME,T.EMAIL,T.AREA_PHONE_NUMBER,T.PHONE,T.EXTENSION,T.AREA_FAX_NUMBER,T.FAX HAVING COUNT(*) > 0)B
) A
WHERE A.UNIVERSITY_KEY='{0}'

UNION ALL

SELECT T.ORGAN+T.JOB_TITLE AS ORGAN,T.TEACHER_NAME,T.EMAIL,T.AREA_PHONE_NUMBER+'-'+T.PHONE AS PHONE,T.EXTENSION,T.AREA_FAX_NUMBER+'-'+T.FAX AS FAX,99 AS SEQ
FROM SYS_B_UNIVERSITY U
INNER JOIN SYS_B_UNI_TEA UT ON U.UNIVERSITY_KEY=UT.UNIVERSITY_KEY
INNER JOIN SYS_B_TEACHER T ON UT.TEACHER_KEY =T.TEACHER_KEY
LEFT JOIN SYS_B_UNIT UU ON U.UNIVERSITY_KEY=UU.UNIVERSITY_KEY AND T.ORGAN=UU.UNIT_NAME
WHERE
T.TEACHER_TYPE='Manager' AND U.UNIVERSITY_KEY='{0}' AND U.IMPORT_TYPE='FIRST' AND UNIT_TYPE='Admin' AND ORGAN NOT IN
(
SELECT A.ORGAN FROM (

SELECT DISTINCT RRA.UNIVERSITY_KEY,RRA.UNIVERSITY_ID,RRA.UNIVERSITY_TYPE,RRA.UNIVERSITY_NAME,RRA.JOB_TITLE,RRA.ORGAN,RE.ORGANE AS R_ORGAN,RRA.SEQ,RE.ORGAN_SEQ,RRA.COUNT
 FROM ORAGAN_RELATION RE

 LEFT JOIN (

SELECT U.UNIVERSITY_KEY,U.UNIVERSITY_ID,U.UNIVERSITY_TYPE,UNIVERSITY_NAME,T.JOB_TITLE,T.ORGAN,RE.ORGANE AS R_ORGAN,
CASE WHEN T.JOB_TITLE LIKE '%副%' THEN  RE.SEQ+1 ELSE RE.SEQ END AS SEQ
,COUNT(*) AS COUNT
FROM ORAGAN_RELATION RE
LEFT OUTER JOIN SYS_B_TEACHER T ON RE.R_ORGAN=T.ORGAN
INNER JOIN SYS_B_UNI_TEA UT ON T.TEACHER_KEY=UT.TEACHER_KEY
INNER JOIN SYS_B_UNIVERSITY U ON UT.UNIVERSITY_KEY=U.UNIVERSITY_KEY
WHERE
T.TEACHER_TYPE='Manager' AND U.IMPORT_TYPE='FIRST'
GROUP BY U.UNIVERSITY_KEY,U.UNIVERSITY_ID,U.UNIVERSITY_TYPE,UNIVERSITY_NAME,T.JOB_TITLE,T.ORGAN,RE.ORGANE,RE.SEQ HAVING COUNT(*) > 0) RRA ON RE.ORGANE =RRA.R_ORGAN

UNION ALL

SELECT A.UNIVERSITY_KEY,A.UNIVERSITY_ID,A.UNIVERSITY_TYPE,A.UNIVERSITY_NAME,A.JOB_TITLE,A.ORGAN,'校長' AS R_ORGAN,0 AS SEQ,0 AS ORGAN_SEQ,A.COUNT FROM (
SELECT U.UNIVERSITY_KEY,U.UNIVERSITY_ID,U.UNIVERSITY_TYPE,UNIVERSITY_NAME,T.JOB_TITLE,T.ORGAN,COUNT(*) AS COUNT
FROM SYS_B_UNIVERSITY U
INNER JOIN SYS_B_UNI_TEA UT ON U.UNIVERSITY_KEY=UT.UNIVERSITY_KEY
INNER JOIN SYS_B_TEACHER T ON T.TEACHER_KEY=UT.TEACHER_KEY
WHERE T.TEACHER_TYPE='Manager' AND U.IMPORT_TYPE='FIRST'
AND (
T.JOB_TITLE LIKE '%校長%'
AND T.JOB_TITLE NOT LIKE '%副校長%'
)
GROUP BY U.UNIVERSITY_KEY,U.UNIVERSITY_ID,U.UNIVERSITY_TYPE,UNIVERSITY_NAME,T.JOB_TITLE,T.ORGAN HAVING COUNT(*) > 0) A

UNION ALL

SELECT B.UNIVERSITY_KEY,B.UNIVERSITY_ID,B.UNIVERSITY_TYPE,B.UNIVERSITY_NAME,B.JOB_TITLE,B.ORGAN,'副校長' AS R_ORGAN,1 AS SEQ,1 AS ORGAN_SEQ,B.COUNT FROM (
SELECT U.UNIVERSITY_KEY,U.UNIVERSITY_ID,U.UNIVERSITY_TYPE,UNIVERSITY_NAME,T.JOB_TITLE,T.ORGAN,COUNT(*) AS COUNT
FROM SYS_B_UNIVERSITY U
INNER JOIN SYS_B_UNI_TEA UT ON U.UNIVERSITY_KEY=UT.UNIVERSITY_KEY
INNER JOIN SYS_B_TEACHER T ON T.TEACHER_KEY=UT.TEACHER_KEY
WHERE T.TEACHER_TYPE='Manager' AND U.IMPORT_TYPE='FIRST'
AND (
T.JOB_TITLE LIKE '%副校長%'
)
GROUP BY U.UNIVERSITY_KEY,U.UNIVERSITY_ID,U.UNIVERSITY_TYPE,UNIVERSITY_NAME,T.JOB_TITLE,T.ORGAN HAVING COUNT(*) > 0)B
) A
WHERE A.UNIVERSITY_KEY='{0}'
)
)A
ORDER BY A.SEQ, A.G_ORGAN COLLATE Chinese_PRC_Stroke_ci_as

", UNIID);
            var cmd = db.Database.Connection.CreateCommand();
            cmd.CommandText = sql;
            cmd.Connection.Open();
            dt.Load(cmd.ExecuteReader());
            cmd.Connection.Close();
            //dt = db.Database.SqlQuery<DataTable>(sql, new SqlParameter("UNIVERSITY_KEY", UNIID)).FirstOrDefault();
            //dt = Agent_Conn.ActiveucClient.GetDataReader(sql, "UNI_MANAGER");
            return dt;
        }

        private DataTable SelectCollege(string UNIID)
        {
            DataTable dt = new DataTable();
            string sql = string.Format(@"    SELECT C.* FROM SYS_B_UNIVERSITY U
INNER JOIN SYS_B_COLLEGE C ON U.UNIVERSITY_KEY=C.UNIVERSITY_KEY
 WHERE U.UNIVERSITY_KEY='{0}' AND U.IMPORT_TYPE ='FIRST'", UNIID);
            var cmd = db.Database.Connection.CreateCommand();
            cmd.CommandText = sql;
            cmd.Connection.Open();
            dt.Load(cmd.ExecuteReader());
            cmd.Connection.Close();
            //dt = db.Database.SqlQuery<DataTable>(sql, new SqlParameter("UNIVERSITY_KEY", UNIID)).FirstOrDefault();
            //dt = Agent_Conn.ActiveucClient.GetDataReader(sql, "SYS_B_COLLEGE");
            return dt;
        }

        public static DataTable NewSelectCollegeDetail(string UNIID, string COLKEY)
        {
            IPEntities db = new IPEntities();
            DataTable dt = new DataTable();
            string sql = string.Format(@"SELECT
DISTINCT UNIVERSITY_ID, UNIVERSITY_NAME, COLLEGE_KEY
, COLLEGE_NAME, DEPARTMENT_KEY,DEPARTMENT_ID, DEPARTMENT_NAME,
DEP_DET_NAME
,JOB_TITLE,TEACHER_NAME,PHONE,EXTENSION,FAX,EMAIL
FROM
(

SELECT U.UNIVERSITY_ID,U.UNIVERSITY_NAME,C.COLLEGE_KEY,C.COLLEGE_NAME,'' AS DEPARTMENT_KEY,''AS DEPARTMENT_ID,C.COLLEGE_NAME AS DEPARTMENT_NAME
,''AS DEP_DET_NAME
,T.JOB_TITLE,T.TEACHER_NAME,T.AREA_PHONE_NUMBER+'-'+T.PHONE AS PHONE,T.EXTENSION,T.AREA_FAX_NUMBER+'-'+T.FAX AS FAX,T.EMAIL
FROM SYS_B_UNIVERSITY U
INNER JOIN SYS_B_COLLEGE C ON U.UNIVERSITY_KEY=C.UNIVERSITY_KEY
INNER JOIN SYS_B_COL_TEA CT ON C.COLLEGE_KEY=CT.COLLEGE_KEY
INNER JOIN SYS_B_TEACHER T ON CT.TEACHER_KEY=T.TEACHER_KEY AND T.TEACHER_TYPE='Manager'
WHERE U.UNIVERSITY_KEY = '{0}' AND C.COLLEGE_KEY='{1}' AND U.IMPORT_TYPE ='FIRST'
UNION ALL
SELECT DISTINCT U.UNIVERSITY_ID, UNIVERSITY_NAME, C.COLLEGE_KEY
 , COLLEGE_NAME, DEP.DEPARTMENT_KEY, DEP.DEPARTMENT_ID, DEPARTMENT_NAME
  ,STUFF ((SELECT '、' +QUERY_EDU_SYSTEM FROM (
  SELECT DISTINCT TOP 20  A.QUERY_EDU_SYSTEM,A.SORING_CODE FROM
  (
   SELECT DISTINCT TOP 20  QE.QUERY_EDU_SYSTEM,QE.SORING_CODE
  FROM SYS_B_DEP_DET S
  LEFT JOIN SYS_SYSTEM_DET D ON S.DEP_DET_ID=D.SYSTEM_DET_KEY
  LEFT JOIN SYS_QUERY_EDU_SYSTEM QE ON D.SCHOOL_SYSTEM=QE.BASIC_EDU_SYSTEM
  WHERE S.DEPARTMENT_KEY =DEP.DEPARTMENT_KEY  AND S.STATUS='Y'
 )A ORDER BY A.SORING_CODE)A
  FOR XML PATH('')),1,1,'') AS DEP_DET_NAME
 ,T.JOB_TITLE,T.TEACHER_NAME,T.AREA_PHONE_NUMBER+'-'+T.PHONE AS PHONE,T.EXTENSION,T.AREA_FAX_NUMBER +'-'+T.FAX AS FAX,T.EMAIL
 FROM SYS_B_UNIVERSITY U
 INNER JOIN SYS_B_COLLEGE C ON U.UNIVERSITY_KEY = C.UNIVERSITY_KEY
 INNER JOIN SYS_B_COLLEGE_GROUP CG ON C.COLLEGE_KEY = CG.COLLEGE_KEY
 INNER JOIN SYS_B_DEPARTMENT DEP ON CG.DEPARTMENT_KEY = DEP.DEPARTMENT_KEY
 LEFT JOIN
 (SELECT D.DEPARTMENT_KEY,T.* FROM SYS_B_TEACHER T
 INNER JOIN SYS_B_DEP_TEA DT ON T.TEACHER_KEY=DT.TEACHER_KEY
 INNER JOIN SYS_B_DEPARTMENT D ON DT.DEPARTMENT_KEY=D.DEPARTMENT_KEY
 WHERE T.TEACHER_TYPE='Manager') T ON DEP.DEPARTMENT_KEY=T.DEPARTMENT_KEY
 LEFT JOIN SYS_B_DEP_DET DD ON DEP.DEPARTMENT_KEY = DD.DEPARTMENT_KEY
 LEFT JOIN SYS_SYSTEM_DET SD on DD.DEP_DET_ID = SD.SYSTEM_DET_KEY
WHERE
U.UNIVERSITY_KEY = '{0}' AND C.COLLEGE_KEY='{1}' AND
DD.STATUS='Y' AND U.IMPORT_TYPE ='FIRST'
) N
ORDER BY N.UNIVERSITY_ID,N.COLLEGE_NAME,N.DEPARTMENT_ID", UNIID, COLKEY);
            var cmd = db.Database.Connection.CreateCommand();
            cmd.CommandText = sql;
            cmd.Connection.Open();
            dt.Load(cmd.ExecuteReader());
            cmd.Connection.Close();
            //dt = db.Database.SqlQuery<DataTable>(sql, new SqlParameter("UNIVERSITY_KEY", UNIID)).FirstOrDefault();
            //dt = Agent_Conn.ActiveucClient.GetDataReader(Newsql, "COLLEGE_DETAIL");
            return dt;
        }

        private DataTable SelectUnitDetail(string UNIID)
        {
            DataTable dt = new DataTable();
            string sql = string.Format(@"SELECT ORGAN,T.TEACHER_NAME
,T.JOB_TITLE
,T.AREA_PHONE_NUMBER+'-'+T.PHONE AS PHONE,T.EXTENSION,T.AREA_FAX_NUMBER+'-'+T.FAX AS FAX,T.EMAIL
FROM SYS_B_UNIVERSITY U
INNER JOIN SYS_B_UNI_TEA UT ON U.UNIVERSITY_KEY=UT.UNIVERSITY_KEY
INNER JOIN SYS_B_TEACHER T ON UT.TEACHER_KEY =T.TEACHER_KEY
LEFT JOIN SYS_B_UNIT UU ON U.UNIVERSITY_KEY=UU.UNIVERSITY_KEY AND T.ORGAN=UU.UNIT_NAME
WHERE
T.TEACHER_TYPE='Manager' AND U.IMPORT_TYPE='FIRST'
AND UNIT_TYPE IN ('Science','Other')
AND U.UNIVERSITY_KEY='{0}'", UNIID);
            var cmd = db.Database.Connection.CreateCommand();
            cmd.CommandText = sql;
            cmd.Connection.Open();
            dt.Load(cmd.ExecuteReader());
            cmd.Connection.Close();
            //dt = db.Database.SqlQuery<DataTable>(sql, new SqlParameter("UNIVERSITY_KEY", UNIID)).FirstOrDefault();
            //dt = Agent_Conn.ActiveucClient.GetDataReader(sql, "UNIT_DETAIL");
            return dt;
        }

        public static DataTable SelectUnit(string UNIKEY)
        {
            IPEntities db = new IPEntities();
            DataTable dt = new DataTable();
            string unitSql = string.Format(@"SELECT U.UNIT_NAME,U.UNIT_TYPE,U.AREA_PHONE_NUMBER+'-'+U.PHONE AS PHONE,U.EXTENSION,U.AREA_FAX_NUMBER+'-'+U.FAX AS FAX,U.E_MAIL,U.WEB_ADDRESS

FROM SYS_B_UNIT U

WHERE UNIVERSITY_KEY='{0}' ", UNIKEY);
            var cmd = db.Database.Connection.CreateCommand();
            cmd.CommandText = unitSql;
            cmd.Connection.Open();
            dt.Load(cmd.ExecuteReader());
            cmd.Connection.Close();
            //dt = db.Database.SqlQuery<DataTable>(unitSql, new SqlParameter("UNIVERSITY_KEY", UNIKEY)).FirstOrDefault();
            //dt = Agent_Conn.ActiveucClient.GetDataReader(unitSql, "Unit");
            return dt;
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}