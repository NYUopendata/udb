using IP_Web.DataAccess.Heip;
using OpenData.Helpers;
using OpenData.Models;
using OpenData.Models.ViewModel;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Data.Entity.Infrastructure;
using System.IO;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace OpenData.Controllers
{
    public class QueryController : Controller
    {
        private HEIPEntities HeipDb = new HEIPEntities();
        private ProjectEntities db = new ProjectEntities();

        //例外錯誤訊息
        string sErrorMsg = "";

        // GET: Query
        public ActionResult Index()
        {

            IQueryable<StatISCEDViewModel> IQ_SYS_DEP_CODE = (from stat in HeipDb.STAT_ISCED
                                                              select new StatISCEDViewModel()
                                                              {
                                                                  ISCED_ID = stat.ISCED_ID,
                                                                  CHT_NAME = stat.CHT_NAME,
                                                                  COMMENT = stat.COMMENT,
                                                                  ISCED_LEVEL = stat.ISCED_LEVEL,
                                                              });
            //語法範例
            //            string areaSql = @"SELECT U.UNIVERSITY_KEY AS University_Key
            //,U.UNIVERSITY_ID AS University_Id
            //,U.UNIVERSITY_NAME AS University_Name
            //,SL1.DATA_NAME AS University_Kind
            //,SL2.DATA_NAME AS University_Type
            //,UA.ADDRESS AS Address
            //,U.WEB_ADDRESS AS Web_Address
            //FROM SYS_B_UNIVERSITY U
            //JOIN SSYS_COMBOBOX_LIST SL1 ON SL1.DATA_ID = U.UNIVERSITY_KIND AND SL1.DATA_TYPE = 'BUILD_TYPE'
            //JOIN SSYS_COMBOBOX_LIST SL2 ON SL2.DATA_ID = U.UNIVERSITY_TYPE AND SL2.DATA_TYPE = 'UNIVERSITY_TYPE'
            //JOIN SYS_B_UNIVERSITY_AREA UA ON U.UNIVERSITY_KEY=UA.UNIVERSITY_KEY AND UA.UNIVERSITY_TYPE='0' AND UA.COL_OF_LEETER='Y'
            //WHERE UA.COUNTY_ID LIKE @COUNTY_ID
            //ORDER BY SL1.SORTING_CODE,SL2.SORTING_CODE,UNIVERSITY_ID";

            //            List<NormalView> Result = db.Database.SqlQuery<NormalView>(areaSql, new SqlParameter("@COUNTY_ID", string.Format("{0}%", Filters.Area))).ToList();



            //IQ_SYS_DEP_CODE = (from A in HeipDb.STAT_ISCED
            //                       //where A.AREA_ID == "8"
            //                   select A);

            //I_SYS_DEP_CODE = (from A in db.SYS_DEP_CODE
            //                  group A by new { A.AREA_ID, A.AREA_NAME } into X
            //                  select new SYS_DEP_CODE
            //                  {
            //                      AREA_ID = X.Key.AREA_ID,
            //                      AREA_NAME = X.Key.AREA_NAME
            //                  });          

            return View(IQ_SYS_DEP_CODE);
        }
        
        //顯示學門清單      
        public ActionResult Discpline_List(string sDep_ID)
        {
            //IQueryable<StatISCEDViewModel> IQ_SYS_DEP_CODE = (from stat in HeipDb.STAT_ISCED
            //                                                  where stat.ISCED_ID.Contains(sDep_ID)
            //                                                  select new StatISCEDViewModel()
            //                                                  {
            //                                                      ISCED_ID = stat.ISCED_ID,
            //                                                      CHT_NAME = stat.CHT_NAME,
            //                                                      COMMENT = stat.COMMENT,
            //                                                      ISCED_LEVEL = stat.ISCED_LEVEL,
            //                                                  });
            //DiscplineViewModel IQ_SYS_DEP_CODE = new DiscplineViewModel();
            DiscplineViewModel IQ_SYS_DEP_CODE = new DiscplineViewModel();
            
            IQ_SYS_DEP_CODE.Discpline_List = (from stat in HeipDb.STAT_ISCED
                                                  where stat.ISCED_ID.StartsWith(sDep_ID)
                                                  select new Discpline_List
                                                  {
                                                      ISCED_ID = stat.ISCED_ID,
                                                      ISCED_NAME = stat.CHT_NAME,
                                                      COMMENT = stat.COMMENT,
                                                      ISCED_LEVEL = stat.ISCED_LEVEL
                                                  }).OrderBy(d => d.ISCED_ID).AsNoTracking();

            foreach (var item in IQ_SYS_DEP_CODE.Discpline_List.Take(1))
            {
                IQ_SYS_DEP_CODE.ISCED_ID = item.ISCED_ID;
                IQ_SYS_DEP_CODE.ISCED_NAME = item.ISCED_NAME;                        
            }
            
            return View(IQ_SYS_DEP_CODE);
        }

        //學類找學校清單
        public ActionResult Discpline_To_Sch(string Dis_ID, string Dis_Name, string sClass_ID, string sClass_Name)
        {
            ViewBag.Dis_ID = sClass_ID.Substring(0, 3);
            string disName = HeipDb.STAT_ISCED.Where(x => x.ISCED_ID.Equals(sClass_ID.Substring(0, 3))).Select(x => new { x.CHT_NAME }).SingleOrDefault().CHT_NAME;
            ViewBag.Dis_Name = disName;
            ViewBag.Class_Name = sClass_Name;            
            ViewBag.Class_ID = sClass_ID;

            IQueryable<StatSch_ViewModel> IQ_School = (from stat in HeipDb.OPENDATA_STAT_STUDENT_STATISTICS_REPORT_VIEW
                                                           //join stat_isced in HeipDb.STAT_ISCED
                                                           //on stat.DEPARTMENT_ID equals stat_isced.ISCED_ID
                                                       where stat.ISCED_ID.Contains(sClass_ID)
                                                       //group stat by new { stat.UNIVERSITY_ID, stat.D_1_COUNT, stat.D_2_COUNT, stat.DEPARTMENT_ID, stat.D_3_COUNT } into g
                                                       group stat by new { stat.UNIVERSITY_KEY, stat.UNIVERSITY_ID, stat.BUILD_TYPE_NAME, stat.UNIVERSITY_TYPE_NAME, stat.UNIVERSITY_NAME } into g
                                                       select new StatSch_ViewModel()
                                                       {
                                                           UniversityKey= g.Key.UNIVERSITY_KEY,
                                                           University_ID = g.Key.UNIVERSITY_ID,
                                                           University_Kind = g.Key.BUILD_TYPE_NAME,
                                                           University_Type = g.Key.UNIVERSITY_TYPE_NAME,
                                                           University_Name = g.Key.UNIVERSITY_NAME,
                                                           //Department_ID = stat.DEPARTMENT_ID,
                                                           //Department_Name = g.Key.D_4_COUNT,
                                                           //Department_Count=g.Count(stat.D_4_COUNT)
                                                           // Department_Count = g.Sum(x => Int32.Parse(x.DEPARTMENT_ID))
                                                           //Department_Count = g.Sum(p => p.D_7_COUNT.Value)
                                                           // Department_Count = g.Count(DEPARTMENT_ID)
                                                       });


            //(from stat in HeipDb.OPENDATA_STAT_STUDENT_STATISTICS_REPORT_VIEW
            // where stat.UNIVERSITY_ID.Equals(UNIVERSITY_ID)
            // group stat by new { stat.YEAR, stat.SEMESTER, stat.UNIVERSITY_ID } into g
            // select new Student_Sum
            // {
            //     YEAR = g.Key.YEAR.ToString(),
            //     SEMESTER = g.Key.SEMESTER.ToString(),
            //     UNIVERSITY_ID = "",
            //     UNIVERSITY_KIND = "",
            //     UNIVERSITY_TYPE = "",
            //     UNIVERSITY_NAME = "",

            //     TOTAL = g.Sum(p => p.D_6_COUNT.Value)
            //     ,
            //     MALE = g.Sum(p => p.D_7_COUNT.Value)
            //     ,
            //     FEMALE = g.Sum(p => p.D_8_COUNT.Value)
            // })

            //Sql sql = new Sql();
            //string str_sql = " select  UNIVERSITY_ID ,D_1_COUNT ,D_2_COUNT ,DEPARTMENT_ID ,count(DEPARTMENT_ID) as DEPARTMENT_count  from HEIP_DB.[HEIP].[dbo].[OPENDATA_STAT_STUDENT_STATISTICS_REPORT_VIEW]";
            //str_sql += " where department_Id like  " + "'" + sClass_ID + "'";
            //str_sql += " group by  UNIVERSITY_ID ,D_1_COUNT ,D_2_COUNT ,DEPARTMENT_ID";

            ////string str_sql = "select *,count(DEPARTMENT_ID) as DEPARTMENT_count from HEIP_DB.[HEIP].[dbo].[OPENDATA_STAT_STUDENT_STATISTICS_REPORT_VIEW] where department_Id like " + "'"+ sClass_ID+"'";
            //ViewBag.Department_Count=sql.Get_Data(str_sql, "DEPARTMENT_count");

            return View(IQ_School);
        }

        //顯示學校清單
        public ActionResult School_List(string sClass_ID)
        {

            IQueryable<BASE_FORM> IQ_Student_01 = db.Student_01;

            IEnumerable<BASE_FORM> IQ_Student_02 = db.Student_01;

            try
            {
                if (sClass_ID == null)
                {
                    sClass_ID = "1401";
                }

                //取得學類名稱
                string sClass_Name = (from A in db.SYS_DEP_CODE
                                      where A.CLASS_ID == sClass_ID
                                      select A.CLASS_NAME).First().ToString();

                //string sClass_Name = (from A in db.Discipline
                //                      where A.STATISTICS_ID.Substring(0,4) == sClass_ID
                //                      select A.First_5_Code_Name).First().ToString();

                ViewBag.Class_Name = sClass_Name;

                //依[學類編號]取得[學校名稱]和[系所名稱]
                IQ_Student_01 = (from A in db.Student_01
                                 where A.Department_ID.Substring(0, 4) == sClass_ID
                                 select A).OrderBy(P => P.University_ID).Skip(0).Take(10)
                                 .Distinct();

                IQ_Student_02 = (from P in db.Student_01
                                 group P by new
                                 {
                                     P.Year,
                                     P.University_Kind,
                                     P.University_Type,
                                     P.University_ID,
                                     P.University_Name,
                                     P.Department_ID,
                                     P.Department_Name,
                                     //P.System_Name,
                                     //P.SEQ
                                 }


                                 ).ToList().Select(X => new Tbl_Student_01_View
                                 {

                                 }).OrderBy(P => P.Year)
                                   .ThenBy(P => P.University_Kind)
                                   .ThenBy(P => P.University_Type)
                                   .ThenBy(P => P.University_ID)
                                   .ThenBy(P => P.Department_ID);

                IQ_Student_02 = (from P in db.Student_01
                                 where P.Department_ID.Substring(0, 4) == sClass_ID
                                 select new Tbl_Student_01_View
                                 {
                                     University_Kind = P.University_Kind,
                                     University_Type = P.University_Type,
                                     University_ID = P.University_ID,
                                     University_Name = P.University_Name,
                                     Department_ID = P.Department_ID,
                                     Department_Name = P.Department_Name

                                 }).Distinct();

                // BrowseView.EDU_SYSTEM_NAME = EDU_SYSTEM.AsNoTracking();



            }
            catch (Exception e)
            {
                sErrorMsg = e.InnerException.Message.ToString();

            }

            //sUniversity_Type.Contains(A.New_Uni_Type_ID.ToString())        

            return View(IQ_Student_02);
        }

        //資訊公開五大類-依[校]表冊
        public ActionResult OpenInfo_for_School(string sUniversity_ID)
        {

            IQueryable<BASE_FORM> IQ_Student_01 = db.Student_01.AsNoTracking();
            //IEnumerable<BASE_FORM> IQ_Student_02 = db.Student_01;

            try
            {

                //取得學類名稱
                string sUniversity_Name = (from A in db.Tbl_B_Uni_Name
                                           where A.New_Uni_ID == sUniversity_ID + "_A"
                                           select A.New_Uni_Name).First().ToString();

                ViewBag.University_Name = sUniversity_Name;

                //依[學類編號]取得[學校名稱]和[系所名稱]
                IQ_Student_01 = (from A in db.Student_01
                                 where A.University_ID.Substring(0, 4) == sUniversity_ID
                                 select A)
                                 .OrderBy(P => P.Year).AsNoTracking()
                                ;

                //IQ_Student_02 = (from P in db.Student_01
                //                 group P by new
                //                 {
                //                     P.Year,
                //                     P.University_Kind,
                //                     P.University_Type,
                //                     P.University_ID,
                //                     P.University_Name,
                //                     P.Department_ID,
                //                     P.Department_Name,
                //                     P.System_Name,
                //                     P.SEQ
                //                 } into X
                //                 select new
                //                 {
                //                     Year = X.Key.Year,
                //                     University_Kind = X.Key.University_Kind,
                //                     University_Type = X.Key.University_Type,
                //                     University_ID = X.Key.University_ID,
                //                     University_Name = X.Key.University_Name,
                //                     Department_ID = X.Key.Department_ID,
                //                     Department_Name = X.Key.Department_Name,
                //                     System_Name = X.Key.System_Name,
                //                     Male = X.Sum(P => P.Male),
                //                     Female = X.Sum(P => P.Female),
                //                     Total_Count = X.Sum(P => P.Total_Count),
                //                     SEQ = X.Key.SEQ

                //                 }).ToList().Select(X => new Tbl_Student_01
                //                 {
                //                     Year = X.Year,
                //                     University_Kind = X.University_Kind,
                //                     University_Type = X.University_Type,
                //                     University_ID = X.University_ID,
                //                     University_Name = X.University_Name,
                //                     Department_ID = X.Department_ID,
                //                     Department_Name = X.Department_Name,
                //                     System_Name = X.System_Name,
                //                     Male = X.Male,
                //                     Female = X.Female,
                //                     Total_Count = X.Total_Count,
                //                     SEQ = X.SEQ
                //                 }).OrderBy(P => P.Year)
                //                   .ThenBy(P => P.University_Kind)
                //                   .ThenBy(P => P.University_Type)
                //                   .ThenBy(P => P.University_ID)
                //                   .ThenBy(P => P.Department_ID)
                //                   .ThenBy(P => P.SEQ);




            }
            catch (Exception e)
            {
                sErrorMsg = e.InnerException.Message.ToString();

            }

            //sUniversity_Type.Contains(A.New_Uni_Type_ID.ToString())        

            return View(IQ_Student_01);
            //return View(IQ_Student_02);

            //return View();
        }

        //資訊公開五大類-依[系所]表冊
        public ActionResult OpenInfo_for_Deparment(string sUniversity_ID, string sDepartment_ID)
        {

            IQueryable<BASE_FORM> IQ_Student_01 = db.Student_01.AsNoTracking();
            //IEnumerable<BASE_FORM> IQ_Student_02 = db.Student_01;

            try
            {

                //取得學校名稱
                string sUniversity_Name = (from A in db.Student_01
                                           where A.University_ID.Substring(0, 4) == sUniversity_ID
                                           && A.Department_ID == sDepartment_ID
                                           select A.University_Name).First().ToString();

                //取得系所名稱
                string sDepartment_Name = (from A in db.Student_01
                                           where A.University_ID.Substring(0, 4) == sUniversity_ID
                                           && A.Department_ID == sDepartment_ID
                                           select A.Department_Name).First().ToString();


                ViewBag.University_Name = sUniversity_Name;
                ViewBag.Department_Name = sDepartment_Name;

                //依[學校、系所編號]取得[系所]
                IQ_Student_01 = (from A in db.Student_01
                                 where A.University_ID.Substring(0, 4) == sUniversity_ID
                                 && A.Department_ID == sDepartment_ID
                                 select A)
                                 .OrderBy(P => P.Year)
                                ;

                //IQ_Student_02 = (from P in db.Student_01
                //                 group P by new
                //                 {
                //                     P.Year,
                //                     P.University_Kind,
                //                     P.University_Type,
                //                     P.University_ID,
                //                     P.University_Name,
                //                     P.Department_ID,
                //                     P.Department_Name,
                //                     P.System_Name,
                //                     P.SEQ
                //                 } into X
                //                 select new
                //                 {
                //                     Year = X.Key.Year,
                //                     University_Kind = X.Key.University_Kind,
                //                     University_Type = X.Key.University_Type,
                //                     University_ID = X.Key.University_ID,
                //                     University_Name = X.Key.University_Name,
                //                     Department_ID = X.Key.Department_ID,
                //                     Department_Name = X.Key.Department_Name,
                //                     System_Name = X.Key.System_Name,
                //                     Male = X.Sum(P => P.Male),
                //                     Female = X.Sum(P => P.Female),
                //                     Total_Count = X.Sum(P => P.Total_Count),
                //                     SEQ = X.Key.SEQ

                //                 }).ToList().Select(X => new Tbl_Student_01
                //                 {
                //                     Year = X.Year,
                //                     University_Kind = X.University_Kind,
                //                     University_Type = X.University_Type,
                //                     University_ID = X.University_ID,
                //                     University_Name = X.University_Name,
                //                     Department_ID = X.Department_ID,
                //                     Department_Name = X.Department_Name,
                //                     System_Name = X.System_Name,
                //                     Male = X.Male,
                //                     Female = X.Female,
                //                     Total_Count = X.Total_Count,
                //                     SEQ = X.SEQ
                //                 }).OrderBy(P => P.Year)
                //                   .ThenBy(P => P.University_Kind)
                //                   .ThenBy(P => P.University_Type)
                //                   .ThenBy(P => P.University_ID)
                //                   .ThenBy(P => P.Department_ID)
                //                   .ThenBy(P => P.SEQ);




            }
            catch (Exception e)
            {
                sErrorMsg = e.InnerException.Message.ToString();

            }

            //sUniversity_Type.Contains(A.New_Uni_Type_ID.ToString())        

            return View(IQ_Student_01);
            //return View(IQ_Student_02);

            //return View();
        }

        //快速查詢學校/系名
        //[HttpPost]
        [ValidateInput(false)]
        //[AjaxValidateAntiForgeryTokenAttribute]
        //[Throttle(TimeUnit = TimeUnit.Minute, Count = 60)]
        public async Task<ActionResult> QuickSearch(string QUERYITEM, string KeyWord)
        {
            IQueryable<Tbl_Student_01> IQ_Student_01 = db.Student_01.AsNoTracking();
            IQueryable<Tbl_Student_01> Result = null;

            try
            {
                if (QUERYITEM == "UNINAME")
                {
                    //依[學校名稱]取得[學校清單]
                    List<string> keywordlist = new List<string>();
                    if (!string.IsNullOrEmpty(KeyWord))
                    {
                        KeyWord = KeyWord.Trim();
                        for (int i = 0; i < KeyWord.Length; i++)
                        {
                            char[] chs = KeyWord.ToCharArray();
                            keywordlist.Add(chs[i].ToString());
                        }
                    }

                    if (keywordlist.Count() != 0)
                    {
                        foreach (var obj in keywordlist)
                        {
                            Result = IQ_Student_01.Where(u => u.University_Name.Contains(obj));
                        }
                    }
                }
                else
                {
                    //依[學系名稱]取得[學校清單]
                    List<string> keywordlist = new List<string>();
                    if (!string.IsNullOrEmpty(KeyWord))
                    {
                        KeyWord = KeyWord.Trim();
                        for (int i = 0; i < KeyWord.Length; i++)
                        {
                            char[] chs = KeyWord.ToCharArray();
                            keywordlist.Add(chs[i].ToString());
                        }
                    }

                    if (keywordlist.Count() != 0)
                    {
                        Result = IQ_Student_01;

                        foreach (var obj in keywordlist)
                        {
                            Result = (from A in Result
                                      where A.Department_Name.Contains(obj)
                                      select A);
                        }

                    }
                }
            }
            catch (Exception e)
            {
                sErrorMsg = e.InnerException.Message.ToString();

            }

            return View(Result);
            //return PartialView("_QueryResult");            
        }

        public ActionResult Discipline_Dep()
        {
            return View();
        }


    }
}