using OpenData.Helpers;
using OpenData.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Data.Entity.Infrastructure;
using System.IO;
using System.Linq;
using System.Net;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;


namespace OpenData.Controllers
{
    public class FormController : Controller
    {
        const int PageSize = 10;
        string sErrorMsg = "";       

        private ProjectEntities db = new ProjectEntities();

        #region  "小程式"

        //每頁幾筆資料
        public static SelectList PageSizeSelectList()
        {
            var pageSizes = new List<string> { "10", "50", "100" };

            return new SelectList(pageSizes, "Value");
        }

        //View 會叫這支程式.把[數字]加入千分位符號
        [ValidateInput(false)]
        public static string GetIntFormater(string strValue)
        {
            string strResult = "";
            double dblTryParse = 0;

            //先去掉空白, 後面程式就可以不加Trim()
            strValue = strValue.Trim();

            //含有~數字, 要拆開
            if (strValue.IndexOf("~") != -1)
            {
                string[] strTemp = strValue.Split('~');
               
                //[加-千分位符號]
                //10,000 ~ 20,000
                //String.Format("{0:#,##0.#####}, 
                //0:表示取後面第一個參數
                //#代表:0不顯示,其他數字則顯示
                //0代表:0和其他數字都顯示
                strResult = String.Format("{0:#,##0.#####}", double.Parse(strTemp[0].Trim())) + 
                            "~" + String.Format("{0:#,##0.#####}", double.Parse(strTemp[1].Trim()));                          

              
            }
            else
            {
                //[非數字]或[長度不足4位的數字],則不作格式化
                if (double.TryParse(strValue, out dblTryParse) == false || strValue.Length < 4)
                {
                    strResult = strValue;
                }
                else
                {
                    //[加-千分位符號]
                    strResult = String.Format("{0:#,##0.#####}", double.Parse(strValue));
                }

            }

            return strResult;


            //[數字字串]轉成[特定格式]
            //return String.Format("{0:#,##0.#####}", double.Parse(number));

            //[數字字串]轉成[特定格式]
            //return strResult;
        }

        [Route("Form/Work")]
        public ActionResult Work()
        {
            return View();
        }

        //顯示校務資訊(教學面、學務面、財務面)
        [Route("Form/AllFormList")]
        public ActionResult AllFormList()
        {
            return View();
        }

        [HttpGet]
        [Route("Form/AllFormList")]
        [ValidateInput(false)]
        public ActionResult AllFormList(string RptType)
        {
            ViewData["RptType"] = RptType;
            ViewData["HideRptType"] = RptType;

            return View();
        }
        //校務資訊-學生類目錄
        public ActionResult StudentFormList(string RptType)
        {
            ViewData["RptType"] = RptType;
            ViewData["HideRptType"] = RptType;

            return View();
        }
        //校務資訊-教職類目錄
        public ActionResult TeacherFormList(string RptType)
        {
            ViewData["RptType"] = RptType;
            ViewData["HideRptType"] = RptType;

            return View();
        }
        //校務資訊-研究類目錄
        public ActionResult ResearchFormList(string RptType)
        {
            ViewData["RptType"] = RptType;
            ViewData["HideRptType"] = RptType;

            return View();
        }
        //校務資訊-校務類目錄
        public ActionResult SchoolStuffFormList(string RptType)
        {
            ViewData["RptType"] = RptType;
            ViewData["HideRptType"] = RptType;

            return View();
        }
        //校務資訊-財務類目錄
        public ActionResult FinanceFormList(string RptType)
        {
            ViewData["RptType"] = RptType;
            ViewData["HideRptType"] = RptType;

            return View();
        }
        //[HttpGet]
        //[Route("Form/FormIndex/3")]
        //[ValidateInput(false)]
        //public ActionResult FormIndex2()
        //{
        //    ViewData["RptType"] = "財務面";

        //    return View();
        //}

        #endregion

        #region  "主程式"

        //依User點選哪一張報表
        [Route("Form/Rpt/{RPT_NAME?}")]
        [ValidateInput(false)]
        public async Task<ActionResult> Index(string RPT_NAME)
        {
            int iPage = 1;

            //建立SelectModel Class
            SelectModel cls_Select_Model = new SelectModel();

            try
            {

                //fun_Check_Class();

                //參數
                //Get_Data(string[] sYear, string[] sUniversity_ID, string[] sDepartment_ID
                //       , string sRpt_Name,int iCur_Page, int iPage_Size)

                cls_Select_Model = await Get_Data(null, null, null, null, null
                                                , null, null, null, null, null, null, null
                                                , null, null, null
                                                , RPT_NAME
                                                , 0, 0
                                                , iPage, PageSize);

               

                ViewData["Hide_Rpt_Name"] = RPT_NAME;              

                if (RPT_NAME == "Student_19_1")
                {
                    ViewBag.Year = cls_Select_Model.Form.Get_Year();

                    //新方法,必須加在父類別
                    ViewBag.Grade = cls_Select_Model.Form.Get_Grade();

                    //學制,給他預設值
                    //ViewBag.System = new SelectList("", "");
                    ViewBag.System = cls_Select_Model.Form.Get_System();

                    //學門
                    //ViewBag.Discipline = new SelectList("", "");
                    ViewBag.Discipline = cls_Select_Model.Form.Get_Discipline();

                    //學類
                    //ViewBag.Edu_Type = new SelectList("", "");
                    ViewBag.Edu_Type = cls_Select_Model.Form.Get_Edu_Type();

                    //ViewBag.Choose = new SelectList(db.Student_19_1, "no", "name", db.Student_19_1.Where(a => a.Code == 2).First().Code);

                }
                else if (RPT_NAME == "Student_17_1")
                {
                    //ViewBag.Stu17_Reg_Type = cls_Select_Model.Form.Get_Stu17_Reg_Type();
                    ViewBag.Year = cls_Select_Model.Form.Get_Year();
                    ViewBag.University_Kind = cls_Select_Model.Form.Get_University_Kind();
                    ViewBag.University_Type = cls_Select_Model.Form.Get_University_Type();
                    //ViewBag.University_Type = cls_Select_Model.Form.Get_University_Type();

                    ViewBag.Stu17_Static_DNS = cls_Select_Model.Form.Get_Stu17_Static_DNS(/*null*/);
                    ViewBag.Stu17_System_Name = cls_Select_Model.Form.Get_Stu17_System_Name();
                    ViewBag.Area= cls_Select_Model.Form.Get_Area();
                    ViewBag.Edu_Discipline = cls_Select_Model.Form.Get_Edu_Discipline();
                    ViewBag.Edu_Class = cls_Select_Model.Form.Get_Edu_Class();

                    // ViewBag.University = new SelectList("", "");
                    ViewBag.University = cls_Select_Model.Form.Get_University_Name();

                    //ViewBag.Department = new SelectList("", "");
                    ViewBag.Department = cls_Select_Model.Form.Get_Department();
                }
                else if (RPT_NAME == "Student_17_2")
                {
                    //ViewBag.Stu17_Reg_Type = cls_Select_Model.Form.Get_Stu17_Reg_Type();
                    ViewBag.Year = cls_Select_Model.Form.Get_Year();
                    ViewBag.University_Kind = cls_Select_Model.Form.Get_University_Kind();
                    ViewBag.University_Type = cls_Select_Model.Form.Get_University_Type();

                    ViewBag.Stu17_Static_DNS = cls_Select_Model.Form.Get_Stu17_Static_DNS(/*null*/);
                    ViewBag.Stu17_System_Name = cls_Select_Model.Form.Get_Stu17_System_Name();

                    //ViewBag.University = new SelectList("", "");
                    ViewBag.University = cls_Select_Model.Form.Get_University_Name();

                    //ViewBag.Department = new SelectList("", "");
                    //ViewBag.Department = cls_Select_Model.Form.Get_Department();
                }
                else if (RPT_NAME == "Teacher_01_2")
                {
                    ViewBag.Year = cls_Select_Model.Form.Get_Year();
                    ViewBag.University_Kind = cls_Select_Model.Form.Get_University_Kind();
                    ViewBag.University_Type = cls_Select_Model.Form.Get_University_Type();
                                     
                    ViewBag.University = cls_Select_Model.Form.Get_University_Name();

                }

                else
                {
                    //年度, 從SelectModel.cs, 取得年度ComboBox資料
                    ViewBag.Year = cls_Select_Model.Form.Get_Year();

                    //設立別, 從SelectModel.cs, 取得設立別ComboBox資料
                    ViewBag.University_Kind = cls_Select_Model.Form.Get_University_Kind();

                    ViewBag.University_Type = cls_Select_Model.Form.Get_University_Type();
                    //學校類別
                    //已寫死在Filter.cshtml

                    //dbSCHOOL = 對應資料庫的SYS_B_UNIVERSITY Table
                    //大學ID去掉重覆,然後排序(大學ID,大學名稱)

                    //[學校名稱]
                    //ViewBag.University = new SelectList("", "");  //20171002修改預設全選項目
                    ViewBag.University = cls_Select_Model.Form.Get_University_Name();

                    //[系所]
                    //ViewBag.Department = new SelectList("", "");   //20171002修改預設全選項目
                    ViewBag.Department = cls_Select_Model.Form.Get_Department();

                    //ViewBag.University = new SelectList(db.SCHOOL
                    //                                .OrderBy(S => S.UNIVERSITY_ID).Distinct()
                    //                                      , "UNIVERSITY_ID"
                    //                                      , "University_Name");

                    //ViewBag.Department = new SelectList(db.DEPARTMENT
                    //                                       .Where(X => X.Department_ID == "1")
                    //                                       .OrderBy(S => S.Department_ID)
                    //                                              , "Department_ID"
                    //                                              , "Department_Name");
                }

                //取得User IP, 偵錯模式無法取得IP.                 
                //ViewBag.UserIP = Request.UserHostAddress;

                //可以取得Server IP, 偵錯模式無法取得IP.
                ViewBag.ServerIP = Request.ServerVariables["LOCAL_ADDR"];



                //clsPager是一個Class
                clsPager customPager = new clsPager { PageIndex = 1, PageSize = 10, ItemTotalCount = 0 };
                ViewData["customPager"] = customPager;
                ViewData["page"] = iPage;
                ViewData["RptType"] = cls_Select_Model.Form.TableType;  //RptType=教學面,學務面,財務面
                ViewData["ShowFilter"] = cls_Select_Model.Form.ShowFilter.ToString();
                ViewData["Message"] = cls_Select_Model.Form.EmptyMessage;
            }
            catch (Exception e)
            {
                sErrorMsg = e.InnerException.Message.ToString();

            }

            //回傳Select Class給From/Filter.cshtml
            return View(cls_Select_Model);

        }

        //Filter查詢鈕 觸動(新版)
        [HttpPost]
        [Route("Form/Query_Data")]
        [ValidateInput(false)]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Query_Data(string[] sYear
                                                 , string[] sUniversity_Kind, string[] sUniversity_Type
                                                 , string[] sUniversity_ID, string[] sDepartment_Name
                                                 , string[] sGrade_ID, string[] sSystem_ID
                                                 , string[] sDiscipline_ID, string[] sEdu_Type_ID
                                                 , string[] sStu17_Reg_Type, string[] sStu17_Static_DNS
                                                 , string[] sStu17_System_Name
                                                 , string[] sArea 
                                                 , string[] sEdu_Discipline
                                                 , string[] sEdu_Class
                                                 , int iS_Reg_Percent 
                                                 , int iE_Reg_Percent
                                                 , string sRpt_Name)
        {            
            int iCur_Page = 1;       //預設第1頁
            int iPage_Size = 10;  //一頁10筆
            SelectModel cls_Select_Model = new SelectModel();
            clsPager customPager;

            try
            {
                //BaseFrom
                //取得過濾後的資料
                cls_Select_Model = await Get_Data(sYear, sUniversity_Kind, sUniversity_Type
                                                , sUniversity_ID, sDepartment_Name
                                                , sGrade_ID, sSystem_ID, sDiscipline_ID, sEdu_Type_ID
                                                , sStu17_Reg_Type, sStu17_Static_DNS, sStu17_System_Name
                                                , sArea, sEdu_Discipline, sEdu_Class
                                                , sRpt_Name
                                                , iS_Reg_Percent, iE_Reg_Percent
                                                , iCur_Page, iPage_Size);


                //var Data;
                customPager = new clsPager { PageIndex = 1, PageSize = 10, ItemTotalCount = cls_Select_Model.Form.MaterForm.Count() };

                ViewData["customPager"] = customPager;
                ViewData["page"] = iCur_Page;
                ViewData["pageSize"] = iPage_Size;

                //儲存User的過濾條件, 以便做[分頁]時, 使用User[原條件]. 而非使用[新條件]
                //ViewData["Hide_Year"] = sYear;
                //ViewData["Hide_University"] = sUniversity_ID;
                //ViewData["Hide_Department"] = sDepartment_Name;

                //ViewData["HideRegType"] = sStu17_Reg_Type;
                //ViewData["HideStu17StaticDNS"] = sStu17_Static_DNS;
                //ViewData["HideStu17SystemName"] = sStu17_System_Name;

                ViewData["Hide_Rpt_Name"] = cls_Select_Model.Form.TableEngName;
                ViewData["RptType"] = cls_Select_Model.Form.TableType;   //教學面,學務面,財務面
                ViewData["ShowFilter"] = cls_Select_Model.Form.ShowFilter.ToString();
                ViewData["Message"] = cls_Select_Model.Form.EmptyMessage;

                //判斷查詢後,是否有資料. 如果資料,則可以匯出Excel、CSV、ODS
                if (customPager.ItemTotalCount > 0)
                {
                    ViewData["DataExist"] = "Y";
                }
                else
                {
                    ViewData["DataExist"] = "N";
                }

                // Form/I_02_DataArea.cshtml
                return PartialView("I_02_DataArea", cls_Select_Model.Form);

            }
            catch (Exception e)
            {
                //如何回傳錯誤
                return PartialView("I_02_DataArea", cls_Select_Model.Form);
            }                                 
        }

        //Get_Data (新版)
        private async Task<SelectModel> Get_Data(string[] sYear
                                               , string[] sUniversity_Kind
                                               , string[] sUniversity_Type
                                               , string[] sUniversity_ID
                                               , string[] sDepartment_Name
                                               , string[] sGrade_ID
                                               , string[] sSystem_ID
                                               , string[] sDiscipline_ID
                                               , string[] sEdu_Type_ID
                                               , string[] sStu17_Reg_Type
                                               , string[] sStu17_Static_DNS
                                               , string[] sStu17_System_Name
                                               , string[] sArea
                                               , string[] sEdu_Discipline
                                               , string[] sEdu_Class
                                               , string sRpt_Name
                                               , int iS_Reg_Percent
                                               , int iE_Reg_Percent
                                               , int iCur_Page
                                               , int iPage_Size)
        {
           

            SelectModel cls_Select_Model = new SelectModel();

            try
            {
                string sClass_Name = "cls_" + sRpt_Name;

                //StaticsForm:父類別
                //RPT_NAEM (必須跟Models裡的Class Name一樣)
                cls_Select_Model.Form = Activator.CreateInstance(Type.GetType(
                                         string.Format("OpenData.Models.{0}", sClass_Name)))
                                         as StaticsForm;

                //檢查Class_Name是否存在
                //if (cls_Select_Model.Form == null)
                //{
                //    throw new Exception("在SelectModel, 找不到" + sClass_Name);
                //}               

                
                if (sRpt_Name == "Student_17_1")
                {
                    if (sStu17_Reg_Type == null)
                    {
                        return cls_Select_Model;
                    }

                    cls_Select_Model.BaseForm = await Task.Run(() => cls_Select_Model.Form
                                                                    .Stu17_Data_Filter(iPage_Size, iCur_Page, sYear
                                                                                    , sUniversity_Kind, sUniversity_Type
                                                                                    , sUniversity_ID, sDepartment_Name
                                                                                    , sStu17_Reg_Type, sStu17_Static_DNS
                                                                                    , sStu17_System_Name
                                                                                    , sArea, sEdu_Discipline, sEdu_Class
                                                                                    , iS_Reg_Percent, iE_Reg_Percent
                                                                                    ));
                                       
                }
                else if (sRpt_Name == "Student_17_2")
                {
                    if (sStu17_Reg_Type == null)
                    {
                        return cls_Select_Model;
                    }

                    cls_Select_Model.BaseForm = await Task.Run(() => cls_Select_Model.Form
                                                                    .Stu17_Data_Filter(iPage_Size, iCur_Page, sYear
                                                                                    , sUniversity_Kind, sUniversity_Type
                                                                                    , sUniversity_ID, sDepartment_Name
                                                                                    , sStu17_Reg_Type, sStu17_Static_DNS
                                                                                    , sStu17_System_Name
                                                                                    , sArea, sEdu_Discipline, sEdu_Class
                                                                                    , iS_Reg_Percent, iE_Reg_Percent
                                                                                    ));

                }
                else if (sRpt_Name == "Student_19_1")
                {

                    if (sYear == null || sGrade_ID == null || sSystem_ID == null
                        || sDiscipline_ID == null || sEdu_Type_ID == null)
                    {
                        return cls_Select_Model;
                    }

                    cls_Select_Model.BaseForm = await Task.Run(() => cls_Select_Model.Form.Data_Filter_2(iPage_Size, iCur_Page, sYear, sGrade_ID, sSystem_ID, sDiscipline_ID, sEdu_Type_ID));

                }

                //else if (sRpt_Name == "Teacher_01_2")
                //{
                //    if (sStu17_Reg_Type == null)
                //    {
                //        return cls_Select_Model;
                //    }

                //    cls_Select_Model.BaseForm = await Task.Run(() => cls_Select_Model.Form
                //                                                    .Data_Filter_Sch(iPage_Size, iCur_Page, sYear                                                                                   
                //                                                                    , sUniversity_ID
                //                                                                    ));

                //}


                else if (sRpt_Name == "New_Teacher_01_2")
                {
                    if (sYear == null || sUniversity_ID == null)
                    {
                        return cls_Select_Model;
                    }
                    if (sYear.Length == 0 || sUniversity_ID.Length == 0)
                    {
                        return cls_Select_Model;
                    }

                    cls_Select_Model.BaseForm = await Task.Run(() => cls_Select_Model.Form
                                                                    .Data_Filter_Sch(iPage_Size, iCur_Page, sYear                                                                                    
                                                                                    , sUniversity_ID
                                                                                    ));

                }

                else
                {

                    //年度或大學ID, 如果是空值, 則回傳[空的cls_Select_Model]
                    if (sYear == null || sUniversity_ID == null)
                    {
                        return cls_Select_Model;
                    }

                    if (sYear.Length == 0 || sUniversity_ID.Length == 0)
                    {
                        return cls_Select_Model;
                    }

                    //ShowFilter true:表示含[系所下拉選單], false:則沒有[系所]
                    if (cls_Select_Model.Form.ShowFilter)
                    {
                        //系所ID, 如果是空值, 則回傳[空的cls_Select_Model]
                        if (sDepartment_Name == null)
                        {
                            return cls_Select_Model;
                        }

                        if (sDepartment_Name.Length == 0)
                        {
                            return cls_Select_Model;
                        }
                    }

                    //執行 Data_Filter
                    cls_Select_Model.BaseForm = await Task.Run(() => cls_Select_Model.Form.Data_Filter(iPage_Size, iCur_Page, sYear, sUniversity_ID, sDepartment_Name));
                }
            }
            catch (Exception e)
            {
                string sErrorMsg = e.Message.ToString();
            }

            return cls_Select_Model;
        }  

        //判斷是否有[系所名稱]  
        [HttpPost]
        [Route("Form/JudgeData")]
        [ValidateInput(false)]
        public ActionResult JudgeData(int Year
                                    , string BuildType
                                    , string UnivertyType
                                    , string UniversityID
                                    , string sRpt_Name)
        {
            SelectModel cls_Select_Model = new SelectModel();

            string sClass_Name = "cls_" + sRpt_Name;

            //建立 SelectModel.cs
            cls_Select_Model.Form = Activator.CreateInstance(
                                    Type.GetType(string.Format("OpenData.Models.{0}", sClass_Name)))
                                    as StaticsForm;

            //回傳空值訊息
            ViewData["Message"] = cls_Select_Model.Form.EmptyMessage;

            //回傳Filter.cshtml
            //EmptyData回傳N, FromQueryAction.js才會呼叫GetDepartment
            return Json(cls_Select_Model.Form.EmptyData(BuildType, UnivertyType, Year, UniversityID), JsonRequestBehavior.AllowGet);

        }

        //[學校名稱]
        [HttpPost]
        [Route("Form/Get_University_ID")]
        [ValidateInput(false)]
        public ActionResult Get_University_ID(string[] sYear
                                            , string[] sUniversity_Kind
                                            , string[] sUniversity_Type
                                            , string sRpt_Name)
        {
            List<SelectListItem> obj_List_Data = new List<SelectListItem>();

            SelectModel cls_Select_Model = new SelectModel();

            string sClass_Name = "cls_" + sRpt_Name;

            cls_Select_Model.Form = Activator.CreateInstance(
                                    Type.GetType(string.Format("OpenData.Models.{0}", sClass_Name)))
                                    as StaticsForm;


            //取得[學校名稱]下拉選單資料
            obj_List_Data = cls_Select_Model.Form.Get_University_Name(sYear, sUniversity_Kind, sUniversity_Type);

            //回傳結果-FormQueryAction.js
            return Json(obj_List_Data, JsonRequestBehavior.AllowGet);

        }


        //取得[系所]
        [HttpPost]
        [Route("Form/Get_Department_ID")]
        [ValidateInput(false)]
        public ActionResult Get_Department_ID(string[] sYear, string[] sUniversity_ID, string sRpt_Name)
        {
            List<SelectListItem> obj_List_Data = new List<SelectListItem>();

            SelectModel cls_Select_Model = new SelectModel();

            string sClass_Name = "cls_" + sRpt_Name;

            cls_Select_Model.Form = Activator.CreateInstance(
                                    Type.GetType(string.Format("OpenData.Models.{0}", sClass_Name)))
                                    as StaticsForm;

            //取得[系所名稱]下拉選單資料
            obj_List_Data = cls_Select_Model.Form.Get_Department(sYear, sUniversity_ID);

            //回傳結果-FormQueryAction.js
            return Json(obj_List_Data, JsonRequestBehavior.AllowGet);
        }

        //取得[系所2]
        [HttpPost]
        [Route("Form/Get_Department_ID2")]
        [ValidateInput(false)]
        public ActionResult Get_Department_ID2(string[] sYear, string[] sUniversity_ID, string sRpt_Name)
        {
            List<SelectListItem> obj_List_Data = new List<SelectListItem>();
            StringBuilder sb = new StringBuilder();

            SelectModel cls_Select_Model = new SelectModel();

            string sClass_Name = "cls_" + sRpt_Name;

            cls_Select_Model.Form = Activator.CreateInstance(
                                    Type.GetType(string.Format("OpenData.Models.{0}", sClass_Name)))
                                    as StaticsForm;

            //取得[系所名稱]下拉選單資料
            sb.Append(cls_Select_Model.Form.Get_Department2(sYear, sUniversity_ID));

            //回傳結果-FormQueryAction.js
            return Content(sb.ToString());
        }

        //取得[學制]
        [HttpPost]
        [Route("Form/Get_System")]
        [ValidateInput(false)]
        public ActionResult Get_System(string[] sGrade_ID, string sRpt_Name)
        {
            List<SelectListItem> districtNames = new List<SelectListItem>();

            SelectModel cls_Select_Model = new SelectModel();

            string sClass_Name = "cls_" + sRpt_Name;
                       
            cls_Select_Model.Form = Activator.CreateInstance(
                           Type.GetType(string.Format("OpenData.Models.{0}", sClass_Name))
                           ) as StaticsForm;
                       
            districtNames = cls_Select_Model.Form.Get_System(sGrade_ID);

            //回傳學校名稱清單給Filter.cshtml
            return Json(districtNames, JsonRequestBehavior.AllowGet);

        }


        //[學門]
        [HttpPost]
        [Route("Form/Get_Discipline")]
        [ValidateInput(false)]
        public ActionResult Get_Discipline(string[] sYear, string[] sGrade_ID, string[] sSystem_ID, string sRpt_Name)
        {
            //int iYear,int iGrade_ID,int iSystem_ID, string sRpt_Name

            List<SelectListItem> districtNames = new List<SelectListItem>();
            SelectModel cls_Select_Model = new SelectModel();

            string sClass_Name = "cls_" + sRpt_Name;

            //建立 SelectModel.cs-
            cls_Select_Model.Form = Activator.CreateInstance(
                           Type.GetType(string.Format("OpenData.Models.{0}", sClass_Name))
                           ) as StaticsForm;

            //Get_Discipline方法
            districtNames = cls_Select_Model.Form.Get_Discipline(sYear, sGrade_ID, sSystem_ID);

            //回傳學校名稱清單給Filter.cshtml
            return Json(districtNames, JsonRequestBehavior.AllowGet);

        }

        //[學類]
        [HttpPost]
        [Route("Form/Get_Edu_Type")]
        [ValidateInput(false)]
        public ActionResult Get_Edu_Type(string[] sYear, string[] sGrade_ID
                                       , string[] sSystem_ID
                                       , string[] sDiscipline_ID
                                       , string sRpt_Name)
        {
            //int iYear,int iGrade_ID,int iSystem_ID, string sRpt_Name

            List<SelectListItem> districtNames = new List<SelectListItem>();
            SelectModel cls_Select_Model = new SelectModel();

            string sClass_Name = "cls_" + sRpt_Name;

            //建立 SelectModel.cs-
            cls_Select_Model.Form = Activator.CreateInstance(
                           Type.GetType(string.Format("OpenData.Models.{0}", sClass_Name))
                           ) as StaticsForm;

            //Get_Discipline方法
            districtNames = cls_Select_Model.Form.Get_Edu_Type(sYear, sGrade_ID, sSystem_ID, sDiscipline_ID);

            //回傳學校名稱清單給Filter.cshtml
            return Json(districtNames, JsonRequestBehavior.AllowGet);

        }


        //[註冊率-學制]
        [HttpPost]
        [Route("Form/Get_Stu17_Static_DNS")]
        [ValidateInput(false)]
        public ActionResult Get_Stu17_Static_DNS(string[] sYear, string sRpt_Name)
        {
            List<SelectListItem> obj_List_Data = new List<SelectListItem>();

            SelectModel cls_Select_Model = new SelectModel();

            string sClass_Name = "cls_" + sRpt_Name;

            cls_Select_Model.Form = Activator.CreateInstance(
                                    Type.GetType(string.Format("OpenData.Models.{0}", sClass_Name)))
                                    as StaticsForm;


            //取得[學校名稱]下拉選單資料
            obj_List_Data = cls_Select_Model.Form.Get_Stu17_Static_DNS(sYear);

            //回傳結果-FormQueryAction.js
            return Json(obj_List_Data, JsonRequestBehavior.AllowGet);

        }


        //[註冊率-領域]
        [HttpPost]
        [Route("Form/Get_Area")]
        [ValidateInput(false)]
        public ActionResult Get_Area(string[] sYear,string[] sArea, string sRpt_Name)
        {
            List<SelectListItem> obj_List_Data = new List<SelectListItem>();

            SelectModel cls_Select_Model = new SelectModel();

            string sClass_Name = "cls_" + sRpt_Name;

            cls_Select_Model.Form = Activator.CreateInstance(
                                    Type.GetType(string.Format("OpenData.Models.{0}", sClass_Name)))
                                    as StaticsForm;

            //取得[系所名稱]下拉選單資料
            obj_List_Data = cls_Select_Model.Form.Get_Area();

            //回傳結果-FormQueryAction.js
            return Json(obj_List_Data, JsonRequestBehavior.AllowGet);

        }


        //點選[某一頁],顯示這頁內容
        [Route("Form/Assign_Cur_Page")]
        [ValidateInput(false)]
        public async Task<ActionResult> Assign_Cur_Page(string sRpt_Name, int iCur_Page, int iPage_Size
                                                  , string[] sYear
                                                  , string[] sUniversity_Kind, string[] sUniversity_Type
                                                  , string[] sUniversity_ID, string[] sDepartment_Name
                                                  , string[] sGrade_ID, string[] sSystem_ID
                                                  , string[] sDiscipline_ID, string[] sEdu_Type_ID
                                                  , string[] sStu17_Reg_Type, string[] sStu17_Static_DNS
                                                  , string[] sArea  
                                                  , string[] sEdu_Discipline
                                                  , string[] sEdu_Class
                                                  , string[] sStu17_System_Name
                                                  , int iS_Reg_Percent, int iE_Reg_Percent

                                                  )
        {
            SelectModel cls_Select_Model = new SelectModel();
            clsPager customPager;

            cls_Select_Model = await Get_Data(sYear, sUniversity_Kind, sUniversity_Type
                                            , sUniversity_ID, sDepartment_Name
                                            , sGrade_ID, sSystem_ID, sDiscipline_ID
                                            , sEdu_Type_ID, sStu17_Reg_Type
                                            , sStu17_Static_DNS, sStu17_System_Name
                                            , sArea,sEdu_Discipline, sEdu_Class 
                                            , sRpt_Name
                                            , iS_Reg_Percent, iE_Reg_Percent
                                            , iCur_Page, iPage_Size);

            //MaterForm
            customPager = new clsPager { PageIndex = iCur_Page, PageSize = iPage_Size, ItemTotalCount = cls_Select_Model.Form.MaterForm.Count() };


            ViewData["customPager"] = customPager;
            ViewData["page"] = iCur_Page;
            ViewData["pageSize"] = iPage_Size;

            return PartialView("I_02_DataArea", cls_Select_Model.Form);
        }

        //顯示[一頁有多少筆 10,50,100] (新版)
        [Route("Form/Set_Page_Size")]
        [ValidateInput(false)]
        public async Task<ActionResult> Set_Page_Size(string sRpt_Name, int iCur_Page, int iPage_Size
                                                  , string[] sYear
                                                  , string[] sUniversity_Kind, string[] sUniversity_Type
                                                  , string[] sUniversity_ID, string[] sDepartment_Name
                                                  , string[] sGrade_ID, string[] sSystem_ID
                                                  , string[] sDiscipline_ID, string[] sEdu_Type_ID
                                                  , string[] sStu17_Reg_Type, string[] sStu17_Static_DNS
                                                  , string[] sArea, string[] sEdu_Discipline, string[] sEdu_Class
                                                  , int iS_Reg_Percent, int iE_Reg_Percent
                                                  , string[] sStu17_System_Name)
        {
            SelectModel cls_Select_Model = new SelectModel();
            clsPager customPager;

            cls_Select_Model = await Get_Data(sYear, sUniversity_Kind, sUniversity_Type
                                            , sUniversity_ID, sDepartment_Name
                                            , sGrade_ID, sSystem_ID, sDiscipline_ID
                                            , sEdu_Type_ID, sStu17_Reg_Type
                                            , sStu17_Static_DNS, sStu17_System_Name
                                            , sArea, sEdu_Discipline, sEdu_Class
                                            , sRpt_Name
                                            , iS_Reg_Percent, iE_Reg_Percent
                                            , iCur_Page, iPage_Size);

            //MaterForm
            customPager = new clsPager { PageIndex = iCur_Page, PageSize = iPage_Size, ItemTotalCount = cls_Select_Model.Form.MaterForm.Count() };


            ViewData["customPager"] = customPager;
            ViewData["page"] = iCur_Page;
            ViewData["pageSize"] = iPage_Size;

            return PartialView("I_02_DataArea", cls_Select_Model.Form);
        }



        [HttpGet]
        [Route("Form/Download")]
        [ValidateInput(false)]
        public virtual ActionResult Download(string file)
        {

            string sExcel_Path = Server.MapPath("~") + @"03_Excel_Template_File"
                                + @"\02_Complete_File\" + file;

            return File(sExcel_Path, "application/vnd.ms-excel", file);
        }

        //註冊率17-1 學校特色         
        public ActionResult Student_17_1_Dialog(string sCode, string sDialog_Tilte)
        {
            if (sCode != null && sCode != "")
            {
                IEnumerable<Tbl_Student_17_1> Student_17_1 = db.Student_17_1;

                Student_17_1 = (from A in db.Student_17_1
                                where sCode == A.Code.ToString()
                                select A);

                DataTable dtTemp = Student_17_1.AsDataTable();

                ViewData["Dialog_Tilte"] = sDialog_Tilte;

                ViewData["Year"] = dtTemp.Rows[0]["Year"].ToString();
                ViewData["Static_DNS_2"] = dtTemp.Rows[0]["Static_DNS_2"].ToString();
                ViewData["Department_Name"] = dtTemp.Rows[0]["Department_Name"].ToString();
                ViewData["Reg_Percent"] = dtTemp.Rows[0]["Reg_Percent"].ToString();

                ViewData["University_Name"] = dtTemp.Rows[0]["University_Name"].ToString();
                ViewData["System_Name"] = dtTemp.Rows[0]["System_Name"].ToString();

                ViewData["School_Explain"] = dtTemp.Rows[0]["School_Explain"].ToString();
                ViewData["School_WebSite"] = dtTemp.Rows[0]["School_WebSite"].ToString();

            }

            return PartialView("_Student_17_1_Dialog");

            #region "測試Code"

            //return PartialView("_Student_17_Dialog");

            //ViewData["Year"] = dtTemp.Rows[0][0].ToString();
            //ViewData["Year"] = dtTemp.Rows[0][0].ToString();
            //ViewData["Year"] = dtTemp.Rows[0][0].ToString();


            //SelectModel cls_Select_Model = new SelectModel();
            //SelectModel cls_Result = new SelectModel();

            //string sClass_Name = "cls_Student_17_2";

            ////建立 SelectModel.cs
            //cls_Select_Model.Form = Activator.CreateInstance(
            //                        Type.GetType(string.Format("OpenData.Models.{0}", sClass_Name)))
            //                        as StaticsForm;

            //cls_Select_Model.BaseForm = cls_Select_Model.Form.fun_Get_School_Explain(sCode);

            //if (cls_Select_Model.Form.FilterForm.Count() > 0)
            //{
            //    foreach (var item in cls_Select_Model.Form.FilterForm)
            //    {
            //        ViewData["Year"] = item.


            //    }
            //}

            //foreach (var item in Model)
            //{
            //            < tr >
            //                @*item裡的屬性,有分大小寫 *@
            //                < td style = "vertical-align: middle; text-align: left" >
            //                     @Html.DisplayFor(model => item.Year)
            //                 </ td >

            //ViewData["Year"] = cls_Select_Model.BaseForm;
            //ViewData["Year"] = cls_Select_Model.Form.;


            //回傳空值訊息
            //ViewData["Message"] = cls_Select_Model.Form.EmptyMessage;

            //回傳Filter.cshtml
            //EmptyData回傳N, FromQueryAction.js才會呼叫GetDepartment
            //return Json(cls_Select_Model.Form.Get_School_Explain(), JsonRequestBehavior.AllowGet);

            //return View();

            #endregion

        }

        //註冊率17-2 學校特色         
        public ActionResult Student_17_2_Dialog(string sCode, string sDialog_Tilte)
        {
            if (sCode != null && sCode != "")
            {
                IEnumerable<Tbl_Student_17_2> Student_17_2 = db.Student_17_2;

                Student_17_2 = (from A in db.Student_17_2
                                where sCode == A.Code.ToString()
                                select A);

                DataTable dtTemp = Student_17_2.AsDataTable();

                ViewData["Dialog_Tilte"] = sDialog_Tilte;

                ViewData["Year"] = dtTemp.Rows[0]["Year"].ToString();
                ViewData["Static_DNS_2"] = dtTemp.Rows[0]["Static_DNS_2"].ToString();
                //ViewData["Department_Name"] = dtTemp.Rows[0]["Department_Name"].ToString();
                ViewData["Reg_Percent"] = dtTemp.Rows[0]["Reg_Percent"].ToString();

                ViewData["University_Name"] = dtTemp.Rows[0]["University_Name"].ToString();
                ViewData["System_Name"] = dtTemp.Rows[0]["System_Name"].ToString();

                ViewData["School_Explain"] = dtTemp.Rows[0]["School_Explain"].ToString();
                //ViewData["School_WebSite"] = dtTemp.Rows[0]["School_WebSite"].ToString();

            }

            return PartialView("_Student_17_2_Dialog");

            #region "測試Code"

            //return PartialView("_Student_17_Dialog");

            //ViewData["Year"] = dtTemp.Rows[0][0].ToString();
            //ViewData["Year"] = dtTemp.Rows[0][0].ToString();
            //ViewData["Year"] = dtTemp.Rows[0][0].ToString();


            //SelectModel cls_Select_Model = new SelectModel();
            //SelectModel cls_Result = new SelectModel();

            //string sClass_Name = "cls_Student_17_2";

            ////建立 SelectModel.cs
            //cls_Select_Model.Form = Activator.CreateInstance(
            //                        Type.GetType(string.Format("OpenData.Models.{0}", sClass_Name)))
            //                        as StaticsForm;

            //cls_Select_Model.BaseForm = cls_Select_Model.Form.fun_Get_School_Explain(sCode);

            //if (cls_Select_Model.Form.FilterForm.Count() > 0)
            //{
            //    foreach (var item in cls_Select_Model.Form.FilterForm)
            //    {
            //        ViewData["Year"] = item.


            //    }
            //}

            //foreach (var item in Model)
            //{
            //            < tr >
            //                @*item裡的屬性,有分大小寫 *@
            //                < td style = "vertical-align: middle; text-align: left" >
            //                     @Html.DisplayFor(model => item.Year)
            //                 </ td >

            //ViewData["Year"] = cls_Select_Model.BaseForm;
            //ViewData["Year"] = cls_Select_Model.Form.;


            //回傳空值訊息
            //ViewData["Message"] = cls_Select_Model.Form.EmptyMessage;

            //回傳Filter.cshtml
            //EmptyData回傳N, FromQueryAction.js才會呼叫GetDepartment
            //return Json(cls_Select_Model.Form.Get_School_Explain(), JsonRequestBehavior.AllowGet);

            //return View();

            #endregion

        }

        //關閉DB
        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }

            base.Dispose(disposing);
        }

        #endregion

        #region "匯出Excel、CSV、ODS"

        //匯出Excel
        [Route("Form/Export")]
        [ValidateInput(false)]
        public async Task<ActionResult> Export(string sRpt_Name
                                              , string sFile_Type
                                              , string[] sYear
                                              , string[] sUniversity_Kind
                                              , string[] sUniversity_Type
                                              , string[] sUniversity_ID
                                              , string[] sDepartment_Name
                                              , string sGrade_Name
                                              , string sSystem_Name
                                              , string[] sDiscipline_ID
                                              , string[] sEdu_Type_ID
                                              , string[] sStu17_Reg_Type
                                              , string[] sStu17_Static_DNS
                                              , string[] sStu17_System_Name
                                              , string[] sArea, string[] sEdu_Discipline, string[] sEdu_Class
                                              , int iS_Reg_Percent, int iE_Reg_Percent
                                              )
        {    

            SelectModel cls_Select_Model = new SelectModel();
            DataTable dtTemp = new DataTable();

            string sFile_Name = "", sMain_Name = "";
            int iCur_Page = 1;
            int iPage_Size = 10;

            string sSample_File_Path = "", sSheet_Name = "", sComplete_File_Path = "";
            string sExcel_Path = "";
            string[] ar_Header = null;
            string[] ar_Columns = null;

            try
            {
                //=============================================================
                //建立cls_Select_Model和取得DataTable資料
                if (sRpt_Name.ToUpper() == "Student_15_2".ToUpper())
                {
                    //iCur_Page在此報表,特別改為-1,在取得資料時,
                    //MaterForm需要特別處理
                    iCur_Page = -1;


                    //取得資料
                    cls_Select_Model = await Get_Data(sYear, null, null, sUniversity_ID, sDepartment_Name
                                                    , null, null, null, null
                                                    , null, null, null
                                                    , null, null, null                                              
                                                    , sRpt_Name,
                                                    iS_Reg_Percent, iE_Reg_Percent,
                                                    iCur_Page, iPage_Size);

                    //將MaterForm轉為DataTable
                    dtTemp = cls_Select_Model.Form.MaterForm.AsDataTable();

                    //將DataTable欄位和列對調格式
                    cls_Select_Model.FilterDataTable = fun_Change_Format(sYear, dtTemp);

                }
                else
                {
                    //取得資料
                    cls_Select_Model = await Get_Data(sYear, null, null, sUniversity_ID, sDepartment_Name
                                                    , null, null, null, null
                                                    , sStu17_Reg_Type, sStu17_Static_DNS, sStu17_System_Name
                                                    , sArea, sEdu_Discipline, sEdu_Class
                                                    , sRpt_Name
                                                    , iS_Reg_Percent, iE_Reg_Percent
                                                    , iCur_Page, iPage_Size);

                    //將MaterForm轉為DataTable
                    cls_Select_Model.FilterDataTable = cls_Select_Model.Form.MaterForm.AsDataTable();
                }  

                //=======================================================
                //取得[主檔名]和[CSV格式]
                if (sRpt_Name.ToUpper() == "Finance_04_2_1".ToUpper() || sRpt_Name.ToUpper() == "Finance_04_2_2".ToUpper())
                {
                    if (sYear[0] == "103")
                    {
                        sMain_Name = cls_Select_Model.Form.FileName.Split('.')[0] + "_103Y";
                    }
                    else
                    {
                        sMain_Name = cls_Select_Model.Form.FileName.Split('.')[0] + "_104Y";
                    }
                }
                else
                {
                    //取得[主檔名]
                    sMain_Name = cls_Select_Model.Form.FileName.Split('.')[0];            
                }

                //[檔名]:產生完整Excel的檔案名稱
                sFile_Name = sMain_Name + "." + sFile_Type;


                if (sFile_Type.ToUpper() == "CSV")
                {
                    if ((sRpt_Name.ToUpper() == "Finance_04_2_1".ToUpper() || sRpt_Name.ToUpper() == "Finance_04_2_2".ToUpper())
                        && sYear[0] == "104")
                    {
                        //Finance_04_2_1 [104年度]-CSV格式    
                        ar_Header = cls_Select_Model.Form.Header_2.ToArray();
                        ar_Columns = cls_Select_Model.Form.Columns_2.ToArray();
                    }
                    else
                    {   
                        ar_Header = cls_Select_Model.Form.Header.ToArray();
                        ar_Columns = cls_Select_Model.Form.Columns.ToArray();
                    }
                }


                //取得Excel = 應用程式路徑 + \03_Excel_Template_File
                sExcel_Path = Server.MapPath("~") + @"03_Excel_Template_File";

                //[範本檔]路徑                
                sSample_File_Path = sExcel_Path + @"\01_Teamplate_File\";

                //[完成檔]路徑
                sComplete_File_Path = sExcel_Path + @"\02_Complete_File\";

                sSheet_Name = cls_Select_Model.Form.TableChgName;

                //===============================================================
                //產生一個FileExport Class
                FileExport clsExport = new FileExport();

                if (sRpt_Name.ToUpper() == "Student_15_2".ToUpper())
                {
                    if (sFile_Type.ToUpper() == "ODS")
                    {
                        clsExport.fun_Excel_for_Student_15_2(cls_Select_Model
                                                         , sSample_File_Path + sMain_Name + ".xlsx"
                                                         , sComplete_File_Path
                                                         , sMain_Name + ".ods"
                                                         , sSheet_Name
                                                         , sRpt_Name);
                    }
                    else if (sFile_Type.ToUpper() == "XLSX")
                    {
                        //因為Student_15_2 欄位名稱會依年度變動
                        //所以匯出Excel另外寫一支   

                        clsExport.fun_Excel_for_Student_15_2(cls_Select_Model
                                                        , sSample_File_Path + sMain_Name + ".xlsx"
                                                        , sComplete_File_Path
                                                        , sMain_Name + ".xlsx"
                                                        , sSheet_Name
                                                        , sRpt_Name);

                        //clsExport.fun_Excel_for_MS(cls_Select_Model
                        //                        , sSample_File_Path + sMain_Name + ".xlsx"
                        //                        , sComplete_File_Path
                        //                        , sMain_Name + ".xlsx"
                        //                        , sSheet_Name
                        //                        , sRpt_Name);
                    }
                    else if (sFile_Type.ToUpper() == "CSV")
                    {

                        clsExport.fun_Excel_for_Student_15_2(cls_Select_Model
                                                        , sSample_File_Path + sMain_Name + ".xlsx"
                                                        , sComplete_File_Path
                                                        , sMain_Name + ".csv"
                                                        , sSheet_Name
                                                        , sRpt_Name);

                        //產生CSV File
                        //fun_Save_To_CSV(cls_Select_Model.FilterDataTable
                        //                , sRpt_Name
                        //                , sComplete_File_Path + sMain_Name + ".csv"
                        //                , ar_Header
                        //                , ar_Columns);
                    }
                    else
                    {
                        throw new Exception("副檔名:" + sFile_Type + ", 未設定產出方式!!");
                    }

                }
                else
                {
                    if (sFile_Type.ToUpper() == "ODS")
                    {
                        clsExport.fun_Excel_for_GemBox(cls_Select_Model
                                                     , sSample_File_Path + sMain_Name + ".xlsx"
                                                     , sComplete_File_Path
                                                     , sMain_Name + ".ods"
                                                     , sSheet_Name
                                                     , sRpt_Name);                     
                    }
                    else if (sFile_Type.ToUpper() == "XLSX")
                    {
                        clsExport.fun_Excel_for_GemBox(cls_Select_Model
                                                     , sSample_File_Path + sMain_Name + ".xlsx"
                                                     , sComplete_File_Path
                                                     , sMain_Name + ".xlsx"
                                                     , sSheet_Name
                                                     , sRpt_Name);

                        //clsExport.fun_Excel_for_NPOI(cls_Select_Model
                        //                           , sSample_File_Path + sMain_Name + ".xlsx"
                        //                           , sComplete_File_Path
                        //                           , sMain_Name + ".xlsx"
                        //                           , sSheet_Name
                        //                           , sRpt_Name);
                    }
                    else if (sFile_Type.ToUpper() == "CSV")
                    {
                        clsExport.fun_Excel_for_GemBox(cls_Select_Model
                                                     , sSample_File_Path + sMain_Name + ".xlsx"
                                                     , sComplete_File_Path
                                                     , sMain_Name + ".csv"
                                                     , sSheet_Name
                                                     , sRpt_Name);
                        //產生CSV File
                        //fun_Save_To_CSV(cls_Select_Model.FilterDataTable
                        //              , sRpt_Name
                        //              , sComplete_File_Path + sMain_Name + ".csv"
                        //              , ar_Header
                        //              , ar_Columns);
                    }
                    else
                    {
                        throw new Exception("副檔名:" + sFile_Type + ", 未設定產出方式!!");
                    }
                }

            }
            catch (Exception ex)
            {
                //檔名加Error,在前端跳出錯誤訊息視窗
                sFile_Name = "Error:" + ex.Message.ToString();
            }

            return Json(sFile_Name);
        }

        public DataTable fun_Change_Format(string[] sYear, DataTable dtTemp)
        {
         
            string sUniversity_Name = "", sUniversity_ID = "";
            int iMinYear = 9999, iMaxYear = -1, iYear = 0;

            DataTable dtTemp2 = new DataTable("Generated");
            dtTemp2.Columns.Add("University_Name", typeof(String));
            dtTemp2.Columns.Add("University_ID", typeof(String));

            if (sYear.Length > 0)
            {
                //取得最大年度             
                foreach (string sTemp_Year in sYear)
                {
                    //取得最大年份
                    if (Convert.ToInt32(sTemp_Year) > iMaxYear)
                    {
                        iMaxYear = Convert.ToInt32(sTemp_Year);
                    }

                    //取得最小年份
                    if (Convert.ToInt32(sTemp_Year) < iMinYear)
                    {
                        iMinYear = Convert.ToInt32(sTemp_Year);
                    }
                }
            }

            //**********************************
            //以下程式,會使用到101年欄位造成錯誤
            //*********************************

            //最大年份還要加1,Ex:選103年,要帶出104教師人數
            //設定dtTemp2欄位名稱(學年度專任教師數)
            for (int i = (iMaxYear + 1); i >= iMinYear; i--)
            {
                dtTemp2.Columns.Add(i.ToString() + " 學年度專任教師數", typeof(String));
            }

            //設定dtTemp2欄位名稱(教師數增減比率)
            for (int i = iMaxYear; i >= iMinYear; i--)
            {
                dtTemp2.Columns.Add(i.ToString() + " 學年度專任教師數增減比率", typeof(String));
            }

            DataRow row = null;

            try
            {
                for (int i = 0; i < dtTemp.Rows.Count; i++)
                {
                    if (sUniversity_Name == "")
                    {
                        //iYear = 最大年度 + 1
                        iYear = (iMaxYear + 1);

                        sUniversity_Name = dtTemp.Rows[i]["University_Name"].ToString();
                        sUniversity_ID = dtTemp.Rows[i]["University_ID"].ToString();

                        //dtTemp2 新增一筆
                        row = dtTemp2.NewRow();
                        row["University_Name"] = sUniversity_Name;
                        row["University_ID"] = sUniversity_ID;

                        row[iYear.ToString() + " 學年度專任教師數"] = dtTemp.Rows[i]["Teacher_Num"].ToString();
                        //row[i.ToString() + " 學年度專任教師數增減比率"] = "";

                    }
                    else if (sUniversity_Name == dtTemp.Rows[i]["University_Name"].ToString())
                    {
                        row[iYear.ToString() + " 學年度專任教師數"] = dtTemp.Rows[i]["Teacher_Num"].ToString();
                        row[iYear.ToString() + " 學年度專任教師數增減比率"] = dtTemp.Rows[i]["Change_Rate"].ToString();

                    }
                    else
                    {
                        //不同[學校名稱] ===========================================

                        //將整列資料插入dtTemp2
                        //上一個[學校名稱]資料存入dtTemp2
                        dtTemp2.Rows.Add(row);
                        //===========================================
                        //iYear = 最大年度 + 1
                        iYear = (iMaxYear + 1);

                        //dtTemp2 新增一筆
                        row = dtTemp2.NewRow();

                        sUniversity_Name = dtTemp.Rows[i]["University_Name"].ToString();
                        sUniversity_ID = dtTemp.Rows[i]["University_ID"].ToString();

                        row["University_Name"] = sUniversity_Name;
                        row["University_ID"] = sUniversity_ID;

                        row[iYear.ToString() + " 學年度專任教師數"] = dtTemp.Rows[i]["Teacher_Num"].ToString();
                    }

                    iYear = iYear - 1;
                }

            }
            catch (Exception e)
            {

            }
            

            //將整列資料插入dtTemp2
            dtTemp2.Rows.Add(row);

            return dtTemp2;
        }

        //匯出CSV
        public void fun_Save_To_CSV(DataTable dtTemp, string sRpt_Name, string sFile_Path
                                  , string[] ar_sHeader, string[] ar_sColumns)
        {
            //FilePath是CSV輸出路徑
            StreamWriter obj_SW = new StreamWriter(sFile_Path, false, Encoding.Default);
            string sRow_Data = "", strTempValue = "";

            try
            {
                if (sRpt_Name.ToUpper() == "Student_15_2".ToUpper())
                {
                    //塞入欄位名稱
                    for (int xlCol = 0; xlCol < dtTemp.Columns.Count; xlCol++)
                    {
                        if (dtTemp.Columns[xlCol].ColumnName.ToUpper() == "University_Name".ToUpper())
                        {
                            sRow_Data = "學校名稱";
                        }
                        else
                        {
                            sRow_Data += "," + dtTemp.Columns[xlCol].ColumnName;
                        }
                    }

                    sRow_Data += "\n"; //換行

                    //寫入資料到csv檔案
                    obj_SW.Write(sRow_Data);

                    //===============================================
                    //讀取每一列

                    for (int xlRow = 0; xlRow < dtTemp.Rows.Count; xlRow++)
                    {
                        //清空一列資料
                        sRow_Data = "";

                        for (int xlCol = 0; xlCol < dtTemp.Columns.Count; xlCol++)
                        {
                            strTempValue = dtTemp.Rows[xlRow].ItemArray[xlCol].ToString();

                            if (dtTemp.Columns[xlCol].ColumnName.ToUpper() == "UNIVERSITY_ID")
                            {
                                sRow_Data += strTempValue.PadLeft(4, '0') + ",";
                            }
                            else
                            {
                                //如果值,有含千分位逗號,將值加雙引號
                                if (strTempValue.IndexOf(",") != -1)
                                {
                                    //格式化為strTempValue = "38,123",
                                    //反斜線+1個雙引號
                                    sRow_Data += "\"" + strTempValue + "\"" + ",";
                                }
                                else
                                {
                                    sRow_Data += strTempValue + ",";
                                }
                            }
                        }

                        sRow_Data += "\n"; //換行

                        //寫入資料到csv檔案
                        obj_SW.Write(sRow_Data);
                    }

                }
                else
                {
                    //===============================================
                    //塞入第一列欄位名稱(Header)
                    //Header依Model定義多少個,抓多少個欄位
                    foreach (string sHeader in ar_sHeader)
                    {
                        sRow_Data += sHeader + ",";
                    }

                    sRow_Data += "\n"; //換行

                    //寫入資料到csv檔案
                    obj_SW.Write(sRow_Data);

                    //===============================================
                    //讀取每一列

                    foreach (DataRow row in dtTemp.Rows)
                    {
                        //清空一列資料
                        sRow_Data = "";

                        //Columns依Model定義多少個,抓多少個欄位
                        foreach (string column in ar_sColumns)
                        {
                            strTempValue = row[column].ToString().Trim();

                            //去掉斷行符號
                            //Finance_04_2_2報表,有\n
                            strTempValue = strTempValue.Replace("\n", "");

                            if (column.ToUpper() == "UNIVERSITY_ID")
                            {
                                sRow_Data += strTempValue.PadLeft(4, '0') + ",";
                            }
                            else
                            {
                                //如果值,有含千分位逗號,將值加雙引號
                                if (strTempValue.IndexOf(",") != -1)
                                {
                                    //格式化為strTempValue = "38,123",
                                    //反斜線+1個雙引號
                                    sRow_Data += "\"" + strTempValue + "\"" + ",";
                                }
                                else
                                {
                                    sRow_Data += strTempValue + ",";
                                }
                            }
                        }

                        sRow_Data += "\n"; //換行

                        //寫入資料到csv檔案
                        obj_SW.Write(sRow_Data);

                    }
                }
            }
            catch (Exception e)
            {
                throw new Exception(e.Message.ToString());
            }
            finally
            {
                //關閉StreamWriter
                obj_SW.Dispose();
                obj_SW.Close();
            }
        }

        #endregion

        
    }
}