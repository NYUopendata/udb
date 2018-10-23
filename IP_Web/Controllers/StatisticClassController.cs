using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using IP_Web.Models;
using IP_Web.Models;
using System.Data;
using NPOI.HSSF.UserModel;
using System.IO;
using System.Text;
using IP_Web.HtmlHelp;
using System.Reflection;
using NPOI.SS.Util;
using NPOI.HSSF.Record;
using NPOI.SS.UserModel;
using System.Linq.Expressions;
using Ionic.Zip;
using System.Web.Mvc.Html;
using System.Diagnostics;
using System.Web.Mvc.Ajax;
using Newtonsoft.Json;
using System.Collections;
using System.Threading;
using System.Web.UI.DataVisualization.Charting;
using System.Drawing;

namespace IP_Web.Controllers
{
    [MyRequireSsl]
    [SwitchSsl(Redirect = true, Mode = SwitchSsl.Protocol.https)]    
    //[CreateMenu]
    public class StatisticClassController : BaseController
    {
        [HttpGet]
        public ActionResult TestDownload()
        {            
            return View();
        }
        public const string physicPath=@"C:\TEMP\";
        public const int PageSize = 10;
        public int OrgPageSize = 10;
        public StatisticClassController()
        {
            ViewData["SiteTitle"] = SiteBase.HEIP;            
        }

        ConnDB objConn = new ConnDB();

        public static string GetIntFormater(string number)
        {
            //return String.Format("{0:#,##0.#####}", int.Parse(number));
            if(number.Contains("無資料"))
                return number;
            else
            return String.Format("{0:#,##0.#####}", double.Parse(number));
        }
        //
        //GET: /StatisticClass/

        #region 分頁功能
        private void UpdatePagerViewData(int totalPages, int totalRows, int currentPage, int pageSize)
        {
            ViewData["pagerStats"] = GenPagerStats(totalRows, currentPage, pageSize);

            if (totalPages == 1)
            {
                ViewData["isPagerVisible"] = false;
                return;
            }

            int lastPage = totalPages;

            ViewData["isPagerVisible"] = true;
            ViewData["currentPage"] = currentPage;
            ViewData["totalPages"] = totalPages;


            if (currentPage == 1)
            {
                ViewData["isFirstPage"] = true;
            }
            else
            {
                ViewData["isFirstPage"] = false;
                ViewData["previousPage"] = currentPage - 1;
            }


            if (currentPage == lastPage)
            {
                ViewData["isLastPage"] = true;
            }
            else
            {
                ViewData["isLastPage"] = false;

                ViewData["nextPage"] = currentPage + 1;
                ViewData["lastPage"] = lastPage;
            }
        }

        private string GenPagerStats(int totalRows, int currentPage, int pageSize)
        {
            int firstRow = (currentPage - 1) * pageSize + 1;
            int lastRow = Math.Min(firstRow + pageSize - 1, totalRows);

            string stats;
            if (firstRow == lastRow)
                stats = string.Format(@"共有{1}項結果", firstRow, totalRows);
            else
                stats = string.Format("共有{2}項結果", firstRow, lastRow, totalRows);

            return stats;
        }

        public static SelectList PageSizeSelectList()
        {
            var pageSizes = new List<string> {  "10", "50", "100" };
            return new SelectList(pageSizes, "Value");
        }

        private IQueryable<UniversityClass> AddQueryPaging(IQueryable<UniversityClass> query, int pageSize, int currentPage)
        {
            query = query.Skip((currentPage - 1) * pageSize)
                        .Take(pageSize);
            return query;
        }

        private IQueryable<Table> AddQuerySorting(IQueryable<Table> query, string sortField, string sortDirection)
        {
            //Used approach from http://www.singingeels.com/Articles/Self_Sorting_GridView_with_LINQ_Expression_Trees.aspx
            //instead of a long switch statement 
            var param = Expression.Parameter(typeof(Table), "Table");
            var sortExpression = Expression.Lambda<Func<Table, object>>
                                    (Expression.Convert(Expression.Property(param, sortField), typeof(object)), param);

            if (sortDirection == "Asc")
                query = query.OrderBy(sortExpression);
            else
                query = query.OrderByDescending(sortExpression);

            return query;
        }

        private void UpdateSorterViewData(string sortField, string sortDirection)
        {
            ViewData["sortField"] = sortField;
            ViewData["sortDirection"] = sortDirection;
        }

        public static string GetGridThClass<T>(ViewDataDictionary<T> viewData, string sortField)
        {
            if ((string)viewData["SortField"] != sortField)
                return "";

            if ((string)viewData["SortDirection"] == "Asc")
                return "asc";

            return "desc";
        }

        public static string GetGridThOnClick<T>(ViewDataDictionary<T> viewData, string sortField, int page)
        {
            if ((string)viewData["SortField"] == sortField && (string)viewData["SortDirection"] == "Asc")
                return "sort('" + sortField + "', 'Desc');";

            return "sort('" + sortField + "', 'Asc');";
        }
        #endregion
        public ActionResult Index()
        {
            TempData.Clear();
            return View();
        }

        #region 統計類別
        public ActionResult BasicClass()
        {
            TempData.Clear();
           return  View();
        }
        public ActionResult StudentClass()
        {
            TempData.Clear();
            return View();
        }
        public ActionResult TeacherClass()
        {
            TempData.Clear();
            return View();
        }
        public ActionResult ResearchClass()
        {
            TempData.Clear();
            return View();
        }
        public ActionResult SchoolClass()
        {
            TempData.Clear();
            return View();
        }
        public ActionResult FinanceClass()
        {
            TempData.Clear();
            return View();
        }
        
        //綜合類
        public ActionResult CompositeClass()
        {
            TempData.Clear();
            return View();
        }
        
        

        public void SetPaging(ref BrowseViewModels model, int page)
        {
            int totalRows = model.TotalResult.Count();
            int totalPages = (int)Math.Ceiling((double)totalRows / (double)10);
            if (totalPages != 1)
                model.PagerResult = model.TotalResult.Skip((page - 1) * PageSize).Take(PageSize);
            else
                model.PagerResult = model.TotalResult;
        }

        public void SetPaging(ref BrowseViewModels model, int page, int PageSize)
        {
            int totalRows = model.TotalResult.Count();
            int totalPages = (int)Math.Ceiling((double)totalRows / (double)10);
            if (totalPages != 1)
                model.PagerResult = model.TotalResult.Skip((page - 1) * PageSize).Take(PageSize);
            else
                model.PagerResult = model.TotalResult;
        }

        public void SetFormPaging(ref BrowseViewModels model, int page, int PageSize)
        {
            if (model.Form.FilterDataTable.Rows.Count == 0)
            {
                model.PagerResult = QueryModelHelper<Table>.GetQueryable(new Table(), model.Form.FilterDataTable);
                return;
            }

            int totalRows = model.Form.FilterDataTable.Rows.Count;
            int totalPages = (int)Math.Ceiling((double)totalRows / (double)10);
            DataTable Targetdt = new DataTable();
           
            if (totalPages != 1)
                Targetdt = model.Form.FilterDataTable.AsEnumerable().Skip((page - 1) * PageSize).Take(PageSize).CopyToDataTable();
            else
                Targetdt = model.Form.FilterDataTable.AsEnumerable().Skip((0) * PageSize).Take(PageSize).CopyToDataTable();
            model.PagerResult = QueryModelHelper<Table>.GetQueryable(new Table(), Targetdt);
        }

        public List<SelectListItem> CheckedBox(string[] Checked, List<SelectListItem> Checkboxlist)
        {
            if (Checked==null || Checked.Length == 0)
                return Checkboxlist;
                foreach (SelectListItem Value in Checkboxlist)
                {
                    foreach (string strCheck in Checked)
                    {
                        if (Value.Value == strCheck)
                        {
                            Value.Selected = true;
                        }
                    }
                }
                return Checkboxlist;
        }

        #region 基本資料
        public ActionResult AccountSchoolKindTypeTable1()
        {
            //記錄查詢那一表冊            
            UsingFormsLog(User.UserData.ID, ChooseSheetName("RPTO001"));

            return View();
        }

        public ActionResult AccountSchoolKindTypeTable2()
        {
            //記錄查詢那一表冊            
            UsingFormsLog(User.UserData.ID, ChooseSheetName("RPTO002"));

            return View();
        }

        public ActionResult AccountSchoolAreaTypeTable1()
        {
            //記錄查詢那一表冊            
            UsingFormsLog(User.UserData.ID, ChooseSheetName("RPTO003"));

            return View();
        }

        public ActionResult AccountSchoolAreaTypeTable2()
        {
            //記錄查詢那一表冊            
            UsingFormsLog(User.UserData.ID, ChooseSheetName("RPTO005"));

            return View();
        }

        public ActionResult School()
        {
            return View();
        }

        public ActionResult HistoryOfSchool()
        {
            //記錄查詢那一表冊            
            UsingFormsLog(User.UserData.ID, ChooseSheetName("RPTO004"));

            return View();
        }

        #endregion

        #region 學生類
        ////28.大學校院「一般生及原住民生」休、退學學生統計表(3、10月)
        //public ActionResult Student13_1()
        //{
        //    return View();
        //}
        //61.博士畢業生畢業於23學門之統計表-以「學校體系」統計
        public ActionResult Student51()
        {
            //記錄查詢那一表冊            
            UsingFormsLog(User.UserData.ID, ChooseSheetName("RPTStudent51"));

            return View();
        }
        //63.畢業於獲得頂尖大學之「博士學位」統計表-以23學門區分
        public ActionResult Student52()
        {
            //記錄查詢那一表冊            
            UsingFormsLog(User.UserData.ID, ChooseSheetName("RPTStudent52"));

            IP_Web.Models.BrowseViewModels Model = new BrowseViewModels();
            Model.TopSchoolClass = false;
            return View(Model);
        }
        //64.獲得頂尖大學「博士班」總量內核定招生名額表-以23個學門呈現
        public ActionResult Student54()
        {
            //記錄查詢那一表冊            
            UsingFormsLog(User.UserData.ID, ChooseSheetName("RPTStudent54"));

            IP_Web.Models.BrowseViewModels Model = new BrowseViewModels();
            Model.TopSchoolClass = false;
            return View(Model);            
        }                
        #endregion

        #region 教職類
        public ActionResult Teacher01_1()
        {
            //記錄查詢那一表冊            
            UsingFormsLog(User.UserData.ID, ChooseSheetName("RPT0020-Type"));

            return View();
        }

        public ActionResult Teacher01_2()
        {
            //記錄查詢那一表冊            
            UsingFormsLog(User.UserData.ID, ChooseSheetName("RPT0020-Kind"));

            return View();
        }
        //教職類11.大專校院專任教師數-按單齡資料分布-以「學校體系」統計(10月)
        public ActionResult Teacher01_3()
        {
            //記錄查詢那一表冊            
            UsingFormsLog(User.UserData.ID, ChooseSheetName("RPTTeacher01_3"));

            IP_Web.Models.BrowseViewModels Model = new BrowseViewModels();
            Model.TopSchoolClass = false;
            return View(Model);
        }
        //教職類14.畢業於頂大及其他學校具博士學位且第1次受聘為專任助理教授人數統計表-以「學校體系」統計(10月)
        public ActionResult Teacher01_4()
        {
            //記錄查詢那一表冊            
            UsingFormsLog(User.UserData.ID, ChooseSheetName("RPTTeacher01_4"));
            
            IP_Web.Models.BrowseViewModels Model = new BrowseViewModels();
            Model.TopSchoolClass = false;
            return View(Model);
        }
        //教職類15.畢業於各頂尖大學之助理教授受聘於全國大學23個學門(10月)
        public ActionResult Teacher01_5()
        {
            //記錄查詢那一表冊            
            UsingFormsLog(User.UserData.ID, ChooseSheetName("RPTTeacher01_5"));

            IP_Web.Models.BrowseViewModels Model = new BrowseViewModels();
            Model.TopSchoolClass = false;
            return View(Model);
        }
        //教職類16.畢業於各頂尖大學之助理教授受聘於全國大學23個學門-以「學校體系」統計(10月)
        public ActionResult Teacher01_6()
        {
            //記錄查詢那一表冊            
            UsingFormsLog(User.UserData.ID, ChooseSheetName("RPTTeacher01_6"));

            IP_Web.Models.BrowseViewModels Model = new BrowseViewModels();
            Model.TopSchoolClass = false;
            return View(Model);
        }
        //教職類17.全國各大專校院聘任「第1次擔任專任助理教授」之統計表-以「學校體系」統計 (10月)
        public ActionResult Teacher01_7()
        {
            //記錄查詢那一表冊            
            UsingFormsLog(User.UserData.ID, ChooseSheetName("RPTTeacher01_7"));

            return View();
        }
        #endregion

        #region 頂大類
        public ActionResult TopSchoolClass()
        {
            TempData.Clear();
            return View();
        }
        public ActionResult TopSchoolIndex(string SiteMapIndex)
        {
            IP_Web.Models.BrowseViewModels Model = new BrowseViewModels();

            Model.TopSchoolClass = true;

            //記錄查詢那一表冊            
            UsingFormsLog(User.UserData.ID, ChooseSheetName("RPT" + SiteMapIndex));

            switch (SiteMapIndex)
            {
                case "Student52":
                    return View("Student52", Model);                    
                    break;
                case "Student54":
                    return View("Student54", Model);
                    break;
                case "Teacher01_4":
                    return View("Teacher01_4", Model);
                    break;
                case "Teacher01_5":
                    return View("Teacher01_5", Model);
                    break;
                case "Teacher01_6":
                    return View("Teacher01_6", Model);
                    break;
                default:
                    return View();
                    break;
            }
        }

        //頂大類6. 各頂尖大學聘任「第一次擔任專任助理教授」之統計表 (10月)
        public ActionResult TopSchool6()
        {
            return View();
        }
        //頂大類7.各頂尖大學與非頂尖大學之正式學籍在學學生人數統計表 (10月)
        public ActionResult TopSchool7()
        {
            return View();
        }
        //頂大類8.各頂尖大學與非頂尖大學之專任教師統計表 (10月)
        public ActionResult TopSchool8()
        {
            return View();
        }
        //頂大類9.各頂尖大學與非頂尖大學之兼任教師統計表(10月)
        public ActionResult TopSchool9()
        {
            return View();
        }
        #endregion

        private void CreateTempData(string tableEngName, BrowseViewModels Model)
        {            
            Model.TableEngName = tableEngName;
            Model.TableChgName = ParameterHelper.Parameters.ReturnFormName(tableEngName);            
            switch (tableEngName)
            {
                case "CountDepartment":
                    #region 建立CheckBoxList
                    CheckBoxListHelper.CreateStaticCheckBox(ref Model, "SYS_RPT_UNIVERSITY_DEPARTMENT_STAT");
                    #region 建立篩選學校體系清單
                    BindComboBox(ref Model);
                    #endregion
                    #endregion
                    ViewData["CheckBoxYearTitle"] = "學年度：";
                    ViewData["SiteMapUrl"] = "BasicClass";
                    ViewData["SiteMapTitle"] = "基本資料";
                    break;
                #region 學生類TempData
                case "Student01-1":
                    #region 建立CheckBoxList
                    CheckBoxListHelper.CreateStaticCheckBox(ref Model, "SYS_RPT_S1_SUM_VIEW");
                    #region 建立篩選學校體系清單
                    BindComboBox(ref Model);
                    #endregion
                    #endregion
                    ViewData["CheckBoxYearTitle"] = "學年度：";
                    ViewData["SiteMapUrl"] = "StudentClass";
                    ViewData["SiteMapTitle"] = "學生類";
                    break;
                case "Student01-1-2":
                    #region 建立CheckBoxList
                    CheckBoxListHelper.CreateStaticCheckBox(ref Model, "SYS_RPT_S1_SUM_VIEW");
                    #region 建立篩選學校體系清單
                    BindComboBox(ref Model);
                    #endregion
                    #endregion
                    ViewData["CheckBoxYearTitle"] = "學年度：";
                    ViewData["SiteMapUrl"] = "StudentClass";
                    ViewData["SiteMapTitle"] = "學生類";
                    break;
                case "Student01-1-3":
                    #region 建立CheckBoxList
                    CheckBoxListHelper.CreateStaticCheckBox(ref Model, "SYS_RPT_S1_SUM_VIEW");
                    #region 建立篩選學校體系清單
                    BindComboBox(ref Model);
                    #endregion
                    #endregion
                    ViewData["CheckBoxYearTitle"] = "學年度：";
                    ViewData["SiteMapUrl"] = "StudentClass";
                    ViewData["SiteMapTitle"] = "學生類";
                    break;
                case "Student01-1-4":
                    #region 建立CheckBoxList
                    CheckBoxListHelper.CreateStaticCheckBox(ref Model, "SYS_RPT_S1_SUM_VIEW");
                    #endregion
                    ViewData["CheckBoxYearTitle"] = "學年度：";
                    ViewData["SiteMapUrl"] = "StudentClass";
                    ViewData["SiteMapTitle"] = "學生類";
                    break;
                case "Student01-2":
                    #region 建立CheckBoxList
                    CheckBoxListHelper.CreateStaticCheckBox(ref Model, "SYS_RPT_S1_SUM_VIEW");
                    #region 建立篩選學校體系清單
                    BindComboBox(ref Model);
                    #endregion
                    #endregion
                    ViewData["CheckBoxYearTitle"] = "學年度：";
                    ViewData["SiteMapUrl"] = "StudentClass";
                    ViewData["SiteMapTitle"] = "學生類";
                    break;
                case "Student02-1":
                    #region 建立CheckBoxList
                    CheckBoxListHelper.CreateStaticCheckBox(ref Model, "SYS_RPT_S2_SUM_VIEW");
                    #region 建立篩選學校體系清單
                    BindComboBox(ref Model);
                    #endregion
                    #endregion
                    ViewData["CheckBoxYearTitle"] = "學年度：";
                    ViewData["SiteMapUrl"] = "StudentClass";
                    ViewData["SiteMapTitle"] = "學生類";
                    break;
                case "Student02-2":
                    #region 建立CheckBoxList
                    CheckBoxListHelper.CreateStaticCheckBox(ref Model, "SYS_RPT_S2_SUM_VIEW");
                    #region 建立篩選學校體系清單
                    BindComboBox(ref Model);
                    #endregion
                    #endregion
                    ViewData["CheckBoxYearTitle"] = "學年度：";
                    ViewData["SiteMapUrl"] = "StudentClass";
                    ViewData["SiteMapTitle"] = "學生類";
                    break;
                case "Student03-1":
                    #region 建立CheckBoxList
                    CheckBoxListHelper.CreateStaticCheckBox(ref Model, "SYS_RPT_STUDENT15");
                    #region 建立篩選學校體系清單
                    BindComboBox(ref Model);
                    #endregion
                    #endregion
                    ViewData["CheckBoxYearTitle"] = "學年度：";
                    ViewData["SiteMapUrl"] = "StudentClass";
                    ViewData["SiteMapTitle"] = "學生類";
                    break;
                case "Student03-2":
                    #region 建立CheckBoxList
                    CheckBoxListHelper.CreateStaticCheckBox(ref Model, "SYS_RPT_STUDENT15");
                    #region 建立篩選學校體系清單
                    BindComboBox(ref Model);
                    #endregion
                    #endregion
                    ViewData["CheckBoxYearTitle"] = "學年度：";
                    ViewData["SiteMapUrl"] = "StudentClass";
                    ViewData["SiteMapTitle"] = "學生類";
                    break;
                case "Student04-1":
                    #region 建立CheckBoxList
                    CheckBoxListHelper.CreateStaticCheckBox(ref Model, "SYS_RPT_STUDENT2");
                    #region 建立篩選學校體系清單
                    BindComboBox(ref Model);
                    #endregion
                    #endregion
                    ViewData["CheckBoxYearTitle"] = "學年度：";
                    ViewData["SiteMapUrl"] = "StudentClass";
                    ViewData["SiteMapTitle"] = "學生類";
                    break;
                case "Student04-2":
                    #region 建立CheckBoxList
                    CheckBoxListHelper.CreateStaticCheckBox(ref Model, "SYS_RPT_STUDENT2");
                    #region 建立篩選學校體系清單
                    BindComboBox(ref Model);
                    #endregion
                    #endregion
                    ViewData["CheckBoxYearTitle"] = "學年度：";
                    ViewData["SiteMapUrl"] = "StudentClass";
                    ViewData["SiteMapTitle"] = "學生類";
                    break;
                case "Student05-1":
                    #region 建立CheckBoxList
                    CheckBoxListHelper.CreateStaticCheckBox(ref Model, "SYS_RPT_S4_SUM_VIEW");
                    #region 建立篩選學校體系清單
                    BindComboBox(ref Model);
                    #endregion
                    #region 建立篩選國別清單
                    //BindStateComboBox(ref Model);
                    #endregion
                    #endregion
                    ViewData["CheckBoxYearTitle"] = "學年度：";
                    ViewData["SiteMapUrl"] = "StudentClass";
                    ViewData["SiteMapTitle"] = "學生類";
                    break;
                case "Student05-2":
                    #region 建立CheckBoxList
                    CheckBoxListHelper.CreateStaticCheckBox(ref Model, "SYS_RPT_S4_SUM_VIEW");
                    #region 建立篩選學校體系清單
                    BindComboBox(ref Model);
                    #endregion
                    #region 建立篩選國別清單
                    BindStateComboBox(ref Model);
                    #endregion
                    #endregion

                    ViewData["CheckBoxYearTitle"] = "學年度：";
                    ViewData["SiteMapUrl"] = "StudentClass";
                    ViewData["SiteMapTitle"] = "學生類";
                    break;
                case "Student06-1":
                    #region 建立CheckBoxList
                    CheckBoxListHelper.CreateStaticCheckBox(ref Model, "SYS_RPT_STUDENT4");
                    #region 建立篩選學校體系清單
                    BindComboBox(ref Model);
                    #endregion
                    #endregion
                    ViewData["CheckBoxYearTitle"] = "學年度：";
                    ViewData["SiteMapUrl"] = "StudentClass";
                    ViewData["SiteMapTitle"] = "學生類";
                    break;
                case "Student06-1-1":
                    #region 建立CheckBoxList
                    CheckBoxListHelper.CreateStaticCheckBox(ref Model, "SYS_RPT_STUDENT4");
                    #region 建立篩選學校體系清單
                    BindComboBox(ref Model);
                    #endregion
                    #region 建立篩選國別清單
                    BindStateComboBox(ref Model);
                    #endregion
                    #endregion
                    ViewData["CheckBoxYearTitle"] = "學年度：";
                    ViewData["SiteMapUrl"] = "StudentClass";
                    ViewData["SiteMapTitle"] = "學生類";
                    break;
                case "Student06-2":
                    #region 建立CheckBoxList
                    CheckBoxListHelper.CreateStaticCheckBox(ref Model, "SYS_RPT_STUDENT4");
                    #region 建立篩選學校體系清單
                    BindComboBox(ref Model);
                    #endregion
                    #region 建立篩選國別清單
                    BindStateComboBox(ref Model);
                    #endregion
                    #endregion
                    ViewData["CheckBoxYearTitle"] = "學年度：";
                    ViewData["SiteMapUrl"] = "StudentClass";
                    ViewData["SiteMapTitle"] = "學生類";
                    break;
                case "Student07-1":
                    #region 建立CheckBoxList
                    CheckBoxListHelper.CreateStaticCheckBox(ref Model, "SYS_RPT_S8_SUM_VIEW");
                    #region 建立篩選學校體系清單
                    BindComboBox(ref Model);
                    #endregion
                    #endregion
                    ViewData["CheckBoxYearTitle"] = "學年度：";
                    ViewData["SiteMapUrl"] = "StudentClass";
                    ViewData["SiteMapTitle"] = "學生類";
                    break;
                case "Student07-1-1":
                    #region 建立CheckBoxList
                    CheckBoxListHelper.CreateStaticCheckBox(ref Model, "SYS_RPT_S8_SUM_VIEW");
                    #region 建立篩選學校體系清單
                    BindComboBox(ref Model);
                    #endregion
                    #region 建立篩選國別清單
                    BindStateComboBox(ref Model);
                    #endregion
                    #endregion
                    ViewData["CheckBoxYearTitle"] = "學年度：";
                    ViewData["SiteMapUrl"] = "StudentClass";
                    ViewData["SiteMapTitle"] = "學生類";
                    break;
                case "Student07-2":
                    #region 建立CheckBoxList
                    CheckBoxListHelper.CreateStaticCheckBox(ref Model, "SYS_RPT_S8_SUM_VIEW");
                    #region 建立篩選學校體系清單
                    BindComboBox(ref Model);
                    #endregion
                    #region 建立篩選國別清單
                    BindStateComboBox(ref Model);
                    #endregion
                    #endregion
                    ViewData["CheckBoxYearTitle"] = "學年度：";
                    ViewData["SiteMapUrl"] = "StudentClass";
                    ViewData["SiteMapTitle"] = "學生類";
                    break;
                case "Student08-1":
                    #region 建立CheckBoxList
                    CheckBoxListHelper.CreateStaticCheckBox(ref Model, "SYS_RPT_S9_SUM_VIEW");
                    #region 建立篩選學校體系清單
                    BindComboBox(ref Model);
                    #endregion
                    #endregion
                    ViewData["CheckBoxYearTitle"] = "學年度：";
                    ViewData["SiteMapUrl"] = "StudentClass";
                    ViewData["SiteMapTitle"] = "學生類";
                    break;
                case "Student08-1-1":
                    #region 建立CheckBoxList
                    CheckBoxListHelper.CreateStaticCheckBox(ref Model, "SYS_RPT_S9_SUM_VIEW");
                    #region 建立篩選學校體系清單
                    BindComboBox(ref Model);
                    #endregion
                    #endregion
                    ViewData["CheckBoxYearTitle"] = "學年度：";
                    ViewData["SiteMapUrl"] = "StudentClass";
                    ViewData["SiteMapTitle"] = "學生類";
                    break;
                case "Student08-2":
                    #region 建立CheckBoxList
                    CheckBoxListHelper.CreateStaticCheckBox(ref Model, "SYS_RPT_S9_SUM_VIEW");
                    #region 建立篩選學校體系清單
                    BindComboBox(ref Model);
                    #endregion
                    #region 建立篩選國別清單
                    BindStateComboBox(ref Model);
                    #endregion
                    #endregion
                    ViewData["CheckBoxYearTitle"] = "學年度：";
                    ViewData["SiteMapUrl"] = "StudentClass";
                    ViewData["SiteMapTitle"] = "學生類";
                    break;
                case "Student09-1":
                    #region 建立CheckBoxList
                    CheckBoxListHelper.CreateStaticCheckBox(ref Model, "SYS_RPT_S10_SUM_VIEW");
                    #region 建立篩選學校體系清單
                    BindComboBox(ref Model);
                    #endregion
                    #endregion

                    ViewData["CheckBoxYearTitle"] = "學年度：";
                    ViewData["SiteMapUrl"] = "StudentClass";
                    ViewData["SiteMapTitle"] = "學生類";
                    break;
                case "Student09-1-1":
                    #region 建立CheckBoxList
                    CheckBoxListHelper.CreateStaticCheckBox(ref Model, "SYS_RPT_S10_SUM_VIEW");
                    #region 建立篩選學校體系清單
                    BindComboBox(ref Model);
                    #endregion
                    #region 建立篩選國別清單
                    BindStateComboBox(ref Model);
                    #endregion
                    #endregion

                    ViewData["CheckBoxYearTitle"] = "學年度：";
                    ViewData["SiteMapUrl"] = "StudentClass";
                    ViewData["SiteMapTitle"] = "學生類";
                    break;
                case "Student09-2":
                    #region 建立CheckBoxList
                    CheckBoxListHelper.CreateStaticCheckBox(ref Model, "SYS_RPT_S10_SUM_VIEW");
                    #region 建立篩選學校體系清單
                    BindComboBox(ref Model);
                    #endregion
                    #region 建立篩選國別清單
                    BindStateComboBox(ref Model);
                    #endregion
                    #endregion
                    ViewData["CheckBoxYearTitle"] = "學年度：";
                    ViewData["SiteMapUrl"] = "StudentClass";
                    ViewData["SiteMapTitle"] = "學生類";
                    break;
                case "Student10-1":
                    #region 建立CheckBoxList
                    CheckBoxListHelper.CreateStaticCheckBox(ref Model, "SYS_RPT_S11_SUM_VIEW");
                    #region 建立篩選學校體系清單
                    BindComboBox(ref Model);
                    #endregion
                    #endregion
                    ViewData["CheckBoxYearTitle"] = "學年度：";
                    ViewData["SiteMapUrl"] = "StudentClass";
                    ViewData["SiteMapTitle"] = "學生類";
                    break;
                case "Student10-2":
                    #region 建立CheckBoxList
                    CheckBoxListHelper.CreateStaticCheckBox(ref Model, "SYS_RPT_S11_SUM_VIEW");
                    #region 建立篩選學校體系清單
                    BindComboBox(ref Model);
                    #endregion
                    #endregion
                    ViewData["CheckBoxYearTitle"] = "學年度：";
                    ViewData["SiteMapUrl"] = "StudentClass";
                    ViewData["SiteMapTitle"] = "學生類";
                    break;
                case "Student11-1":
                    #region 建立CheckBoxList
                    CheckBoxListHelper.CreateStaticCheckBox(ref Model, "SYS_RPT_STUDENT8");
                    #region 建立篩選學校體系清單
                    BindComboBox(ref Model);
                    #endregion
                    #endregion
                    ViewData["CheckBoxYearTitle"] = "學年度：";
                    ViewData["SiteMapUrl"] = "StudentClass";
                    ViewData["SiteMapTitle"] = "學生類";
                    break;
                case "Student11-2":
                    #region 建立CheckBoxList
                    CheckBoxListHelper.CreateStaticCheckBox(ref Model, "SYS_RPT_STUDENT8");
                    #region 建立篩選學校體系清單
                    BindComboBox(ref Model);
                    #endregion
                    #endregion
                    ViewData["CheckBoxYearTitle"] = "學年度：";
                    ViewData["SiteMapUrl"] = "StudentClass";
                    ViewData["SiteMapTitle"] = "學生類";
                    break;
                case "Student12-1":
                    #region 建立CheckBoxList
                    CheckBoxListHelper.CreateStaticCheckBox(ref Model, "SYS_RPT_S13_SUM_VIEW");
                    #region 建立篩選學校體系清單
                    BindComboBox(ref Model);
                    #endregion
                    #endregion

                    ViewData["CheckBoxYearTitle"] = "學年度：";
                    ViewData["SiteMapUrl"] = "StudentClass";
                    ViewData["SiteMapTitle"] = "學生類";
                    break;
                case "Student12-2":
                    #region 建立CheckBoxList
                    CheckBoxListHelper.CreateStaticCheckBox(ref Model, "SYS_RPT_S13_SUM_VIEW");
                    #region 建立篩選學校體系清單
                    BindComboBox(ref Model);
                    #endregion
                    #endregion
                    ViewData["CheckBoxYearTitle"] = "學年度：";
                    ViewData["SiteMapUrl"] = "StudentClass";
                    ViewData["SiteMapTitle"] = "學生類";
                    break;
                case "Student13-1":
                    #region 建立CheckBoxList
                    CheckBoxListHelper.CreateStaticCheckBox(ref Model, "SYS_RPT_S14_SUM_VIEW");
                    #region 建立篩選學校體系清單
                    BindComboBox(ref Model);
                    #endregion
                    #endregion
                    ViewData["CheckBoxYearTitle"] = "學年度：";
                    ViewData["SiteMapUrl"] = "StudentClass";
                    ViewData["SiteMapTitle"] = "學生類";
                    break;
                case "Student13-2":
                    #region 建立CheckBoxList
                    CheckBoxListHelper.CreateStaticCheckBox(ref Model, "SYS_RPT_S14_SUM_VIEW");
                    #region 建立篩選學校體系清單
                    BindComboBox(ref Model);
                    #endregion
                    #endregion
                    ViewData["CheckBoxYearTitle"] = "學年度：";
                    ViewData["SiteMapUrl"] = "StudentClass";
                    ViewData["SiteMapTitle"] = "學生類";
                    break;
                case "Student13-3":
                    #region 建立CheckBoxList
                    CheckBoxListHelper.CreateStaticCheckBox(ref Model, "SYS_RPT_S14_SUM_VIEW");
                    #region 建立篩選學校體系清單
                    BindComboBox(ref Model);
                    #endregion
                    #endregion
                    ViewData["CheckBoxYearTitle"] = "學年度：";
                    ViewData["SiteMapUrl"] = "StudentClass";
                    ViewData["SiteMapTitle"] = "學生類";
                    break;
                case "Student14-1":
                    #region 建立CheckBoxList
                    CheckBoxListHelper.CreateStaticCheckBox(ref Model, "SYS_RPT_S15_SUM_VIEW");
                    #region 建立篩選學校體系清單
                    BindComboBox(ref Model);
                    #endregion
                    #endregion
                    ViewData["CheckBoxYearTitle"] = "學年度：";
                    ViewData["SiteMapUrl"] = "StudentClass";
                    ViewData["SiteMapTitle"] = "學生類";
                    break;
                case "Student14-2":
                    #region 建立CheckBoxList
                    CheckBoxListHelper.CreateStaticCheckBox(ref Model, "SYS_RPT_S15_SUM_VIEW");
                    #region 建立篩選學校體系清單
                    BindComboBox(ref Model);
                    #endregion
                    #endregion
                    ViewData["CheckBoxYearTitle"] = "學年度：";
                    ViewData["SiteMapUrl"] = "StudentClass";
                    ViewData["SiteMapTitle"] = "學生類";
                    break;
                case "Student15-1":
                    #region 建立CheckBoxList
                    CheckBoxListHelper.CreateStaticCheckBox(ref Model, "SYS_RPT_S16_SUM_VIEW");
                    #region 建立篩選學校體系清單
                    BindComboBox(ref Model);
                    #endregion
                    #endregion
                    ViewData["CheckBoxYearTitle"] = "學年度：";
                    ViewData["SiteMapUrl"] = "StudentClass";
                    ViewData["SiteMapTitle"] = "學生類";
                    break;
                case "Student15-2":
                    #region 建立CheckBoxList
                    CheckBoxListHelper.CreateStaticCheckBox(ref Model, "SYS_RPT_S16_SUM_VIEW");
                    #region 建立篩選學校體系清單
                    BindComboBox(ref Model);
                    #endregion
                    #endregion
                    ViewData["CheckBoxYearTitle"] = "學年度：";
                    ViewData["SiteMapUrl"] = "StudentClass";
                    ViewData["SiteMapTitle"] = "學生類";
                    break;
                case "Student16-1":
                    #region 建立CheckBoxList
                    CheckBoxListHelper.CreateStaticCheckBox(ref Model, "SYS_RPT_S19_SUM_VIEW");
                    #region 建立篩選學校體系清單
                    BindComboBox(ref Model);
                    #endregion
                    #endregion
                    ViewData["CheckBoxYearTitle"] = "學年度：";
                    ViewData["SiteMapUrl"] = "StudentClass";
                    ViewData["SiteMapTitle"] = "學生類";
                    break;
                case "Student16-2":
                    #region 建立CheckBoxList
                    CheckBoxListHelper.CreateStaticCheckBox(ref Model, "SYS_RPT_S19_SUM_VIEW");
                    #region 建立篩選學校體系清單
                    BindComboBox(ref Model);
                    #endregion
                    #endregion
                    ViewData["CheckBoxYearTitle"] = "學年度：";
                    ViewData["SiteMapUrl"] = "StudentClass";
                    ViewData["SiteMapTitle"] = "學生類";
                    break;
                case "Student17-0-1":
                    #region 建立CheckBoxList
                    CheckBoxListHelper.CreateStaticCheckBox(ref Model, "SYS_RPT_S17_SUM_VIEW");
                    #region 建立篩選學校體系清單
                    BindComboBox(ref Model);
                    #endregion
                    #endregion
                    ViewData["CheckBoxYearTitle"] = "學年度：";
                    ViewData["SiteMapUrl"] = "StudentClass";
                    ViewData["SiteMapTitle"] = "學生類";
                    break;
                case "Student17-0-2":
                    #region 建立CheckBoxList
                    CheckBoxListHelper.CreateStaticCheckBox(ref Model, "SYS_RPT_S17_SUM_VIEW");
                    #region 建立篩選學校體系清單
                    BindComboBox(ref Model);
                    #endregion
                    #endregion
                    ViewData["CheckBoxYearTitle"] = "學年度：";
                    ViewData["SiteMapUrl"] = "StudentClass";
                    ViewData["SiteMapTitle"] = "學生類";
                    break;
                case "Student17-1":
                    #region 建立CheckBoxList
                    CheckBoxListHelper.CreateStaticCheckBox(ref Model, "SYS_RPT_S17_SUM_VIEW");
                    #region 建立篩選學校體系清單
                    BindComboBox(ref Model);
                    #endregion
                    #endregion
                    ViewData["CheckBoxYearTitle"] = "學年度：";
                    ViewData["SiteMapUrl"] = "StudentClass";
                    ViewData["SiteMapTitle"] = "學生類";
                    break;
                case "Student17-2":
                    #region 建立CheckBoxList
                    CheckBoxListHelper.CreateStaticCheckBox(ref Model, "SYS_RPT_S17_SUM_VIEW");
                    #region 建立篩選學校體系清單
                    BindComboBox(ref Model);
                    #endregion
                    #endregion
                    ViewData["CheckBoxYearTitle"] = "學年度：";
                    ViewData["SiteMapUrl"] = "StudentClass";
                    ViewData["SiteMapTitle"] = "學生類";
                    break;
                case "Student18-1":
                    #region 建立CheckBoxList
                    CheckBoxListHelper.CreateStaticCheckBox(ref Model, "SYS_RPT_S18_SUM_VIEW");
                    #region 建立篩選學校體系清單
                    BindComboBox(ref Model);
                    #endregion
                    #endregion
                    ViewData["CheckBoxYearTitle"] = "學年度：";
                    ViewData["SiteMapUrl"] = "StudentClass";
                    ViewData["SiteMapTitle"] = "學生類";
                    break;
                case "Student18-2":
                    #region 建立CheckBoxList
                    CheckBoxListHelper.CreateStaticCheckBox(ref Model, "SYS_RPT_S18_SUM_VIEW");
                    #region 建立篩選學校體系清單
                    BindComboBox(ref Model);
                    #endregion
                    #endregion
                    ViewData["CheckBoxYearTitle"] = "學年度：";
                    ViewData["SiteMapUrl"] = "StudentClass";
                    ViewData["SiteMapTitle"] = "學生類";
                    break;
                case "StudentContest01-2":
                    #region 建立CheckBoxList
                    CheckBoxListHelper.CreateStaticCheckBox(ref Model, "SBR_STUDENT_PARTICIPATE");
                    #region 建立篩選學校體系清單
                    BindComboBox(ref Model);
                    #endregion
                    #endregion
                    ViewData["CheckBoxYearTitle"] = "學年度：";
                    ViewData["SiteMapUrl"] = "StudentClass";
                    ViewData["SiteMapTitle"] = "學生類";
                    break;
                case "Student19-1":
                    #region 建立CheckBoxList
                    CheckBoxListHelper.CreateStaticCheckBox(ref Model, "SYS_RPT_STUDENT14");
                    #region 建立篩選學校體系清單
                    BindComboBox(ref Model);
                    #endregion
                    #endregion
                    ViewData["CheckBoxYearTitle"] = "學年度：";
                    ViewData["SiteMapUrl"] = "StudentClass";
                    ViewData["SiteMapTitle"] = "學生類";
                    break;
                case "Student19-2-1":
                    #region 建立CheckBoxList
                    CheckBoxListHelper.CreateStaticCheckBox(ref Model, "SYS_RPT_STUDENT14");
                    #region 建立篩選學校體系清單
                    BindComboBox(ref Model);
                    #endregion
                    #endregion
                    ViewData["CheckBoxYearTitle"] = "學年度：";
                    ViewData["SiteMapUrl"] = "StudentClass";
                    ViewData["SiteMapTitle"] = "學生類";
                    break;
                case "Student19-2-2":
                    #region 建立CheckBoxList
                    CheckBoxListHelper.CreateStaticCheckBox(ref Model, "SYS_RPT_STUDENT14");
                    #region 建立篩選學校體系清單
                    BindComboBox(ref Model);
                    #endregion
                    #endregion
                    ViewData["CheckBoxYearTitle"] = "學年度：";
                    ViewData["SiteMapUrl"] = "StudentClass";
                    ViewData["SiteMapTitle"] = "學生類";
                    break;
                case "Student19-2-3":
                    #region 建立CheckBoxList
                    CheckBoxListHelper.CreateStaticCheckBox(ref Model, "SYS_RPT_STUDENT14");
                    #region 建立篩選學校體系清單
                    BindComboBox(ref Model);
                    #endregion
                    #endregion
                    ViewData["CheckBoxYearTitle"] = "學年度：";
                    ViewData["SiteMapUrl"] = "StudentClass";
                    ViewData["SiteMapTitle"] = "學生類";
                    break;
                case "Student20-1":
                    #region 建立CheckBoxList
                    CheckBoxListHelper.CreateStaticCheckBox(ref Model, "SYS_RPT_S20_SUM_VIEW");
                    #region 建立篩選學校體系清單
                    BindComboBox(ref Model);
                    #endregion
                    #endregion
                    ViewData["CheckBoxYearTitle"] = "學年度：";
                    ViewData["SiteMapUrl"] = "StudentClass";
                    ViewData["SiteMapTitle"] = "學生類";
                    break;
                case "Student21-0":
                    #region 建立CheckBoxList
                    CheckBoxListHelper.CreateStaticCheckBox(ref Model, "SYS_RPT_STUDENT17");
                    #region 建立篩選學校體系清單
                    BindComboBox(ref Model);
                    #endregion
                    #region 建立篩選台灣縣市地區清單
                    BindAreaComboBox(ref Model);
                    #endregion
                    #endregion
                    ViewData["CheckBoxYearTitle"] = "學年度：";
                    ViewData["SiteMapUrl"] = "StudentClass";
                    ViewData["SiteMapTitle"] = "學生類";
                    break;
                case "Student21-1":
                    #region 建立CheckBoxList
                    CheckBoxListHelper.CreateStaticCheckBox(ref Model, "SYS_RPT_STUDENT17");
                    #region 建立篩選學校體系清單
                    BindComboBox(ref Model);
                    #endregion
                    #region 建立篩選台灣縣市地區清單
                    BindAreaComboBox(ref Model);
                    #endregion
                    #endregion
                    ViewData["CheckBoxYearTitle"] = "學年度：";
                    ViewData["SiteMapUrl"] = "StudentClass";
                    ViewData["SiteMapTitle"] = "學生類";
                    break;
                case "Student22-1-1":
                    #region 建立CheckBoxList
                    CheckBoxListHelper.CreateStaticCheckBox(ref Model, "SYS_RPT_STUDENT18");
                    #region 建立篩選學校體系清單
                    BindComboBox(ref Model);
                    #endregion
                    #endregion
                    ViewData["CheckBoxYearTitle"] = "學年度：";
                    ViewData["SiteMapUrl"] = "StudentClass";
                    ViewData["SiteMapTitle"] = "學生類";
                    break;
                case "Student22-2-1":
                    #region 建立CheckBoxList
                    CheckBoxListHelper.CreateStaticCheckBox(ref Model, "SYS_RPT_STUDENT18");
                    #region 建立篩選學校體系清單
                    BindComboBox(ref Model);
                    #endregion
                    #endregion
                    ViewData["CheckBoxYearTitle"] = "學年度：";
                    ViewData["SiteMapUrl"] = "StudentClass";
                    ViewData["SiteMapTitle"] = "學生類";
                    break;
                case "Student22-3-0":
                    #region 建立CheckBoxList
                    CheckBoxListHelper.CreateStaticCheckBox(ref Model, "SYS_RPT_STUDENT18");
                    #region 建立篩選學校體系清單
                    BindComboBox(ref Model);
                    #endregion
                    #endregion
                    ViewData["CheckBoxYearTitle"] = "學年度：";
                    ViewData["SiteMapUrl"] = "StudentClass";
                    ViewData["SiteMapTitle"] = "學生類";
                    break;
                case "Student22-3":
                    #region 建立CheckBoxList
                    CheckBoxListHelper.CreateStaticCheckBox(ref Model, "SYS_RPT_STUDENT18");
                    #region 建立篩選學校體系清單
                    BindComboBox(ref Model);
                    #endregion
                    #endregion
                    ViewData["CheckBoxYearTitle"] = "學年度：";
                    ViewData["SiteMapUrl"] = "StudentClass";
                    ViewData["SiteMapTitle"] = "學生類";
                    break;
                case "Student48-0":
                    #region 建立CheckBoxList
                    CheckBoxListHelper.CreateStaticCheckBox(ref Model, "SYS_RPT_STUDENT19");
                    #region 建立篩選學校體系清單
                    BindComboBox(ref Model);
                    #endregion
                    #endregion
                    ViewData["CheckBoxYearTitle"] = "學年度：";
                    ViewData["SiteMapUrl"] = "StudentClass";
                    ViewData["SiteMapTitle"] = "學生類";
                    break;
                case "Student48":
                    #region 建立CheckBoxList
                    CheckBoxListHelper.CreateStaticCheckBox(ref Model, "SYS_RPT_STUDENT19");
                    #region 建立篩選學校體系清單
                    BindComboBox(ref Model);
                    #endregion
                    #endregion
                    ViewData["CheckBoxYearTitle"] = "學年度：";
                    ViewData["SiteMapUrl"] = "StudentClass";
                    ViewData["SiteMapTitle"] = "學生類";
                    break;
                case "Student48-1-1":
                    #region 建立CheckBoxList
                    CheckBoxListHelper.CreateStaticCheckBox(ref Model, "SYS_RPT_STUDENT19");
                    #region 建立篩選學校體系清單
                    BindComboBox(ref Model);
                    #endregion
                    #endregion
                    ViewData["CheckBoxYearTitle"] = "學年度：";
                    ViewData["SiteMapUrl"] = "StudentClass";
                    ViewData["SiteMapTitle"] = "學生類";
                    break;
                case "Student48-1-2":
                    #region 建立CheckBoxList
                    CheckBoxListHelper.CreateStaticCheckBox(ref Model, "SYS_RPT_STUDENT19");
                    #region 建立篩選學校體系清單
                    BindComboBox(ref Model);
                    #endregion
                    #endregion
                    ViewData["CheckBoxYearTitle"] = "學年度：";
                    ViewData["SiteMapUrl"] = "StudentClass";
                    ViewData["SiteMapTitle"] = "學生類";
                    break;
                case "Student53":
                    #region 建立CheckBoxList
                    CheckBoxListHelper.CreateStaticCheckBox(ref Model, "SYS_RPT_S21_SUM_VIEW");
                    #region 建立篩選學校體系清單
                    BindComboBox(ref Model);
                    #endregion
                    #endregion
                    ViewData["CheckBoxYearTitle"] = "學年度：";
                    ViewData["SiteMapUrl"] = "StudentClass";
                    ViewData["SiteMapTitle"] = "學生類";
                    break;
                case "Student57":
                    #region 建立CheckBoxList
                    CheckBoxListHelper.CreateStaticCheckBox(ref Model, "SYS_RPT_STUDENT20");
                    #region 建立篩選學校體系清單
                    BindComboBox(ref Model);
                    #endregion
                    #endregion
                    ViewData["CheckBoxYearTitle"] = "學年度：";
                    ViewData["SiteMapUrl"] = "StudentClass";
                    ViewData["SiteMapTitle"] = "學生類";
                    break;
                case "Student57-0":
                    #region 建立CheckBoxList
                    CheckBoxListHelper.CreateStaticCheckBox(ref Model, "SYS_RPT_STUDENT20");
                    #region 建立篩選學校體系清單
                    BindComboBox(ref Model);
                    #endregion
                    #endregion
                    ViewData["CheckBoxYearTitle"] = "學年度：";
                    ViewData["SiteMapUrl"] = "StudentClass";
                    ViewData["SiteMapTitle"] = "學生類";
                    break;
                case "Student58":
                    #region 建立CheckBoxList
                    CheckBoxListHelper.CreateStaticCheckBox(ref Model, "SYS_RPT_STUDENT20");
                    #region 建立篩選學校體系清單
                    BindComboBox(ref Model);
                    #endregion
                    #endregion
                    ViewData["CheckBoxYearTitle"] = "學年度：";
                    ViewData["SiteMapUrl"] = "StudentClass";
                    ViewData["SiteMapTitle"] = "學生類";
                    break;
                case "Student59":
                    #region 建立CheckBoxList
                    CheckBoxListHelper.CreateStaticCheckBox(ref Model, "SYS_RPT_STUDENT20");
                    #region 建立篩選學校體系清單
                    BindComboBox(ref Model);
                    #endregion
                    #endregion
                    ViewData["CheckBoxYearTitle"] = "學年度：";
                    ViewData["SiteMapUrl"] = "StudentClass";
                    ViewData["SiteMapTitle"] = "學生類";
                    break;
                case "Student61":
                    #region 建立CheckBoxList
                    CheckBoxListHelper.CreateStaticCheckBox(ref Model, "SYS_RPT_STUDENT21");
                    #region 建立篩選學校體系清單
                    BindComboBox(ref Model);
                    #endregion
                    #endregion
                    ViewData["CheckBoxYearTitle"] = "學年度：";
                    ViewData["SiteMapUrl"] = "StudentClass";
                    ViewData["SiteMapTitle"] = "學生類";
                    break;
                case "Student62":
                    #region 建立CheckBoxList
                    CheckBoxListHelper.CreateStaticCheckBox(ref Model, "SYS_RPT_STUDENT21");
                    #region 建立篩選學校體系清單
                    BindComboBox(ref Model);
                    #endregion
                    #endregion
                    ViewData["CheckBoxYearTitle"] = "學年度：";
                    ViewData["SiteMapUrl"] = "StudentClass";
                    ViewData["SiteMapTitle"] = "學生類";
                    break;
                case "Student63":
                    #region 建立CheckBoxList
                    CheckBoxListHelper.CreateStaticCheckBox(ref Model, "SYS_RPT_STUDENT21");
                    #region 建立篩選學校體系清單
                    BindComboBox(ref Model);
                    #endregion
                    #endregion
                    ViewData["CheckBoxYearTitle"] = "學年度：";
                    ViewData["SiteMapUrl"] = "StudentClass";
                    ViewData["SiteMapTitle"] = "學生類";
                    break;
                case "StudentSchoolEngAbility01-1":
                    #region 建立CheckBoxList
                    CheckBoxListHelper.CreateStaticCheckBox(ref Model, "SBR_DEPARTMENT_REQUIREMENT_FOR_GRADUATION");
                    #region 建立篩選學校體系清單
                    BindComboBox(ref Model);
                    #endregion
                    #endregion
                    ViewData["CheckBoxYearTitle"] = "學年度：";
                    ViewData["SiteMapUrl"] = "StudentClass";
                    ViewData["SiteMapTitle"] = "學生類";
                    break;
                case "StudentSchoolEngAbility01-2":
                    #region 建立CheckBoxList
                    CheckBoxListHelper.CreateStaticCheckBox(ref Model, "SBR_DEPARTMENT_REQUIREMENT_FOR_GRADUATION");
                    #region 建立篩選學校體系清單
                    BindComboBox(ref Model);
                    #endregion
                    #endregion
                    ViewData["CheckBoxYearTitle"] = "學年度：";
                    ViewData["SiteMapUrl"] = "StudentClass";
                    ViewData["SiteMapTitle"] = "學生類";
                    break;
                case "StudentDepartmentEngAbility01-1":
                    #region 建立CheckBoxList
                    CheckBoxListHelper.CreateStaticCheckBox(ref Model, "SBR_DEPARTMENT_REQUIREMENT_FOR_GRADUATION");
                    #region 建立篩選學校體系清單
                    BindComboBox(ref Model);
                    #endregion
                    #endregion
                    ViewData["CheckBoxYearTitle"] = "學年度：";
                    ViewData["SiteMapUrl"] = "StudentClass";
                    ViewData["SiteMapTitle"] = "學生類";
                    break;
                case "StudentDepartmentEngAbility01-2":
                    #region 建立CheckBoxList
                    CheckBoxListHelper.CreateStaticCheckBox(ref Model, "SBR_DEPARTMENT_REQUIREMENT_FOR_GRADUATION");
                    #region 建立篩選學校體系清單
                    BindComboBox(ref Model);
                    #endregion
                    #endregion
                    ViewData["CheckBoxYearTitle"] = "學年度：";
                    ViewData["SiteMapUrl"] = "StudentClass";
                    ViewData["SiteMapTitle"] = "學生類";
                    break;
                #endregion
                #region 教職類TempData
                case "Teacher01_3-1":
                    #region 建立CheckBoxList
                    CheckBoxListHelper.CreateStaticCheckBox(ref Model, "SYS_RPT_T1_SUM_VIEW");
                    #endregion
                    ViewData["CheckBoxYearTitle"] = "學年度：";
                    ViewData["SiteMapUrl"] = "TeacherClass";
                    ViewData["SiteMapTitle"] = "教職類";
                    break;
                case "Teacher01_3-2":
                    #region 建立CheckBoxList
                    CheckBoxListHelper.CreateStaticCheckBox(ref Model, "SYS_RPT_T1_SUM_VIEW");
                    #endregion
                    ViewData["CheckBoxYearTitle"] = "學年度：";
                    ViewData["SiteMapUrl"] = "TeacherClass";
                    ViewData["SiteMapTitle"] = "教職類";
                    break;
                case "Teacher03-0":
                    #region 建立CheckBoxList
                    CheckBoxListHelper.CreateStaticCheckBox(ref Model, "SYS_RPT_T1_SUM_VIEW");
                    #region 建立篩選學校體系清單
                    BindComboBox(ref Model);
                    #endregion

                    #endregion
                    ViewData["CheckBoxYearTitle"] = "學年度：";
                    ViewData["SiteMapUrl"] = "TeacherClass";
                    ViewData["SiteMapTitle"] = "教職類";
                    break;
                case "Teacher03-1":
                    #region 建立CheckBoxList
                    CheckBoxListHelper.CreateStaticCheckBox(ref Model, "SYS_RPT_T1_SUM_VIEW");
                    #region 建立篩選學校體系清單
                    BindComboBox(ref Model);
                    #endregion

                    #endregion
                    ViewData["CheckBoxYearTitle"] = "學年度：";
                    ViewData["SiteMapUrl"] = "TeacherClass";
                    ViewData["SiteMapTitle"] = "教職類";
                    break;
                case "Teacher04-1":
                    #region 建立CheckBoxList
                    CheckBoxListHelper.CreateStaticCheckBox(ref Model, "SYS_RPT_T1_SUM_VIEW");
                    #region 建立篩選學校體系清單
                    BindComboBox(ref Model);
                    #endregion

                    #endregion
                    ViewData["CheckBoxYearTitle"] = "學年度：";
                    ViewData["SiteMapUrl"] = "TeacherClass";
                    ViewData["SiteMapTitle"] = "教職類";
                    break;
                case "Teacher04-2":
                    #region 建立CheckBoxList
                    CheckBoxListHelper.CreateStaticCheckBox(ref Model, "SYS_RPT_T2_SUM_VIEW");
                    #region 建立篩選學校體系清單
                    BindComboBox(ref Model);
                    #endregion

                    #endregion
                    ViewData["CheckBoxYearTitle"] = "學年度：";
                    ViewData["SiteMapUrl"] = "TeacherClass";
                    ViewData["SiteMapTitle"] = "教職類";
                    break;
                case "Teacher04-3":
                    #region 建立CheckBoxList
                    CheckBoxListHelper.CreateStaticCheckBox(ref Model, "SYS_RPT_T3_SUM_VIEW");
                    #region 建立篩選學校體系清單
                    BindComboBox(ref Model);
                    #endregion

                    #endregion
                    ViewData["CheckBoxYearTitle"] = "學年度：";
                    ViewData["SiteMapUrl"] = "TeacherClass";
                    ViewData["SiteMapTitle"] = "教職類";
                    break;
                case "Teacher05-1":
                    #region 建立CheckBoxList
                    CheckBoxListHelper.CreateStaticCheckBox(ref Model, "SYS_RPT_TEACHER1");
                    #region 建立篩選學校體系清單
                    BindComboBox(ref Model);
                    #endregion

                    #endregion
                    ViewData["CheckBoxYearTitle"] = "學年度：";
                    ViewData["SiteMapUrl"] = "TeacherClass";
                    ViewData["SiteMapTitle"] = "教職類";
                    break;
                case "TeacherEng":
                    #region 建立CheckBoxList
                    CheckBoxListHelper.CreateStaticCheckBox(ref Model, "SBR_COURSES_TAUGHT_IN_ENGLISH");
                    #region 建立篩選學校體系清單
                    BindComboBox(ref Model);
                    #endregion

                    #endregion
                    ViewData["CheckBoxYearTitle"] = "學年度：";
                    ViewData["SiteMapUrl"] = "TeacherClass";
                    ViewData["SiteMapTitle"] = "教職類";
                    break;                
                case "TeacherPartStatus01-1":
                    #region 建立CheckBoxList
                    CheckBoxListHelper.CreateStaticCheckBox(ref Model, "SBR_ADJUNT_TEACHER_HIRING_STATISTICS");
                    #region 建立篩選學校體系清單
                    BindComboBox(ref Model);
                    #endregion

                    #endregion
                    ViewData["CheckBoxYearTitle"] = "學年度：";
                    ViewData["SiteMapUrl"] = "TeacherClass";
                    ViewData["SiteMapTitle"] = "教職類";
                    break;
                case "TeacherPartStatus01-2":
                    #region 建立CheckBoxList
                    CheckBoxListHelper.CreateStaticCheckBox(ref Model, "SBR_ADJUNT_TEACHER_HIRING_STATISTICS");
                    #region 建立篩選學校體系清單
                    BindComboBox(ref Model);
                    #endregion

                    #endregion
                    ViewData["CheckBoxYearTitle"] = "學年度：";
                    ViewData["SiteMapUrl"] = "TeacherClass";
                    ViewData["SiteMapTitle"] = "教職類";
                    break;
                case "TeacherPartUnemploy01-1":
                    #region 建立CheckBoxList
                    CheckBoxListHelper.CreateStaticCheckBox(ref Model, "SBR_REASONS_TO_NOT_REHIRE_ADJUNCT_TEACHER");
                    #region 建立篩選學校體系清單
                    BindComboBox(ref Model);
                    #endregion

                    #endregion
                    ViewData["CheckBoxYearTitle"] = "學年度：";
                    ViewData["SiteMapUrl"] = "TeacherClass";
                    ViewData["SiteMapTitle"] = "教職類";
                    break;
                case "TeacherPartUnemploy01-2":
                    #region 建立CheckBoxList
                    CheckBoxListHelper.CreateStaticCheckBox(ref Model, "SBR_REASONS_TO_NOT_REHIRE_ADJUNCT_TEACHER");
                    #region 建立篩選學校體系清單
                    BindComboBox(ref Model);
                    #endregion

                    #endregion
                    ViewData["CheckBoxYearTitle"] = "學年度：";
                    ViewData["SiteMapUrl"] = "TeacherClass";
                    ViewData["SiteMapTitle"] = "教職類";
                    break;
                case "Teacher06-1":
                    #region 建立CheckBoxList
                    CheckBoxListHelper.CreateStaticCheckBox(ref Model, "SYS_RPT_JOB1");
                    #region 建立篩選學校體系清單
                    BindComboBox(ref Model);
                    #endregion

                    #endregion
                    ViewData["CheckBoxYearTitle"] = "學年度：";
                    ViewData["SiteMapUrl"] = "TeacherClass";
                    ViewData["SiteMapTitle"] = "教職類";
                    break;
                case "Teacher06-2":
                    #region 建立CheckBoxList
                    CheckBoxListHelper.CreateStaticCheckBox(ref Model, "SYS_RPT_JOB1");
                    #region 建立篩選學校體系清單
                    BindComboBox(ref Model);
                    #endregion

                    #endregion
                    ViewData["CheckBoxYearTitle"] = "學年度：";
                    ViewData["SiteMapUrl"] = "TeacherClass";
                    ViewData["SiteMapTitle"] = "教職類";
                    break;
                case "Teacher07-1":
                    #region 建立CheckBoxList
                    CheckBoxListHelper.CreateStaticCheckBox(ref Model, "SYS_RPT_TEACHER3");
                    #region 建立篩選學校體系清單
                    BindComboBox(ref Model);
                    #endregion

                    #endregion

                    ViewData["CheckBoxYearTitle"] = "學年度：";
                    ViewData["SiteMapUrl"] = "TeacherClass";
                    ViewData["SiteMapTitle"] = "教職類";
                    break;
                case "Teacher08-1":
                    #region 建立CheckBoxList
                    CheckBoxListHelper.CreateStaticCheckBox(ref Model, "SYS_RPT_TEACHER1");
                    #region 建立篩選學校體系清單
                    BindComboBox(ref Model);
                    #endregion

                    #endregion

                    ViewData["CheckBoxYearTitle"] = "學年度：";
                    ViewData["SiteMapUrl"] = "TeacherClass";
                    ViewData["SiteMapTitle"] = "教職類";
                    break;
                case "Teacher09-1":
                    #region 建立CheckBoxList
                    CheckBoxListHelper.CreateStaticCheckBox(ref Model, "SYS_RPT_TEACHER3");
                    #region 建立篩選學校體系清單
                    BindComboBox(ref Model);
                    #endregion

                    #endregion

                    ViewData["CheckBoxYearTitle"] = "學年度：";
                    ViewData["SiteMapUrl"] = "TeacherClass";
                    ViewData["SiteMapTitle"] = "教職類";
                    break;
                case "Teacher10-1":
                    #region 建立CheckBoxList
                    CheckBoxListHelper.CreateStaticCheckBox(ref Model, "SYS_RPT_JOB4");
                    #region 建立篩選學校體系清單
                    BindComboBox(ref Model);
                    #endregion

                    #endregion

                    ViewData["CheckBoxYearTitle"] = "學年度：";
                    ViewData["SiteMapUrl"] = "TeacherClass";
                    ViewData["SiteMapTitle"] = "教職類";
                    break;
                case "Teacher10-2":
                    #region 建立CheckBoxList
                    CheckBoxListHelper.CreateStaticCheckBox(ref Model, "SYS_RPT_EMPLOYMENT_COUNSELOR");
                    #region 建立篩選學校體系清單
                    BindComboBox(ref Model);
                    #endregion
                    #endregion

                    ViewData["CheckBoxYearTitle"] = "學年度：";
                    ViewData["SiteMapUrl"] = "TeacherClass";
                    ViewData["SiteMapTitle"] = "教職類";
                    break;
                case "Teacher11-1":
                    #region 建立CheckBoxList
                    CheckBoxListHelper.CreateStaticCheckBox(ref Model, "SYS_RPT_JOB2");
                    #region 建立篩選學校體系清單
                    BindComboBox(ref Model);
                    #endregion

                    #endregion

                    ViewData["CheckBoxYearTitle"] = "學年度：";
                    ViewData["SiteMapUrl"] = "TeacherClass";
                    ViewData["SiteMapTitle"] = "教職類";
                    break;
                case "Teacher11-2":
                    #region 建立CheckBoxList
                    CheckBoxListHelper.CreateStaticCheckBox(ref Model, "SYS_RPT_JOB2");
                    #region 建立篩選學校體系清單
                    BindComboBox(ref Model);
                    #endregion
                    #region 建立篩選國別清單
                    BindStateComboBox(ref Model);
                    #endregion
                    #endregion

                    ViewData["CheckBoxYearTitle"] = "學年度：";
                    ViewData["SiteMapUrl"] = "TeacherClass";
                    ViewData["SiteMapTitle"] = "教職類";
                    break;
                case "Teacher18":
                    #region 建立CheckBoxList
                    CheckBoxListHelper.CreateStaticCheckBox(ref Model, "SYS_RPT_T1_TEACH_HOUR_SUM_VIEW");
                    #region 建立篩選學校體系清單
                    BindComboBox(ref Model);
                    #endregion
                    #endregion

                    ViewData["CheckBoxYearTitle"] = "學年度：";
                    ViewData["SiteMapUrl"] = "TeacherClass";
                    ViewData["SiteMapTitle"] = "教職類";
                    break;
                case "Teacher19":
                    #region 建立CheckBoxList
                    CheckBoxListHelper.CreateStaticCheckBox(ref Model, "SYS_RPT_WORK_STATUS_SUM");
                    #region 建立篩選學校體系清單
                    BindComboBox(ref Model);
                    #endregion
                    #endregion

                    ViewData["CheckBoxYearTitle"] = "學年度：";
                    ViewData["SiteMapUrl"] = "TeacherClass";
                    ViewData["SiteMapTitle"] = "教職類";
                    break;
                case "Teacher20":
                    #region 建立CheckBoxList
                    CheckBoxListHelper.CreateStaticCheckBox(ref Model, "SYS_RPT_T1_SECONDMENT_SUM_VIEW");
                    #region 建立篩選學校體系清單
                    BindComboBox(ref Model);
                    #endregion
                    #endregion

                    ViewData["CheckBoxYearTitle"] = "學年度：";
                    ViewData["SiteMapUrl"] = "TeacherClass";
                    ViewData["SiteMapTitle"] = "教職類";
                    break;
                #endregion
                #region 研究類TempData
                case "Research01-1":
                    #region 建立CheckBoxList
                    CheckBoxListHelper.CreateStaticCheckBox(ref Model, "SYS_RPT_RESEARCH1");
                    #region 建立篩選學校體系清單
                    BindComboBox(ref Model);
                    #endregion

                    #endregion

                    ViewData["CheckBoxYearTitle"] = "年度：";
                    ViewData["SiteMapUrl"] = "ResearchClass";
                    ViewData["SiteMapTitle"] = "研究類";
                    break;
                case "Research02-1":
                    #region 建立CheckBoxList
                    CheckBoxListHelper.CreateStaticCheckBox(ref Model, "SYS_RPT_RESEARCH2");
                    #region 建立篩選學校體系清單
                    BindComboBox(ref Model);
                    #endregion

                    #endregion

                    ViewData["CheckBoxYearTitle"] = "年度：";
                    ViewData["SiteMapUrl"] = "ResearchClass";
                    ViewData["SiteMapTitle"] = "研究類";
                    //Explain_context.Add("2.正式學籍在學學生人數包含本國生、僑生、港澳生、陸生、外國學生。");
                    break;
                case "Research03-1":
                    #region 建立CheckBoxList
                    CheckBoxListHelper.CreateStaticCheckBox(ref Model, "SYS_RPT_RESEARCH3");
                    #region 建立篩選學校體系清單
                    BindComboBox(ref Model);
                    #endregion

                    #endregion

                    ViewData["CheckBoxYearTitle"] = "年度：";
                    ViewData["SiteMapUrl"] = "ResearchClass";
                    ViewData["SiteMapTitle"] = "研究類";
                    break;
                case "Research03-2":
                    #region 建立CheckBoxList
                    CheckBoxListHelper.CreateStaticCheckBox(ref Model, "SYS_RPT_RESEARCH3");
                    #region 建立篩選學校體系清單
                    BindComboBox(ref Model);
                    #endregion

                    #endregion

                    ViewData["CheckBoxYearTitle"] = "年度：";
                    ViewData["SiteMapUrl"] = "ResearchClass";
                    ViewData["SiteMapTitle"] = "研究類";
                    break;
                case "Research04-0":
                    #region 建立CheckBoxList
                    CheckBoxListHelper.CreateStaticCheckBox(ref Model, "SYS_RPT_RESEARCH4");
                    #region 建立篩選學校體系清單
                    BindComboBox(ref Model);
                    #endregion

                    #endregion

                    ViewData["CheckBoxYearTitle"] = "年度：";
                    ViewData["SiteMapUrl"] = "ResearchClass";
                    ViewData["SiteMapTitle"] = "研究類";
                    break;
                case "Research04-1":
                    #region 建立CheckBoxList
                    CheckBoxListHelper.CreateStaticCheckBox(ref Model, "SYS_RPT_TEACHER_RESEARCH_SPONSOR");
                    #region 建立篩選學校體系清單
                    BindComboBox(ref Model);
                    #endregion

                    #endregion

                    ViewData["CheckBoxYearTitle"] = "年度：";
                    ViewData["SiteMapUrl"] = "ResearchClass";
                    ViewData["SiteMapTitle"] = "研究類";
                    break;
                case "Research04-2":
                    #region 建立CheckBoxList
                    CheckBoxListHelper.CreateStaticCheckBox(ref Model, "SYS_RPT_TEACHER_RESEARCH_SPONSOR");
                    #region 建立篩選學校體系清單
                    BindComboBox(ref Model);
                    #endregion

                    #endregion

                    ViewData["CheckBoxYearTitle"] = "年度：";
                    ViewData["SiteMapUrl"] = "ResearchClass";
                    ViewData["SiteMapTitle"] = "研究類";
                    break;
                case "Research05-0-1":
                    #region 建立CheckBoxList
                    CheckBoxListHelper.CreateStaticCheckBox(ref Model, "SYS_RPT_RESEARCH5");
                    #region 建立篩選學校體系清單
                    BindComboBox(ref Model);
                    #endregion
                    //#region 建立篩選國別清單
                    //BindStateComboBox(ref Model);
                    //#endregion
                    #endregion
                    ViewData["CheckBoxYearTitle"] = "學年度：";
                    ViewData["SiteMapUrl"] = "ResearchClass";
                    ViewData["SiteMapTitle"] = "研究類";
                    break;
                case "Research05-0-2":
                    #region 建立CheckBoxList
                    CheckBoxListHelper.CreateStaticCheckBox(ref Model, "SYS_RPT_RESEARCH5");
                    #region 建立篩選學校體系清單
                    BindComboBox(ref Model);
                    #endregion
                    #region 建立篩選國別清單
                    BindStateComboBox(ref Model);
                    #endregion
                    #endregion
                    ViewData["CheckBoxYearTitle"] = "學年度：";
                    ViewData["SiteMapUrl"] = "ResearchClass";
                    ViewData["SiteMapTitle"] = "研究類";
                    break;
                case "Research05-2":
                    #region 建立CheckBoxList
                    CheckBoxListHelper.CreateStaticCheckBox(ref Model, "SYS_RPT_RESEARCH5");
                    #region 建立篩選學校體系清單
                    BindComboBox(ref Model);
                    #endregion
                    #region 建立篩選國別清單
                    BindStateComboBox(ref Model);
                    #endregion

                    #endregion

                    ViewData["CheckBoxYearTitle"] = "學年度：";
                    ViewData["SiteMapUrl"] = "ResearchClass";
                    ViewData["SiteMapTitle"] = "研究類";
                    break;
                case "Research06-0-1":
                    #region 建立CheckBoxList
                    CheckBoxListHelper.CreateStaticCheckBox(ref Model, "SYS_RPT_RESEARCH6");
                    #region 建立篩選學校體系清單
                    BindComboBox(ref Model);
                    #endregion
                    #endregion
                    ViewData["CheckBoxYearTitle"] = "學年度：";
                    ViewData["SiteMapUrl"] = "ResearchClass";
                    ViewData["SiteMapTitle"] = "研究類";
                    break;
                case "Research06-0-2":
                    #region 建立CheckBoxList
                    CheckBoxListHelper.CreateStaticCheckBox(ref Model, "SYS_RPT_RESEARCH6");
                    #region 建立篩選學校體系清單
                    BindComboBox(ref Model);
                    #endregion
                    #region 建立篩選國別清單
                    BindStateComboBox(ref Model);
                    #endregion
                    #endregion
                    ViewData["CheckBoxYearTitle"] = "學年度：";
                    ViewData["SiteMapUrl"] = "ResearchClass";
                    ViewData["SiteMapTitle"] = "研究類";
                    break;
                //case "Research06-1":
                //    #region 建立CheckBoxList
                //    CheckBoxListHelper.CreateStaticCheckBox(ref Model, "SYS_RPT_RESEARCH6");
                //    #region 建立篩選學校體系清單
                //    BindComboBox(ref Model);
                //    #endregion
                //    #region 建立篩選國別清單
                //    BindStateComboBox(ref Model);
                //    #endregion                    
                //    #endregion                    
                //    ViewData["CheckBoxYearTitle"] = "學年度：";
                //    ViewData["SiteMapUrl"] = "ResearchClass";
                //    ViewData["SiteMapTitle"] = "研究類";
                //    break;
                case "Research07-1":
                    #region 建立CheckBoxList
                    CheckBoxListHelper.CreateStaticCheckBox(ref Model, "SYS_RPT_RESEARCH7");
                    #region 建立篩選學校體系清單
                    BindComboBox(ref Model);
                    #endregion

                    #endregion

                    ViewData["CheckBoxYearTitle"] = "年度：";
                    ViewData["SiteMapUrl"] = "ResearchClass";
                    ViewData["SiteMapTitle"] = "研究類";
                    break;
                case "Research08-1":
                    #region 建立CheckBoxList
                    CheckBoxListHelper.CreateStaticCheckBox(ref Model, "SYS_RPT_RESEARCH8");
                    #region 建立篩選學校體系清單
                    BindComboBox(ref Model);
                    #endregion

                    #endregion

                    ViewData["CheckBoxYearTitle"] = "年度：";
                    ViewData["SiteMapUrl"] = "ResearchClass";
                    ViewData["SiteMapTitle"] = "研究類";
                    break;
                case "Research09-1":
                    #region 建立CheckBoxList
                    CheckBoxListHelper.CreateStaticCheckBox(ref Model, "SYS_RPT_RESEARCH8");
                    #region 建立篩選學校體系清單
                    BindComboBox(ref Model);
                    #endregion

                    #endregion

                    ViewData["CheckBoxYearTitle"] = "年度：";
                    ViewData["SiteMapUrl"] = "ResearchClass";
                    ViewData["SiteMapTitle"] = "研究類";
                    break;
                case "Research10-1":
                    #region 建立CheckBoxList
                    CheckBoxListHelper.CreateStaticCheckBox(ref Model, "SYS_RPT_RESEARCH_AUTHORIZATION");
                    #region 建立篩選學校體系清單
                    BindComboBox(ref Model);
                    #endregion

                    #endregion

                    ViewData["CheckBoxYearTitle"] = "年度：";
                    ViewData["SiteMapUrl"] = "ResearchClass";
                    ViewData["SiteMapTitle"] = "研究類";
                    break;
                case "Research11-1":
                    #region 建立CheckBoxList
                    CheckBoxListHelper.CreateStaticCheckBox(ref Model, "SYS_RPT_RESEARCH10");
                    #region 建立篩選學校體系清單
                    BindComboBox(ref Model);
                    #endregion

                    #endregion

                    ViewData["CheckBoxYearTitle"] = "年度：";
                    ViewData["SiteMapUrl"] = "ResearchClass";
                    ViewData["SiteMapTitle"] = "研究類";
                    break;
                case "Research12-1":
                    #region 建立CheckBoxList
                    CheckBoxListHelper.CreateStaticCheckBox(ref Model, "SYS_RPT_RESEARCH11");
                    #region 建立篩選學校體系清單
                    BindComboBox(ref Model);
                    #endregion

                    #endregion

                    ViewData["CheckBoxYearTitle"] = "年度：";
                    ViewData["SiteMapUrl"] = "ResearchClass";
                    ViewData["SiteMapTitle"] = "研究類";
                    break;
                case "Research13-1":
                    #region 建立CheckBoxList
                    CheckBoxListHelper.CreateStaticCheckBox(ref Model, "SYS_RPT_RESEARCH12");
                    #region 建立篩選學校體系清單
                    BindComboBox(ref Model);
                    #endregion

                    #endregion

                    ViewData["CheckBoxYearTitle"] = "年度：";
                    ViewData["SiteMapUrl"] = "ResearchClass";
                    ViewData["SiteMapTitle"] = "研究類";
                    break;
                case "Research14-1":
                    #region 建立CheckBoxList
                    CheckBoxListHelper.CreateStaticCheckBox(ref Model, "SYS_RPT_RESEARCH13");
                    #region 建立篩選學校體系清單
                    BindComboBox(ref Model);
                    #endregion

                    #endregion

                    ViewData["CheckBoxYearTitle"] = "年度：";
                    ViewData["SiteMapUrl"] = "ResearchClass";
                    ViewData["SiteMapTitle"] = "研究類";
                    break;
                case "Research14-2":
                    #region 建立CheckBoxList
                    CheckBoxListHelper.CreateStaticCheckBox(ref Model, "SYS_RPT_RESEARCH13");
                    #region 建立篩選學校體系清單
                    BindComboBox(ref Model);
                    #endregion
                    #region 建立篩選國別清單
                    BindStateComboBox(ref Model);
                    #endregion
                    #endregion

                    ViewData["CheckBoxYearTitle"] = "年度：";
                    ViewData["SiteMapUrl"] = "ResearchClass";
                    ViewData["SiteMapTitle"] = "研究類";
                    break;
                case "Research15-1":
                    #region 建立CheckBoxList
                    CheckBoxListHelper.CreateStaticCheckBox(ref Model, "SYS_RPT_RESEARCH14");
                    #region 建立篩選學校體系清單
                    BindComboBox(ref Model);
                    #endregion
                    #region 建立篩選國別清單
                    BindStateComboBox(ref Model);
                    #endregion
                    #endregion

                    ViewData["CheckBoxYearTitle"] = "年度：";
                    ViewData["SiteMapUrl"] = "ResearchClass";
                    ViewData["SiteMapTitle"] = "研究類";
                    break;
                case "Research15-2":
                    #region 建立CheckBoxList
                    CheckBoxListHelper.CreateStaticCheckBox(ref Model, "SYS_RPT_RESEARCH14");
                    #region 建立篩選學校體系清單
                    BindComboBox(ref Model);
                    #endregion
                    #region 建立篩選國別清單
                    BindStateComboBox(ref Model);
                    #endregion
                    #endregion

                    ViewData["CheckBoxYearTitle"] = "年度：";
                    ViewData["SiteMapUrl"] = "ResearchClass";
                    ViewData["SiteMapTitle"] = "研究類";
                    break;
                case "Research16-1":
                    #region 建立CheckBoxList
                    CheckBoxListHelper.CreateStaticCheckBox(ref Model, "SYS_RPT_RESEARCH15");
                    #region 建立篩選學校體系清單
                    BindComboBox(ref Model);
                    #endregion
                    #endregion

                    ViewData["CheckBoxYearTitle"] = "年度：";
                    ViewData["SiteMapUrl"] = "ResearchClass";
                    ViewData["SiteMapTitle"] = "研究類";
                    break;
                case "Research16-2":
                    #region 建立CheckBoxList
                    CheckBoxListHelper.CreateStaticCheckBox(ref Model, "SYS_RPT_RESEARCH15");
                    #region 建立篩選學校體系清單
                    BindComboBox(ref Model);
                    #endregion
                    #endregion

                    ViewData["CheckBoxYearTitle"] = "年度：";
                    ViewData["SiteMapUrl"] = "ResearchClass";
                    ViewData["SiteMapTitle"] = "研究類";
                    break;
                case "Research17-0-1":
                    #region 建立CheckBoxList
                    CheckBoxListHelper.CreateStaticCheckBox(ref Model, "SYS_RPT_RESEARCH16");
                    #region 建立篩選學校體系清單
                    BindComboBox(ref Model);
                    #endregion
                    #endregion
                    ViewData["CheckBoxYearTitle"] = "年度：";
                    ViewData["SiteMapUrl"] = "ResearchClass";
                    ViewData["SiteMapTitle"] = "研究類";
                    break;
                case "Research17-0-2":
                    #region 建立CheckBoxList
                    CheckBoxListHelper.CreateStaticCheckBox(ref Model, "SYS_RPT_RESEARCH16");
                    #region 建立篩選學校體系清單
                    BindComboBox(ref Model);
                    #endregion
                    #region 建立篩選國別清單
                    BindStateComboBox(ref Model);
                    #endregion
                    #endregion
                    ViewData["CheckBoxYearTitle"] = "年度：";
                    ViewData["SiteMapUrl"] = "ResearchClass";
                    ViewData["SiteMapTitle"] = "研究類";
                    break;
                //case "Research17-1":
                //    #region 建立CheckBoxList
                //    CheckBoxListHelper.CreateStaticCheckBox(ref Model, "SYS_RPT_RESEARCH16");
                //    #region 建立篩選學校體系清單
                //    BindComboBox(ref Model);
                //    #endregion
                //    #region 建立篩選國別清單
                //    BindStateComboBox(ref Model);
                //    #endregion
                //    #endregion

                //    ViewData["CheckBoxYearTitle"] = "年度：";
                //    ViewData["SiteMapUrl"] = "ResearchClass";
                //    ViewData["SiteMapTitle"] = "研究類";
                //    break;
                case "Research17-2":
                    #region 建立CheckBoxList
                    CheckBoxListHelper.CreateStaticCheckBox(ref Model, "SYS_RPT_RESEARCH16");
                    #region 建立篩選學校體系清單
                    BindComboBox(ref Model);
                    #endregion
                    #region 建立篩選國別清單
                    BindStateComboBox(ref Model);
                    #endregion
                    #endregion

                    ViewData["CheckBoxYearTitle"] = "年度：";
                    ViewData["SiteMapUrl"] = "ResearchClass";
                    ViewData["SiteMapTitle"] = "研究類";
                    break;
                case "Research31-1":
                    #region 建立CheckBoxList
                    CheckBoxListHelper.CreateStaticCheckBox(ref Model, "SYS_RPT_RESEARCH17");
                    #region 建立篩選學校體系清單
                    BindComboBox(ref Model);
                    #endregion

                    #endregion
                    ViewData["CheckBoxYearTitle"] = "年度：";
                    ViewData["SiteMapUrl"] = "ResearchClass";
                    ViewData["SiteMapTitle"] = "研究類";
                    break;
                case "Research31-2":
                    #region 建立CheckBoxList
                    CheckBoxListHelper.CreateStaticCheckBox(ref Model, "SYS_RPT_RESEARCH18");
                    #region 建立篩選學校體系清單
                    BindComboBox(ref Model);
                    #endregion

                    #endregion
                    ViewData["CheckBoxYearTitle"] = "年度：";
                    ViewData["SiteMapUrl"] = "ResearchClass";
                    ViewData["SiteMapTitle"] = "研究類";
                    break;
                case "Research32-1":
                    #region 建立CheckBoxList
                    CheckBoxListHelper.CreateStaticCheckBox(ref Model, "SYS_RPT_RESEARCH19");
                    #region 建立篩選學校體系清單
                    BindComboBox(ref Model);
                    #endregion

                    #endregion
                    ViewData["CheckBoxYearTitle"] = "年度：";
                    ViewData["SiteMapUrl"] = "ResearchClass";
                    ViewData["SiteMapTitle"] = "研究類";
                    break;
                case "Research33-1":
                    #region 建立CheckBoxList
                    CheckBoxListHelper.CreateStaticCheckBox(ref Model, "SYS_RPT_RESEARCH20");
                    #region 建立篩選學校體系清單
                    BindComboBox(ref Model);
                    #endregion
                    #endregion
                    ViewData["CheckBoxYearTitle"] = "年度：";
                    ViewData["SiteMapUrl"] = "ResearchClass";
                    ViewData["SiteMapTitle"] = "研究類";
                    break;
                #endregion
                #region 校務類TempData
                case "SchoolStuff01-1":
                    #region 建立CheckBoxList
                    CheckBoxListHelper.CreateStaticCheckBox(ref Model, "SYS_RPT_SCHOOL1");
                    #region 建立篩選學校體系清單
                    BindComboBox(ref Model);
                    #endregion
                    #region 建立篩選台灣縣市地區清單
                    BindAreaComboBox(ref Model);
                    #endregion
                    #endregion
                    ViewData["CheckBoxYearTitle"] = "學年度：";
                    ViewData["SiteMapUrl"] = "SchoolClass";
                    ViewData["SiteMapTitle"] = "校務類";
                    //Explain_context.Add("2.正式學籍在學學生人數包含本國生、僑生、港澳生、陸生、外國學生。");
                    break;
                case "SchoolStuff01-2":
                    #region 建立CheckBoxList
                    CheckBoxListHelper.CreateStaticCheckBox(ref Model, "SYS_RPT_SCHOOL1");
                    #region 建立篩選學校體系清單
                    BindComboBox(ref Model);
                    #endregion
                    #region 建立篩選台灣縣市地區清單
                    BindAreaComboBox(ref Model);
                    #endregion
                    #endregion
                    ViewData["CheckBoxYearTitle"] = "學年度：";
                    ViewData["SiteMapUrl"] = "SchoolClass";
                    ViewData["SiteMapTitle"] = "校務類";
                    break;
                case "SchoolStuff02-1":
                    #region 建立CheckBoxList
                    CheckBoxListHelper.CreateStaticCheckBox(ref Model, "SYS_RPT_SCHOOL2");
                    #region 建立篩選學校體系清單
                    BindComboBox(ref Model);
                    #endregion
                    #region 建立篩選台灣縣市地區清單
                    BindAreaComboBox(ref Model);
                    #endregion
                    #endregion

                    ViewData["CheckBoxYearTitle"] = "學年度：";
                    ViewData["SiteMapUrl"] = "SchoolClass";
                    ViewData["SiteMapTitle"] = "校務類";
                    break;
                case "SchoolStuff02-2":
                    #region 建立CheckBoxList
                    CheckBoxListHelper.CreateStaticCheckBox(ref Model, "SYS_RPT_SCHOOL2");
                    #region 建立篩選學校體系清單
                    BindComboBox(ref Model);
                    #endregion

                    #endregion

                    ViewData["CheckBoxYearTitle"] = "學年度：";
                    ViewData["SiteMapUrl"] = "SchoolClass";
                    ViewData["SiteMapTitle"] = "校務類";
                    break;
                case "SchoolStuff03-1":
                    #region 建立CheckBoxList
                    CheckBoxListHelper.CreateStaticCheckBox(ref Model, "SYS_RPT_SCHOOL3");
                    #region 建立篩選學校體系清單
                    BindComboBox(ref Model);
                    #endregion
                    #region 建立篩選台灣縣市地區清單
                    BindAreaComboBox(ref Model);
                    #endregion
                    #endregion

                    ViewData["CheckBoxYearTitle"] = "學年度：";
                    ViewData["SiteMapUrl"] = "SchoolClass";
                    ViewData["SiteMapTitle"] = "校務類";
                    break;
                case "SchoolStuff03-2":
                    #region 建立CheckBoxList
                    CheckBoxListHelper.CreateStaticCheckBox(ref Model, "SYS_RPT_SCHOOL3");
                    #region 建立篩選學校體系清單
                    BindComboBox(ref Model);
                    #endregion
                    #region 建立篩選台灣縣市地區清單
                    BindAreaComboBox(ref Model);
                    #endregion
                    #endregion

                    ViewData["CheckBoxYearTitle"] = "學年度：";
                    ViewData["SiteMapUrl"] = "SchoolClass";
                    ViewData["SiteMapTitle"] = "校務類";
                    break;
                case "SchoolStuff04-1":
                    #region 建立CheckBoxList
                    CheckBoxListHelper.CreateStaticCheckBox(ref Model, "SYS_RPT_SCHOOL4");
                    #region 建立篩選學校體系清單
                    BindComboBox(ref Model);
                    #endregion
                    #region 建立篩選台灣縣市地區清單
                    BindAreaComboBox(ref Model);
                    #endregion
                    #endregion

                    ViewData["CheckBoxYearTitle"] = "學年度：";
                    ViewData["SiteMapUrl"] = "SchoolClass";
                    ViewData["SiteMapTitle"] = "校務類";
                    break;
                case "SchoolStuff04-2":
                    #region 建立CheckBoxList
                    CheckBoxListHelper.CreateStaticCheckBox(ref Model, "SYS_RPT_SCHOOL4");
                    #region 建立篩選學校體系清單
                    BindComboBox(ref Model);
                    #endregion

                    #endregion

                    ViewData["CheckBoxYearTitle"] = "學年度：";
                    ViewData["SiteMapUrl"] = "SchoolClass";
                    ViewData["SiteMapTitle"] = "校務類";
                    break;
                case "SchoolStuff05-1":
                    #region 建立CheckBoxList
                    CheckBoxListHelper.CreateStaticCheckBox(ref Model, "SYS_RPT_SCHOOL5");
                    #region 建立篩選學校體系清單
                    BindComboBox(ref Model);
                    #endregion
                    #region 建立篩選台灣縣市地區清單
                    BindAreaComboBox(ref Model);
                    #endregion
                    #endregion

                    ViewData["CheckBoxYearTitle"] = "學年度：";
                    ViewData["SiteMapUrl"] = "SchoolClass";
                    ViewData["SiteMapTitle"] = "校務類";
                    break;
                case "SchoolStuff06-1":
                    #region 建立CheckBoxList
                    CheckBoxListHelper.CreateStaticCheckBox(ref Model, "SYS_RPT_SCHOOL6");
                    #region 建立篩選學校體系清單
                    BindComboBox(ref Model);
                    #endregion

                    #endregion

                    ViewData["CheckBoxYearTitle"] = "學年度：";
                    ViewData["SiteMapUrl"] = "SchoolClass";
                    ViewData["SiteMapTitle"] = "校務類";
                    break;
                case "SchoolStuff06-2":
                    #region 建立CheckBoxList
                    CheckBoxListHelper.CreateStaticCheckBox(ref Model, "SYS_RPT_SCHOOL6");
                    #region 建立篩選學校體系清單
                    BindComboBox(ref Model);
                    #endregion
                    #endregion
                    ViewData["CheckBoxYearTitle"] = "學年度：";
                    ViewData["SiteMapUrl"] = "SchoolClass";
                    ViewData["SiteMapTitle"] = "校務類";
                    break;
                case "SchoolStuff07-1":
                    #region 建立CheckBoxList
                    CheckBoxListHelper.CreateStaticCheckBox(ref Model, "SYS_RPT_SCHOOL7");
                    #region 建立篩選學校體系清單
                    BindComboBox(ref Model);
                    #endregion
                    #endregion
                    ViewData["CheckBoxYearTitle"] = "學年度：";
                    ViewData["SiteMapUrl"] = "SchoolClass";
                    ViewData["SiteMapTitle"] = "校務類";
                    break;
                case "SchoolStuff08-1":
                    #region 建立CheckBoxList
                    CheckBoxListHelper.CreateStaticCheckBox(ref Model, "SYS_RPT_SCHOOL8");
                    #region 建立篩選學校體系清單
                    BindComboBox(ref Model);
                    #endregion
                    #endregion
                    ViewData["CheckBoxYearTitle"] = "學年度：";
                    ViewData["SiteMapUrl"] = "SchoolClass";
                    ViewData["SiteMapTitle"] = "校務類";
                    break;
                case "SchoolStuff09-1":
                    #region 建立CheckBoxList
                    CheckBoxListHelper.CreateStaticCheckBox(ref Model, "SYS_RPT_SCHOOL8");
                    #region 建立篩選學校體系清單
                    BindComboBox(ref Model);
                    #endregion
                    #endregion
                    ViewData["CheckBoxYearTitle"] = "學年度：";
                    ViewData["SiteMapUrl"] = "SchoolClass";
                    ViewData["SiteMapTitle"] = "校務類";
                    break;
                case "SchoolStuff10-1":
                    #region 建立CheckBoxList
                    CheckBoxListHelper.CreateStaticCheckBox(ref Model, "SYS_RPT_SCHOOL8");
                    #region 建立篩選學校體系清單
                    BindComboBox(ref Model);
                    #endregion
                    #endregion
                    ViewData["CheckBoxYearTitle"] = "學年度：";
                    ViewData["SiteMapUrl"] = "SchoolClass";
                    ViewData["SiteMapTitle"] = "校務類";
                    break;
                case "SchoolStuff11-0":
                    #region 建立CheckBoxList
                    CheckBoxListHelper.CreateStaticCheckBox(ref Model, "SYS_RPT_SCHOOL9");
                    #region 建立篩選學校體系清單
                    BindComboBox(ref Model);
                    #endregion
                    #endregion
                    ViewData["CheckBoxYearTitle"] = "學年度：";
                    ViewData["SiteMapUrl"] = "SchoolClass";
                    ViewData["SiteMapTitle"] = "校務類";
                    break;
                case "SchoolStuff11-1":
                    #region 建立CheckBoxList
                    CheckBoxListHelper.CreateStaticCheckBox(ref Model, "SYS_RPT_SCHOOL9");
                    #region 建立篩選學校體系清單
                    BindComboBox(ref Model);
                    #endregion
                    #endregion
                    ViewData["CheckBoxYearTitle"] = "學年度：";
                    ViewData["SiteMapUrl"] = "SchoolClass";
                    ViewData["SiteMapTitle"] = "校務類";
                    break;
                case "SchoolStuff11-1-1":
                    #region 建立CheckBoxList
                    CheckBoxListHelper.CreateStaticCheckBox(ref Model, "SYS_RPT_SCHOOL9");
                    #region 建立篩選學校體系清單
                    BindComboBox(ref Model);
                    #endregion
                    #endregion
                    ViewData["CheckBoxYearTitle"] = "學年度：";
                    ViewData["SiteMapUrl"] = "SchoolClass";
                    ViewData["SiteMapTitle"] = "校務類";
                    break;
                case "SchoolStuff11-1-2":
                    #region 建立CheckBoxList
                    CheckBoxListHelper.CreateStaticCheckBox(ref Model, "SYS_RPT_SCHOOL9");
                    #region 建立篩選學校體系清單
                    BindComboBox(ref Model);
                    #endregion
                    #endregion
                    ViewData["CheckBoxYearTitle"] = "學年度：";
                    ViewData["SiteMapUrl"] = "SchoolClass";
                    ViewData["SiteMapTitle"] = "校務類";
                    break;
                case "SchoolStuff11-2":
                    #region 建立CheckBoxList
                    CheckBoxListHelper.CreateStaticCheckBox(ref Model, "SYS_RPT_SCHOOL9");
                    #region 建立篩選學校體系清單
                    BindComboBox(ref Model);
                    #endregion
                    #endregion
                    ViewData["CheckBoxYearTitle"] = "學年度：";
                    ViewData["SiteMapUrl"] = "SchoolClass";
                    ViewData["SiteMapTitle"] = "校務類";
                    break;
                case "SchoolStuff12-1":
                    #region 建立CheckBoxList
                    CheckBoxListHelper.CreateStaticCheckBox(ref Model, "SYS_RPT_SCHOOL10");
                    #region 建立篩選學校體系清單
                    BindComboBox(ref Model);
                    #endregion
                    #endregion
                    ViewData["CheckBoxYearTitle"] = "學年度：";
                    ViewData["SiteMapUrl"] = "SchoolClass";
                    ViewData["SiteMapTitle"] = "校務類";
                    break;
                case "SchoolStuffEngCourse01-1":
                    #region 建立CheckBoxList
                    CheckBoxListHelper.CreateStaticCheckBox(ref Model, "SBR_FOREIGN_LANGUAGE_TEACHER_AND_STUDENT_STATISTIC");
                    #region 建立篩選學校體系清單
                    BindComboBox(ref Model);
                    #endregion
                    #endregion
                    ViewData["CheckBoxYearTitle"] = "學年度：";
                    ViewData["SiteMapUrl"] = "SchoolClass";
                    ViewData["SiteMapTitle"] = "校務類";
                    break;
                case "SchoolStuffCourseCredits01-1":
                    #region 建立CheckBoxList
                    CheckBoxListHelper.CreateStaticCheckBox(ref Model, "SBR_COMPULSORY_COURSE_CREDITS");
                    #region 建立篩選學校體系清單
                    BindComboBox(ref Model);
                    #endregion
                    #endregion
                    ViewData["CheckBoxYearTitle"] = "學年度：";
                    ViewData["SiteMapUrl"] = "SchoolClass";
                    ViewData["SiteMapTitle"] = "校務類";
                    break;
                case "SchoolStuffGraduateCreditStructure01-1":
                    #region 建立CheckBoxList
                    CheckBoxListHelper.CreateStaticCheckBox(ref Model, "SBR_GRADUATE_CREDIT_STRUCTURE");
                    #region 建立篩選學校體系清單
                    BindComboBox(ref Model);
                    #endregion
                    #endregion
                    ViewData["CheckBoxYearTitle"] = "學年度：";
                    ViewData["SiteMapUrl"] = "SchoolClass";
                    ViewData["SiteMapTitle"] = "校務類";
                    break;
                case "SchoolStuffAssistantFund01-1":
                    #region 建立CheckBoxList
                    CheckBoxListHelper.CreateStaticCheckBox(ref Model, "SBR_PART_TIME_ASSISTANT_AND_EXPENDITURE");
                    #region 建立篩選學校體系清單
                    BindComboBox(ref Model);
                    #endregion
                    #endregion
                    ViewData["CheckBoxYearTitle"] = "學年度：";
                    ViewData["SiteMapUrl"] = "SchoolClass";
                    ViewData["SiteMapTitle"] = "校務類";
                    break;
                case "SchoolStuffAssistantFundSource01-1":
                    #region 建立CheckBoxList
                    CheckBoxListHelper.CreateStaticCheckBox(ref Model, "SBR_PART_TIME_ASSISTANT_EXPENDITURE_SOURCE");
                    #region 建立篩選學校體系清單
                    BindComboBox(ref Model);
                    #endregion
                    #endregion
                    ViewData["CheckBoxYearTitle"] = "學年度：";
                    ViewData["SiteMapUrl"] = "SchoolClass";
                    ViewData["SiteMapTitle"] = "校務類";
                    break;
                case "SchoolStuffStipendImplementationEffect01-1":
                    #region 建立CheckBoxList
                    CheckBoxListHelper.CreateStaticCheckBox(ref Model, "SBR_STIPEND_IMPLEMENTATION_EFFECT");
                    #region 建立篩選學校體系清單
                    BindComboBox(ref Model);
                    #endregion
                    #endregion
                    ViewData["CheckBoxYearTitle"] = "學年度：";
                    ViewData["SiteMapUrl"] = "SchoolClass";
                    ViewData["SiteMapTitle"] = "校務類";
                    break;
                case "SchoolStuffAvgMonthlyExpensesOfAssistant01-1":
                    #region 建立CheckBoxList
                    CheckBoxListHelper.CreateStaticCheckBox(ref Model, "SBR_AVG_MONTHLY_EXPENSES_OF_ASSISTANT");
                    #region 建立篩選學校體系清單
                    BindComboBox(ref Model);
                    #endregion
                    #endregion
                    ViewData["CheckBoxYearTitle"] = "學年度：";
                    ViewData["SiteMapUrl"] = "SchoolClass";
                    ViewData["SiteMapTitle"] = "校務類";
                    break;
                case "SchoolStuffMonthlyOfQuotasForSpecialPersonnel01-1":
                    #region 建立CheckBoxList
                    CheckBoxListHelper.CreateStaticCheckBox(ref Model, "SBR_MONTHLY_OF_QUOTAS_FOR_SPECIAL_PERSONNEL");
                    #region 建立篩選學校體系清單
                    BindComboBox(ref Model);
                    #endregion
                    #endregion
                    ViewData["CheckBoxYearTitle"] = "學年度：";
                    ViewData["SiteMapUrl"] = "SchoolClass";
                    ViewData["SiteMapTitle"] = "校務類";
                    break;
                #endregion
                #region 財務類TempData
                case "Finance01-1":
                    #region 建立CheckBoxList
                    CheckBoxListHelper.CreateStaticCheckBox(ref Model, "SYS_RPT_FINANCIAL8");
                    #region 建立篩選學校體系清單
                    BindComboBox(ref Model);
                    #endregion
                    #endregion
                    ViewData["CheckBoxYearTitle"] = "年度：";
                    ViewData["SiteMapUrl"] = "FinanceClass";
                    ViewData["SiteMapTitle"] = "財務類";
                    break;
                case "Finance01-2":
                    #region 建立CheckBoxList
                    CheckBoxListHelper.CreateStaticCheckBox(ref Model, "SYS_RPT_FINANCIAL8");
                    #region 建立篩選學校體系清單
                    BindComboBox(ref Model);
                    #endregion
                    #endregion
                    ViewData["CheckBoxYearTitle"] = "學年度：";
                    ViewData["SiteMapUrl"] = "FinanceClass";
                    ViewData["SiteMapTitle"] = "財務類";
                    break;
                case "Finance02-1":
                    #region 建立CheckBoxList
                    CheckBoxListHelper.CreateStaticCheckBox(ref Model, "SYS_RPT_FINANCIAL8");
                    #region 建立篩選學校體系清單
                    BindComboBox(ref Model);
                    #endregion
                    #endregion
                    ViewData["CheckBoxYearTitle"] = "年度：";
                    ViewData["SiteMapUrl"] = "FinanceClass";
                    ViewData["SiteMapTitle"] = "財務類";
                    break;
                case "Finance02-2":
                    #region 建立CheckBoxList
                    CheckBoxListHelper.CreateStaticCheckBox(ref Model, "SYS_RPT_FINANCIAL8");
                    #region 建立篩選學校體系清單
                    BindComboBox(ref Model);
                    #endregion
                    #endregion
                    ViewData["CheckBoxYearTitle"] = "學年度：";
                    ViewData["SiteMapUrl"] = "FinanceClass";
                    ViewData["SiteMapTitle"] = "財務類";
                    break;
                case "Finance03-1":
                    #region 建立CheckBoxList
                    CheckBoxListHelper.CreateStaticCheckBox(ref Model, "SYS_RPT_FINANCIAL8");
                    #region 建立篩選學校體系清單
                    BindComboBox(ref Model);
                    #endregion
                    #endregion
                    ViewData["CheckBoxYearTitle"] = "學年度：";
                    ViewData["SiteMapUrl"] = "FinanceClass";
                    ViewData["SiteMapTitle"] = "財務類";
                    break;
                case "Finance03-2":
                    #region 建立CheckBoxList
                    CheckBoxListHelper.CreateStaticCheckBox(ref Model, "SYS_RPT_FINANCIAL8");
                    #region 建立篩選學校體系清單
                    BindComboBox(ref Model);
                    #endregion
                    #endregion
                    ViewData["CheckBoxYearTitle"] = "學年度：";
                    ViewData["SiteMapUrl"] = "FinanceClass";
                    ViewData["SiteMapTitle"] = "財務類";
                    break;
                case "Finance04-1":
                    #region 建立CheckBoxList
                    CheckBoxListHelper.CreateStaticCheckBox(ref Model, "SYS_RPT_FINANCIAL8");
                    #region 建立篩選學校體系清單
                    BindComboBox(ref Model);
                    #endregion
                    #endregion
                    ViewData["CheckBoxYearTitle"] = "學年度：";
                    ViewData["SiteMapUrl"] = "FinanceClass";
                    ViewData["SiteMapTitle"] = "財務類";
                    break;
                case "Finance04-2":
                    #region 建立CheckBoxList
                    CheckBoxListHelper.CreateStaticCheckBox(ref Model, "SYS_RPT_FINANCIAL8");
                    #region 建立篩選學校體系清單
                    BindComboBox(ref Model);
                    #endregion
                    #endregion
                    ViewData["CheckBoxYearTitle"] = "學年度：";
                    ViewData["SiteMapUrl"] = "FinanceClass";
                    ViewData["SiteMapTitle"] = "財務類";
                    break;
                case "Finance20":
                    #region 建立CheckBoxList
                    CheckBoxListHelper.CreateStaticCheckBox(ref Model, "SYS_RPT_FINANCIAL8");
                    #region 建立篩選學校體系清單
                    BindComboBox(ref Model);
                    #endregion
                    #endregion
                    ViewData["CheckBoxYearTitle"] = "學年度：";
                    ViewData["SiteMapUrl"] = "FinanceClass";
                    ViewData["SiteMapTitle"] = "財務類";
                    break;
                #endregion
                #region 綜合類TempData
                case "Composite01-1":
                    #region 建立CheckBoxList
                    CheckBoxListHelper.CreateStaticCheckBox(ref Model, "SYS_RPT_FINANCIAL8");
                    #region 建立篩選學校體系清單
                    BindComboBox(ref Model);
                    #endregion
                    #endregion
                    ViewData["CheckBoxYearTitle"] = "學年度：";
                    ViewData["SiteMapUrl"] = "CompositeClass";
                    ViewData["SiteMapTitle"] = "綜合類";
                    break;
                case "Composite02-1":
                    #region 建立CheckBoxList
                    CheckBoxListHelper.CreateStaticCheckBox(ref Model, "SYS_RPT_FINANCIAL8");
                    #region 建立篩選學校體系清單
                    BindComboBox(ref Model);
                    #endregion
                    #endregion
                    ViewData["CheckBoxYearTitle"] = "學年度：";
                    ViewData["SiteMapUrl"] = "CompositeClass";
                    ViewData["SiteMapTitle"] = "綜合類";
                    break;
                case "Composite03-1":
                    #region 建立CheckBoxList
                    CheckBoxListHelper.CreateStaticCheckBox(ref Model, "SYS_RPT_FINANCIAL8");
                    #region 建立篩選學校體系清單
                    BindComboBox(ref Model);
                    #endregion
                    #endregion
                    ViewData["CheckBoxYearTitle"] = "學年度：";
                    ViewData["SiteMapUrl"] = "CompositeClass";
                    ViewData["SiteMapTitle"] = "綜合類";
                    break;
                case "Composite04-1":
                    #region 建立CheckBoxList
                    CheckBoxListHelper.CreateStaticCheckBox(ref Model, "SYS_RPT_STUDENT15");
                    #region 建立篩選學校體系清單
                    BindComboBox(ref Model);
                    #endregion
                    #endregion
                    ViewData["CheckBoxYearTitle"] = "學年度：";
                    ViewData["SiteMapUrl"] = "CompositeClass";
                    ViewData["SiteMapTitle"] = "綜合類";
                    break;
                #endregion
            }
            BindStaticCheckBox(ref Model);
            //Model.TableDefine = Explain_context;
            TempData[tableEngName] = Model;
        }

        private void BindStaticCheckBox(ref BrowseViewModels Model)
        {
            Model.CheckBoxList_Kind_Model = CheckedBox(Model.CheckKind, Model.CheckBoxList_Kind_Model);
            Model.CheckBoxList_Type_Model = CheckedBox(Model.CheckType, Model.CheckBoxList_Type_Model);
            Model.CheckBoxList_YEAR_Model = CheckedBox(Model.CheckYEAR, Model.CheckBoxList_YEAR_Model);
            Model.CheckBoxList_SEMESTER_Model = CheckedBox(Model.CheckSEMESTER, Model.CheckBoxList_SEMESTER_Model);
            Model.CheckBoxList_School_Model = CheckedBox(Model.CheckSchool, Model.CheckBoxList_School_Model);

            ViewData["YEAR"] = Model.CheckBoxList_YEAR_Model;
            ViewData["SEMESTER"] = Model.CheckBoxList_SEMESTER_Model;
            ViewData["Kind"] = Model.CheckBoxList_Kind_Model;
            ViewData["Type"] = Model.CheckBoxList_Type_Model;
            ViewData["School"] = Model.CheckBoxList_School_Model;

            ViewData["TopSchool"] = Model.CheckBoxList_School_Model;
            


            switch (Model.TableEngName)
            {
                #region 學生類CheckBox
                case "Student01-2":
                    //Model.CheckBoxList_ThreeKind_Model = CheckedBox(Model.CheckThreeKind, Model.CheckBoxList_ThreeKind_Model);
                    //ViewData["treekind_list"] = Model.Check_treekind_list;
                    //Model.CheckBoxList_dicDiscipline_Model = CheckedBox(Model.Checkdic, Model.CheckBoxList_dicDiscipline_Model);
                    //Model.CheckBoxList_ClassName_Model = CheckedBox(Model.CheckClass, Model.CheckBoxList_ClassName_Model);
                    //ViewData["Dic"] = Model.CheckBoxList_dicDiscipline_Model;
                    //ViewData["ClassName"] = Model.CheckBoxList_ClassName_Model;
                    Model.CheckBoxList_IscedLevel1_Model = CheckedBox(Model.CheckThreeKind, Model.CheckBoxList_IscedLevel1_Model);
                    Model.CheckBoxList_IscedLevel2_Model = CheckedBox(Model.Checkdic, Model.CheckBoxList_IscedLevel2_Model);
                    Model.CheckBoxList_IscedLevel3_Model = CheckedBox(Model.CheckClass, Model.CheckBoxList_IscedLevel3_Model);
                    Model.CheckBoxList_IscedLevel4_Model = CheckedBox(Model.CheckClass, Model.CheckBoxList_IscedLevel4_Model);
                    

                    Model.CheckBoxList_DEP_DET_ID_Model = CheckedBox(Model.CheckDEP_DET_ID, Model.CheckBoxList_DEP_DET_ID_Model);
                    ViewData["DEP_DET"] = Model.CheckBoxList_DEP_DET_ID_Model;
                    Model.CheckBoxList_Grade_Model = CheckedBox(Model.CheckGrade, Model.CheckBoxList_Grade_Model);
                    ViewData["Grade"] = Model.CheckBoxList_Grade_Model;
                    break;
                case "Student01-1-2":
                    Model.CheckBoxList_DEP_DET_ID_Model = CheckedBox(Model.CheckDEP_DET_ID, Model.CheckBoxList_DEP_DET_ID_Model);
                    ViewData["DEP_DET"] = Model.CheckBoxList_DEP_DET_ID_Model;
                    break;
                case "Student01-1-3":
                    //Model.CheckBoxList_ThreeKind_Model = CheckedBox(Model.CheckThreeKind, Model.CheckBoxList_ThreeKind_Model);
                    //ViewData["treekind_list"] = Model.Check_treekind_list;
                    //Model.CheckBoxList_dicDiscipline_Model = CheckedBox(Model.Checkdic, Model.CheckBoxList_dicDiscipline_Model);
                    //Model.CheckBoxList_ClassName_Model = CheckedBox(Model.CheckClass, Model.CheckBoxList_ClassName_Model);
                    //ViewData["Dic"] = Model.CheckBoxList_dicDiscipline_Model;
                    //ViewData["ClassName"] = Model.CheckBoxList_ClassName_Model;                    
                    Model.CheckBoxList_IscedLevel1_Model = CheckedBox(Model.CheckThreeKind, Model.CheckBoxList_IscedLevel1_Model);
                    Model.CheckBoxList_IscedLevel2_Model = CheckedBox(Model.Checkdic, Model.CheckBoxList_IscedLevel2_Model);
                    Model.CheckBoxList_IscedLevel3_Model = CheckedBox(Model.CheckClass, Model.CheckBoxList_IscedLevel3_Model);
                    Model.CheckBoxList_IscedLevel4_Model = CheckedBox(Model.CheckClass, Model.CheckBoxList_IscedLevel4_Model);
                    
                    Model.CheckBoxList_DEP_DET_ID_Model = CheckedBox(Model.CheckDEP_DET_ID, Model.CheckBoxList_DEP_DET_ID_Model);
                    ViewData["DEP_DET"] = Model.CheckBoxList_DEP_DET_ID_Model;
                    break;
                case "Student01-1-4":
                    Model.CheckBoxList_DEP_DET_ID_Model = CheckedBox(Model.CheckDEP_DET_ID, Model.CheckBoxList_DEP_DET_ID_Model);
                    ViewData["DEP_DET"] = Model.CheckBoxList_DEP_DET_ID_Model;
                    break;
                case "Student02-2":
                    //Model.CheckBoxList_ThreeKind_Model = CheckedBox(Model.CheckThreeKind, Model.CheckBoxList_ThreeKind_Model);
                    //ViewData["treekind_list"] = Model.Check_treekind_list;
                    //Model.CheckBoxList_dicDiscipline_Model = CheckedBox(Model.Checkdic, Model.CheckBoxList_dicDiscipline_Model);
                    //Model.CheckBoxList_ClassName_Model = CheckedBox(Model.CheckClass, Model.CheckBoxList_ClassName_Model);
                    //ViewData["Dic"] = Model.CheckBoxList_dicDiscipline_Model;
                    //ViewData["ClassName"] = Model.CheckBoxList_ClassName_Model;
                    Model.CheckBoxList_IscedLevel1_Model = CheckedBox(Model.CheckThreeKind, Model.CheckBoxList_IscedLevel1_Model);
                    Model.CheckBoxList_IscedLevel2_Model = CheckedBox(Model.Checkdic, Model.CheckBoxList_IscedLevel2_Model);
                    Model.CheckBoxList_IscedLevel3_Model = CheckedBox(Model.CheckClass, Model.CheckBoxList_IscedLevel3_Model);
                    Model.CheckBoxList_IscedLevel4_Model = CheckedBox(Model.CheckClass, Model.CheckBoxList_IscedLevel4_Model);

                    Model.CheckBoxList_DEP_DET_ID_Model = CheckedBox(Model.CheckDEP_DET_ID, Model.CheckBoxList_DEP_DET_ID_Model);
                    ViewData["DEP_DET"] = Model.CheckBoxList_DEP_DET_ID_Model;                    
                    break;
                case "Student03-2":
                    //Model.CheckBoxList_ThreeKind_Model = CheckedBox(Model.CheckThreeKind, Model.CheckBoxList_ThreeKind_Model);
                    //ViewData["treekind_list"] = Model.Check_treekind_list;
                    //Model.CheckBoxList_dicDiscipline_Model = CheckedBox(Model.Checkdic, Model.CheckBoxList_dicDiscipline_Model);
                    //Model.CheckBoxList_ClassName_Model = CheckedBox(Model.CheckClass, Model.CheckBoxList_ClassName_Model);
                    //ViewData["Dic"] = Model.CheckBoxList_dicDiscipline_Model;
                    //ViewData["ClassName"] = Model.CheckBoxList_ClassName_Model;
                    Model.CheckBoxList_IscedLevel1_Model = CheckedBox(Model.CheckThreeKind, Model.CheckBoxList_IscedLevel1_Model);
                    Model.CheckBoxList_IscedLevel2_Model = CheckedBox(Model.Checkdic, Model.CheckBoxList_IscedLevel2_Model);
                    Model.CheckBoxList_IscedLevel3_Model = CheckedBox(Model.CheckClass, Model.CheckBoxList_IscedLevel3_Model);
                    Model.CheckBoxList_IscedLevel4_Model = CheckedBox(Model.CheckClass, Model.CheckBoxList_IscedLevel4_Model);

                    Model.CheckBoxList_DEP_DET_ID_Model = CheckedBox(Model.CheckDEP_DET_ID, Model.CheckBoxList_DEP_DET_ID_Model);
                    ViewData["DEP_DET"] = Model.CheckBoxList_DEP_DET_ID_Model;
                    break;
                case "Student04-2":
                    //Model.CheckBoxList_ThreeKind_Model = CheckedBox(Model.CheckThreeKind, Model.CheckBoxList_ThreeKind_Model);
                    //ViewData["treekind_list"] = Model.Check_treekind_list;
                    //Model.CheckBoxList_dicDiscipline_Model = CheckedBox(Model.Checkdic, Model.CheckBoxList_dicDiscipline_Model);
                    //Model.CheckBoxList_ClassName_Model = CheckedBox(Model.CheckClass, Model.CheckBoxList_ClassName_Model);
                    //ViewData["Dic"] = Model.CheckBoxList_dicDiscipline_Model;
                    //ViewData["ClassName"] = Model.CheckBoxList_ClassName_Model;
                    ////Model.CheckBoxList_StaticDNS_Model = CheckedBox(Model.CheckStaticDNS, Model.CheckBoxList_StaticDNS_Model);
                    ////ViewData["StaticDNS"] = Model.CheckBoxList_StaticDNS_Model;
                    ////Model.CheckBoxList_StaticLV_Model = CheckedBox(Model.CheckStaticLV, Model.CheckBoxList_StaticLV_Model);
                    ////ViewData["StaticLV"] = Model.CheckBoxList_StaticLV_Model;
                    Model.CheckBoxList_IscedLevel1_Model = CheckedBox(Model.CheckThreeKind, Model.CheckBoxList_IscedLevel1_Model);
                    Model.CheckBoxList_IscedLevel2_Model = CheckedBox(Model.Checkdic, Model.CheckBoxList_IscedLevel2_Model);
                    Model.CheckBoxList_IscedLevel3_Model = CheckedBox(Model.CheckClass, Model.CheckBoxList_IscedLevel3_Model);
                    Model.CheckBoxList_IscedLevel4_Model = CheckedBox(Model.CheckClass, Model.CheckBoxList_IscedLevel4_Model);

                    Model.CheckBoxList_DEP_DET_ID_Model = CheckedBox(Model.CheckDEP_DET_ID, Model.CheckBoxList_DEP_DET_ID_Model);
                    ViewData["DEP_DET"] = Model.CheckBoxList_DEP_DET_ID_Model;
                    Model.CheckBoxList_Grade_Model = CheckedBox(Model.CheckGrade, Model.CheckBoxList_Grade_Model);
                    ViewData["Grade"] = Model.CheckBoxList_Grade_Model;
                    Model.CheckBoxList_Race_Model = CheckedBox(Model.CheckRace, Model.CheckBoxList_Race_Model);
                    ViewData["Race"] = Model.CheckBoxList_Race_Model;
                    break;
                case "Student05-1":
                    Model.CheckBoxList_Filter1_Model = CheckedBox(Model.CheckFilter1, Model.CheckBoxList_Filter1_Model);
                    ViewData["CheckBoxG1"] = Model.CheckBoxList_Filter1_Model;
                    ViewData["CheckBoxG1Title"] = "身分類別：";
                    //Model.CheckBoxList_Nation_Model = CheckedBox(Model.CheckNation, Model.CheckBoxList_Nation_Model);
                    //ViewData["Nation"] = Model.CheckBoxList_Nation_Model;
                    //ViewData["CheckBoxNationName"] = "僑居地國別(中文)：";
                    break;
                case "Student05-2":
                    //Model.CheckBoxList_ThreeKind_Model = CheckedBox(Model.CheckThreeKind, Model.CheckBoxList_ThreeKind_Model);
                    //ViewData["treekind_list"] = Model.Check_treekind_list;
                    //Model.CheckBoxList_dicDiscipline_Model = CheckedBox(Model.Checkdic, Model.CheckBoxList_dicDiscipline_Model);
                    //Model.CheckBoxList_ClassName_Model = CheckedBox(Model.CheckClass, Model.CheckBoxList_ClassName_Model);
                    //ViewData["Dic"] = Model.CheckBoxList_dicDiscipline_Model;
                    //ViewData["ClassName"] = Model.CheckBoxList_ClassName_Model;
                    Model.CheckBoxList_IscedLevel1_Model = CheckedBox(Model.CheckThreeKind, Model.CheckBoxList_IscedLevel1_Model);
                    Model.CheckBoxList_IscedLevel2_Model = CheckedBox(Model.Checkdic, Model.CheckBoxList_IscedLevel2_Model);
                    Model.CheckBoxList_IscedLevel3_Model = CheckedBox(Model.CheckClass, Model.CheckBoxList_IscedLevel3_Model);
                    Model.CheckBoxList_IscedLevel4_Model = CheckedBox(Model.CheckClass, Model.CheckBoxList_IscedLevel4_Model);

                    Model.CheckBoxList_DEP_DET_ID_Model = CheckedBox(Model.CheckDEP_DET_ID, Model.CheckBoxList_DEP_DET_ID_Model);
                    ViewData["DEP_DET"] = Model.CheckBoxList_DEP_DET_ID_Model;
                    Model.CheckBoxList_Grade_Model = CheckedBox(Model.CheckGrade, Model.CheckBoxList_Grade_Model);
                    ViewData["Grade"] = Model.CheckBoxList_Grade_Model;
                    Model.CheckBoxList_Filter1_Model = CheckedBox(Model.CheckFilter1, Model.CheckBoxList_Filter1_Model);
                    ViewData["CheckBoxG1"] = Model.CheckBoxList_Filter1_Model;
                    ViewData["CheckBoxG1Title"] = "身分類別：";
                    Model.CheckBoxList_Nation_Model = CheckedBox(Model.CheckNation, Model.CheckBoxList_Nation_Model);
                    ViewData["Nation"] = Model.CheckBoxList_Nation_Model;
                    ViewData["CheckBoxNationName"] = "僑居地國別(中文)：";
                    break;
                case "Student06-1-1":
                    //Model.CheckBoxList_StaticLV_Model = CheckedBox(Model.CheckStaticLV, Model.CheckBoxList_StaticLV_Model);
                    //ViewData["StaticLV"] = Model.CheckBoxList_StaticLV_Model;
                    Model.CheckBoxList_DEP_DET_ID_Model = CheckedBox(Model.CheckDEP_DET_ID, Model.CheckBoxList_DEP_DET_ID_Model);
                    ViewData["DEP_DET"] = Model.CheckBoxList_DEP_DET_ID_Model;

                    Model.CheckBoxList_State_Model = CheckedBox(Model.CheckState, Model.CheckBoxList_State_Model);
                    ViewData["State"] = Model.CheckBoxList_State_Model;

                    Model.CheckBoxList_Nation_Model = CheckedBox(Model.CheckNation, Model.CheckBoxList_Nation_Model);
                    ViewData["Nation"] = Model.CheckBoxList_Nation_Model;
                    ViewData["CheckBoxNationName"] = "僑居地國別(中文)：";
                    break;
                case "Student06-2":
                    //Model.CheckBoxList_ThreeKind_Model = CheckedBox(Model.CheckThreeKind, Model.CheckBoxList_ThreeKind_Model);
                    //ViewData["treekind_list"] = Model.Check_treekind_list;
                    //Model.CheckBoxList_dicDiscipline_Model = CheckedBox(Model.Checkdic, Model.CheckBoxList_dicDiscipline_Model);
                    //Model.CheckBoxList_ClassName_Model = CheckedBox(Model.CheckClass, Model.CheckBoxList_ClassName_Model);
                    //ViewData["Dic"] = Model.CheckBoxList_dicDiscipline_Model;
                    //ViewData["ClassName"] = Model.CheckBoxList_ClassName_Model;
                    Model.CheckBoxList_IscedLevel1_Model = CheckedBox(Model.CheckThreeKind, Model.CheckBoxList_IscedLevel1_Model);
                    Model.CheckBoxList_IscedLevel2_Model = CheckedBox(Model.Checkdic, Model.CheckBoxList_IscedLevel2_Model);
                    Model.CheckBoxList_IscedLevel3_Model = CheckedBox(Model.CheckClass, Model.CheckBoxList_IscedLevel3_Model);
                    Model.CheckBoxList_IscedLevel4_Model = CheckedBox(Model.CheckClass, Model.CheckBoxList_IscedLevel4_Model);
                    //Model.CheckBoxList_StaticLV_Model = CheckedBox(Model.CheckStaticLV, Model.CheckBoxList_StaticLV_Model);
                    //ViewData["StaticLV"] = Model.CheckBoxList_StaticLV_Model;

                    Model.CheckBoxList_DEP_DET_ID_Model = CheckedBox(Model.CheckDEP_DET_ID, Model.CheckBoxList_DEP_DET_ID_Model);
                    ViewData["DEP_DET"] = Model.CheckBoxList_DEP_DET_ID_Model;

                    Model.CheckBoxList_Grade_Model = CheckedBox(Model.CheckGrade, Model.CheckBoxList_Grade_Model);
                    ViewData["Grade"] = Model.CheckBoxList_Grade_Model;
                    
                    Model.CheckBoxList_State_Model = CheckedBox(Model.CheckState, Model.CheckBoxList_State_Model);
                    ViewData["State"] = Model.CheckBoxList_State_Model;

                    Model.CheckBoxList_Nation_Model = CheckedBox(Model.CheckNation, Model.CheckBoxList_Nation_Model);
                    ViewData["Nation"] = Model.CheckBoxList_Nation_Model;
                    ViewData["CheckBoxNationName"] = "僑居地國別(中文)：";
                    break;
                case "Student07-1-1":
                    Model.CheckBoxList_DEP_DET_ID_Model = CheckedBox(Model.CheckDEP_DET_ID, Model.CheckBoxList_DEP_DET_ID_Model);
                    ViewData["DEP_DET"] = Model.CheckBoxList_DEP_DET_ID_Model;
                    Model.CheckBoxList_State_Model = CheckedBox(Model.CheckState, Model.CheckBoxList_State_Model);
                    ViewData["State"] = Model.CheckBoxList_State_Model;
                    Model.CheckBoxList_Nation_Model = CheckedBox(Model.CheckNation, Model.CheckBoxList_Nation_Model);
                    ViewData["Nation"] = Model.CheckBoxList_Nation_Model;
                    ViewData["CheckBoxNationName"] = "合作學校國別(地區)：";
                    break;
                case "Student07-2":
                    //Model.CheckBoxList_ThreeKind_Model = CheckedBox(Model.CheckThreeKind, Model.CheckBoxList_ThreeKind_Model);
                    //ViewData["treekind_list"] = Model.Check_treekind_list;
                    //Model.CheckBoxList_dicDiscipline_Model = CheckedBox(Model.Checkdic, Model.CheckBoxList_dicDiscipline_Model);
                    //Model.CheckBoxList_ClassName_Model = CheckedBox(Model.CheckClass, Model.CheckBoxList_ClassName_Model);
                    //ViewData["Dic"] = Model.CheckBoxList_dicDiscipline_Model;
                    //ViewData["ClassName"] = Model.CheckBoxList_ClassName_Model;
                    Model.CheckBoxList_IscedLevel1_Model = CheckedBox(Model.CheckThreeKind, Model.CheckBoxList_IscedLevel1_Model);
                    Model.CheckBoxList_IscedLevel2_Model = CheckedBox(Model.Checkdic, Model.CheckBoxList_IscedLevel2_Model);
                    Model.CheckBoxList_IscedLevel3_Model = CheckedBox(Model.CheckClass, Model.CheckBoxList_IscedLevel3_Model);
                    Model.CheckBoxList_IscedLevel4_Model = CheckedBox(Model.CheckClass, Model.CheckBoxList_IscedLevel4_Model);

                    Model.CheckBoxList_DEP_DET_ID_Model = CheckedBox(Model.CheckDEP_DET_ID, Model.CheckBoxList_DEP_DET_ID_Model);
                    ViewData["DEP_DET"] = Model.CheckBoxList_DEP_DET_ID_Model;
                    Model.CheckBoxList_Nation_Model = CheckedBox(Model.CheckNation, Model.CheckBoxList_Nation_Model);
                    ViewData["Nation"] = Model.CheckBoxList_Nation_Model;
                    ViewData["CheckBoxNationName"] = "合作學校國別(地區)：";
                    Model.CheckBoxList_Filter1_Model = CheckedBox(Model.CheckFilter1, Model.CheckBoxList_Filter1_Model);
                    ViewData["CheckBoxG1"] = Model.CheckBoxList_Filter1_Model;
                    ViewData["CheckBoxG1Title"] = "授予學位：";
                    break;
                case "Student08-2":
                    //Model.CheckBoxList_ThreeKind_Model = CheckedBox(Model.CheckThreeKind, Model.CheckBoxList_ThreeKind_Model);
                    //ViewData["treekind_list"] = Model.Check_treekind_list;
                    //Model.CheckBoxList_dicDiscipline_Model = CheckedBox(Model.Checkdic, Model.CheckBoxList_dicDiscipline_Model);
                    //Model.CheckBoxList_ClassName_Model = CheckedBox(Model.CheckClass, Model.CheckBoxList_ClassName_Model);
                    //ViewData["Dic"] = Model.CheckBoxList_dicDiscipline_Model;
                    //ViewData["ClassName"] = Model.CheckBoxList_ClassName_Model;
                    Model.CheckBoxList_IscedLevel1_Model = CheckedBox(Model.CheckThreeKind, Model.CheckBoxList_IscedLevel1_Model);
                    Model.CheckBoxList_IscedLevel2_Model = CheckedBox(Model.Checkdic, Model.CheckBoxList_IscedLevel2_Model);
                    Model.CheckBoxList_IscedLevel3_Model = CheckedBox(Model.CheckClass, Model.CheckBoxList_IscedLevel3_Model);
                    Model.CheckBoxList_IscedLevel4_Model = CheckedBox(Model.CheckClass, Model.CheckBoxList_IscedLevel4_Model);

                    Model.CheckBoxList_DEP_DET_ID_Model = CheckedBox(Model.CheckDEP_DET_ID, Model.CheckBoxList_DEP_DET_ID_Model);
                    ViewData["DEP_DET"] = Model.CheckBoxList_DEP_DET_ID_Model;
                    Model.CheckBoxList_Nation_Model = CheckedBox(Model.CheckNation, Model.CheckBoxList_Nation_Model);
                    ViewData["Nation"] = Model.CheckBoxList_Nation_Model;
                    ViewData["CheckBoxNationName"] = "對方學校國別(地區)：";
                    Model.CheckBoxList_Filter1_Model = CheckedBox(Model.CheckFilter1, Model.CheckBoxList_Filter1_Model);
                    ViewData["CheckBoxG1"] = Model.CheckBoxList_Filter1_Model;
                    ViewData["CheckBoxG1Title"] = "來臺進修、交流期間：";
                    break;
                case "Student09-1-1":
                    Model.CheckBoxList_DEP_DET_ID_Model = CheckedBox(Model.CheckDEP_DET_ID, Model.CheckBoxList_DEP_DET_ID_Model);
                    ViewData["DEP_DET"] = Model.CheckBoxList_DEP_DET_ID_Model;
                    
                    //Model.CheckBoxList_State_Model = CheckedBox(Model.CheckState, Model.CheckBoxList_State_Model);
                    //ViewData["State"] = Model.CheckBoxList_State_Model;
                    Model.CheckBoxList_Filter1_Model = CheckedBox(Model.CheckFilter1, Model.CheckBoxList_Filter1_Model);
                    ViewData["CheckBoxG1"] = Model.CheckBoxList_Filter1_Model;
                    ViewData["CheckBoxG1Title"] = "對方學校(機構)洲別：";

                    Model.CheckBoxList_Nation_Model = CheckedBox(Model.CheckNation, Model.CheckBoxList_Nation_Model);
                    ViewData["Nation"] = Model.CheckBoxList_Nation_Model;
                    ViewData["CheckBoxNationName"] = "對方學校(機構)國別(地區)：";
                    break;
                case "Student09-2":
                    //Model.CheckBoxList_ThreeKind_Model = CheckedBox(Model.CheckThreeKind, Model.CheckBoxList_ThreeKind_Model);
                    //ViewData["treekind_list"] = Model.Check_treekind_list;
                    //Model.CheckBoxList_dicDiscipline_Model = CheckedBox(Model.Checkdic, Model.CheckBoxList_dicDiscipline_Model);
                    //Model.CheckBoxList_ClassName_Model = CheckedBox(Model.CheckClass, Model.CheckBoxList_ClassName_Model);
                    //ViewData["Dic"] = Model.CheckBoxList_dicDiscipline_Model;
                    //ViewData["ClassName"] = Model.CheckBoxList_ClassName_Model;
                    Model.CheckBoxList_IscedLevel1_Model = CheckedBox(Model.CheckThreeKind, Model.CheckBoxList_IscedLevel1_Model);
                    Model.CheckBoxList_IscedLevel2_Model = CheckedBox(Model.Checkdic, Model.CheckBoxList_IscedLevel2_Model);
                    Model.CheckBoxList_IscedLevel3_Model = CheckedBox(Model.CheckClass, Model.CheckBoxList_IscedLevel3_Model);
                    Model.CheckBoxList_IscedLevel4_Model = CheckedBox(Model.CheckClass, Model.CheckBoxList_IscedLevel4_Model);

                    Model.CheckBoxList_DEP_DET_ID_Model = CheckedBox(Model.CheckDEP_DET_ID, Model.CheckBoxList_DEP_DET_ID_Model);
                    ViewData["DEP_DET"] = Model.CheckBoxList_DEP_DET_ID_Model;
                    Model.CheckBoxList_Nation_Model = CheckedBox(Model.CheckNation, Model.CheckBoxList_Nation_Model);
                    ViewData["Nation"] = Model.CheckBoxList_Nation_Model;
                    ViewData["CheckBoxNationName"] = "對方學校(機構)國別(地區)：";
                    Model.CheckBoxList_Filter1_Model = CheckedBox(Model.CheckFilter1, Model.CheckBoxList_Filter1_Model);
                    ViewData["CheckBoxG1"] = Model.CheckBoxList_Filter1_Model;
                    ViewData["CheckBoxG1Title"] = "出國進修、交流期間：";
                    break;
                case "Student10-1":
                    Model.CheckBoxList_Filter1_Model = CheckedBox(Model.CheckFilter1, Model.CheckBoxList_Filter1_Model);
                    ViewData["CheckBoxG1"] = Model.CheckBoxList_Filter1_Model;
                    ViewData["CheckBoxG1Title"] = "性別：";
                    break;
                case "Student10-2":
                    //Model.CheckBoxList_ThreeKind_Model = CheckedBox(Model.CheckThreeKind, Model.CheckBoxList_ThreeKind_Model);
                    //ViewData["treekind_list"] = Model.Check_treekind_list;
                    //Model.CheckBoxList_dicDiscipline_Model = CheckedBox(Model.Checkdic, Model.CheckBoxList_dicDiscipline_Model);
                    //Model.CheckBoxList_ClassName_Model = CheckedBox(Model.CheckClass, Model.CheckBoxList_ClassName_Model);
                    //ViewData["Dic"] = Model.CheckBoxList_dicDiscipline_Model;
                    //ViewData["ClassName"] = Model.CheckBoxList_ClassName_Model;
                    Model.CheckBoxList_IscedLevel1_Model = CheckedBox(Model.CheckThreeKind, Model.CheckBoxList_IscedLevel1_Model);
                    Model.CheckBoxList_IscedLevel2_Model = CheckedBox(Model.Checkdic, Model.CheckBoxList_IscedLevel2_Model);
                    Model.CheckBoxList_IscedLevel3_Model = CheckedBox(Model.CheckClass, Model.CheckBoxList_IscedLevel3_Model);
                    Model.CheckBoxList_IscedLevel4_Model = CheckedBox(Model.CheckClass, Model.CheckBoxList_IscedLevel4_Model);

                    Model.CheckBoxList_DEP_DET_ID_Model = CheckedBox(Model.CheckDEP_DET_ID, Model.CheckBoxList_DEP_DET_ID_Model);
                    ViewData["DEP_DET"] = Model.CheckBoxList_DEP_DET_ID_Model;
                    Model.CheckBoxList_Filter1_Model = CheckedBox(Model.CheckFilter1, Model.CheckBoxList_Filter1_Model);
                    ViewData["CheckBoxG1"] = Model.CheckBoxList_Filter1_Model;
                    ViewData["CheckBoxG1Title"] = "性別：";
                    break;
                case "Student11-1":
                    Model.CheckBoxList_Filter1_Model = CheckedBox(Model.CheckFilter1, Model.CheckBoxList_Filter1_Model);
                    ViewData["CheckBoxG1"] = Model.CheckBoxList_Filter1_Model;
                    ViewData["CheckBoxG1Title"] = "實習場所：";
                    Model.CheckBoxList_Filter2_Model = CheckedBox(Model.CheckFilter2, Model.CheckBoxList_Filter2_Model);
                    ViewData["CheckBoxG2"] = Model.CheckBoxList_Filter2_Model;
                    ViewData["CheckBoxG2Title"] = "證明文件類型：";
                    break;
                case "Student11-2":
                    //Model.CheckBoxList_ThreeKind_Model = CheckedBox(Model.CheckThreeKind, Model.CheckBoxList_ThreeKind_Model);
                    //ViewData["treekind_list"] = Model.Check_treekind_list;
                    //Model.CheckBoxList_dicDiscipline_Model = CheckedBox(Model.Checkdic, Model.CheckBoxList_dicDiscipline_Model);
                    //Model.CheckBoxList_ClassName_Model = CheckedBox(Model.CheckClass, Model.CheckBoxList_ClassName_Model);
                    //ViewData["Dic"] = Model.CheckBoxList_dicDiscipline_Model;
                    //ViewData["ClassName"] = Model.CheckBoxList_ClassName_Model;
                    Model.CheckBoxList_IscedLevel1_Model = CheckedBox(Model.CheckThreeKind, Model.CheckBoxList_IscedLevel1_Model);
                    Model.CheckBoxList_IscedLevel2_Model = CheckedBox(Model.Checkdic, Model.CheckBoxList_IscedLevel2_Model);
                    Model.CheckBoxList_IscedLevel3_Model = CheckedBox(Model.CheckClass, Model.CheckBoxList_IscedLevel3_Model);
                    Model.CheckBoxList_IscedLevel4_Model = CheckedBox(Model.CheckClass, Model.CheckBoxList_IscedLevel4_Model);

                    Model.CheckBoxList_DEP_DET_ID_Model = CheckedBox(Model.CheckDEP_DET_ID, Model.CheckBoxList_DEP_DET_ID_Model);
                    ViewData["DEP_DET"] = Model.CheckBoxList_DEP_DET_ID_Model;
                    Model.CheckBoxList_Filter1_Model = CheckedBox(Model.CheckFilter1, Model.CheckBoxList_Filter1_Model);
                    ViewData["CheckBoxG1"] = Model.CheckBoxList_Filter1_Model;
                    ViewData["CheckBoxG1Title"] = "實習場所：";
                    Model.CheckBoxList_Filter2_Model = CheckedBox(Model.CheckFilter2, Model.CheckBoxList_Filter2_Model);
                    ViewData["CheckBoxG2"] = Model.CheckBoxList_Filter2_Model;
                    ViewData["CheckBoxG2Title"] = "證明文件類型：";
                    break;
                case "Student12-2":
                    //Model.CheckBoxList_ThreeKind_Model = CheckedBox(Model.CheckThreeKind, Model.CheckBoxList_ThreeKind_Model);
                    //ViewData["treekind_list"] = Model.Check_treekind_list;
                    //Model.CheckBoxList_dicDiscipline_Model = CheckedBox(Model.Checkdic, Model.CheckBoxList_dicDiscipline_Model);
                    //Model.CheckBoxList_ClassName_Model = CheckedBox(Model.CheckClass, Model.CheckBoxList_ClassName_Model);
                    //ViewData["Dic"] = Model.CheckBoxList_dicDiscipline_Model;
                    //ViewData["ClassName"] = Model.CheckBoxList_ClassName_Model;
                    Model.CheckBoxList_IscedLevel1_Model = CheckedBox(Model.CheckThreeKind, Model.CheckBoxList_IscedLevel1_Model);
                    Model.CheckBoxList_IscedLevel2_Model = CheckedBox(Model.Checkdic, Model.CheckBoxList_IscedLevel2_Model);
                    Model.CheckBoxList_IscedLevel3_Model = CheckedBox(Model.CheckClass, Model.CheckBoxList_IscedLevel3_Model);
                    Model.CheckBoxList_IscedLevel4_Model = CheckedBox(Model.CheckClass, Model.CheckBoxList_IscedLevel4_Model);

                    Model.CheckBoxList_DEP_DET_ID_Model = CheckedBox(Model.CheckDEP_DET_ID, Model.CheckBoxList_DEP_DET_ID_Model);
                    ViewData["DEP_DET"] = Model.CheckBoxList_DEP_DET_ID_Model;
                    Model.CheckBoxList_Filter1_Model = CheckedBox(Model.CheckFilter1, Model.CheckBoxList_Filter1_Model);
                    ViewData["CheckBoxG1"] = Model.CheckBoxList_Filter1_Model;
                    ViewData["CheckBoxG1Title"] = "性別：";
                    Model.CheckBoxList_Filter2_Model = CheckedBox(Model.CheckFilter2, Model.CheckBoxList_Filter2_Model);
                    ViewData["CheckBoxG2"] = Model.CheckBoxList_Filter2_Model;
                    ViewData["CheckBoxG2Title"] = "身份類別：";
                    break;
                case "Student13-2":
                    //Model.CheckBoxList_ThreeKind_Model = CheckedBox(Model.CheckThreeKind, Model.CheckBoxList_ThreeKind_Model);
                    //ViewData["treekind_list"] = Model.Check_treekind_list;
                    //Model.CheckBoxList_dicDiscipline_Model = CheckedBox(Model.Checkdic, Model.CheckBoxList_dicDiscipline_Model);
                    //Model.CheckBoxList_ClassName_Model = CheckedBox(Model.CheckClass, Model.CheckBoxList_ClassName_Model);
                    //ViewData["Dic"] = Model.CheckBoxList_dicDiscipline_Model;
                    //ViewData["ClassName"] = Model.CheckBoxList_ClassName_Model;
                    Model.CheckBoxList_IscedLevel1_Model = CheckedBox(Model.CheckThreeKind, Model.CheckBoxList_IscedLevel1_Model);
                    Model.CheckBoxList_IscedLevel2_Model = CheckedBox(Model.Checkdic, Model.CheckBoxList_IscedLevel2_Model);
                    Model.CheckBoxList_IscedLevel3_Model = CheckedBox(Model.CheckClass, Model.CheckBoxList_IscedLevel3_Model);
                    Model.CheckBoxList_IscedLevel4_Model = CheckedBox(Model.CheckClass, Model.CheckBoxList_IscedLevel4_Model);

                    Model.CheckBoxList_DEP_DET_ID_Model = CheckedBox(Model.CheckDEP_DET_ID, Model.CheckBoxList_DEP_DET_ID_Model);
                    ViewData["DEP_DET"] = Model.CheckBoxList_DEP_DET_ID_Model;
                    Model.CheckBoxList_Filter1_Model = CheckedBox(Model.CheckFilter1, Model.CheckBoxList_Filter1_Model);
                    ViewData["CheckBoxG1"] = Model.CheckBoxList_Filter1_Model;
                    ViewData["CheckBoxG1Title"] = "性別：";
                    Model.CheckBoxList_Filter2_Model = CheckedBox(Model.CheckFilter2, Model.CheckBoxList_Filter2_Model);
                    ViewData["CheckBoxG2"] = Model.CheckBoxList_Filter2_Model;
                    ViewData["CheckBoxG2Title"] = "身份類別：";
                    break;
                case "Student13-3":                    
                    Model.CheckBoxList_DEP_DET_ID_Model = CheckedBox(Model.CheckDEP_DET_ID, Model.CheckBoxList_DEP_DET_ID_Model);
                    ViewData["DEP_DET"] = Model.CheckBoxList_DEP_DET_ID_Model;                    
                    break;
                case "Student14-2":
                    Model.CheckBoxList_DEP_DET_ID_Model = CheckedBox(Model.CheckDEP_DET_ID, Model.CheckBoxList_DEP_DET_ID_Model);
                    ViewData["DEP_DET"] = Model.CheckBoxList_DEP_DET_ID_Model;
                    Model.CheckBoxList_Grade_Model = CheckedBox(Model.CheckGrade, Model.CheckBoxList_Grade_Model);
                    ViewData["Grade"] = Model.CheckBoxList_Grade_Model;
                    Model.CheckBoxList_Filter1_Model = CheckedBox(Model.CheckFilter1, Model.CheckBoxList_Filter1_Model);
                    ViewData["CheckBoxG1"] = Model.CheckBoxList_Filter1_Model;
                    ViewData["CheckBoxG1Title"] = "性別：";
                    break;
                case "Student15-1":
                    Model.CheckBoxList_Filter1_Model = CheckedBox(Model.CheckFilter1, Model.CheckBoxList_Filter1_Model);
                    ViewData["CheckBoxG1"] = Model.CheckBoxList_Filter1_Model;
                    ViewData["CheckBoxG1Title"] = "學生在學情況：";
                    break;
                case "Student15-2":
                    //Model.CheckBoxList_ThreeKind_Model = CheckedBox(Model.CheckThreeKind, Model.CheckBoxList_ThreeKind_Model);
                    //ViewData["treekind_list"] = Model.Check_treekind_list;
                    //Model.CheckBoxList_dicDiscipline_Model = CheckedBox(Model.Checkdic, Model.CheckBoxList_dicDiscipline_Model);
                    //Model.CheckBoxList_ClassName_Model = CheckedBox(Model.CheckClass, Model.CheckBoxList_ClassName_Model);
                    //ViewData["Dic"] = Model.CheckBoxList_dicDiscipline_Model;
                    //ViewData["ClassName"] = Model.CheckBoxList_ClassName_Model;
                    Model.CheckBoxList_IscedLevel1_Model = CheckedBox(Model.CheckThreeKind, Model.CheckBoxList_IscedLevel1_Model);
                    Model.CheckBoxList_IscedLevel2_Model = CheckedBox(Model.Checkdic, Model.CheckBoxList_IscedLevel2_Model);
                    Model.CheckBoxList_IscedLevel3_Model = CheckedBox(Model.CheckClass, Model.CheckBoxList_IscedLevel3_Model);
                    Model.CheckBoxList_IscedLevel4_Model = CheckedBox(Model.CheckClass, Model.CheckBoxList_IscedLevel4_Model);

                    Model.CheckBoxList_DEP_DET_ID_Model = CheckedBox(Model.CheckDEP_DET_ID, Model.CheckBoxList_DEP_DET_ID_Model);
                    ViewData["DEP_DET"] = Model.CheckBoxList_DEP_DET_ID_Model;
                    Model.CheckBoxList_Filter1_Model = CheckedBox(Model.CheckFilter1, Model.CheckBoxList_Filter1_Model);
                    ViewData["CheckBoxG1"] = Model.CheckBoxList_Filter1_Model;
                    ViewData["CheckBoxG1Title"] = "學生在學情況：";
                    break;
                case "Student16-1":
                    Model.CheckBoxList_Filter1_Model = CheckedBox(Model.CheckFilter1, Model.CheckBoxList_Filter1_Model);
                    ViewData["CheckBoxG1"] = Model.CheckBoxList_Filter1_Model;
                    ViewData["CheckBoxG1Title"] = "學生在學情況：";
                    break;
                case "Student16-2":
                    //Model.CheckBoxList_ThreeKind_Model = CheckedBox(Model.CheckThreeKind, Model.CheckBoxList_ThreeKind_Model);
                    //ViewData["treekind_list"] = Model.Check_treekind_list;
                    //Model.CheckBoxList_dicDiscipline_Model = CheckedBox(Model.Checkdic, Model.CheckBoxList_dicDiscipline_Model);
                    //Model.CheckBoxList_ClassName_Model = CheckedBox(Model.CheckClass, Model.CheckBoxList_ClassName_Model);
                    //ViewData["Dic"] = Model.CheckBoxList_dicDiscipline_Model;
                    //ViewData["ClassName"] = Model.CheckBoxList_ClassName_Model;
                    Model.CheckBoxList_IscedLevel1_Model = CheckedBox(Model.CheckThreeKind, Model.CheckBoxList_IscedLevel1_Model);
                    Model.CheckBoxList_IscedLevel2_Model = CheckedBox(Model.Checkdic, Model.CheckBoxList_IscedLevel2_Model);
                    Model.CheckBoxList_IscedLevel3_Model = CheckedBox(Model.CheckClass, Model.CheckBoxList_IscedLevel3_Model);
                    Model.CheckBoxList_IscedLevel4_Model = CheckedBox(Model.CheckClass, Model.CheckBoxList_IscedLevel4_Model);

                    Model.CheckBoxList_DEP_DET_ID_Model = CheckedBox(Model.CheckDEP_DET_ID, Model.CheckBoxList_DEP_DET_ID_Model);
                    ViewData["DEP_DET"] = Model.CheckBoxList_DEP_DET_ID_Model;
                    Model.CheckBoxList_Filter1_Model = CheckedBox(Model.CheckFilter1, Model.CheckBoxList_Filter1_Model);
                    ViewData["CheckBoxG1"] = Model.CheckBoxList_Filter1_Model;
                    ViewData["CheckBoxG1Title"] = "學生在學情況：";
                    break;
                case "Student17-1":
                    Model.CheckBoxList_Filter1_Model = CheckedBox(Model.CheckFilter1, Model.CheckBoxList_Filter1_Model);
                    ViewData["CheckBoxG1"] = Model.CheckBoxList_Filter1_Model;
                    ViewData["CheckBoxG1Title"] = "學生在學情況：";
                    Model.CheckBoxList_Filter2_Model = CheckedBox(Model.CheckFilter1, Model.CheckBoxList_Filter2_Model);
                    ViewData["CheckBoxG2"] = Model.CheckBoxList_Filter2_Model;
                    ViewData["CheckBoxG2Title"] = "是否為CEFB1等級：";
                    break;
                case "Student17-0-2":                    
                    Model.CheckBoxList_Filter1_Model = CheckedBox(Model.CheckFilter1, Model.CheckBoxList_Filter1_Model);
                    ViewData["CheckBoxG1"] = Model.CheckBoxList_Filter1_Model;
                    ViewData["CheckBoxG1Title"] = "學生在學情況：";                    
                    break;
                case "Student17-2":
                    //Model.CheckBoxList_ThreeKind_Model = CheckedBox(Model.CheckThreeKind, Model.CheckBoxList_ThreeKind_Model);
                    //ViewData["treekind_list"] = Model.Check_treekind_list;
                    //Model.CheckBoxList_dicDiscipline_Model = CheckedBox(Model.Checkdic, Model.CheckBoxList_dicDiscipline_Model);
                    //Model.CheckBoxList_ClassName_Model = CheckedBox(Model.CheckClass, Model.CheckBoxList_ClassName_Model);
                    //ViewData["Dic"] = Model.CheckBoxList_dicDiscipline_Model;
                    //ViewData["ClassName"] = Model.CheckBoxList_ClassName_Model;
                    Model.CheckBoxList_IscedLevel1_Model = CheckedBox(Model.CheckThreeKind, Model.CheckBoxList_IscedLevel1_Model);
                    Model.CheckBoxList_IscedLevel2_Model = CheckedBox(Model.Checkdic, Model.CheckBoxList_IscedLevel2_Model);
                    Model.CheckBoxList_IscedLevel3_Model = CheckedBox(Model.CheckClass, Model.CheckBoxList_IscedLevel3_Model);
                    Model.CheckBoxList_IscedLevel4_Model = CheckedBox(Model.CheckClass, Model.CheckBoxList_IscedLevel4_Model);

                    Model.CheckBoxList_DEP_DET_ID_Model = CheckedBox(Model.CheckDEP_DET_ID, Model.CheckBoxList_DEP_DET_ID_Model);
                    ViewData["DEP_DET"] = Model.CheckBoxList_DEP_DET_ID_Model;
                    Model.CheckBoxList_Filter1_Model = CheckedBox(Model.CheckFilter1, Model.CheckBoxList_Filter1_Model);
                    ViewData["CheckBoxG1"] = Model.CheckBoxList_Filter1_Model;
                    ViewData["CheckBoxG1Title"] = "學生在學情況：";
                    Model.CheckBoxList_Filter2_Model = CheckedBox(Model.CheckFilter1, Model.CheckBoxList_Filter2_Model);
                    ViewData["CheckBoxG2"] = Model.CheckBoxList_Filter2_Model;
                    ViewData["CheckBoxG2Title"] = "是否為CEFB1等級：";
                    break;
                case "Student18-1":
                    Model.CheckBoxList_Filter1_Model = CheckedBox(Model.CheckFilter1, Model.CheckBoxList_Filter1_Model);
                    ViewData["CheckBoxG1"] = Model.CheckBoxList_Filter1_Model;
                    ViewData["CheckBoxG1Title"] = "學生在學情況：";
                    break;
                case "Student18-2":
                    //Model.CheckBoxList_ThreeKind_Model = CheckedBox(Model.CheckThreeKind, Model.CheckBoxList_ThreeKind_Model);
                    //ViewData["treekind_list"] = Model.Check_treekind_list;
                    //Model.CheckBoxList_dicDiscipline_Model = CheckedBox(Model.Checkdic, Model.CheckBoxList_dicDiscipline_Model);
                    //Model.CheckBoxList_ClassName_Model = CheckedBox(Model.CheckClass, Model.CheckBoxList_ClassName_Model);
                    //ViewData["Dic"] = Model.CheckBoxList_dicDiscipline_Model;
                    //ViewData["ClassName"] = Model.CheckBoxList_ClassName_Model;
                    Model.CheckBoxList_IscedLevel1_Model = CheckedBox(Model.CheckThreeKind, Model.CheckBoxList_IscedLevel1_Model);
                    Model.CheckBoxList_IscedLevel2_Model = CheckedBox(Model.Checkdic, Model.CheckBoxList_IscedLevel2_Model);
                    Model.CheckBoxList_IscedLevel3_Model = CheckedBox(Model.CheckClass, Model.CheckBoxList_IscedLevel3_Model);
                    Model.CheckBoxList_IscedLevel4_Model = CheckedBox(Model.CheckClass, Model.CheckBoxList_IscedLevel4_Model);

                    Model.CheckBoxList_DEP_DET_ID_Model = CheckedBox(Model.CheckDEP_DET_ID, Model.CheckBoxList_DEP_DET_ID_Model);
                    ViewData["DEP_DET"] = Model.CheckBoxList_DEP_DET_ID_Model;
                    Model.CheckBoxList_Filter1_Model = CheckedBox(Model.CheckFilter1, Model.CheckBoxList_Filter1_Model);
                    ViewData["CheckBoxG1"] = Model.CheckBoxList_Filter1_Model;
                    ViewData["CheckBoxG1Title"] = "學生在學情況：";
                    break;
                case "StudentContest01-2":
                    //Model.CheckBoxList_ThreeKind_Model = CheckedBox(Model.CheckThreeKind, Model.CheckBoxList_ThreeKind_Model);
                    //ViewData["treekind_list"] = Model.Check_treekind_list;
                    //Model.CheckBoxList_dicDiscipline_Model = CheckedBox(Model.Checkdic, Model.CheckBoxList_dicDiscipline_Model);
                    //Model.CheckBoxList_ClassName_Model = CheckedBox(Model.CheckClass, Model.CheckBoxList_ClassName_Model);
                    //ViewData["Dic"] = Model.CheckBoxList_dicDiscipline_Model;
                    //ViewData["ClassName"] = Model.CheckBoxList_ClassName_Model;
                    Model.CheckBoxList_IscedLevel1_Model = CheckedBox(Model.CheckThreeKind, Model.CheckBoxList_IscedLevel1_Model);
                    Model.CheckBoxList_IscedLevel2_Model = CheckedBox(Model.Checkdic, Model.CheckBoxList_IscedLevel2_Model);
                    Model.CheckBoxList_IscedLevel3_Model = CheckedBox(Model.CheckClass, Model.CheckBoxList_IscedLevel3_Model);
                    Model.CheckBoxList_IscedLevel4_Model = CheckedBox(Model.CheckClass, Model.CheckBoxList_IscedLevel4_Model);

                    Model.CheckBoxList_DEP_DET_ID_Model = CheckedBox(Model.CheckDEP_DET_ID, Model.CheckBoxList_DEP_DET_ID_Model);
                    ViewData["DEP_DET"] = Model.CheckBoxList_DEP_DET_ID_Model;
                    ViewData["CheckBoxG1"] = Model.CheckBoxList_Filter1_Model;
                    ViewData["CheckBoxG1Title"] = "學生在學情況：";
                    break;
                case "Student19-2-1":
                    //Model.CheckBoxList_ThreeKind_Model = CheckedBox(Model.CheckThreeKind, Model.CheckBoxList_ThreeKind_Model);
                    //ViewData["treekind_list"] = Model.Check_treekind_list;
                    //Model.CheckBoxList_dicDiscipline_Model = CheckedBox(Model.Checkdic, Model.CheckBoxList_dicDiscipline_Model);
                    //Model.CheckBoxList_ClassName_Model = CheckedBox(Model.CheckClass, Model.CheckBoxList_ClassName_Model);
                    //ViewData["Dic"] = Model.CheckBoxList_dicDiscipline_Model;
                    //ViewData["ClassName"] = Model.CheckBoxList_ClassName_Model;
                    Model.CheckBoxList_IscedLevel1_Model = CheckedBox(Model.CheckThreeKind, Model.CheckBoxList_IscedLevel1_Model);
                    Model.CheckBoxList_IscedLevel2_Model = CheckedBox(Model.Checkdic, Model.CheckBoxList_IscedLevel2_Model);
                    Model.CheckBoxList_IscedLevel3_Model = CheckedBox(Model.CheckClass, Model.CheckBoxList_IscedLevel3_Model);
                    Model.CheckBoxList_IscedLevel4_Model = CheckedBox(Model.CheckClass, Model.CheckBoxList_IscedLevel4_Model);

                    Model.CheckBoxList_DEP_DET_ID_Model = CheckedBox(Model.CheckDEP_DET_ID, Model.CheckBoxList_DEP_DET_ID_Model);
                    ViewData["DEP_DET"] = Model.CheckBoxList_DEP_DET_ID_Model;
                    //Model.CheckBoxList_StaticDNS_Model = CheckedBox(Model.CheckStaticDNS, Model.CheckBoxList_StaticDNS_Model);
                    //ViewData["StaticDNS"] = Model.CheckBoxList_StaticDNS_Model;
                    //Model.CheckBoxList_StaticLV_Model = CheckedBox(Model.CheckStaticLV, Model.CheckBoxList_StaticLV_Model);
                    //ViewData["StaticLV"] = Model.CheckBoxList_StaticLV_Model;
                    break;
                case "Student19-2-2":
                    //Model.CheckBoxList_ThreeKind_Model = CheckedBox(Model.CheckThreeKind, Model.CheckBoxList_ThreeKind_Model);
                    //ViewData["treekind_list"] = Model.Check_treekind_list;
                    //Model.CheckBoxList_dicDiscipline_Model = CheckedBox(Model.Checkdic, Model.CheckBoxList_dicDiscipline_Model);
                    //Model.CheckBoxList_ClassName_Model = CheckedBox(Model.CheckClass, Model.CheckBoxList_ClassName_Model);
                    //ViewData["Dic"] = Model.CheckBoxList_dicDiscipline_Model;
                    //ViewData["ClassName"] = Model.CheckBoxList_ClassName_Model;
                    Model.CheckBoxList_IscedLevel1_Model = CheckedBox(Model.CheckThreeKind, Model.CheckBoxList_IscedLevel1_Model);
                    Model.CheckBoxList_IscedLevel2_Model = CheckedBox(Model.Checkdic, Model.CheckBoxList_IscedLevel2_Model);
                    Model.CheckBoxList_IscedLevel3_Model = CheckedBox(Model.CheckClass, Model.CheckBoxList_IscedLevel3_Model);
                    Model.CheckBoxList_IscedLevel4_Model = CheckedBox(Model.CheckClass, Model.CheckBoxList_IscedLevel4_Model);

                    Model.CheckBoxList_DEP_DET_ID_Model = CheckedBox(Model.CheckDEP_DET_ID, Model.CheckBoxList_DEP_DET_ID_Model);
                    ViewData["DEP_DET"] = Model.CheckBoxList_DEP_DET_ID_Model;
                    //Model.CheckBoxList_StaticDNS_Model = CheckedBox(Model.CheckStaticDNS, Model.CheckBoxList_StaticDNS_Model);
                    //ViewData["StaticDNS"] = Model.CheckBoxList_StaticDNS_Model;
                    //Model.CheckBoxList_StaticLV_Model = CheckedBox(Model.CheckStaticLV, Model.CheckBoxList_StaticLV_Model);
                    //ViewData["StaticLV"] = Model.CheckBoxList_StaticLV_Model;
                    break;
                case "Student19-2-3":
                    //Model.CheckBoxList_ThreeKind_Model = CheckedBox(Model.CheckThreeKind, Model.CheckBoxList_ThreeKind_Model);
                    //ViewData["treekind_list"] = Model.Check_treekind_list;
                    //Model.CheckBoxList_dicDiscipline_Model = CheckedBox(Model.Checkdic, Model.CheckBoxList_dicDiscipline_Model);
                    //Model.CheckBoxList_ClassName_Model = CheckedBox(Model.CheckClass, Model.CheckBoxList_ClassName_Model);
                    //ViewData["Dic"] = Model.CheckBoxList_dicDiscipline_Model;
                    //ViewData["ClassName"] = Model.CheckBoxList_ClassName_Model;
                    Model.CheckBoxList_IscedLevel1_Model = CheckedBox(Model.CheckThreeKind, Model.CheckBoxList_IscedLevel1_Model);
                    Model.CheckBoxList_IscedLevel2_Model = CheckedBox(Model.Checkdic, Model.CheckBoxList_IscedLevel2_Model);
                    Model.CheckBoxList_IscedLevel3_Model = CheckedBox(Model.CheckClass, Model.CheckBoxList_IscedLevel3_Model);
                    Model.CheckBoxList_IscedLevel4_Model = CheckedBox(Model.CheckClass, Model.CheckBoxList_IscedLevel4_Model);

                    Model.CheckBoxList_DEP_DET_ID_Model = CheckedBox(Model.CheckDEP_DET_ID, Model.CheckBoxList_DEP_DET_ID_Model);
                    ViewData["DEP_DET"] = Model.CheckBoxList_DEP_DET_ID_Model;
                    Model.CheckBoxList_Filter1_Model = CheckedBox(Model.CheckFilter1, Model.CheckBoxList_Filter1_Model);
                    ViewData["CheckBoxG1"] = Model.CheckBoxList_Filter1_Model;
                    ViewData["CheckBoxG1Title"] = "類別：";
                    //Model.CheckBoxList_StaticLV_Model = CheckedBox(Model.CheckStaticLV, Model.CheckBoxList_StaticLV_Model);
                    //ViewData["StaticLV"] = Model.CheckBoxList_StaticLV_Model;
                    break;
                case "Student21-0":
                    Model.CheckBoxList_DEP_DET_ID_Model = CheckedBox(Model.CheckDEP_DET_ID, Model.CheckBoxList_DEP_DET_ID_Model);
                    ViewData["DEP_DET"] = Model.CheckBoxList_DEP_DET_ID_Model;

                    Model.CheckBoxList_Filter1_Model = CheckedBox(Model.CheckFilter1, Model.CheckBoxList_Filter1_Model);
                    ViewData["CheckBoxG1"] = Model.CheckBoxList_Filter1_Model;
                    ViewData["CheckBoxG1Title"] = "縣市別：";
                    break;
                case "Student21-1":
                    Model.CheckBoxList_DEP_DET_ID_Model = CheckedBox(Model.CheckDEP_DET_ID, Model.CheckBoxList_DEP_DET_ID_Model);
                    ViewData["DEP_DET"] = Model.CheckBoxList_DEP_DET_ID_Model;

                    Model.CheckBoxList_Filter1_Model = CheckedBox(Model.CheckFilter1, Model.CheckBoxList_Filter1_Model);
                    ViewData["CheckBoxG1"] = Model.CheckBoxList_Filter1_Model;
                    ViewData["CheckBoxG1Title"] = "縣市別：";
                    break;
                //case "Student22-1-1":
                //    Model.CheckBoxList_Filter2_Model = CheckedBox(Model.CheckFilter2, Model.CheckBoxList_Filter2_Model);
                //    ViewData["CheckBoxG2"] = Model.CheckBoxList_Filter2_Model;
                //    ViewData["CheckBoxG2Title"] = "全/兼職：";
                //    //Model.CheckBoxList_Filter3_Model = CheckedBox(Model.CheckFilter3, Model.CheckBoxList_Filter3_Model);
                //    //ViewData["CheckBoxG3"] = Model.CheckBoxList_Filter3_Model;
                //    //ViewData["CheckBoxG3Title"] = "任職單位：";
                //    break;
                case "Student22-2-1":
                    Model.CheckBoxList_Filter1_Model = CheckedBox(Model.CheckFilter1, Model.CheckBoxList_Filter1_Model);
                    ViewData["CheckBoxG1"] = Model.CheckBoxList_Filter1_Model;
                    ViewData["CheckBoxG1Title"] = "學門類別：";
                    //Model.CheckBoxList_Filter2_Model = CheckedBox(Model.CheckFilter2, Model.CheckBoxList_Filter2_Model);
                    //ViewData["CheckBoxG2"] = Model.CheckBoxList_Filter2_Model;
                    //ViewData["CheckBoxG2Title"] = "全/兼職：";
                    //Model.CheckBoxList_Filter3_Model = CheckedBox(Model.CheckFilter3, Model.CheckBoxList_Filter3_Model);
                    //ViewData["CheckBoxG3"] = Model.CheckBoxList_Filter3_Model;
                    //ViewData["CheckBoxG3Title"] = "任職單位：";
                    break;
                case "Student22-3":
                    Model.CheckBoxList_Filter1_Model = CheckedBox(Model.CheckFilter1, Model.CheckBoxList_Filter1_Model);
                    ViewData["CheckBoxG1"] = Model.CheckBoxList_Filter1_Model;
                    ViewData["CheckBoxG1Title"] = "學門：";
                    break;
                case "Student48-0":
                    //Model.CheckBoxList_ThreeKind_Model = CheckedBox(Model.CheckThreeKind, Model.CheckBoxList_ThreeKind_Model);
                    //ViewData["treekind_list"] = Model.Check_treekind_list;
                    //Model.CheckBoxList_dicDiscipline_Model = CheckedBox(Model.Checkdic, Model.CheckBoxList_dicDiscipline_Model);
                    //Model.CheckBoxList_ClassName_Model = CheckedBox(Model.CheckClass, Model.CheckBoxList_ClassName_Model);
                    //ViewData["Dic"] = Model.CheckBoxList_dicDiscipline_Model;
                    //ViewData["ClassName"] = Model.CheckBoxList_ClassName_Model;
                    Model.CheckBoxList_IscedLevel1_Model = CheckedBox(Model.CheckThreeKind, Model.CheckBoxList_IscedLevel1_Model);
                    Model.CheckBoxList_IscedLevel2_Model = CheckedBox(Model.Checkdic, Model.CheckBoxList_IscedLevel2_Model);
                    Model.CheckBoxList_IscedLevel3_Model = CheckedBox(Model.CheckClass, Model.CheckBoxList_IscedLevel3_Model);
                    Model.CheckBoxList_IscedLevel4_Model = CheckedBox(Model.CheckClass, Model.CheckBoxList_IscedLevel4_Model);

                    Model.CheckBoxList_DEP_DET_ID_Model = CheckedBox(Model.CheckDEP_DET_ID, Model.CheckBoxList_DEP_DET_ID_Model);
                    ViewData["DEP_DET"] = Model.CheckBoxList_DEP_DET_ID_Model;
                    break;
                case "Student48-1-1":
                    Model.CheckBoxList_DEP_DET_ID_Model = CheckedBox(Model.CheckDEP_DET_ID, Model.CheckBoxList_DEP_DET_ID_Model);
                    ViewData["DEP_DET"] = Model.CheckBoxList_DEP_DET_ID_Model;
                    break;
                case "Student48-1-2":
                    //Model.CheckBoxList_ThreeKind_Model = CheckedBox(Model.CheckThreeKind, Model.CheckBoxList_ThreeKind_Model);
                    //ViewData["treekind_list"] = Model.Check_treekind_list;
                    //Model.CheckBoxList_dicDiscipline_Model = CheckedBox(Model.Checkdic, Model.CheckBoxList_dicDiscipline_Model);
                    //Model.CheckBoxList_ClassName_Model = CheckedBox(Model.CheckClass, Model.CheckBoxList_ClassName_Model);
                    //ViewData["Dic"] = Model.CheckBoxList_dicDiscipline_Model;
                    //ViewData["ClassName"] = Model.CheckBoxList_ClassName_Model;
                    Model.CheckBoxList_IscedLevel1_Model = CheckedBox(Model.CheckThreeKind, Model.CheckBoxList_IscedLevel1_Model);
                    Model.CheckBoxList_IscedLevel2_Model = CheckedBox(Model.Checkdic, Model.CheckBoxList_IscedLevel2_Model);
                    Model.CheckBoxList_IscedLevel3_Model = CheckedBox(Model.CheckClass, Model.CheckBoxList_IscedLevel3_Model);
                    Model.CheckBoxList_IscedLevel4_Model = CheckedBox(Model.CheckClass, Model.CheckBoxList_IscedLevel4_Model);

                    Model.CheckBoxList_DEP_DET_ID_Model = CheckedBox(Model.CheckDEP_DET_ID, Model.CheckBoxList_DEP_DET_ID_Model);
                    ViewData["DEP_DET"] = Model.CheckBoxList_DEP_DET_ID_Model;
                    break;
                case "Student57":
                    //Model.CheckBoxList_ThreeKind_Model = CheckedBox(Model.CheckThreeKind, Model.CheckBoxList_ThreeKind_Model);
                    //ViewData["treekind_list"] = Model.Check_treekind_list;
                    //Model.CheckBoxList_dicDiscipline_Model = CheckedBox(Model.Checkdic, Model.CheckBoxList_dicDiscipline_Model);
                    //Model.CheckBoxList_ClassName_Model = CheckedBox(Model.CheckClass, Model.CheckBoxList_ClassName_Model);
                    //ViewData["Dic"] = Model.CheckBoxList_dicDiscipline_Model;
                    //ViewData["ClassName"] = Model.CheckBoxList_ClassName_Model;
                    Model.CheckBoxList_IscedLevel1_Model = CheckedBox(Model.CheckThreeKind, Model.CheckBoxList_IscedLevel1_Model);
                    Model.CheckBoxList_IscedLevel2_Model = CheckedBox(Model.Checkdic, Model.CheckBoxList_IscedLevel2_Model);
                    Model.CheckBoxList_IscedLevel3_Model = CheckedBox(Model.CheckClass, Model.CheckBoxList_IscedLevel3_Model);
                    Model.CheckBoxList_IscedLevel4_Model = CheckedBox(Model.CheckClass, Model.CheckBoxList_IscedLevel4_Model);

                    Model.CheckBoxList_DEP_DET_ID_Model = CheckedBox(Model.CheckDEP_DET_ID, Model.CheckBoxList_DEP_DET_ID_Model);
                    ViewData["DEP_DET"] = Model.CheckBoxList_DEP_DET_ID_Model;
                    break;
                case "Student57-0":
                    //Model.CheckBoxList_ThreeKind_Model = CheckedBox(Model.CheckThreeKind, Model.CheckBoxList_ThreeKind_Model);
                    //ViewData["treekind_list"] = Model.Check_treekind_list;
                    //Model.CheckBoxList_dicDiscipline_Model = CheckedBox(Model.Checkdic, Model.CheckBoxList_dicDiscipline_Model);
                    //Model.CheckBoxList_ClassName_Model = CheckedBox(Model.CheckClass, Model.CheckBoxList_ClassName_Model);
                    //ViewData["Dic"] = Model.CheckBoxList_dicDiscipline_Model;
                    //ViewData["ClassName"] = Model.CheckBoxList_ClassName_Model;
                    Model.CheckBoxList_IscedLevel1_Model = CheckedBox(Model.CheckThreeKind, Model.CheckBoxList_IscedLevel1_Model);
                    Model.CheckBoxList_IscedLevel2_Model = CheckedBox(Model.Checkdic, Model.CheckBoxList_IscedLevel2_Model);
                    Model.CheckBoxList_IscedLevel3_Model = CheckedBox(Model.CheckClass, Model.CheckBoxList_IscedLevel3_Model);
                    Model.CheckBoxList_IscedLevel4_Model = CheckedBox(Model.CheckClass, Model.CheckBoxList_IscedLevel4_Model);

                    Model.CheckBoxList_DEP_DET_ID_Model = CheckedBox(Model.CheckDEP_DET_ID, Model.CheckBoxList_DEP_DET_ID_Model);
                    ViewData["DEP_DET"] = Model.CheckBoxList_DEP_DET_ID_Model;
                    break;
                case "Student59":
                    Model.CheckBoxList_DEP_DET_ID_Model = CheckedBox(Model.CheckDEP_DET_ID, Model.CheckBoxList_DEP_DET_ID_Model);
                    ViewData["DEP_DET"] = Model.CheckBoxList_DEP_DET_ID_Model;
                    break;
                case "Student62":
                    //Model.CheckBoxList_ThreeKind_Model = CheckedBox(Model.CheckThreeKind, Model.CheckBoxList_ThreeKind_Model);
                    //ViewData["treekind_list"] = Model.Check_treekind_list;
                    //Model.CheckBoxList_dicDiscipline_Model = CheckedBox(Model.Checkdic, Model.CheckBoxList_dicDiscipline_Model);
                    //Model.CheckBoxList_ClassName_Model = CheckedBox(Model.CheckClass, Model.CheckBoxList_ClassName_Model);
                    //ViewData["Dic"] = Model.CheckBoxList_dicDiscipline_Model;
                    //ViewData["ClassName"] = Model.CheckBoxList_ClassName_Model;
                    Model.CheckBoxList_IscedLevel1_Model = CheckedBox(Model.CheckThreeKind, Model.CheckBoxList_IscedLevel1_Model);
                    Model.CheckBoxList_IscedLevel2_Model = CheckedBox(Model.Checkdic, Model.CheckBoxList_IscedLevel2_Model);
                    Model.CheckBoxList_IscedLevel3_Model = CheckedBox(Model.CheckClass, Model.CheckBoxList_IscedLevel3_Model);
                    Model.CheckBoxList_IscedLevel4_Model = CheckedBox(Model.CheckClass, Model.CheckBoxList_IscedLevel4_Model);

                    Model.CheckBoxList_DEP_DET_ID_Model = CheckedBox(Model.CheckDEP_DET_ID, Model.CheckBoxList_DEP_DET_ID_Model);
                    ViewData["DEP_DET"] = Model.CheckBoxList_DEP_DET_ID_Model;
                    break;
                case "Student63":
                    //Model.CheckBoxList_ThreeKind_Model = CheckedBox(Model.CheckThreeKind, Model.CheckBoxList_ThreeKind_Model);
                    //ViewData["treekind_list"] = Model.Check_treekind_list;
                    //Model.CheckBoxList_dicDiscipline_Model = CheckedBox(Model.Checkdic, Model.CheckBoxList_dicDiscipline_Model);
                    //Model.CheckBoxList_ClassName_Model = CheckedBox(Model.CheckClass, Model.CheckBoxList_ClassName_Model);
                    //ViewData["Dic"] = Model.CheckBoxList_dicDiscipline_Model;
                    //ViewData["ClassName"] = Model.CheckBoxList_ClassName_Model;
                    Model.CheckBoxList_IscedLevel1_Model = CheckedBox(Model.CheckThreeKind, Model.CheckBoxList_IscedLevel1_Model);
                    Model.CheckBoxList_IscedLevel2_Model = CheckedBox(Model.Checkdic, Model.CheckBoxList_IscedLevel2_Model);
                    Model.CheckBoxList_IscedLevel3_Model = CheckedBox(Model.CheckClass, Model.CheckBoxList_IscedLevel3_Model);
                    Model.CheckBoxList_IscedLevel4_Model = CheckedBox(Model.CheckClass, Model.CheckBoxList_IscedLevel4_Model);
                                        
                    Model.CheckBoxList_DEP_DET_ID_Model = CheckedBox(Model.CheckDEP_DET_ID, Model.CheckBoxList_DEP_DET_ID_Model);
                    ViewData["DEP_DET"] = Model.CheckBoxList_DEP_DET_ID_Model;
                    Model.CheckBoxList_Filter1_Model = CheckedBox(Model.CheckFilter1, Model.CheckBoxList_Filter1_Model);
                    ViewData["CheckBoxG1"] = Model.CheckBoxList_Filter1_Model;
                    ViewData["CheckBoxG1Title"] = "性別：";
                    Model.CheckBoxList_Filter2_Model = CheckedBox(Model.CheckFilter2, Model.CheckBoxList_Filter2_Model);
                    ViewData["CheckBoxG2"] = Model.CheckBoxList_Filter2_Model;
                    ViewData["CheckBoxG2Title"] = "身份類別：";
                    break;
                case "StudentSchoolEngAbility01-1":                    
                    Model.CheckBoxList_Filter1_Model = CheckedBox(Model.CheckFilter1, Model.CheckBoxList_Filter1_Model);
                    ViewData["CheckBoxG1"] = Model.CheckBoxList_Filter1_Model;
                    ViewData["CheckBoxG1Title"] = "設有全校性英語能力畢業門檻：";
                    break;
                case "StudentSchoolEngAbility01-2":
                    Model.CheckBoxList_Filter1_Model = CheckedBox(Model.CheckFilter1, Model.CheckBoxList_Filter1_Model);
                    ViewData["CheckBoxG1"] = Model.CheckBoxList_Filter1_Model;
                    ViewData["CheckBoxG1Title"] = "設有全校性英語能力畢業門檻：";
                    Model.CheckBoxList_Filter2_Model = CheckedBox(Model.CheckFilter2, Model.CheckBoxList_Filter2_Model);
                    ViewData["CheckBoxG2"] = Model.CheckBoxList_Filter2_Model;
                    ViewData["CheckBoxG2Title"] = "是否達CEFB1等級（含以上）：";
                    
                    break;
                case "StudentDepartmentEngAbility01-1":
                    //Model.CheckBoxList_ThreeKind_Model = CheckedBox(Model.CheckThreeKind, Model.CheckBoxList_ThreeKind_Model);
                    //ViewData["treekind_list"] = Model.Check_treekind_list;
                    //Model.CheckBoxList_dicDiscipline_Model = CheckedBox(Model.Checkdic, Model.CheckBoxList_dicDiscipline_Model);
                    //Model.CheckBoxList_ClassName_Model = CheckedBox(Model.CheckClass, Model.CheckBoxList_ClassName_Model);
                    //ViewData["Dic"] = Model.CheckBoxList_dicDiscipline_Model;
                    //ViewData["ClassName"] = Model.CheckBoxList_ClassName_Model;
                    Model.CheckBoxList_IscedLevel1_Model = CheckedBox(Model.CheckThreeKind, Model.CheckBoxList_IscedLevel1_Model);
                    Model.CheckBoxList_IscedLevel2_Model = CheckedBox(Model.Checkdic, Model.CheckBoxList_IscedLevel2_Model);
                    Model.CheckBoxList_IscedLevel3_Model = CheckedBox(Model.CheckClass, Model.CheckBoxList_IscedLevel3_Model);
                    Model.CheckBoxList_IscedLevel4_Model = CheckedBox(Model.CheckClass, Model.CheckBoxList_IscedLevel4_Model);
                                        
                    Model.CheckBoxList_DEP_DET_ID_Model = CheckedBox(Model.CheckDEP_DET_ID, Model.CheckBoxList_DEP_DET_ID_Model);
                    ViewData["DEP_DET"] = Model.CheckBoxList_DEP_DET_ID_Model;
                    Model.CheckBoxList_Filter1_Model = CheckedBox(Model.CheckFilter1, Model.CheckBoxList_Filter1_Model);
                    ViewData["CheckBoxG1"] = Model.CheckBoxList_Filter1_Model;
                    ViewData["CheckBoxG1Title"] = "系所類別：";
                    Model.CheckBoxList_Filter2_Model = CheckedBox(Model.CheckFilter2, Model.CheckBoxList_Filter2_Model);
                    ViewData["CheckBoxG2"] = Model.CheckBoxList_Filter2_Model;
                    ViewData["CheckBoxG2Title"] = "設有系(學位學程)英語能力畢業門檻：";
                    break;
                case "StudentDepartmentEngAbility01-2":
                    //Model.CheckBoxList_ThreeKind_Model = CheckedBox(Model.CheckThreeKind, Model.CheckBoxList_ThreeKind_Model);
                    //ViewData["treekind_list"] = Model.Check_treekind_list;
                    //Model.CheckBoxList_dicDiscipline_Model = CheckedBox(Model.Checkdic, Model.CheckBoxList_dicDiscipline_Model);
                    //Model.CheckBoxList_ClassName_Model = CheckedBox(Model.CheckClass, Model.CheckBoxList_ClassName_Model);
                    //ViewData["Dic"] = Model.CheckBoxList_dicDiscipline_Model;
                    //ViewData["ClassName"] = Model.CheckBoxList_ClassName_Model;
                    Model.CheckBoxList_IscedLevel1_Model = CheckedBox(Model.CheckThreeKind, Model.CheckBoxList_IscedLevel1_Model);
                    Model.CheckBoxList_IscedLevel2_Model = CheckedBox(Model.Checkdic, Model.CheckBoxList_IscedLevel2_Model);
                    Model.CheckBoxList_IscedLevel3_Model = CheckedBox(Model.CheckClass, Model.CheckBoxList_IscedLevel3_Model);
                    Model.CheckBoxList_IscedLevel4_Model = CheckedBox(Model.CheckClass, Model.CheckBoxList_IscedLevel4_Model);
                                        
                    Model.CheckBoxList_DEP_DET_ID_Model = CheckedBox(Model.CheckDEP_DET_ID, Model.CheckBoxList_DEP_DET_ID_Model);
                    ViewData["DEP_DET"] = Model.CheckBoxList_DEP_DET_ID_Model;
                    Model.CheckBoxList_Filter1_Model = CheckedBox(Model.CheckFilter1, Model.CheckBoxList_Filter1_Model);
                    ViewData["CheckBoxG1"] = Model.CheckBoxList_Filter1_Model;
                    ViewData["CheckBoxG1Title"] = "系所類別：";
                    Model.CheckBoxList_Filter2_Model = CheckedBox(Model.CheckFilter2, Model.CheckBoxList_Filter2_Model);
                    ViewData["CheckBoxG2"] = Model.CheckBoxList_Filter2_Model;
                    ViewData["CheckBoxG2Title"] = "設有系(學位學程)英語能力畢業門檻：";
                    Model.CheckBoxList_Filter3_Model = CheckedBox(Model.CheckFilter3, Model.CheckBoxList_Filter3_Model);
                    ViewData["CheckBoxG3"] = Model.CheckBoxList_Filter3_Model;
                    ViewData["CheckBoxG3Title"] = "是否達CEFB1等級（含以上）：";
                    break;
                #endregion
                #region 教師類CheckBox
                case "Teacher01_3-2":
                    Model.CheckBoxList_Filter1_Model = CheckedBox(Model.CheckFilter1, Model.CheckBoxList_Filter1_Model);
                    ViewData["CheckBoxG1"] = Model.CheckBoxList_Filter1_Model;
                    ViewData["CheckBoxG1Title"] = "三分類：";
                    Model.CheckBoxList_Filter2_Model = CheckedBox(Model.CheckFilter2, Model.CheckBoxList_Filter2_Model);
                    ViewData["CheckBoxG2"] = Model.CheckBoxList_Filter2_Model;
                    ViewData["CheckBoxG2Title"] = "領域：";
                    Model.CheckBoxList_Filter3_Model = CheckedBox(Model.CheckFilter3, Model.CheckBoxList_Filter3_Model);
                    ViewData["CheckBoxG3"] = Model.CheckBoxList_Filter3_Model;
                    ViewData["CheckBoxG3Title"] = "學門：";
                    break;
                case "Teacher03-1":
                    Model.CheckBoxList_Filter1_Model = CheckedBox(Model.CheckFilter1, Model.CheckBoxList_Filter1_Model);
                    ViewData["CheckBoxG1"] = Model.CheckBoxList_Filter1_Model;
                    ViewData["CheckBoxG1Title"] = "專兼任：";
                    Model.CheckBoxList_Filter2_Model = CheckedBox(Model.CheckFilter2, Model.CheckBoxList_Filter2_Model);
                    ViewData["CheckBoxG2"] = Model.CheckBoxList_Filter2_Model;
                    ViewData["CheckBoxG2Title"] = "編制內/編制外：";
                    ViewData["CheckBoxG3"] = Model.CheckBoxList_Filter3_Model;
                    ViewData["CheckBoxG3Title"] = "國籍：";
                    break;
                case "Teacher04-1":
                    //Model.CheckBoxList_ThreeKind_Model = CheckedBox(Model.CheckThreeKind, Model.CheckBoxList_ThreeKind_Model);
                    //ViewData["treekind_list"] = Model.Check_treekind_list;
                    //Model.CheckBoxList_dicDiscipline_Model = CheckedBox(Model.Checkdic, Model.CheckBoxList_dicDiscipline_Model);
                    //Model.CheckBoxList_ClassName_Model = CheckedBox(Model.CheckClass, Model.CheckBoxList_ClassName_Model);
                    //ViewData["Dic"] = Model.CheckBoxList_dicDiscipline_Model;
                    //ViewData["ClassName"] = Model.CheckBoxList_ClassName_Model;
                    Model.CheckBoxList_IscedLevel1_Model = CheckedBox(Model.CheckThreeKind, Model.CheckBoxList_IscedLevel1_Model);
                    Model.CheckBoxList_IscedLevel2_Model = CheckedBox(Model.Checkdic, Model.CheckBoxList_IscedLevel2_Model);
                    Model.CheckBoxList_IscedLevel3_Model = CheckedBox(Model.CheckClass, Model.CheckBoxList_IscedLevel3_Model);
                    Model.CheckBoxList_IscedLevel4_Model = CheckedBox(Model.CheckClass, Model.CheckBoxList_IscedLevel4_Model);

                    Model.CheckBoxList_Filter1_Model = CheckedBox(Model.CheckFilter1, Model.CheckBoxList_Filter1_Model);
                    ViewData["CheckBoxG1"] = Model.CheckBoxList_Filter1_Model;
                    ViewData["CheckBoxG1Title"] = "專兼任：";
                    Model.CheckBoxList_Filter2_Model = CheckedBox(Model.CheckFilter2, Model.CheckBoxList_Filter2_Model);
                    ViewData["CheckBoxG2"] = Model.CheckBoxList_Filter2_Model;
                    ViewData["CheckBoxG2Title"] = "編制內/編制外：";
                    Model.CheckBoxList_Filter3_Model = CheckedBox(Model.CheckFilter3, Model.CheckBoxList_Filter3_Model);
                    ViewData["CheckBoxG3"] = Model.CheckBoxList_Filter3_Model;
                    ViewData["CheckBoxG3Title"] = "國籍：";
                    break;
                case "Teacher04-2":
                    Model.CheckBoxList_Filter1_Model = CheckedBox(Model.CheckFilter1, Model.CheckBoxList_Filter1_Model);
                    ViewData["CheckBoxG1"] = Model.CheckBoxList_Filter1_Model;
                    ViewData["CheckBoxG1Title"] = "專兼任：";
                    Model.CheckBoxList_Filter2_Model = CheckedBox(Model.CheckFilter2, Model.CheckBoxList_Filter2_Model);
                    ViewData["CheckBoxG2"] = Model.CheckBoxList_Filter2_Model;
                    ViewData["CheckBoxG2Title"] = "編制內/編制外：";
                    Model.CheckBoxList_Filter3_Model = CheckedBox(Model.CheckFilter3, Model.CheckBoxList_Filter3_Model);
                    ViewData["CheckBoxG3"] = Model.CheckBoxList_Filter3_Model;
                    ViewData["CheckBoxG3Title"] = "國籍：";
                    break;
                case "Teacher04-3":
                    Model.CheckBoxList_Filter1_Model = CheckedBox(Model.CheckFilter1, Model.CheckBoxList_Filter1_Model);
                    ViewData["CheckBoxG1"] = Model.CheckBoxList_Filter1_Model;
                    ViewData["CheckBoxG1Title"] = "專兼任：";
                    Model.CheckBoxList_Filter2_Model = CheckedBox(Model.CheckFilter2, Model.CheckBoxList_Filter2_Model);
                    ViewData["CheckBoxG2"] = Model.CheckBoxList_Filter2_Model;
                    ViewData["CheckBoxG2Title"] = "編制內/編制外：";
                    Model.CheckBoxList_Filter3_Model = CheckedBox(Model.CheckFilter3, Model.CheckBoxList_Filter3_Model);
                    ViewData["CheckBoxG3"] = Model.CheckBoxList_Filter3_Model;
                    ViewData["CheckBoxG3Title"] = "國籍：";
                    break;
                case "Teacher05-1":
                    Model.CheckBoxList_Filter1_Model = CheckedBox(Model.CheckFilter1, Model.CheckBoxList_Filter1_Model);
                    ViewData["CheckBoxG1"] = Model.CheckBoxList_Filter1_Model;
                    ViewData["CheckBoxG1Title"] = "編制內/編制外：";
                    Model.CheckBoxList_Filter2_Model = CheckedBox(Model.CheckFilter2, Model.CheckBoxList_Filter2_Model);
                    ViewData["CheckBoxG2"] = Model.CheckBoxList_Filter2_Model;
                    ViewData["CheckBoxG2Title"] = "國籍：";
                    break;
                case "TeacherPartStatus01-1":
                    Model.CheckBoxList_Filter1_Model = CheckedBox(Model.CheckFilter1, Model.CheckBoxList_Filter1_Model);
                    ViewData["CheckBoxG1"] = Model.CheckBoxList_Filter1_Model;
                    ViewData["CheckBoxG1Title"] = "是否具本職：";

                    break;
                case "TeacherPartUnemploy01-2":
                    Model.CheckBoxList_Filter1_Model = CheckedBox(Model.CheckFilter1, Model.CheckBoxList_Filter1_Model);
                    ViewData["CheckBoxG1"] = Model.CheckBoxList_Filter1_Model;
                    ViewData["CheckBoxG1Title"] = "兼任教師類別：";
                    
                    break;
                case "Teacher06-1":
                    Model.CheckBoxList_Filter1_Model = CheckedBox(Model.CheckFilter1, Model.CheckBoxList_Filter1_Model);
                    ViewData["CheckBoxG1"] = Model.CheckBoxList_Filter1_Model;
                    ViewData["CheckBoxG1Title"] = "類別：";                    
                    break;
                case "Teacher06-2":
                    Model.CheckBoxList_Filter1_Model = CheckedBox(Model.CheckFilter1, Model.CheckBoxList_Filter1_Model);
                    ViewData["CheckBoxG1"] = Model.CheckBoxList_Filter1_Model;
                    ViewData["CheckBoxG1Title"] = "類別：";
                    Model.CheckBoxList_Filter2_Model = CheckedBox(Model.CheckFilter2, Model.CheckBoxList_Filter2_Model);
                    ViewData["CheckBoxG2"] = Model.CheckBoxList_Filter2_Model;
                    ViewData["CheckBoxG2Title"] = "性別：";
                    break;
                case "Teacher10-2":
                    Model.CheckBoxList_Filter1_Model = CheckedBox(Model.CheckFilter1, Model.CheckBoxList_Filter1_Model);
                    ViewData["CheckBoxG1"] = Model.CheckBoxList_Filter1_Model;
                    ViewData["CheckBoxG1Title"] = "專兼任：";
                    //Model.CheckBoxList_Filter2_Model = CheckedBox(Model.CheckFilter2, Model.CheckBoxList_Filter2_Model);
                    //ViewData["CheckBoxG2"] = Model.CheckBoxList_Filter2_Model;
                    //ViewData["CheckBoxG2Title"] = "是否具有專業證照：";
                    break;
                case "Teacher11-1":
                    Model.CheckBoxList_Filter1_Model = CheckedBox(Model.CheckFilter1, Model.CheckBoxList_Filter1_Model);
                    ViewData["CheckBoxG1"] = Model.CheckBoxList_Filter1_Model;
                    ViewData["CheckBoxG1Title"] = "等級：";
                    Model.CheckBoxList_Filter2_Model = CheckedBox(Model.CheckFilter2, Model.CheckBoxList_Filter2_Model);
                    ViewData["CheckBoxG2"] = Model.CheckBoxList_Filter2_Model;
                    ViewData["CheckBoxG2Title"] = "是否支領彈性薪資：";
                    break;
                case "Teacher11-2":
                    //Model.CheckBoxList_ThreeKind_Model = CheckedBox(Model.CheckThreeKind, Model.CheckBoxList_ThreeKind_Model);
                    //ViewData["treekind_list"] = Model.Check_treekind_list;
                    //Model.CheckBoxList_dicDiscipline_Model = CheckedBox(Model.Checkdic, Model.CheckBoxList_dicDiscipline_Model);
                    //Model.CheckBoxList_ClassName_Model = CheckedBox(Model.CheckClass, Model.CheckBoxList_ClassName_Model);
                    //ViewData["Dic"] = Model.CheckBoxList_dicDiscipline_Model;
                    //ViewData["ClassName"] = Model.CheckBoxList_ClassName_Model;
                    Model.CheckBoxList_IscedLevel1_Model = CheckedBox(Model.CheckThreeKind, Model.CheckBoxList_IscedLevel1_Model);
                    Model.CheckBoxList_IscedLevel2_Model = CheckedBox(Model.Checkdic, Model.CheckBoxList_IscedLevel2_Model);
                    Model.CheckBoxList_IscedLevel3_Model = CheckedBox(Model.CheckClass, Model.CheckBoxList_IscedLevel3_Model);
                    Model.CheckBoxList_IscedLevel4_Model = CheckedBox(Model.CheckClass, Model.CheckBoxList_IscedLevel4_Model);

                    Model.CheckBoxList_Nation_Model = CheckedBox(Model.CheckNation, Model.CheckBoxList_Nation_Model);
                    ViewData["Nation"] = Model.CheckBoxList_Nation_Model;
                    ViewData["CheckBoxNationName"] = "國籍/地區別：";
                    Model.CheckBoxList_Filter1_Model = CheckedBox(Model.CheckFilter1, Model.CheckBoxList_Filter1_Model);
                    ViewData["CheckBoxG1"] = Model.CheckBoxList_Filter1_Model;
                    ViewData["CheckBoxG1Title"] = "等級：";
                    Model.CheckBoxList_Filter2_Model = CheckedBox(Model.CheckFilter2, Model.CheckBoxList_Filter2_Model);
                    ViewData["CheckBoxG2"] = Model.CheckBoxList_Filter2_Model;
                    ViewData["CheckBoxG2Title"] = "是否支領彈性薪資：";
                    break;
                case "Teacher18":
                    Model.CheckBoxList_Filter1_Model = CheckedBox(Model.CheckFilter1, Model.CheckBoxList_Filter1_Model);
                    ViewData["CheckBoxG1"] = Model.CheckBoxList_Filter1_Model;
                    ViewData["CheckBoxG1Title"] = "專兼任：";
                    Model.CheckBoxList_Filter2_Model = CheckedBox(Model.CheckFilter2, Model.CheckBoxList_Filter2_Model);
                    ViewData["CheckBoxG2"] = Model.CheckBoxList_Filter2_Model;
                    ViewData["CheckBoxG2Title"] = "授課時數：";
                    Model.CheckBoxList_Filter3_Model = CheckedBox(Model.CheckFilter3, Model.CheckBoxList_Filter3_Model);
                    ViewData["CheckBoxG3"] = Model.CheckBoxList_Filter3_Model;
                    ViewData["CheckBoxG3Title"] = "編制內/編制外：";
                    Model.CheckBoxList_Filter4_Model = CheckedBox(Model.CheckFilter4, Model.CheckBoxList_Filter4_Model);
                    ViewData["CheckBoxG4"] = Model.CheckBoxList_Filter4_Model;
                    ViewData["CheckBoxG4Title"] = "國籍：";
                    break;
                case "Teacher19":
                    Model.CheckBoxList_Filter1_Model = CheckedBox(Model.CheckFilter1, Model.CheckBoxList_Filter1_Model);
                    ViewData["CheckBoxG1"] = Model.CheckBoxList_Filter1_Model;
                    ViewData["CheckBoxG1Title"] = "編制內/編制外：";
                    Model.CheckBoxList_Filter2_Model = CheckedBox(Model.CheckFilter2, Model.CheckBoxList_Filter2_Model);
                    ViewData["CheckBoxG2"] = Model.CheckBoxList_Filter2_Model;
                    ViewData["CheckBoxG2Title"] = "國籍：";
                    break;
                case "Teacher20":
                    Model.CheckBoxList_Filter1_Model = CheckedBox(Model.CheckFilter1, Model.CheckBoxList_Filter1_Model);
                    ViewData["CheckBoxG1"] = Model.CheckBoxList_Filter1_Model;
                    ViewData["CheckBoxG1Title"] = "編制內/編制外：";
                    Model.CheckBoxList_Filter2_Model = CheckedBox(Model.CheckFilter2, Model.CheckBoxList_Filter2_Model);
                    ViewData["CheckBoxG2"] = Model.CheckBoxList_Filter2_Model;
                    ViewData["CheckBoxG2Title"] = "國籍：";
                    break;
                #endregion
                #region 研究類CheckBox
                case "Research03-2":
                    //Model.CheckBoxList_ThreeKind_Model = CheckedBox(Model.CheckThreeKind, Model.CheckBoxList_ThreeKind_Model);
                    //ViewData["treekind_list"] = Model.Check_treekind_list;
                    //Model.CheckBoxList_dicDiscipline_Model = CheckedBox(Model.Checkdic, Model.CheckBoxList_dicDiscipline_Model);
                    //Model.CheckBoxList_ClassName_Model = CheckedBox(Model.CheckClass, Model.CheckBoxList_ClassName_Model);
                    //ViewData["Dic"] = Model.CheckBoxList_dicDiscipline_Model;
                    //ViewData["ClassName"] = Model.CheckBoxList_ClassName_Model;
                    Model.CheckBoxList_IscedLevel1_Model = CheckedBox(Model.CheckThreeKind, Model.CheckBoxList_IscedLevel1_Model);
                    Model.CheckBoxList_IscedLevel2_Model = CheckedBox(Model.Checkdic, Model.CheckBoxList_IscedLevel2_Model);
                    Model.CheckBoxList_IscedLevel3_Model = CheckedBox(Model.CheckClass, Model.CheckBoxList_IscedLevel3_Model);
                    Model.CheckBoxList_IscedLevel4_Model = CheckedBox(Model.CheckClass, Model.CheckBoxList_IscedLevel4_Model);

                    break;
                case "Research04-1":
                    Model.CheckBoxList_Filter1_Model = CheckedBox(Model.CheckFilter1, Model.CheckBoxList_Filter1_Model);
                    ViewData["CheckBoxG1"] = Model.CheckBoxList_Filter1_Model;
                    ViewData["CheckBoxG1Title"] = "計畫主持人類別：";
                    break;
                case "Research04-2":
                    Model.CheckBoxList_Filter1_Model = CheckedBox(Model.CheckFilter1, Model.CheckBoxList_Filter1_Model);
                    ViewData["CheckBoxG1"] = Model.CheckBoxList_Filter1_Model;
                    ViewData["CheckBoxG1Title"] = "計畫主持人類別：";
                    break;
                case "Research05-0-2":
                    Model.CheckBoxList_Filter1_Model = CheckedBox(Model.CheckFilter1, Model.CheckBoxList_Filter1_Model);
                    ViewData["CheckBoxG1"] = Model.CheckBoxList_Filter1_Model;
                    ViewData["CheckBoxG1Title"] = "會議舉行洲別：";

                    Model.CheckBoxList_Nation_Model = CheckedBox(Model.CheckNation, Model.CheckBoxList_Nation_Model);
                    ViewData["Nation"] = Model.CheckBoxList_Nation_Model;
                    ViewData["CheckBoxNationName"] = "會議舉行國家／地區：";
                    break;
                case "Research05-2":
                    Model.CheckBoxList_Filter1_Model = CheckedBox(Model.CheckFilter1, Model.CheckBoxList_Filter1_Model);
                    ViewData["CheckBoxG1"] = Model.CheckBoxList_Filter1_Model;
                    ViewData["CheckBoxG1Title"] = "舉辦方式：";

                    Model.CheckBoxList_Nation_Model = CheckedBox(Model.CheckNation, Model.CheckBoxList_Nation_Model);
                    ViewData["Nation"] = Model.CheckBoxList_Nation_Model;
                    ViewData["CheckBoxNationName"] = "會議舉行國家／地區：";
                    break;
                case "Research06-0-2":
                    Model.CheckBoxList_Filter1_Model = CheckedBox(Model.CheckFilter1, Model.CheckBoxList_Filter1_Model);
                    ViewData["CheckBoxG1"] = Model.CheckBoxList_Filter1_Model;
                    ViewData["CheckBoxG1Title"] = "合作洲別：";

                    Model.CheckBoxList_Nation_Model = CheckedBox(Model.CheckNation, Model.CheckBoxList_Nation_Model);
                    ViewData["Nation"] = Model.CheckBoxList_Nation_Model;
                    ViewData["CheckBoxNationName"] = "合作國別（地區）：";
                    break;
                //case "Research06-1":                    
                //    Model.CheckBoxList_Nation_Model = CheckedBox(Model.CheckNation, Model.CheckBoxList_Nation_Model);
                //    ViewData["Nation"] = Model.CheckBoxList_Nation_Model;
                //    ViewData["CheckBoxNationName"] = "合作國別（地區）：";
                //    break;
                //case "Research07-1":
                //    Model.CheckBoxList_Filter1_Model = CheckedBox(Model.CheckFilter1, Model.CheckBoxList_Filter1_Model);
                //    ViewData["CheckBoxG1"] = Model.CheckBoxList_Filter1_Model;
                //    ViewData["CheckBoxG1Title"] = "經費來源：";
                //    break;
                case "Research08-1":
                    Model.CheckBoxList_Filter1_Model = CheckedBox(Model.CheckFilter1, Model.CheckBoxList_Filter1_Model);
                    ViewData["CheckBoxG1"] = Model.CheckBoxList_Filter1_Model;
                    ViewData["CheckBoxG1Title"] = "承接來源：";
                    break;
                case "Research14-1":
                    Model.CheckBoxList_Filter1_Model = CheckedBox(Model.CheckFilter1, Model.CheckBoxList_Filter1_Model);
                    ViewData["CheckBoxG1"] = Model.CheckBoxList_Filter1_Model;
                    ViewData["CheckBoxG1Title"] = "論文發表型式：";
                    Model.CheckBoxList_Filter2_Model = CheckedBox(Model.CheckFilter2, Model.CheckBoxList_Filter2_Model);
                    ViewData["CheckBoxG2"] = Model.CheckBoxList_Filter2_Model;
                    ViewData["CheckBoxG2Title"] = "期刊/學報是否具有審稿制度：";
                    break;
                case "Research14-2":
                    //Model.CheckBoxList_ThreeKind_Model = CheckedBox(Model.CheckThreeKind, Model.CheckBoxList_ThreeKind_Model);
                    //ViewData["treekind_list"] = Model.Check_treekind_list;
                    //Model.CheckBoxList_dicDiscipline_Model = CheckedBox(Model.Checkdic, Model.CheckBoxList_dicDiscipline_Model);
                    //Model.CheckBoxList_ClassName_Model = CheckedBox(Model.CheckClass, Model.CheckBoxList_ClassName_Model);
                    //ViewData["ClassName"] = Model.CheckBoxList_ClassName_Model;
                    Model.CheckBoxList_IscedLevel1_Model = CheckedBox(Model.CheckThreeKind, Model.CheckBoxList_IscedLevel1_Model);
                    Model.CheckBoxList_IscedLevel2_Model = CheckedBox(Model.Checkdic, Model.CheckBoxList_IscedLevel2_Model);
                    Model.CheckBoxList_IscedLevel3_Model = CheckedBox(Model.CheckClass, Model.CheckBoxList_IscedLevel3_Model);
                    Model.CheckBoxList_IscedLevel4_Model = CheckedBox(Model.CheckClass, Model.CheckBoxList_IscedLevel4_Model);

                    Model.CheckBoxList_Filter1_Model = CheckedBox(Model.CheckFilter1, Model.CheckBoxList_Filter1_Model);
                    ViewData["CheckBoxG1"] = Model.CheckBoxList_Filter1_Model;
                    ViewData["CheckBoxG1Title"] = "論文發表型式：";
                    Model.CheckBoxList_Filter2_Model = CheckedBox(Model.CheckFilter2, Model.CheckBoxList_Filter2_Model);
                    ViewData["CheckBoxG2"] = Model.CheckBoxList_Filter2_Model;
                    ViewData["CheckBoxG2Title"] = "期刊/學報是否具有審稿制度：";
                    Model.CheckBoxList_Nation_Model = CheckedBox(Model.CheckNation, Model.CheckBoxList_Nation_Model);
                    ViewData["Nation"] = Model.CheckBoxList_Nation_Model;
                    ViewData["CheckBoxNationName"] = "論文期刊/學報出版地國別/地區：";
                    break;
                case "Research15-1":
                    Model.CheckBoxList_Filter1_Model = CheckedBox(Model.CheckFilter1, Model.CheckBoxList_Filter1_Model);
                    ViewData["CheckBoxG1"] = Model.CheckBoxList_Filter1_Model;
                    ViewData["CheckBoxG1Title"] = "是否有對外公開徵稿及審稿制度：";
                    Model.CheckBoxList_Nation_Model = CheckedBox(Model.CheckNation, Model.CheckBoxList_Nation_Model);

                    Model.CheckBoxList_Filter2_Model = CheckedBox(Model.CheckFilter2, Model.CheckBoxList_Filter2_Model);
                    ViewData["CheckBoxG2"] = Model.CheckBoxList_Filter2_Model;
                    ViewData["CheckBoxG2Title"] = "洲別：";

                    ViewData["Nation"] = Model.CheckBoxList_Nation_Model;
                    ViewData["CheckBoxNationName"] = "會議舉行國家／地區：";
                    break;
                case "Research15-2":
                    Model.CheckBoxList_Filter1_Model = CheckedBox(Model.CheckFilter1, Model.CheckBoxList_Filter1_Model);
                    ViewData["CheckBoxG1"] = Model.CheckBoxList_Filter1_Model;
                    ViewData["CheckBoxG1Title"] = "是否有對外公開徵稿及審稿制度：";

                    Model.CheckBoxList_Filter2_Model = CheckedBox(Model.CheckFilter2, Model.CheckBoxList_Filter2_Model);
                    ViewData["CheckBoxG2"] = Model.CheckBoxList_Filter2_Model;
                    ViewData["CheckBoxG2Title"] = "洲別：";

                    Model.CheckBoxList_Nation_Model = CheckedBox(Model.CheckNation, Model.CheckBoxList_Nation_Model);
                    ViewData["Nation"] = Model.CheckBoxList_Nation_Model;
                    ViewData["CheckBoxNationName"] = "會議舉行國家／地區：";
                    break;
                case "Research16-1":
                    Model.CheckBoxList_Filter1_Model = CheckedBox(Model.CheckFilter1, Model.CheckBoxList_Filter1_Model);
                    ViewData["CheckBoxG1"] = Model.CheckBoxList_Filter1_Model;
                    ViewData["CheckBoxG1Title"] = "專書類別：";
                    Model.CheckBoxList_Filter2_Model = CheckedBox(Model.CheckFilter2, Model.CheckBoxList_Filter2_Model);
                    ViewData["CheckBoxG2"] = Model.CheckBoxList_Filter2_Model;
                    ViewData["CheckBoxG2Title"] = "使用語文：";
                    Model.CheckBoxList_Filter3_Model = CheckedBox(Model.CheckFilter3, Model.CheckBoxList_Filter3_Model);
                    ViewData["CheckBoxG3"] = Model.CheckBoxList_Filter3_Model;
                    ViewData["CheckBoxG3Title"] = "專書是否有ISBN編號：";
                    Model.CheckBoxList_Filter4_Model = CheckedBox(Model.CheckFilter4, Model.CheckBoxList_Filter4_Model);
                    ViewData["CheckBoxG4"] = Model.CheckBoxList_Filter4_Model;
                    ViewData["CheckBoxG4Title"] = "是否經外部審稿或公開發行出版：";
                    break;
                case "Research16-2":
                    //Model.CheckBoxList_ThreeKind_Model = CheckedBox(Model.CheckThreeKind, Model.CheckBoxList_ThreeKind_Model);
                    //ViewData["treekind_list"] = Model.Check_treekind_list;
                    //Model.CheckBoxList_dicDiscipline_Model = CheckedBox(Model.Checkdic, Model.CheckBoxList_dicDiscipline_Model);
                    //Model.CheckBoxList_ClassName_Model = CheckedBox(Model.CheckClass, Model.CheckBoxList_ClassName_Model);
                    //ViewData["ClassName"] = Model.CheckBoxList_ClassName_Model;
                    Model.CheckBoxList_IscedLevel1_Model = CheckedBox(Model.CheckThreeKind, Model.CheckBoxList_IscedLevel1_Model);
                    Model.CheckBoxList_IscedLevel2_Model = CheckedBox(Model.Checkdic, Model.CheckBoxList_IscedLevel2_Model);
                    Model.CheckBoxList_IscedLevel3_Model = CheckedBox(Model.CheckClass, Model.CheckBoxList_IscedLevel3_Model);
                    Model.CheckBoxList_IscedLevel4_Model = CheckedBox(Model.CheckClass, Model.CheckBoxList_IscedLevel4_Model);

                    Model.CheckBoxList_Filter1_Model = CheckedBox(Model.CheckFilter1, Model.CheckBoxList_Filter1_Model);
                    ViewData["CheckBoxG1"] = Model.CheckBoxList_Filter1_Model;
                    ViewData["CheckBoxG1Title"] = "專書類別：";

                    Model.CheckBoxList_Filter2_Model = CheckedBox(Model.CheckFilter2, Model.CheckBoxList_Filter2_Model);
                    ViewData["CheckBoxG2"] = Model.CheckBoxList_Filter2_Model;
                    ViewData["CheckBoxG2Title"] = "使用語文：";

                    Model.CheckBoxList_Filter3_Model = CheckedBox(Model.CheckFilter3, Model.CheckBoxList_Filter3_Model);
                    ViewData["CheckBoxG3"] = Model.CheckBoxList_Filter3_Model;
                    ViewData["CheckBoxG3Title"] = "專書是否有ISBN編號：";

                    Model.CheckBoxList_Filter4_Model = CheckedBox(Model.CheckFilter4, Model.CheckBoxList_Filter4_Model);
                    ViewData["CheckBoxG4"] = Model.CheckBoxList_Filter4_Model;
                    ViewData["CheckBoxG4Title"] = "是否經外部審稿或公開發行出版：";

                    Model.CheckBoxList_Filter5_Model = CheckedBox(Model.CheckFilter5, Model.CheckBoxList_Filter5_Model);
                    ViewData["CheckBoxG5"] = Model.CheckBoxList_Filter5_Model;
                    ViewData["CheckBoxG5Title"] = "教師是否為通訊作者：";
                    break;
                case "Research17-0-2":
                    Model.CheckBoxList_Filter1_Model = CheckedBox(Model.CheckFilter1, Model.CheckBoxList_Filter1_Model);
                    ViewData["CheckBoxG1"] = Model.CheckBoxList_Filter1_Model;
                    ViewData["CheckBoxG1Title"] = "展演活動辦理洲別：";

                    Model.CheckBoxList_Nation_Model = CheckedBox(Model.CheckNation, Model.CheckBoxList_Nation_Model);
                    ViewData["Nation"] = Model.CheckBoxList_Nation_Model;
                    ViewData["CheckBoxNationName"] = "展演活動辦理國別/地區：";
                    break;
                //case "Research17-1":
                //    Model.CheckBoxList_Nation_Model = CheckedBox(Model.CheckNation, Model.CheckBoxList_Nation_Model);
                //    ViewData["Nation"] = Model.CheckBoxList_Nation_Model;
                //    ViewData["CheckBoxNationName"] = "展演活動辦理國別/地區：";
                //    break;
                case "Research17-2":
                    //Model.CheckBoxList_ThreeKind_Model = CheckedBox(Model.CheckThreeKind, Model.CheckBoxList_ThreeKind_Model);
                    //ViewData["treekind_list"] = Model.Check_treekind_list;
                    //Model.CheckBoxList_dicDiscipline_Model = CheckedBox(Model.Checkdic, Model.CheckBoxList_dicDiscipline_Model);
                    //Model.CheckBoxList_ClassName_Model = CheckedBox(Model.CheckClass, Model.CheckBoxList_ClassName_Model);
                    //ViewData["ClassName"] = Model.CheckBoxList_ClassName_Model;
                    Model.CheckBoxList_IscedLevel1_Model = CheckedBox(Model.CheckThreeKind, Model.CheckBoxList_IscedLevel1_Model);
                    Model.CheckBoxList_IscedLevel2_Model = CheckedBox(Model.Checkdic, Model.CheckBoxList_IscedLevel2_Model);
                    Model.CheckBoxList_IscedLevel3_Model = CheckedBox(Model.CheckClass, Model.CheckBoxList_IscedLevel3_Model);
                    Model.CheckBoxList_IscedLevel4_Model = CheckedBox(Model.CheckClass, Model.CheckBoxList_IscedLevel4_Model);

                    Model.CheckBoxList_Nation_Model = CheckedBox(Model.CheckNation, Model.CheckBoxList_Nation_Model);
                    ViewData["Nation"] = Model.CheckBoxList_Nation_Model;
                    ViewData["CheckBoxNationName"] = "展演活動辦理國別/地區：";
                    break;
                case "Research32-1":
                    Model.CheckBoxList_Filter1_Model = CheckedBox(Model.CheckFilter1, Model.CheckBoxList_Filter1_Model);
                    ViewData["CheckBoxG1"] = Model.CheckBoxList_Filter1_Model;
                    ViewData["CheckBoxG1Title"] = "企業型態：";
                    Model.CheckBoxList_Filter2_Model = CheckedBox(Model.CheckFilter2, Model.CheckBoxList_Filter2_Model);
                    ViewData["CheckBoxG2"] = Model.CheckBoxList_Filter2_Model;
                    ViewData["CheckBoxG2Title"] = "是否符合「研究類28衍生企業」定義之公司：";
                    Model.CheckBoxList_Filter3_Model = CheckedBox(Model.CheckFilter3, Model.CheckBoxList_Filter3_Model);
                    ViewData["CheckBoxG3"] = Model.CheckBoxList_Filter3_Model;
                    ViewData["CheckBoxG3Title"] = "是否曾申請或獲得U-start補助：";
                    Model.CheckBoxList_Filter4_Model = CheckedBox(Model.CheckFilter4, Model.CheckBoxList_Filter4_Model);
                    ViewData["CheckBoxG4"] = Model.CheckBoxList_Filter4_Model;
                    ViewData["CheckBoxG4Title"] = "是否曾獲得政府其他創業計畫補助：";
                    Model.CheckBoxList_Filter5_Model = CheckedBox(Model.CheckFilter5, Model.CheckBoxList_Filter5_Model);
                    ViewData["CheckBoxG5"] = Model.CheckBoxList_Filter5_Model;
                    ViewData["CheckBoxG5Title"] = "公司(行號)成員是否曾接受學校創業課程：";
                    Model.CheckBoxList_Filter6_Model = CheckedBox(Model.CheckFilter6, Model.CheckBoxList_Filter6_Model);
                    ViewData["CheckBoxG6"] = Model.CheckBoxList_Filter6_Model;
                    ViewData["CheckBoxG6Title"] = "是否與學校簽訂產學合作契約：";
                    break;
                #endregion
                #region 校務類CheckBox
                case "SchoolStuff01-1":
                    Model.CheckBoxList_Filter1_Model = CheckedBox(Model.CheckFilter1, Model.CheckBoxList_Filter1_Model);
                    Model.CheckBoxList_Filter2_Model = CheckedBox(Model.CheckFilter2, Model.CheckBoxList_Filter2_Model);
                    ViewData["CheckBoxG1"] = Model.CheckBoxList_Filter1_Model;
                    ViewData["CheckBoxG1Title"] = "建築地點：";
                    ViewData["CheckBoxG2"] = Model.CheckBoxList_Filter2_Model;
                    ViewData["CheckBoxG2Title"] = "校區：";
                    break;
                case "SchoolStuff01-2":
                    Model.CheckBoxList_SEMESTER_Model = CheckedBox(Model.CheckSEMESTER, Model.CheckBoxList_SEMESTER_Model);
                    Model.CheckBoxList_Filter1_Model = CheckedBox(Model.CheckFilter1, Model.CheckBoxList_Filter1_Model);
                    Model.CheckBoxList_Filter2_Model = CheckedBox(Model.CheckFilter2, Model.CheckBoxList_Filter2_Model);
                    Model.CheckBoxList_Filter3_Model = CheckedBox(Model.CheckFilter2, Model.CheckBoxList_Filter3_Model);
                    ViewData["SEMESTER"] = Model.CheckBoxList_SEMESTER_Model;
                    ViewData["CheckBoxG1"] = Model.CheckBoxList_Filter1_Model;
                    ViewData["CheckBoxG1Title"] = "建築地點：";
                    ViewData["CheckBoxG2"] = Model.CheckBoxList_Filter2_Model;
                    ViewData["CheckBoxG2Title"] = "校區：";
                    ViewData["CheckBoxG3"] = Model.CheckBoxList_Filter3_Model;
                    ViewData["CheckBoxG3Title"] = "權屬別：";
                    ViewData["CheckBoxG4"] = Model.CheckBoxList_Filter4_Model;
                    ViewData["CheckBoxG4Title"] = "出租(借)情況：";
                    ViewData["CheckBoxG5"] = Model.CheckBoxList_Filter5_Model;
                    ViewData["CheckBoxG5Title"] = "建築類別：";
                    break;
                case "SchoolStuff02-1":
                    Model.CheckBoxList_Filter1_Model = CheckedBox(Model.CheckFilter1, Model.CheckBoxList_Filter1_Model);
                    Model.CheckBoxList_Filter2_Model = CheckedBox(Model.CheckFilter2, Model.CheckBoxList_Filter2_Model);
                    ViewData["CheckBoxG1"] = Model.CheckBoxList_Filter1_Model;
                    ViewData["CheckBoxG1Title"] = "縣市別：";
                    break;
                case "SchoolStuff03-1":
                    Model.CheckBoxList_Filter1_Model = CheckedBox(Model.CheckFilter1, Model.CheckBoxList_Filter1_Model);
                    Model.CheckBoxList_Filter2_Model = CheckedBox(Model.CheckFilter2, Model.CheckBoxList_Filter2_Model);
                    ViewData["CheckBoxG1"] = Model.CheckBoxList_Filter1_Model;
                    ViewData["CheckBoxG1Title"] = "縣市別：";
                    break;
                case "SchoolStuff03-2":
                    Model.CheckBoxList_Filter1_Model = CheckedBox(Model.CheckFilter1, Model.CheckBoxList_Filter1_Model);
                    Model.CheckBoxList_Filter2_Model = CheckedBox(Model.CheckFilter2, Model.CheckBoxList_Filter2_Model);
                    ViewData["CheckBoxG1"] = Model.CheckBoxList_Filter1_Model;
                    ViewData["CheckBoxG1Title"] = "縣市別：";
                    break;
                case "SchoolStuff04-1":
                    Model.CheckBoxList_Filter1_Model = CheckedBox(Model.CheckFilter1, Model.CheckBoxList_Filter1_Model);                    
                    ViewData["CheckBoxG1"] = Model.CheckBoxList_Filter1_Model;
                    ViewData["CheckBoxG1Title"] = "縣市別：";

                    Model.CheckBoxList_Filter2_Model = CheckedBox(Model.CheckFilter2, Model.CheckBoxList_Filter2_Model);
                    ViewData["CheckBoxG2"] = Model.CheckBoxList_Filter2_Model;
                    ViewData["CheckBoxG2Title"] = "合約是否經法院公證：";
                    break;
                case "SchoolStuff04-2":
                    Model.CheckBoxList_Filter2_Model = CheckedBox(Model.CheckFilter2, Model.CheckBoxList_Filter2_Model);
                    ViewData["CheckBoxG2"] = Model.CheckBoxList_Filter2_Model;
                    ViewData["CheckBoxG2Title"] = "合約是否經法院公證：";
                    break;
                case "SchoolStuff05-1":
                    Model.CheckBoxList_Filter1_Model = CheckedBox(Model.CheckFilter1, Model.CheckBoxList_Filter1_Model);
                    ViewData["CheckBoxG1"] = Model.CheckBoxList_Filter1_Model;
                    ViewData["CheckBoxG1Title"] = "縣市別：";

                    Model.CheckBoxList_Filter2_Model = CheckedBox(Model.CheckFilter2, Model.CheckBoxList_Filter2_Model);
                    ViewData["CheckBoxG2"] = Model.CheckBoxList_Filter2_Model;
                    ViewData["CheckBoxG2Title"] = "學生類別：";
                    break;
                case "SchoolStuff11-1":
                    Model.CheckBoxList_Filter1_Model = CheckedBox(Model.CheckFilter1, Model.CheckBoxList_Filter1_Model);
                    ViewData["CheckBoxG1"] = Model.CheckBoxList_Filter1_Model;
                    ViewData["CheckBoxG1Title"] = "性別：";
                    break;
                case "SchoolStuff11-1-2":
                    Model.CheckBoxList_Filter1_Model = CheckedBox(Model.CheckFilter1, Model.CheckBoxList_Filter1_Model);
                    ViewData["CheckBoxG1"] = Model.CheckBoxList_Filter1_Model;
                    ViewData["CheckBoxG1Title"] = "性別：";
                    break;
                case "SchoolStuff11-2":
                    Model.CheckBoxList_Filter1_Model = CheckedBox(Model.CheckFilter1, Model.CheckBoxList_Filter1_Model);
                    ViewData["CheckBoxG1"] = Model.CheckBoxList_Filter1_Model;
                    ViewData["CheckBoxG1Title"] = "性別：";
                    Model.CheckBoxList_Filter2_Model = CheckedBox(Model.CheckFilter2, Model.CheckBoxList_Filter2_Model);
                    ViewData["CheckBoxG2"] = Model.CheckBoxList_Filter2_Model;
                    ViewData["CheckBoxG2Title"] = "助學措施類別：";
                    break;
                case "SchoolStuffEngCourse01-1":
                    //Model.CheckBoxList_ThreeKind_Model = CheckedBox(Model.CheckThreeKind, Model.CheckBoxList_ThreeKind_Model);
                    //ViewData["treekind_list"] = Model.Check_treekind_list;
                    //Model.CheckBoxList_dicDiscipline_Model = CheckedBox(Model.Checkdic, Model.CheckBoxList_dicDiscipline_Model);
                    //Model.CheckBoxList_ClassName_Model = CheckedBox(Model.CheckClass, Model.CheckBoxList_ClassName_Model);
                    //ViewData["Dic"] = Model.CheckBoxList_dicDiscipline_Model;
                    //ViewData["ClassName"] = Model.CheckBoxList_ClassName_Model;
                    Model.CheckBoxList_DEP_DET_ID_Model = CheckedBox(Model.CheckDEP_DET_ID, Model.CheckBoxList_DEP_DET_ID_Model);
                    ViewData["DEP_DET"] = Model.CheckBoxList_DEP_DET_ID_Model;                    
                    break;
                case "SchoolStuffCourseCredits01-1":
                    //Model.CheckBoxList_ThreeKind_Model = CheckedBox(Model.CheckThreeKind, Model.CheckBoxList_ThreeKind_Model);
                    //ViewData["treekind_list"] = Model.Check_treekind_list;
                    //Model.CheckBoxList_dicDiscipline_Model = CheckedBox(Model.Checkdic, Model.CheckBoxList_dicDiscipline_Model);
                    //Model.CheckBoxList_ClassName_Model = CheckedBox(Model.CheckClass, Model.CheckBoxList_ClassName_Model);
                    //ViewData["Dic"] = Model.CheckBoxList_dicDiscipline_Model;
                    //ViewData["ClassName"] = Model.CheckBoxList_ClassName_Model;
                    Model.CheckBoxList_IscedLevel1_Model = CheckedBox(Model.CheckThreeKind, Model.CheckBoxList_IscedLevel1_Model);
                    Model.CheckBoxList_IscedLevel2_Model = CheckedBox(Model.Checkdic, Model.CheckBoxList_IscedLevel2_Model);
                    Model.CheckBoxList_IscedLevel3_Model = CheckedBox(Model.CheckClass, Model.CheckBoxList_IscedLevel3_Model);
                    Model.CheckBoxList_IscedLevel4_Model = CheckedBox(Model.CheckClass, Model.CheckBoxList_IscedLevel4_Model);


                    Model.CheckBoxList_DEP_DET_ID_Model = CheckedBox(Model.CheckDEP_DET_ID, Model.CheckBoxList_DEP_DET_ID_Model);
                    ViewData["DEP_DET"] = Model.CheckBoxList_DEP_DET_ID_Model;
                    break;
                case "SchoolStuffGraduateCreditStructure01-1":
                    //Model.CheckBoxList_ThreeKind_Model = CheckedBox(Model.CheckThreeKind, Model.CheckBoxList_ThreeKind_Model);
                    //ViewData["treekind_list"] = Model.Check_treekind_list;
                    //Model.CheckBoxList_dicDiscipline_Model = CheckedBox(Model.Checkdic, Model.CheckBoxList_dicDiscipline_Model);
                    //Model.CheckBoxList_ClassName_Model = CheckedBox(Model.CheckClass, Model.CheckBoxList_ClassName_Model);
                    //ViewData["Dic"] = Model.CheckBoxList_dicDiscipline_Model;
                    //ViewData["ClassName"] = Model.CheckBoxList_ClassName_Model;
                    Model.CheckBoxList_IscedLevel1_Model = CheckedBox(Model.CheckThreeKind, Model.CheckBoxList_IscedLevel1_Model);
                    Model.CheckBoxList_IscedLevel2_Model = CheckedBox(Model.Checkdic, Model.CheckBoxList_IscedLevel2_Model);
                    Model.CheckBoxList_IscedLevel3_Model = CheckedBox(Model.CheckClass, Model.CheckBoxList_IscedLevel3_Model);
                    Model.CheckBoxList_IscedLevel4_Model = CheckedBox(Model.CheckClass, Model.CheckBoxList_IscedLevel4_Model);


                    Model.CheckBoxList_DEP_DET_ID_Model = CheckedBox(Model.CheckDEP_DET_ID, Model.CheckBoxList_DEP_DET_ID_Model);
                    ViewData["DEP_DET"] = Model.CheckBoxList_DEP_DET_ID_Model;
                    break;
                case "SchoolStuffAssistantFund01-1":
                    Model.CheckBoxList_Filter1_Model = CheckedBox(Model.CheckFilter1, Model.CheckBoxList_Filter1_Model);
                    ViewData["CheckBoxG1"] = Model.CheckBoxList_Filter1_Model;
                    ViewData["CheckBoxG1Title"] = "兼任助理類別：";                    
                    break;
                case "SchoolStuffStipendImplementationEffect01-1":
                    Model.CheckBoxList_Filter1_Model = CheckedBox(Model.CheckFilter1, Model.CheckBoxList_Filter1_Model);
                    ViewData["CheckBoxG1"] = Model.CheckBoxList_Filter1_Model;
                    ViewData["CheckBoxG1Title"] = "助學金類別：";
                    Model.CheckBoxList_Filter2_Model = CheckedBox(Model.CheckFilter2, Model.CheckBoxList_Filter2_Model);
                    ViewData["CheckBoxG2"] = Model.CheckBoxList_Filter2_Model;
                    ViewData["CheckBoxG2Title"] = "助學方式：";
                    break;
                case "SchoolStuffAvgMonthlyExpensesOfAssistant01-1":
                    Model.CheckBoxList_Filter1_Model = CheckedBox(Model.CheckFilter1, Model.CheckBoxList_Filter1_Model);
                    ViewData["CheckBoxG1"] = Model.CheckBoxList_Filter1_Model;
                    ViewData["CheckBoxG1Title"] = "月數：";
                    
                    break;
                #endregion
                #region 財務類CheckBox
                //case "Finance01":
                //    Model.CheckBoxList_Filter1_Model = CheckedBox(Model.CheckFilter1, Model.CheckBoxList_Filter1_Model);
                //    ViewData["CheckBoxG1"] = Model.CheckBoxList_Filter1_Model;
                //    ViewData["CheckBoxG1Title"] = "預、決算：";
                //    break;
                //case "Finance02-1":
                //    Model.CheckBoxList_Filter1_Model = CheckedBox(Model.CheckFilter1, Model.CheckBoxList_Filter1_Model);
                //    ViewData["CheckBoxG1"] = Model.CheckBoxList_Filter1_Model;
                //    ViewData["CheckBoxG1Title"] = "預、決算：";
                //    break;
                //case "Finance02-2":
                //    Model.CheckBoxList_Filter1_Model = CheckedBox(Model.CheckFilter1, Model.CheckBoxList_Filter1_Model);
                //    ViewData["CheckBoxG1"] = Model.CheckBoxList_Filter1_Model;
                //    ViewData["CheckBoxG1Title"] = "預、決算：";
                //    break;
                //case "Finance03-1":
                //    Model.CheckBoxList_Filter1_Model = CheckedBox(Model.CheckFilter1, Model.CheckBoxList_Filter1_Model);
                //    ViewData["CheckBoxG1"] = Model.CheckBoxList_Filter1_Model;
                //    ViewData["CheckBoxG1Title"] = "預、決算：";
                //    break;
                //case "Finance03-2":
                //    Model.CheckBoxList_Filter1_Model = CheckedBox(Model.CheckFilter1, Model.CheckBoxList_Filter1_Model);
                //    ViewData["CheckBoxG1"] = Model.CheckBoxList_Filter1_Model;
                //    ViewData["CheckBoxG1Title"] = "預、決算：";
                //    break;
                //case "Finance04":
                //    Model.CheckBoxList_Filter1_Model = CheckedBox(Model.CheckFilter1, Model.CheckBoxList_Filter1_Model);
                //    ViewData["CheckBoxG1"] = Model.CheckBoxList_Filter1_Model;
                //    ViewData["CheckBoxG1Title"] = "預、決算：";
                //    break;
                #endregion
                #region 綜合類CheckBox
                case "Composite01-1":
                    Model.CheckBoxList_DEP_DET_ID_Model = CheckedBox(Model.CheckDEP_DET_ID, Model.CheckBoxList_DEP_DET_ID_Model);
                    ViewData["DEP_DET"] = Model.CheckBoxList_DEP_DET_ID_Model;
                    break;
                case "Composite03-1":
                    Model.CheckBoxList_DEP_DET_ID_Model = CheckedBox(Model.CheckDEP_DET_ID, Model.CheckBoxList_DEP_DET_ID_Model);
                    ViewData["DEP_DET"] = Model.CheckBoxList_DEP_DET_ID_Model;
                    break;
                case "Composite04-1":
                    Model.CheckBoxList_DEP_DET_ID_Model = CheckedBox(Model.CheckDEP_DET_ID, Model.CheckBoxList_DEP_DET_ID_Model);
                    ViewData["DEP_DET"] = Model.CheckBoxList_DEP_DET_ID_Model;
                    break;
                #endregion
            }
        }

        public ActionResult SchoolStuffIndex(string tableEngName)
        {
            IP_Web.Models.BrowseViewModels Model = new BrowseViewModels();
            CreateTempData(tableEngName, Model);
            return View(Model);
        }

        public string CheckStringEmpty(string obj)
        {
            if (string.IsNullOrEmpty(obj))
                return "0";
            else
                return obj;
        }
        //計算總數
        private void MathTotal(BrowseViewModels Model)
        {
            switch (Model.TableEngName)
            {
                case "CountDepartment":
                    Model.SumResult = Model.Form.CreateSumResult();
                    break;
                #region 學生類計算總數
                case "Student01-1":
                    Model.SumResult = Model.Form.CreateSumResult();
                    break;
                case "Student01-1-2":
                    Model.SumResult = Model.Form.CreateSumResult();
                    break;
                case "Student01-1-3":
                    Model.SumResult = Model.Form.CreateSumResult();
                    break;
                case "Student01-2":
                    Model.SumResult = Model.Form.CreateSumResult();
                    break;
                case "Student02-1":
                    Model.SumResult = Model.Form.CreateSumResult();
                    break;
                case "Student02-2":
                    Model.SumResult = Model.Form.CreateSumResult();
                    break;
                case "Student03-1":
                    Model.SumResult = Model.Form.CreateSumResult();
                    break;
                case "Student03-2":
                    Model.SumResult = Model.Form.CreateSumResult();
                    break;
                case "Student04-1":
                    Model.SumResult = Model.Form.CreateSumResult();
                    break;
                case "Student04-2":
                    Model.SumResult = Model.Form.CreateSumResult();
                    break;
                case "Student05-1":
                    Model.SumResult = Model.Form.CreateSumResult();
                    break;
                case "Student05-2":
                    Model.SumResult = Model.Form.CreateSumResult();
                    break;
                case "Student06-1":
                    Model.SumResult = Model.Form.CreateSumResult();
                    break;
                case "Student06-1-1":
                    Model.SumResult = Model.Form.CreateSumResult();
                    break;
                case "Student06-2":
                    Model.SumResult = Model.Form.CreateSumResult();
                    break;
                case "Student07-1":
                    Model.SumResult = Model.Form.CreateSumResult();
                    break;
                case "Student07-1-1":
                    Model.SumResult = Model.Form.CreateSumResult();
                    break;
                case "Student07-2":
                    Model.SumResult = Model.Form.CreateSumResult();
                    break;
                case "Student08-1":
                    Model.SumResult = Model.Form.CreateSumResult();
                    break;
                case "Student08-1-1":
                    Model.SumResult = Model.Form.CreateSumResult();
                    break;
                case "Student08-2":
                    Model.SumResult = Model.Form.CreateSumResult();
                    break;
                case "Student09-1":
                    Model.SumResult = Model.Form.CreateSumResult();
                    break;
                case "Student09-1-1":
                    Model.SumResult = Model.Form.CreateSumResult();
                    break;
                case "Student09-2":
                    Model.SumResult = Model.Form.CreateSumResult();
                    break;
                case "Student10-1":
                    Model.SumResult = Model.Form.CreateSumResult();
                    break;
                case "Student10-2":
                    Model.SumResult = Model.Form.CreateSumResult();
                    break;
                case "Student11-1":
                    Model.SumResult = Model.Form.CreateSumResult();
                    break;
                case "Student11-2":
                    Model.SumResult = Model.Form.CreateSumResult();
                    break;
                case "Student12-1":
                    Model.SumResult = Model.Form.CreateSumResult();
                    break;
                case "Student12-2":
                    Model.SumResult = Model.Form.CreateSumResult();
                    break;
                case "Student13-1":
                    Model.SumResult = Model.Form.CreateSumResult();
                    break;
                case "Student13-2":
                    Model.SumResult = Model.Form.CreateSumResult();
                    break;
                //case "Student13-3":
                //    Model.SumResult = Model.Form.CreateSumResult();
                //    break;
                case "Student14-1":
                    Model.SumResult = Model.Form.CreateSumResult();
                    break;
                case "Student14-2":
                    Model.SumResult = Model.Form.CreateSumResult();
                    break;
                case "Student15-1":
                    Model.SumResult = Model.Form.CreateSumResult();
                    break;
                case "Student15-2":
                    Model.SumResult = Model.Form.CreateSumResult();
                    break;
                case "Student16-1":
                    Model.SumResult = Model.Form.CreateSumResult();
                    break;
                case "Student16-2":
                    Model.SumResult = Model.Form.CreateSumResult();
                    break;
                case "Student17-0-1":
                    Model.SumResult = Model.Form.CreateSumResult();
                    break;
                case "Student17-0-2":
                    Model.SumResult = Model.Form.CreateSumResult();
                    break;
                case "Student17-1":
                    Model.SumResult = Model.Form.CreateSumResult();
                    break;
                case "Student17-2":
                    Model.SumResult = Model.Form.CreateSumResult();
                    break;
                case "Student18-1":
                    Model.SumResult = Model.Form.CreateSumResult();
                    break;
                case "Student18-2":
                    Model.SumResult = Model.Form.CreateSumResult();
                    break;
                case "StudentContest01-2":
                    Model.SumResult = Model.Form.CreateSumResult();
                    break;
                case "Student19-1":
                    Model.SumResult = Model.Form.CreateSumResult();
                    break;
                case "Student19-2-1":
                    Model.SumResult = Model.Form.CreateSumResult();
                    break;
                case "Student19-2-2":
                    Model.SumResult = Model.Form.CreateSumResult();
                    break;
                case "Student19-2-3":
                    Model.SumResult = Model.Form.CreateSumResult();
                    break;
                //case "Student19-2-2":
                //    ViewData["F_MaleTotal"] = CheckStringEmpty(String.Format("{0:#,##0.#####}", Model.FilterDataTable.Compute("SUM(D_8_COUNT)", "")));
                //    ViewData["F_FemaleTotal"] = CheckStringEmpty(String.Format("{0:#,##0.#####}", Model.FilterDataTable.Compute("SUM(D_9_COUNT)", "")));
                //    ViewData["F_Total"] = CheckStringEmpty(String.Format("{0:#,##0.#####}", Model.FilterDataTable.Compute("SUM(D_10_COUNT)", "")));
                //    break;
                case "Student20-1":
                    Model.SumResult = Model.Form.CreateSumResult();
                    break;
                case "Student21-0":
                    Model.SumResult = Model.Form.CreateSumResult();
                    break;
                case "Student21-1":
                    Model.SumResult = Model.Form.CreateSumResult();
                    break;
                case "Student22-1-1":
                    Model.SumResult = Model.Form.CreateSumResult();
                    break;
                case "Student22-2-1":
                    Model.SumResult = Model.Form.CreateSumResult();
                    break;
                case "Student48-1-1":
                    Model.SumResult = Model.Form.CreateSumResult();
                    break;
                case "Student48-1-2":
                    Model.SumResult = Model.Form.CreateSumResult();
                    break;
                #endregion
                #region 教師類計算總數
                case "Teacher03-1":
                    Model.SumResult = Model.Form.CreateSumResult();
                    break;
                case "Teacher04-1":
                    Model.SumResult = Model.Form.CreateSumResult();
                    break;
                case "Teacher04-2":
                    Model.SumResult = Model.Form.CreateSumResult();
                    break;
                case "Teacher04-3":
                    Model.SumResult = Model.Form.CreateSumResult();
                    break;
                case "Teacher05-1":
                    Model.SumResult = Model.Form.CreateSumResult();
                    break;
                case "TeacherEng":
                    Model.SumResult = Model.Form.CreateSumResult();
                    break;
                case "TeacherPartUnemploy01-1":
                    Model.SumResult = Model.Form.CreateSumResult();
                    break;
                case "TeacherPartUnemploy01-2":
                    Model.SumResult = Model.Form.CreateSumResult();
                    break;
                case "Teacher06-1":
                    Model.SumResult = Model.Form.CreateSumResult();
                    break;
                case "Teacher06-2":
                    Model.SumResult = Model.Form.CreateSumResult();
                    break;
                case "Teacher08-1":
                    Model.SumResult = Model.Form.CreateSumResult();
                    break;
                case "Teacher10-1":
                    Model.SumResult = Model.Form.CreateSumResult();
                    break;
                case "Teacher10-2":
                    Model.SumResult = Model.Form.CreateSumResult();
                    break;
                case "Teacher11-1":
                    Model.SumResult = Model.Form.CreateSumResult();
                    break;
                case "Teacher11-2":
                    Model.SumResult = Model.Form.CreateSumResult();
                    break;
                case "Teacher18":
                    Model.SumResult = Model.Form.CreateSumResult();
                    break;
                case "Teacher19":
                    Model.SumResult = Model.Form.CreateSumResult();
                    break;
                #endregion                
                #region 校務類計算總數
                //case "SchoolStuff01-1":
                //    ViewData["A_COUNT"] = CheckStringEmpty(String.Format("{0:#,##0.#####}", Model.FilterDataTable.Compute("SUM(D_6_COUNT)", "")));
                //    ViewData["B_COUNT"] = CheckStringEmpty(String.Format("{0:#,##0.#####}", Model.FilterDataTable.Compute("SUM(D_7_COUNT)", "")));
                //    ViewData["C_COUNT"] = CheckStringEmpty(String.Format("{0:#,##0.#####}", Model.FilterDataTable.Compute("SUM(D_8_COUNT)", "")));
                //    ViewData["D_COUNT"] = CheckStringEmpty(String.Format("{0:#,##0.#####}", Model.FilterDataTable.Compute("SUM(D_9_COUNT)", "")));
                //    ViewData["E_COUNT"] = CheckStringEmpty(String.Format("{0:#,##0.#####}", Model.FilterDataTable.Compute("SUM(D_10_COUNT)", "")));
                //    break;
                //case "SchoolStuff01-2":
                //    ViewData["A_COUNT"] = CheckStringEmpty(String.Format("{0:#,##0.#####}", Model.FilterDataTable.Compute("SUM(D_9_COUNT)", "")));
                //    ViewData["B_COUNT"] = CheckStringEmpty(String.Format("{0:#,##0.#####}", Model.FilterDataTable.Compute("SUM(D_10_COUNT)", "")));
                //    ViewData["C_COUNT"] = CheckStringEmpty(String.Format("{0:#,##0.#####}", Model.FilterDataTable.Compute("SUM(D_11_COUNT)", "")));
                //    ViewData["D_COUNT"] = CheckStringEmpty(String.Format("{0:#,##0.#####}", Model.FilterDataTable.Compute("SUM(D_12_COUNT)", "")));
                //    ViewData["E_COUNT"] = CheckStringEmpty(String.Format("{0:#,##0.#####}", Model.FilterDataTable.Compute("SUM(D_13_COUNT)", "")));
                //    break;
                //case "SchoolStuff02-1":
                //    ViewData["A_COUNT"] = CheckStringEmpty(String.Format("{0:#,##0.#####}", Model.FilterDataTable.Compute("SUM(D_5_COUNT)", "")));
                //    ViewData["BCD_COUNT"] = CheckStringEmpty(String.Format("{0:#,##0.#####}", Model.FilterDataTable.Compute("SUM(D_6_COUNT)", "")));
                //    ViewData["FGH_COUNT"] = CheckStringEmpty(String.Format("{0:#,##0.#####}", Model.FilterDataTable.Compute("SUM(D_7_COUNT)", "")));
                //    ViewData["I_COUNT"] = CheckStringEmpty(String.Format("{0:#,##0.#####}", Model.FilterDataTable.Compute("SUM(D_8_COUNT)", "")));
                //    ViewData["FGHI_COUNT"] = CheckStringEmpty(String.Format("{0:#,##0.#####}", Model.FilterDataTable.Compute("SUM(D_9_COUNT)", "")));
                //    ViewData["J_COUNT"] = CheckStringEmpty(String.Format("{0:#,##0.#####}", Model.FilterDataTable.Compute("SUM(D_10_COUNT)", "")));
                //    ViewData["L_COUNT"] = CheckStringEmpty(String.Format("{0:#,##0.#####}", Model.FilterDataTable.Compute("SUM(D_11_COUNT)", "")));
                //    break;
                //case "SchoolStuff02-2":
                //    ViewData["A_COUNT"] = CheckStringEmpty(String.Format("{0:#,##0.#####}", Model.FilterDataTable.Compute("SUM(D_5_COUNT)", "")));
                //    ViewData["B_COUNT"] = CheckStringEmpty(String.Format("{0:#,##0.#####}", Model.FilterDataTable.Compute("SUM(D_6_COUNT)", "")));
                //    ViewData["C_COUNT"] = CheckStringEmpty(String.Format("{0:#,##0.#####}", Model.FilterDataTable.Compute("SUM(D_7_COUNT)", "")));
                //    ViewData["D_COUNT"] = CheckStringEmpty(String.Format("{0:#,##0.#####}", Model.FilterDataTable.Compute("SUM(D_8_COUNT)", "")));
                //    ViewData["E_COUNT"] = CheckStringEmpty(String.Format("{0:#,##0.#####}", Model.FilterDataTable.Compute("SUM(D_9_COUNT)", "")));
                //    ViewData["F_COUNT"] = CheckStringEmpty(String.Format("{0:#,##0.#####}", Model.FilterDataTable.Compute("SUM(D_10_COUNT)", "")));
                //    ViewData["G_COUNT"] = CheckStringEmpty(String.Format("{0:#,##0.#####}", Model.FilterDataTable.Compute("SUM(D_11_COUNT)", "")));
                //    ViewData["H_COUNT"] = CheckStringEmpty(String.Format("{0:#,##0.#####}", Model.FilterDataTable.Compute("SUM(D_12_COUNT)", "")));
                //    ViewData["FGH_COUNT"] = CheckStringEmpty(String.Format("{0:#,##0.#####}", Model.FilterDataTable.Compute("SUM(D_13_COUNT)", "")));
                //    ViewData["I_COUNT"] = CheckStringEmpty(String.Format("{0:#,##0.#####}", Model.FilterDataTable.Compute("SUM(D_14_COUNT)", "")));
                //    ViewData["J_COUNT"] = CheckStringEmpty(String.Format("{0:#,##0.#####}", Model.FilterDataTable.Compute("SUM(D_15_COUNT)", "")));
                //    ViewData["L_COUNT"] = CheckStringEmpty(String.Format("{0:#,##0.#####}", Model.FilterDataTable.Compute("SUM(D_16_COUNT)", "")));
                //    break;
                //case "SchoolStuff03-1":

                //    break;
                //case "SchoolStuff03-2":                    
                //    break;
                //case "SchoolStuff04-1":
                //    ViewData["A_COUNT"] = CheckStringEmpty(String.Format("{0:#,##0.#####}", Model.FilterDataTable.Compute("SUM(D_6_COUNT)", "")));
                //    ViewData["B_COUNT"] = CheckStringEmpty(String.Format("{0:#,##0.#####}", Model.FilterDataTable.Compute("SUM(D_7_COUNT)", "")));
                //    ViewData["C_COUNT"] = CheckStringEmpty(String.Format("{0:#,##0.#####}", Model.FilterDataTable.Compute("SUM(D_8_COUNT)", "")));
                //    break;
                //case "SchoolStuff04-2":
                //    ViewData["A_COUNT"] = CheckStringEmpty(String.Format("{0:#,##0.#####}", Model.FilterDataTable.Compute("SUM(D_8_COUNT)", "")));
                //    ViewData["B_COUNT"] = CheckStringEmpty(String.Format("{0:#,##0.#####}", Model.FilterDataTable.Compute("SUM(D_9_COUNT)", "")));
                //    ViewData["C_COUNT"] = CheckStringEmpty(String.Format("{0:#,##0.#####}", Model.FilterDataTable.Compute("SUM(D_10_COUNT)", "")));
                //    ViewData["D_COUNT"] = CheckStringEmpty(String.Format("{0:#,##0.#####}", Model.FilterDataTable.Compute("SUM(D_11_COUNT)", "")));
                //    ViewData["E_COUNT"] = CheckStringEmpty(String.Format("{0:#,##0.#####}", Model.FilterDataTable.Compute("SUM(D_12_COUNT)", "")));
                //    ViewData["F_COUNT"] = CheckStringEmpty(String.Format("{0:#,##0.#####}", Model.FilterDataTable.Compute("SUM(D_13_COUNT)", "")));
                //    ViewData["G_COUNT"] = CheckStringEmpty(String.Format("{0:#,##0.#####}", Model.FilterDataTable.Compute("SUM(D_14_COUNT)", "")));
                //    break;
                //case "SchoolStuff05-1":
                //    Model.SumResult = Model.Form.CreateSumResult();                    
                //    break;
                //case "SchoolStuff05-2":
                //    ViewData["A_COUNT"] = CheckStringEmpty(String.Format("{0:#,##0.#####}", Model.FilterDataTable.Compute("SUM(D_5_COUNT)", "")));
                //    ViewData["B_COUNT"] = CheckStringEmpty(String.Format("{0:#,##0.#####}", Model.FilterDataTable.Compute("SUM(D_6_COUNT)", "")));
                //    ViewData["C_COUNT"] = CheckStringEmpty(String.Format("{0:#,##0.#####}", Model.FilterDataTable.Compute("SUM(D_7_COUNT)", "")));
                //    ViewData["D_COUNT"] = CheckStringEmpty(String.Format("{0:#,##0.#####}", Model.FilterDataTable.Compute("SUM(D_8_COUNT)", "")));
                //    ViewData["E_COUNT"] = CheckStringEmpty(String.Format("{0:#,##0.#####}", Model.FilterDataTable.Compute("SUM(D_9_COUNT)", "")));
                //    ViewData["F_COUNT"] = CheckStringEmpty(String.Format("{0:#,##0.#####}", Model.FilterDataTable.Compute("SUM(D_10_COUNT)", "")));
                //    ViewData["G_COUNT"] = CheckStringEmpty(String.Format("{0:#,##0.#####}", Model.FilterDataTable.Compute("SUM(D_11_COUNT)", "")));
                //    ViewData["H_COUNT"] = CheckStringEmpty(String.Format("{0:#,##0.#####}", Model.FilterDataTable.Compute("SUM(D_12_COUNT)", "")));
                //    ViewData["I_COUNT"] = CheckStringEmpty(String.Format("{0:#,##0.#####}", Model.FilterDataTable.Compute("SUM(D_13_COUNT)", "")));
                //    ViewData["J_COUNT"] = CheckStringEmpty(String.Format("{0:#,##0.#####}", Model.FilterDataTable.Compute("SUM(D_14_COUNT)", "")));
                //    ViewData["K_COUNT"] = CheckStringEmpty(String.Format("{0:#,##0.#####}", Model.FilterDataTable.Compute("SUM(D_15_COUNT)", "")));
                //    ViewData["L_COUNT"] = CheckStringEmpty(String.Format("{0:#,##0.#####}", Model.FilterDataTable.Compute("SUM(D_16_COUNT)", "")));
                //    break;
                //case "SchoolStuff06-1":
                //    ViewData["A_COUNT"] = CheckStringEmpty(String.Format("{0:#,##0.#####}", Model.FilterDataTable.Compute("SUM(D_4_COUNT)", "")));
                //    ViewData["B_COUNT"] = CheckStringEmpty(String.Format("{0:#,##0.#####}", Model.FilterDataTable.Compute("SUM(D_5_COUNT)", "")));
                //    ViewData["C_COUNT"] = CheckStringEmpty(String.Format("{0:#,##0.#####}", Model.FilterDataTable.Compute("SUM(D_6_COUNT)", "")));
                //    ViewData["D_COUNT"] = CheckStringEmpty(String.Format("{0:#,##0.#####}", Model.FilterDataTable.Compute("SUM(D_7_COUNT)", "")));
                //    ViewData["E_COUNT"] = CheckStringEmpty(String.Format("{0:#,##0.#####}", Model.FilterDataTable.Compute("SUM(D_8_COUNT)", "")));
                //    ViewData["F_COUNT"] = CheckStringEmpty(String.Format("{0:#,##0.#####}", Model.FilterDataTable.Compute("SUM(D_9_COUNT)", "")));
                //    break;
                //case "SchoolStuff06-2":
                //    ViewData["1_COUNT"] = CheckStringEmpty(String.Format("{0:#,##0.#####}", Model.FilterDataTable.Compute("SUM(D_4_COUNT)", "")));
                //    ViewData["2_COUNT"] = CheckStringEmpty(String.Format("{0:#,##0.#####}", Model.FilterDataTable.Compute("SUM(D_5_COUNT)", "")));
                //    ViewData["3_COUNT"] = CheckStringEmpty(String.Format("{0:#,##0.#####}", Model.FilterDataTable.Compute("SUM(D_6_COUNT)", "")));
                //    ViewData["4_COUNT"] = CheckStringEmpty(String.Format("{0:#,##0.#####}", Model.FilterDataTable.Compute("SUM(D_7_COUNT)", "")));
                //    ViewData["5_COUNT"] = CheckStringEmpty(String.Format("{0:#,##0.#####}", Model.FilterDataTable.Compute("SUM(D_8_COUNT)", "")));
                //    ViewData["6_COUNT"] = CheckStringEmpty(String.Format("{0:#,##0.#####}", Model.FilterDataTable.Compute("SUM(D_9_COUNT)", "")));
                //    ViewData["7_COUNT"] = CheckStringEmpty(String.Format("{0:#,##0.#####}", Model.FilterDataTable.Compute("SUM(D_10_COUNT)", "")));
                //    ViewData["8_COUNT"] = CheckStringEmpty(String.Format("{0:#,##0.#####}", Model.FilterDataTable.Compute("SUM(D_11_COUNT)", "")));
                //    ViewData["9_COUNT"] = CheckStringEmpty(String.Format("{0:#,##0.#####}", Model.FilterDataTable.Compute("SUM(D_12_COUNT)", "")));
                //    ViewData["10_COUNT"] = CheckStringEmpty(String.Format("{0:#,##0.#####}", Model.FilterDataTable.Compute("SUM(D_13_COUNT)", "")));
                //    ViewData["11_COUNT"] = CheckStringEmpty(String.Format("{0:#,##0.#####}", Model.FilterDataTable.Compute("SUM(D_14_COUNT)", "")));
                //    ViewData["12_COUNT"] = CheckStringEmpty(String.Format("{0:#,##0.#####}", Model.FilterDataTable.Compute("SUM(D_15_COUNT)", "")));
                //    ViewData["13_COUNT"] = CheckStringEmpty(String.Format("{0:#,##0.#####}", Model.FilterDataTable.Compute("SUM(D_16_COUNT)", "")));
                //    ViewData["14_COUNT"] = CheckStringEmpty(String.Format("{0:#,##0.#####}", Model.FilterDataTable.Compute("SUM(D_17_COUNT)", "")));
                //    ViewData["15_COUNT"] = CheckStringEmpty(String.Format("{0:#,##0.#####}", Model.FilterDataTable.Compute("SUM(D_18_COUNT)", "")));
                //    ViewData["16_COUNT"] = CheckStringEmpty(String.Format("{0:#,##0.#####}", Model.FilterDataTable.Compute("SUM(D_19_COUNT)", "")));
                //    ViewData["17_COUNT"] = CheckStringEmpty(String.Format("{0:#,##0.#####}", Model.FilterDataTable.Compute("SUM(D_20_COUNT)", "")));
                //    ViewData["18_COUNT"] = CheckStringEmpty(String.Format("{0:#,##0.#####}", Model.FilterDataTable.Compute("SUM(D_21_COUNT)", "")));
                //    ViewData["19_COUNT"] = CheckStringEmpty(String.Format("{0:#,##0.#####}", Model.FilterDataTable.Compute("SUM(D_22_COUNT)", "")));
                //    ViewData["20_COUNT"] = CheckStringEmpty(String.Format("{0:#,##0.#####}", Model.FilterDataTable.Compute("SUM(D_23_COUNT)", "")));
                //    ViewData["21_COUNT"] = CheckStringEmpty(String.Format("{0:#,##0.#####}", Model.FilterDataTable.Compute("SUM(D_24_COUNT)", "")));
                //    ViewData["22_COUNT"] = CheckStringEmpty(String.Format("{0:#,##0.#####}", Model.FilterDataTable.Compute("SUM(D_25_COUNT)", "")));
                //    ViewData["23_COUNT"] = CheckStringEmpty(String.Format("{0:#,##0.#####}", Model.FilterDataTable.Compute("SUM(D_26_COUNT)", "")));
                //    ViewData["24_COUNT"] = CheckStringEmpty(String.Format("{0:#,##0.#####}", Model.FilterDataTable.Compute("SUM(D_27_COUNT)", "")));
                //    ViewData["25_COUNT"] = CheckStringEmpty(String.Format("{0:#,##0.#####}", Model.FilterDataTable.Compute("SUM(D_28_COUNT)", "")));
                //    ViewData["26_COUNT"] = CheckStringEmpty(String.Format("{0:#,##0.#####}", Model.FilterDataTable.Compute("SUM(D_29_COUNT)", "")));
                //    ViewData["27_COUNT"] = CheckStringEmpty(String.Format("{0:#,##0.#####}", Model.FilterDataTable.Compute("SUM(D_30_COUNT)", "")));
                //    break;
                //case "SchoolStuff07-1":
                //    ViewData["1_COUNT"] = CheckStringEmpty(String.Format("{0:#,##0.#####}", Model.FilterDataTable.Compute("SUM(D_4_COUNT)", "")));
                //    ViewData["2_COUNT"] = CheckStringEmpty(String.Format("{0:#,##0.#####}", Model.FilterDataTable.Compute("SUM(D_5_COUNT)", "")));
                //    ViewData["3_COUNT"] = CheckStringEmpty(String.Format("{0:#,##0.#####}", Model.FilterDataTable.Compute("SUM(D_6_COUNT)", "")));
                //    ViewData["4_COUNT"] = CheckStringEmpty(String.Format("{0:#,##0.#####}", Model.FilterDataTable.Compute("SUM(D_7_COUNT)", "")));
                //    ViewData["5_COUNT"] = CheckStringEmpty(String.Format("{0:#,##0.#####}", Model.FilterDataTable.Compute("SUM(D_8_COUNT)", "")));
                //    ViewData["6_COUNT"] = CheckStringEmpty(String.Format("{0:#,##0.#####}", Model.FilterDataTable.Compute("SUM(D_9_COUNT)", "")));
                //    ViewData["7_COUNT"] = CheckStringEmpty(String.Format("{0:#,##0.#####}", Model.FilterDataTable.Compute("SUM(D_10_COUNT)", "")));
                //    ViewData["8_COUNT"] = CheckStringEmpty(String.Format("{0:#,##0.#####}", Model.FilterDataTable.Compute("SUM(D_11_COUNT)", "")));                    
                //    break;
                //case "SchoolStuff08-1":                    
                //    break;
                //case "SchoolStuff11-1":
                //    ViewData["1_COUNT"] = CheckStringEmpty(String.Format("{0:#,##0.#####}", Model.FilterDataTable.Compute("SUM(D_5_COUNT)", "")));
                //    ViewData["2_COUNT"] = CheckStringEmpty(String.Format("{0:#,##0.#####}", Model.FilterDataTable.Compute("SUM(D_6_COUNT)", "")));
                //    ViewData["3_COUNT"] = CheckStringEmpty(String.Format("{0:#,##0.#####}", Model.FilterDataTable.Compute("SUM(D_7_COUNT)", "")));
                //    ViewData["4_COUNT"] = CheckStringEmpty(String.Format("{0:#,##0.#####}", Model.FilterDataTable.Compute("SUM(D_8_COUNT)", "")));
                //    break;
                //case "SchoolStuff11-2":
                //    ViewData["1_COUNT"] = CheckStringEmpty(String.Format("{0:#,##0.#####}", Model.FilterDataTable.Compute("SUM(D_6_COUNT)", "")));
                //    ViewData["2_COUNT"] = CheckStringEmpty(String.Format("{0:#,##0.#####}", Model.FilterDataTable.Compute("SUM(D_7_COUNT)", "")));
                //    ViewData["3_COUNT"] = CheckStringEmpty(String.Format("{0:#,##0.#####}", Model.FilterDataTable.Compute("SUM(D_8_COUNT)", "")));
                //    ViewData["4_COUNT"] = CheckStringEmpty(String.Format("{0:#,##0.#####}", Model.FilterDataTable.Compute("SUM(D_9_COUNT)", "")));                    
                //    break;
                //case "SchoolStuff12-1":
                //    ViewData["1_COUNT"] = CheckStringEmpty(String.Format("{0:#,##0.#####}", Model.FilterDataTable.Compute("SUM(D_4_COUNT)", "")));
                //    ViewData["2_COUNT"] = CheckStringEmpty(String.Format("{0:#,##0.#####}", Model.FilterDataTable.Compute("SUM(D_5_COUNT)", "")));
                //    ViewData["3_COUNT"] = CheckStringEmpty(String.Format("{0:#,##0.#####}", Model.FilterDataTable.Compute("SUM(D_6_COUNT)", "")));
                //    ViewData["4_COUNT"] = CheckStringEmpty(String.Format("{0:#,##0.#####}", Model.FilterDataTable.Compute("SUM(D_7_COUNT)", "")));
                //    ViewData["5_COUNT"] = CheckStringEmpty(String.Format("{0:#,##0.#####}", Model.FilterDataTable.Compute("SUM(D_8_COUNT)", "")));
                //    break;
                #endregion
                #region 財務類計算總數
                //case "Finance20":
                //    ViewData["1_COUNT"] = CheckStringEmpty(String.Format("{0:#,##0.#####}", Model.FilterDataTable.Compute("SUM(D_4_COUNT)", "")));
                //    ViewData["2_COUNT"] = CheckStringEmpty(String.Format("{0:#,##0.#####}", Model.FilterDataTable.Compute("SUM(D_5_COUNT)", "")));
                //    ViewData["3_COUNT"] = CheckStringEmpty(String.Format("{0:#,##0.#####}", Model.FilterDataTable.Compute("SUM(D_6_COUNT)", "")));
                //    ViewData["4_COUNT"] = CheckStringEmpty(String.Format("{0:#,##0.#####}", Model.FilterDataTable.Compute("SUM(D_7_COUNT)", "")));
                //    ViewData["5_COUNT"] = CheckStringEmpty(String.Format("{0:#,##0.#####}", Model.FilterDataTable.Compute("SUM(D_8_COUNT)", "")));
                //    ViewData["6_COUNT"] = CheckStringEmpty(String.Format("{0:#,##0.#####}", Model.FilterDataTable.Compute("SUM(D_9_COUNT)", "")));
                //    ViewData["7_COUNT"] = CheckStringEmpty(String.Format("{0:#,##0.#####}", Model.FilterDataTable.Compute("SUM(D_10_COUNT)", "")));
                //    ViewData["8_COUNT"] = CheckStringEmpty(String.Format("{0:#,##0.#####}", Model.FilterDataTable.Compute("SUM(D_11_COUNT)", "")));
                //    ViewData["9_COUNT"] = CheckStringEmpty(String.Format("{0:#,##0.#####}", Model.FilterDataTable.Compute("SUM(D_12_COUNT)", "")));
                //    ViewData["10_COUNT"] = CheckStringEmpty(String.Format("{0:#,##0.#####}", Model.FilterDataTable.Compute("SUM(D_13_COUNT)", "")));
                //    ViewData["11_COUNT"] = CheckStringEmpty(String.Format("{0:#,##0.#####}", Model.FilterDataTable.Compute("SUM(D_14_COUNT)", "")));
                //    ViewData["12_COUNT"] = CheckStringEmpty(String.Format("{0:#,##0.#####}", Model.FilterDataTable.Compute("SUM(D_15_COUNT)", "")));
                //    ViewData["13_COUNT"] = CheckStringEmpty(String.Format("{0:#,##0.#####}", Model.FilterDataTable.Compute("SUM(D_16_COUNT)", "")));
                //    ViewData["14_COUNT"] = CheckStringEmpty(String.Format("{0:#,##0.#####}", Model.FilterDataTable.Compute("SUM(D_17_COUNT)", "")));
                //    ViewData["15_COUNT"] = CheckStringEmpty(String.Format("{0:#,##0.#####}", Model.FilterDataTable.Compute("SUM(D_18_COUNT)", "")));
                //    ViewData["16_COUNT"] = CheckStringEmpty(String.Format("{0:#,##0.#####}", Model.FilterDataTable.Compute("SUM(D_19_COUNT)", "")));
                //    ViewData["17_COUNT"] = CheckStringEmpty(String.Format("{0:#,##0.#####}", Model.FilterDataTable.Compute("SUM(D_20_COUNT)", "")));
                //    ViewData["18_COUNT"] = CheckStringEmpty(String.Format("{0:#,##0.#####}", Model.FilterDataTable.Compute("SUM(D_21_COUNT)", "")));
                //    ViewData["19_COUNT"] = CheckStringEmpty(String.Format("{0:#,##0.#####}", Model.FilterDataTable.Compute("SUM(D_22_COUNT)", "")));
                //    ViewData["20_COUNT"] = CheckStringEmpty(String.Format("{0:#,##0.#####}", Model.FilterDataTable.Compute("SUM(D_23_COUNT)", "")));
                //    ViewData["21_COUNT"] = CheckStringEmpty(String.Format("{0:#,##0.#####}", Model.FilterDataTable.Compute("SUM(D_24_COUNT)", "")));
                //    ViewData["22_COUNT"] = CheckStringEmpty(String.Format("{0:#,##0.#####}", Model.FilterDataTable.Compute("SUM(D_25_COUNT)", "")));
                //    ViewData["23_COUNT"] = CheckStringEmpty(String.Format("{0:#,##0.#####}", Model.FilterDataTable.Compute("SUM(D_26_COUNT)", "")));
                //    ViewData["24_COUNT"] = CheckStringEmpty(String.Format("{0:#,##0.#####}", Model.FilterDataTable.Compute("SUM(D_27_COUNT)", "")));
                //    ViewData["25_COUNT"] = CheckStringEmpty(String.Format("{0:#,##0.#####}", Model.FilterDataTable.Compute("SUM(D_28_COUNT)", "")));
                //    ViewData["26_COUNT"] = CheckStringEmpty(String.Format("{0:#,##0.#####}", Model.FilterDataTable.Compute("SUM(D_29_COUNT)", "")));
                //    ViewData["27_COUNT"] = CheckStringEmpty(String.Format("{0:#,##0.#####}", Model.FilterDataTable.Compute("SUM(D_30_COUNT)", "")));
                //    ViewData["28_COUNT"] = CheckStringEmpty(String.Format("{0:#,##0.#####}", Model.FilterDataTable.Compute("SUM(D_31_COUNT)", "")));
                //    ViewData["29_COUNT"] = CheckStringEmpty(String.Format("{0:#,##0.#####}", Model.FilterDataTable.Compute("SUM(D_32_COUNT)", "")));
                //    ViewData["30_COUNT"] = CheckStringEmpty(String.Format("{0:#,##0.#####}", Model.FilterDataTable.Compute("SUM(D_33_COUNT)", "")));
                //    ViewData["31_COUNT"] = CheckStringEmpty(String.Format("{0:#,##0.#####}", Model.FilterDataTable.Compute("SUM(D_34_COUNT)", "")));
                //    ViewData["32_COUNT"] = CheckStringEmpty(String.Format("{0:#,##0.#####}", Model.FilterDataTable.Compute("SUM(D_35_COUNT)", "")));
                //    ViewData["33_COUNT"] = CheckStringEmpty(String.Format("{0:#,##0.#####}", Model.FilterDataTable.Compute("SUM(D_36_COUNT)", "")));
                //    ViewData["34_COUNT"] = CheckStringEmpty(String.Format("{0:#,##0.#####}", Model.FilterDataTable.Compute("SUM(D_37_COUNT)", "")));
                //    ViewData["35_COUNT"] = CheckStringEmpty(String.Format("{0:#,##0.#####}", Model.FilterDataTable.Compute("SUM(D_38_COUNT)", "")));
                //    ViewData["36_COUNT"] = CheckStringEmpty(String.Format("{0:#,##0.#####}", Model.FilterDataTable.Compute("SUM(D_39_COUNT)", "")));
                //    ViewData["37_COUNT"] = CheckStringEmpty(String.Format("{0:#,##0.#####}", Model.FilterDataTable.Compute("SUM(D_40_COUNT)", "")));
                //    ViewData["38_COUNT"] = CheckStringEmpty(String.Format("{0:#,##0.#####}", Model.FilterDataTable.Compute("SUM(D_41_COUNT)", "")));
                //    break;
                #endregion
            }
        }
        //分頁        
        public ActionResult StaticPager(string tableEngName, int page, string sortField, string sortDirection, string gridAction, string pageSize)
        {
            BrowseViewModels Model = new BrowseViewModels();

            if (TempData[tableEngName] != null)
                Model = TempData[tableEngName] as BrowseViewModels;

            //CreateTempData(tableEngName, Model);

            int TotalCount;
            if (!string.IsNullOrEmpty(pageSize))
            {
                if (!int.TryParse(pageSize, out TotalCount))
                    TotalCount = Model.TotalResult.Count();
                OrgPageSize = TotalCount;
            }
            if (gridAction == "PageSizeChanged")
                page = 1;

            //設定分頁            
            //SetPaging(ref Model, page, OrgPageSize);
            SetFormPaging(ref Model, page, OrgPageSize);
            //IPPager customIPPager = new IPPager { PageIndex = page, PageSize = OrgPageSize, ItemTotalCount = Model.TotalResult.Count() };
            IPPager customPager = new IPPager { PageIndex = page, PageSize = OrgPageSize, ItemTotalCount = Model.Form.FilterDataTable.Rows.Count };            
            ViewData["customPager"] = customPager;
            ViewData["page"] = page;
            ViewData["pageSize"] = OrgPageSize;
            if (!String.IsNullOrEmpty(sortField))
                Model.TotalResult = AddQuerySorting(Model.TotalResult, sortField, sortDirection);
            UpdateSorterViewData(sortField, sortDirection);


            TempData[tableEngName] = Model;

            return PartialView("Static_Table", Model);                        
        }

        private void SelectStaticSQL(BrowseViewModels Model, string tableEngName)
        {
            string strSql = string.Empty;            
            

            //只有從目錄點匯出時，tableEngName才不為空
            if (!string.IsNullOrEmpty(tableEngName))
            {
                Model.TableEngName = tableEngName;
            }


            Stopwatch sw1 = new Stopwatch();
            sw1.Reset();
            sw1.Start();

            switch (Model.TableEngName)
            {
                case "CountDepartment":
                    大專校院科系所數統計表 大專校院科系所數統計表 = new 大專校院科系所數統計表(FormType.Sum);
                    strSql = 大專校院科系所數統計表.SelectSql();
                    Model.Form = 大專校院科系所數統計表;
                    break;
                #region 學生類SQL
                case "Student01-1":
                    Student1 Student01_1 = new Student1(FormType.Sum);
                    strSql = Student01_1.SelectSql();
                    Model.Form = Student01_1;
                    break;
                case "Student01-1-2":
                    Student1_1_2 Student01_1_2 = new Student1_1_2(FormType.Sum);
                    strSql = Student01_1_2.SelectSql();
                    Model.Form = Student01_1_2;
                    break;
                case "Student01-1-3":
                    Student1_1_3 Student01_1_3 = new Student1_1_3(FormType.Sum);
                    strSql = Student01_1_3.SelectSql();
                    Model.Form = Student01_1_3;
                    break;
                case "Student01-1-4":
                    Student1_1_4 Student1_1_4 = new Student1_1_4(FormType.Sum);
                    strSql = Student1_1_4.SelectSql();
                    Model.Form = Student1_1_4;
                    break;
                case "Student01-2":
                    Student1 Student01_2 = new Student1(FormType.Detail);
                    strSql = Student01_2.SelectSql();
                    Model.Form = Student01_2;
                    break;
                case "Student02-1":
                    Student2 Student02_1 = new Student2(FormType.Sum);
                    strSql = Student02_1.SelectSql();
                    Model.Form = Student02_1;
                    break;
                case "Student02-2":
                    Student2 Student02_2 = new Student2(FormType.Detail);
                    strSql = Student02_2.SelectSql();
                    Model.Form = Student02_2;
                    break;
                case "Student03-1":
                    Student3 Student03_1 = new Student3(FormType.Sum);
                    strSql = Student03_1.SelectSql();
                    Model.Form = Student03_1;
                    break;
                case "Student03-2":
                    Student3 Student03_2 = new Student3(FormType.Detail);
                    strSql = Student03_2.SelectSql();
                    Model.Form = Student03_2;
                    break;
                case "Student04-1":
                    Student4 Student04_1 = new Student4(FormType.Sum);
                    strSql = Student04_1.SelectSql();
                    Model.Form = Student04_1;
                    break;
                case "Student04-2":
                    Student4 Student04_2 = new Student4(FormType.Detail);
                    strSql = Student04_2.SelectSql();
                    Model.Form = Student04_2;
                    break;
                case "Student05-1":
                    Student5 Student05_1 = new Student5(FormType.Sum);
                    strSql = Student05_1.SelectSql();
                    Model.Form = Student05_1;
                    break;
                case "Student05-2":
                    Student5 Student05_2 = new Student5(FormType.Detail);
                    strSql = Student05_2.SelectSql();
                    Model.Form = Student05_2;
                    break;
                case "Student06-1":
                    Student6 Student06_1 = new Student6(FormType.Sum);
                    strSql = Student06_1.SelectSql();
                    Model.Form = Student06_1;
                    break;
                case "Student06-1-1":
                    外國學生人數統計表_以洲別國別統計 外國學生人數統計表_以洲別國別統計 = new 外國學生人數統計表_以洲別國別統計(FormType.Sum);
                    strSql = 外國學生人數統計表_以洲別國別統計.SelectSql();
                    Model.Form = 外國學生人數統計表_以洲別國別統計;
                    break;
                case "Student06-2":
                    Student6 Student06_2 = new Student6(FormType.Detail);
                    strSql = Student06_2.SelectSql();
                    Model.Form = Student06_2;
                    break;
                case "Student07-1":
                    Student7 Student07_1 = new Student7(FormType.Sum);
                    strSql = Student07_1.SelectSql();
                    Model.Form = Student07_1;
                    break;
                case "Student07-1-1":
                    雙聯學制學生人數統計表_以洲別國別統計 雙聯學制學生人數統計表_以洲別國別統計 = new 雙聯學制學生人數統計表_以洲別國別統計(FormType.Sum);
                    strSql = 雙聯學制學生人數統計表_以洲別國別統計.SelectSql();
                    Model.Form = 雙聯學制學生人數統計表_以洲別國別統計;
                    break;
                case "Student07-2":
                    Student7 Student07_2 = new Student7(FormType.Detail);
                    strSql = Student07_2.SelectSql();
                    Model.Form = Student07_2;
                    break;
                case "Student08-1":
                    Student8 Student08_1 = new Student8(FormType.Sum);
                    strSql = Student08_1.SelectSql();
                    Model.Form = Student08_1;
                    break;
                case "Student08-1-1":
                    外國境外學生非學位生進修交流統計表_以洲別國別統計 外國境外學生非學位生進修交流統計表_以洲別國別統計 = new 外國境外學生非學位生進修交流統計表_以洲別國別統計(FormType.Sum);
                    strSql = 外國境外學生非學位生進修交流統計表_以洲別國別統計.SelectSql();
                    Model.Form = 外國境外學生非學位生進修交流統計表_以洲別國別統計;
                    break;
                case "Student08-2":
                    Student8 Student08_2 = new Student8(FormType.Detail);
                    strSql = Student08_2.SelectSql();
                    Model.Form = Student08_2;
                    break;
                case "Student09-1":
                    Student9 Student09_1 = new Student9(FormType.Sum);
                    strSql = Student09_1.SelectSql();
                    Model.Form = Student09_1;
                    break;
                case "Student09-1-1":
                    本國學生出國進修交流統計表_以洲別國別統計 本國學生出國進修交流統計表_以洲別國別統計 = new 本國學生出國進修交流統計表_以洲別國別統計(FormType.Sum);
                    strSql = 本國學生出國進修交流統計表_以洲別國別統計.SelectSql();
                    Model.Form = 本國學生出國進修交流統計表_以洲別國別統計;
                    break;
                case "Student09-2":
                    Student9 Student09_2 = new Student9(FormType.Detail);
                    strSql = Student09_2.SelectSql();
                    Model.Form = Student09_2;
                    break;
                case "Student10-1":
                    Student10 Student10_1 = new Student10(FormType.Sum);
                    strSql = Student10_1.SelectSql();
                    Model.Form = Student10_1;
                    break;
                case "Student10-2":
                    Student10 Student10_2 = new Student10(FormType.Detail);
                    strSql = Student10_2.SelectSql();
                    Model.Form = Student10_2;
                    break;
                case "Student11-1":
                    Student11 Student11_1 = new Student11(FormType.Sum);
                    strSql = Student11_1.SelectSql();
                    Model.Form = Student11_1;
                    break;
                case "Student11-2":
                    Student11 Student11_2 = new Student11(FormType.Detail);
                    strSql = Student11_2.SelectSql();
                    Model.Form = Student11_2;
                    break;
                case "Student12-1":
                    Student12 Student12_1 = new Student12(FormType.Sum);
                    strSql = Student12_1.SelectSql();
                    Model.Form = Student12_1;
                    break;
                case "Student12-2":
                    Student12 Student12_2 = new Student12(FormType.Detail);
                    strSql = Student12_2.SelectSql();
                    Model.Form = Student12_2;
                    break;
                case "Student13-1":
                    Student13 Student13_1 = new Student13(FormType.Sum);
                    strSql = Student13_1.SelectSql();
                    Model.Form = Student13_1;
                    break;
                case "Student13-2":
                    Student13 Student13_2 = new Student13(FormType.Detail);
                    strSql = Student13_2.SelectSql();
                    Model.Form = Student13_2;
                    break;
                case "Student13-3":
                    在學生休退學學生統計表 在學生休退學學生統計表 = new 在學生休退學學生統計表(FormType.Sum);
                    strSql = 在學生休退學學生統計表.SelectSql();
                    Model.Form = 在學生休退學學生統計表;
                    break;
                case "Student14-1":
                    Student14 Student14_1 = new Student14(FormType.Sum);
                    strSql = Student14_1.SelectSql();
                    Model.Form = Student14_1;
                    break;
                case "Student14-2":
                    Student14 Student14_2 = new Student14(FormType.Detail);
                    strSql = Student14_2.SelectSql();
                    Model.Form = Student14_2;
                    break;
                case "Student15-1":
                    Student15 Student15_1 = new Student15(FormType.Sum);
                    strSql = Student15_1.SelectSql();
                    Model.Form = Student15_1;
                    break;
                case "Student15-2":
                    Student15 Student15_2 = new Student15(FormType.Detail);
                    strSql = Student15_2.SelectSql();
                    Model.Form = Student15_2;
                    break;
                case "Student16-1":
                    Student16 Student16_1 = new Student16(FormType.Sum);
                    strSql = Student16_1.SelectSql();
                    Model.Form = Student16_1;
                    break;
                case "Student16-2":
                    Student16 Student16_2 = new Student16(FormType.Detail);
                    strSql = Student16_2.SelectSql();
                    Model.Form = Student16_2;
                    break;
                case "Student17-0-1":
                    通過英語類語文證照成效 Student17_0_1 = new 通過英語類語文證照成效(FormType.Sum);
                    strSql = Student17_0_1.SelectSql();
                    Model.Form = Student17_0_1;
                    break;
                case "Student17-0-2":
                    通過英語類語文證照成效 Student17_0_2 = new 通過英語類語文證照成效(FormType.Detail);
                    strSql = Student17_0_2.SelectSql();
                    Model.Form = Student17_0_2;
                    break;
                case "Student17-1":
                    Student17 Student17_1 = new Student17(FormType.Sum);
                    strSql = Student17_1.SelectSql();
                    Model.Form = Student17_1;
                    break;
                case "Student17-2":
                    Student17 Student17_2 = new Student17(FormType.Detail);
                    strSql = Student17_2.SelectSql();
                    Model.Form = Student17_2;
                    break;
                case "Student18-1":
                    Student18 Student18_1 = new Student18(FormType.Sum);
                    strSql = Student18_1.SelectSql();
                    Model.Form = Student18_1;
                    break;
                case "Student18-2":
                    Student18 Student18_2 = new Student18(FormType.Detail);
                    strSql = Student18_2.SelectSql();
                    Model.Form = Student18_2;
                    break;
                case "StudentContest01-2":
                    學生參與競賽論文出版等成效 StudentContest01 = new 學生參與競賽論文出版等成效(FormType.Detail);
                    strSql = StudentContest01.SelectSql();
                    Model.Form = StudentContest01;
                    break;
                case "Student19-1":
                    Student19 Student19_1 = new Student19(FormType.Sum);
                    strSql = Student19_1.SelectSql();
                    Model.Form = Student19_1;
                    break;
                case "Student19-2-1":
                    Student19 Student19_2 = new Student19(FormType.Detail);
                    strSql = Student19_2.SelectSql();
                    Model.Form = Student19_2;
                    break;
                //case "Student19-2-2":
                //    Student19_2_2 Student19_2_2 = new Student19_2_2(FormType.Detail);
                //    strSql = Student19_2_2.SelectSql();
                //    Model.Form = Student19_2_2;
                //    break;
                //case "Student19-2-3":
                //    Student19_2_3 Student19_2_3 = new Student19_2_3(FormType.Detail);
                //    strSql = Student19_2_3.SelectSql();
                //    Model.Form = Student19_2_3;
                //    break;
                case "Student20-1":
                    Student20 Student20_1 = new Student20(FormType.Sum);
                    strSql = Student20_1.SelectSql();
                    Model.Form = Student20_1;
                    break;
                case "Student21-0":
                    Student21 Student21_0 = new Student21(FormType.Sum);
                    strSql = Student21_0.SelectSql();
                    Model.Form = Student21_0;
                    break;
                case "Student21-1":
                    Student21 Student21_1 = new Student21(FormType.Detail);
                    strSql = Student21_1.SelectSql();
                    Model.Form = Student21_1;
                    break;
                case "Student22-1-1":
                    Student22_1 Student22_1_1 = new Student22_1(FormType.Sum);
                    strSql = Student22_1_1.SelectSql();
                    Model.Form = Student22_1_1;
                    break;
                case "Student22-2-1":
                    Student22_1 Student22_2_1 = new Student22_1(FormType.Detail);
                    strSql = Student22_2_1.SelectSql();
                    Model.Form = Student22_2_1;
                    break;
                //case "Student22-1-2":
                //    Student22_2 Student22_1_2 = new Student22_2(FormType.Sum);
                //    strSql = Student22_1_2.SelectSql();
                //    Model.Form = Student22_1_2;
                //    break;
                case "Student22-3-0":
                    學校應屆博士畢業生之工作情形調查表 學校應屆博士畢業生之工作情形 = new 學校應屆博士畢業生之工作情形調查表(FormType.Sum);
                    strSql = 學校應屆博士畢業生之工作情形.SelectSql();
                    Model.Form = 學校應屆博士畢業生之工作情形;
                    break;
                case "Student22-3":
                    學校應屆博士畢業生之工作情形調查表 學校應屆博士畢業生之工作情形調查表 = new 學校應屆博士畢業生之工作情形調查表(FormType.Detail);
                    strSql = 學校應屆博士畢業生之工作情形調查表.SelectSql();
                    Model.Form = 學校應屆博士畢業生之工作情形調查表;
                    break;
                case "Student48-0":
                    大學學校院核定招生名額總量內新生註冊率 大學學校院核定招生名額總量內新生註冊率 = new 大學學校院核定招生名額總量內新生註冊率(FormType.Sum);
                    strSql = 大學學校院核定招生名額總量內新生註冊率.SelectSql();
                    Model.Form = 大學學校院核定招生名額總量內新生註冊率;
                    break;
                case "Student48":
                    大學學校院核定招生名額總量內新生註冊率 大學學校院核定招生名額總量內新生註冊率_以校為單位 = new 大學學校院核定招生名額總量內新生註冊率(FormType.Detail);
                    strSql = 大學學校院核定招生名額總量內新生註冊率_以校為單位.SelectSql();
                    Model.Form = 大學學校院核定招生名額總量內新生註冊率_以校為單位;
                    break;
                case "Student48-1-1":
                    大學學系所學位學程核定招生名額總量內新生註冊率 Student48_1_1 = new 大學學系所學位學程核定招生名額總量內新生註冊率(FormType.Sum);
                    strSql = Student48_1_1.SelectSql();
                    Model.Form = Student48_1_1;
                    break;
                case "Student48-1-2":
                    大學學系所學位學程核定招生名額總量內新生註冊率 Student48_1_2 = new 大學學系所學位學程核定招生名額總量內新生註冊率(FormType.Detail);
                    strSql = Student48_1_2.SelectSql();
                    Model.Form = Student48_1_2;
                    break;
                case "Student53":
                    大學校院博士畢業生畢業於23學門之統計表_以校統計 Student53 = new 大學校院博士畢業生畢業於23學門之統計表_以校統計(FormType.Sum);
                    strSql = Student53.SelectSql();
                    Model.Form = Student53;
                    break;
                case "Student57-0":
                    碩士_碩士在職班_博士班總量內核定招生情形調查表 Student57 = new 碩士_碩士在職班_博士班總量內核定招生情形調查表(FormType.Sum);
                    strSql = Student57.SelectSql();
                    Model.Form = Student57;
                    break;
                case "Student57":
                    碩士_碩士在職班_博士班總量內核定招生情形調查表 Student60 = new 碩士_碩士在職班_博士班總量內核定招生情形調查表(FormType.Detail);
                    strSql = Student60.SelectSql();
                    Model.Form = Student60;
                    break;
                case "Student58":
                    碩士_含碩士在職班_博士班總量內核定招生情形調查表_以校統計 Student58 = new 碩士_含碩士在職班_博士班總量內核定招生情形調查表_以校統計(FormType.Sum);
                    strSql = Student58.SelectSql();
                    Model.Form = Student58;
                    break;
                case "Student59":
                    碩士_含碩士在職班_博士班總量內核定招生情形調查表_以學制統計 Student59 = new 碩士_含碩士在職班_博士班總量內核定招生情形調查表_以學制統計(FormType.Sum);
                    strSql = Student59.SelectSql();
                    Model.Form = Student59;
                    break;
                case "Student61":
                    副學士_學士班學生延長修業年限統計表_以校統計 Student61 = new 副學士_學士班學生延長修業年限統計表_以校統計(FormType.Sum);
                    strSql = Student61.SelectSql();
                    Model.Form = Student61;
                    break;
                case "Student62":
                    副學士_學士班學生延長修業年限統計表_以系統計 Student62 = new 副學士_學士班學生延長修業年限統計表_以系統計(FormType.Sum);
                    strSql = Student62.SelectSql();
                    Model.Form = Student62;
                    break;
                case "Student63":
                    副學士_學士班學生延長修業年限統計表 Student63 = new 副學士_學士班學生延長修業年限統計表(FormType.Sum);
                    strSql = Student63.SelectSql();
                    Model.Form = Student63;
                    break;
                case "StudentSchoolEngAbility01-1":
                    日間學士班_含副學士畢業生通過全校性英語能力 StudentSchoolEngAbility01 = new 日間學士班_含副學士畢業生通過全校性英語能力(FormType.Sum);
                    strSql = StudentSchoolEngAbility01.SelectSql();
                    Model.Form = StudentSchoolEngAbility01;
                    break;
                case "StudentSchoolEngAbility01-2":
                    日間學士班_含副學士畢業生通過全校性英語能力 StudentSchoolEngAbility02 = new 日間學士班_含副學士畢業生通過全校性英語能力(FormType.Detail);
                    strSql = StudentSchoolEngAbility02.SelectSql();
                    Model.Form = StudentSchoolEngAbility02;
                    break;
                case "StudentDepartmentEngAbility01-1":
                    日間學士班_含副學士畢業生通過各系英語能力 DepartmentEngAbility1 = new 日間學士班_含副學士畢業生通過各系英語能力(FormType.Sum);
                    strSql = DepartmentEngAbility1.SelectSql();
                    Model.Form = DepartmentEngAbility1;
                    break;
                case "StudentDepartmentEngAbility01-2":
                    日間學士班_含副學士畢業生通過各系英語能力 DepartmentEngAbility12 = new 日間學士班_含副學士畢業生通過各系英語能力(FormType.Detail);
                    strSql = DepartmentEngAbility12.SelectSql();
                    Model.Form = DepartmentEngAbility12;
                    break;
                #endregion
                #region 教職類SQL
                case "Teacher01_3-1":
                    大專校院專任教師數_按單齡資料分布_以學校類別統計 Teacher01_3_1 = new 大專校院專任教師數_按單齡資料分布_以學校類別統計(FormType.Sum);
                    strSql = Teacher01_3_1.SelectSql();
                    Model.Form = Teacher01_3_1;
                    break;
                case "Teacher01_3-2":
                    大專校院專任教師數_按單齡資料分布_以學門統計 Teacher01_3_2 = new 大專校院專任教師數_按單齡資料分布_以學門統計(FormType.Sum);
                    strSql = Teacher01_3_2.SelectSql();
                    Model.Form = Teacher01_3_2;
                    break;
                case "Teacher03-0":
                    教師分類之專_兼任教師表_以校統計 教師分類之專_兼任教師表_以校統計 = new 教師分類之專_兼任教師表_以校統計(FormType.Sum);
                    strSql = 教師分類之專_兼任教師表_以校統計.SelectSql();
                    Model.Form = 教師分類之專_兼任教師表_以校統計;
                    break;
                case "Teacher03-1":
                    Teacher3 Teacher3 = new Teacher3(FormType.Sum);
                    strSql = Teacher3.SelectSql();
                    Model.Form = Teacher3;
                    break;
                case "Teacher04-1":
                    Teacher4 Teacher4 = new Teacher4(FormType.Sum);
                    strSql = Teacher4.SelectSql();
                    Model.Form = Teacher4;
                    break;
                case "Teacher04-2":
                    大專校院聘書職級及部頒教師證書之專兼任教師表 Teacher4_2 = new 大專校院聘書職級及部頒教師證書之專兼任教師表(FormType.Sum);
                    strSql = Teacher4_2.SelectSql();
                    Model.Form = Teacher4_2;
                    break;
                case "Teacher04-3":
                    大專校院聘書職級之任教中專兼任教師表 Teacher4_3 = new 大專校院聘書職級之任教中專兼任教師表(FormType.Sum);
                    strSql = Teacher4_3.SelectSql();
                    Model.Form = Teacher4_3;
                    break;
                case "Teacher05-1":
                    Teacher5 Teacher5_1 = new Teacher5(FormType.Sum);
                    strSql = Teacher5_1.SelectSql();
                    Model.Form = Teacher5_1;
                    break;
                case "TeacherEng":
                    全校英語授課教師人數表 全校英語授課教師人數表 = new 全校英語授課教師人數表(FormType.Sum);
                    strSql = 全校英語授課教師人數表.SelectSql();
                    Model.Form = 全校英語授課教師人數表;
                    break;
                case "TeacherPartStatus01-1":
                    兼任教師聘任情形 兼任教師聘任情形 = new 兼任教師聘任情形(FormType.Sum);
                    strSql = 兼任教師聘任情形.SelectSql();
                    Model.Form = 兼任教師聘任情形;
                    break;
                case "TeacherPartStatus01-2":
                    兼任教師聘任情形 兼任教師聘任情形2 = new 兼任教師聘任情形(FormType.Detail);
                    strSql = 兼任教師聘任情形2.SelectSql();
                    Model.Form = 兼任教師聘任情形2;
                    break;
                case "TeacherPartUnemploy01-1":
                    兼任教師不予再聘理由 TeacherPartUnemploy01 = new 兼任教師不予再聘理由(FormType.Sum);
                    strSql = TeacherPartUnemploy01.SelectSql();
                    Model.Form = TeacherPartUnemploy01;
                    break;
                case "TeacherPartUnemploy01-2":
                    兼任教師不予再聘理由 兼任教師不予再聘理由 = new 兼任教師不予再聘理由(FormType.Detail);
                    strSql = 兼任教師不予再聘理由.SelectSql();
                    Model.Form = 兼任教師不予再聘理由;
                    break;
                case "Teacher06-1":
                    職技人員統計表 職技人員統計表 = new 職技人員統計表(FormType.Sum);
                    strSql = 職技人員統計表.SelectSql();
                    Model.Form = 職技人員統計表;
                    break;
                case "Teacher06-2":
                    Teacher6 Teacher6 = new Teacher6(FormType.Detail);
                    strSql = Teacher6.SelectSql();
                    Model.Form = Teacher6;
                    break;
                //case "Teacher07-1":
                //    Teacher7 Teacher7 = new Teacher7(FormType.Sum);
                //    strSql = Teacher7.SelectSql();
                //    Model.Form = Teacher7;
                //    break;
                case "Teacher08-1":
                    //Teacher8 Teacher8 = new Teacher8(FormType.Sum);
                    全國各大學校院聘任_第一次擔任專任助理教授_之明細表 Teacher8 = new 全國各大學校院聘任_第一次擔任專任助理教授_之明細表(FormType.Sum);
                    strSql = Teacher8.SelectSql();
                    Model.Form = Teacher8;
                    break;
                //case "Teacher09-1":
                //    Teacher9 Teacher9 = new Teacher9(FormType.Sum);
                //    strSql = Teacher9.SelectSql();
                //    Model.Form = Teacher9;
                //    break;
                case "Teacher10-1":
                    Teacher10 Teacher10 = new Teacher10(FormType.Sum);
                    strSql = Teacher10.SelectSql();
                    Model.Form = Teacher10;
                    break;
                case "Teacher10-2":
                    Teacher10 Teacher10_1 = new Teacher10(FormType.Detail);
                    strSql = Teacher10_1.SelectSql();
                    Model.Form = Teacher10_1;
                    break;
                case "Teacher11-1":
                    Teacher11 Teacher11 = new Teacher11(FormType.Sum);
                    strSql = Teacher11.SelectSql();
                    Model.Form = Teacher11;
                    break;
                case "Teacher11-2":
                    Teacher11 Teacher11_1 = new Teacher11(FormType.Detail);
                    strSql = Teacher11_1.SelectSql();
                    Model.Form = Teacher11_1;
                    break;
                case "Teacher18":
                    聘書職級之教師授課時數明細表 Teacher18_1 = new 聘書職級之教師授課時數明細表(FormType.Sum);
                    strSql = Teacher18_1.SelectSql();
                    Model.Form = Teacher18_1;
                    break;
                case "Teacher19":
                    聘書職級之專任講師以上教師任職狀態統計表 Teacher19_1 = new 聘書職級之專任講師以上教師任職狀態統計表(FormType.Sum);
                    strSql = Teacher19_1.SelectSql();
                    Model.Form = Teacher19_1;
                    break;
                case "Teacher20":
                    聘書職級之專任講師以上教師借調狀態 Teacher20 = new 聘書職級之專任講師以上教師借調狀態(FormType.Sum);
                    strSql = Teacher20.SelectSql();
                    Model.Form = Teacher20;
                    break;
                #endregion
                #region 研究類SQL
                case "Research01-1":
                    Research1 Research1 = new Research1(FormType.Sum);
                    strSql = Research1.SelectSql();
                    Model.Form = Research1;
                    break;
                case "Research02-1":
                    Research2 Research2 = new Research2(FormType.Sum);
                    strSql = Research2.SelectSql();
                    Model.Form = Research2;
                    break;
                case "Research03-1":
                    Research3 Research3_1 = new Research3(FormType.Sum);
                    strSql = Research3_1.SelectSql();
                    Model.Form = Research3_1;
                    break;
                case "Research03-2":
                    Research3 Research3_2 = new Research3(FormType.Detail);
                    strSql = Research3_2.SelectSql();
                    Model.Form = Research3_2;
                    break;
                //case "Research04-0":
                //    Research4_0 Research4_0 = new Research4_0(FormType.Sum);
                //    strSql = Research4_0.SelectSql();
                //    Model.Form = Research4_0;
                //    break;
                case "Research04-1":
                    Research4 Research4_1 = new Research4(FormType.Sum);
                    strSql = Research4_1.SelectSql();
                    Model.Form = Research4_1;
                    break;
                case "Research04-2":
                    Research4 Research4_2 = new Research4(FormType.Detail);
                    strSql = Research4_2.SelectSql();
                    Model.Form = Research4_2;
                    break;
                case "Research05-0-1":
                    Research5_0 Research5_0_1 = new Research5_0(FormType.Sum);
                    strSql = Research5_0_1.SelectSql();
                    Model.Form = Research5_0_1;
                    break;
                case "Research05-0-2":
                    Research5_0 Research5_0_2 = new Research5_0(FormType.Detail);
                    strSql = Research5_0_2.SelectSql();
                    Model.Form = Research5_0_2;
                    break;
                case "Research05-1":
                    Research5 Research5_1 = new Research5(FormType.Sum);
                    strSql = Research5_1.SelectSql();
                    Model.Form = Research5_1;
                    break;
                case "Research05-2":
                    Research5 Research5_2 = new Research5(FormType.Detail);
                    strSql = Research5_2.SelectSql();
                    Model.Form = Research5_2;
                    break;
                case "Research06-0-1":
                    Research6_0 Research6_0_1 = new Research6_0(FormType.Sum);
                    strSql = Research6_0_1.SelectSql();
                    Model.Form = Research6_0_1;
                    break;
                case "Research06-0-2":
                    Research6_0 Research6_0_2 = new Research6_0(FormType.Detail);
                    strSql = Research6_0_2.SelectSql();
                    Model.Form = Research6_0_2;
                    break;
                //case "Research06-1":
                //    Research6 Research6_1 = new Research6(FormType.Sum);
                //    strSql = Research6_1.SelectSql();
                //    Model.Form = Research6_1;
                //    break;
                case "Research07-1":
                    Research7 Research7_1 = new Research7(FormType.Sum);
                    strSql = Research7_1.SelectSql();
                    Model.Form = Research7_1;
                    break;
                case "Research08-1":
                    Research8 Research8_1 = new Research8(FormType.Sum);
                    strSql = Research8_1.SelectSql();
                    Model.Form = Research8_1;
                    break;
                case "Research09-1":
                    Research9 Research9_1 = new Research9(FormType.Sum);
                    strSql = Research9_1.SelectSql();
                    Model.Form = Research9_1;
                    break;
                case "Research10-1":
                    Research10 Research10_1 = new Research10(FormType.Sum);
                    strSql = Research10_1.SelectSql();
                    Model.Form = Research10_1;
                    break;
                case "Research11-1":
                    Research11 Research11_1 = new Research11(FormType.Sum);
                    strSql = Research11_1.SelectSql();
                    Model.Form = Research11_1;
                    break;
                case "Research12-1":
                    Research12 Research12_1 = new Research12(FormType.Sum);
                    strSql = Research12_1.SelectSql();
                    Model.Form = Research12_1;
                    break;
                case "Research13-1":
                    Research13 Research13_1 = new Research13(FormType.Sum);
                    strSql = Research13_1.SelectSql();
                    Model.Form = Research13_1;
                    break;
                case "Research14-1":
                    Research14 Research14_1 = new Research14(FormType.Sum);
                    strSql = Research14_1.SelectSql();
                    Model.Form = Research14_1;
                    break;
                case "Research14-2":
                    Research14 Research14_2 = new Research14(FormType.Detail);
                    strSql = Research14_2.SelectSql();
                    Model.Form = Research14_2;
                    break;
                case "Research15-1":
                    Research15 Research15_1 = new Research15(FormType.Sum);
                    strSql = Research15_1.SelectSql();
                    Model.Form = Research15_1;
                    break;
                case "Research15-2":
                    Research15 Research15_2 = new Research15(FormType.Detail);
                    strSql = Research15_2.SelectSql();
                    Model.Form = Research15_2;
                    break;
                case "Research16-1":
                    Research16 Research16_1 = new Research16(FormType.Sum);
                    strSql = Research16_1.SelectSql();
                    Model.Form = Research16_1;
                    break;
                case "Research16-2":
                    Research16 Research16_2 = new Research16(FormType.Detail);
                    strSql = Research16_2.SelectSql();
                    Model.Form = Research16_2;
                    break;
                case "Research17-0-1":
                    Research17_0 Research17_0_1 = new Research17_0(FormType.Sum);
                    strSql = Research17_0_1.SelectSql();
                    Model.Form = Research17_0_1;
                    break;
                case "Research17-0-2":
                    Research17_0 Research17_0_2 = new Research17_0(FormType.Detail);
                    strSql = Research17_0_2.SelectSql();
                    Model.Form = Research17_0_2;
                    break;
                //case "Research17-1":
                //    Research17 Research17_1 = new Research17(FormType.Sum);
                //    strSql = Research17_1.SelectSql();
                //    Model.Form = Research17_1;
                //    break;
                case "Research17-2":
                    Research17 Research17_2 = new Research17(FormType.Detail);
                    strSql = Research17_2.SelectSql();
                    Model.Form = Research17_2;
                    break;
                case "Research31-1":
                    大學校院推動創新育成及技術移轉 大學校院推動創新育成及技術移轉 = new 大學校院推動創新育成及技術移轉(FormType.Sum);
                    strSql = 大學校院推動創新育成及技術移轉.SelectSql();
                    Model.Form = 大學校院推動創新育成及技術移轉;
                    break;
                case "Research31-2":
                    大學校院推動創新育成及技術移轉 大學校院推動創新育成及技術移轉_1 = new 大學校院推動創新育成及技術移轉(FormType.Detail);
                    strSql = 大學校院推動創新育成及技術移轉_1.SelectSql();
                    Model.Form = 大學校院推動創新育成及技術移轉_1;
                    break;
                case "Research32-1":
                    學校師生創新創業 學校師生創新創業 = new 學校師生創新創業(FormType.Sum);
                    strSql = 學校師生創新創業.SelectSql();
                    Model.Form = 學校師生創新創業;
                    break;
                case "Research33-1":
                    學校衍生企業明細表 學校衍生企業明細表 = new 學校衍生企業明細表(FormType.Sum);
                    strSql = 學校衍生企業明細表.SelectSql();
                    Model.Form = 學校衍生企業明細表;
                    break;
                #endregion
                #region 校務類SQL
                //case "SchoolStuff01-1":
                //    School1 School1_1 = new School1(FormType.Sum);
                //    strSql = School1_1.SelectSql();
                //    Model.Form = School1_1;
                //    break;
                case "SchoolStuff01-2":
                    School1 School1_2 = new School1(FormType.Detail);
                    strSql = School1_2.SelectSql();
                    Model.Form = School1_2;
                    break;
                case "SchoolStuff02-1":
                    School2 School2_1 = new School2(FormType.Sum);
                    strSql = School2_1.SelectSql();
                    Model.Form = School2_1;
                    break;
                case "SchoolStuff03-1":
                    School3 School3_1 = new School3(FormType.Sum);
                    strSql = School3_1.SelectSql();
                    Model.Form = School3_1;
                    break;
                case "SchoolStuff03-2":
                    School3 School3_2 = new School3(FormType.Detail);
                    strSql = School3_2.SelectSql();
                    Model.Form = School3_2;
                    break;
                case "SchoolStuff04-1":
                    School4 School4_1 = new School4(FormType.Sum);
                    strSql = School4_1.SelectSql();
                    Model.Form = School4_1;
                    break;
                case "SchoolStuff05-1":
                    School5 School5_1 = new School5(FormType.Sum);
                    strSql = School5_1.SelectSql();
                    Model.Form = School5_1;
                    break;
                case "SchoolStuff06-1":
                    School6 School6_1 = new School6(FormType.Sum);
                    strSql = School6_1.SelectSql();
                    Model.Form = School6_1;
                    break;
                case "SchoolStuff06-2":
                    School6 School6_2 = new School6(FormType.Detail);
                    strSql = School6_2.SelectSql();
                    Model.Form = School6_2;
                    break;
                case "SchoolStuff07-1":
                    School7 School7_1 = new School7(FormType.Sum);
                    strSql = School7_1.SelectSql();
                    Model.Form = School7_1;
                    break;
                case "SchoolStuff08-1":
                    School8 School8_1 = new School8(FormType.Sum);
                    strSql = School8_1.SelectSql();
                    Model.Form = School8_1;
                    break;
                case "SchoolStuff09-1":
                    School9 School9_1 = new School9(FormType.Sum);
                    strSql = School9_1.SelectSql();
                    Model.Form = School9_1;
                    break;
                case "SchoolStuff10-1":
                    School10 School10_1 = new School10(FormType.Sum);
                    strSql = School10_1.SelectSql();
                    Model.Form = School10_1;
                    break;
                case "SchoolStuff11-0":
                    School11 School11_0 = new School11(FormType.Sum);
                    strSql = School11_0.SelectSql();
                    Model.Form = School11_0;
                    break;
                case "SchoolStuff11-1":
                    School11 School11_1 = new School11(FormType.Detail);
                    strSql = School11_1.SelectSql();
                    Model.Form = School11_1;
                    break;
                case "SchoolStuff11-1-1":
                    School11_1 School11_1_1 = new School11_1(FormType.Sum);
                    strSql = School11_1_1.SelectSql();
                    Model.Form = School11_1_1;
                    break;
                case "SchoolStuff11-1-2":
                    配合大專校院弱勢學生助學計畫之其他助學措施統計表_以經費類別統計 School11_1_2 = new 配合大專校院弱勢學生助學計畫之其他助學措施統計表_以經費類別統計(FormType.Sum);
                    strSql = School11_1_2.SelectSql();
                    Model.Form = School11_1_2;
                    break;
                case "SchoolStuff11-2":
                    School11_1 School11_2 = new School11_1(FormType.Detail);
                    strSql = School11_2.SelectSql();
                    Model.Form = School11_2;
                    break;
                case "SchoolStuff12-1":
                    School12 School12_1 = new School12(FormType.Sum);
                    strSql = School12_1.SelectSql();
                    Model.Form = School12_1;
                    break;
                case "SchoolStuffEngCourse01-1":
                    開設全外語授課之院_系所_學位學程 開設全外語授課之院_系所_學位學程 = new 開設全外語授課之院_系所_學位學程(FormType.Sum);
                    strSql = 開設全外語授課之院_系所_學位學程.SelectSql();
                    Model.Form = 開設全外語授課之院_系所_學位學程;
                    break;
                case "SchoolStuffCourseCredits01-1":
                    系所專業必_選修實際開設學分數 系所專業必_選修實際開設學分數 = new 系所專業必_選修實際開設學分數(FormType.Sum);
                    strSql = 系所專業必_選修實際開設學分數.SelectSql();
                    Model.Form = 系所專業必_選修實際開設學分數;
                    break;
                case "SchoolStuffGraduateCreditStructure01-1":
                    畢業學分結構 畢業學分結構 = new 畢業學分結構(FormType.Sum);
                    strSql = 畢業學分結構.SelectSql();
                    Model.Form = 畢業學分結構;
                    break;
                case "SchoolStuffAssistantFund01-1":
                    學生兼任助理人數及經費統計 學生兼任助理人數及經費統計 = new 學生兼任助理人數及經費統計(FormType.Sum);
                    strSql = 學生兼任助理人數及經費統計.SelectSql();
                    Model.Form = 學生兼任助理人數及經費統計;
                    break;
                case "SchoolStuffAssistantFundSource01-1":
                    勞僱型兼任助理之雇主負擔經費來源 勞僱型兼任助理之雇主負擔經費來源 = new 勞僱型兼任助理之雇主負擔經費來源(FormType.Sum);
                    strSql = 勞僱型兼任助理之雇主負擔經費來源.SelectSql();
                    Model.Form = 勞僱型兼任助理之雇主負擔經費來源;
                    break;
                case "SchoolStuffStipendImplementationEffect01-1":
                    學校執行工讀及生活助學金情形 學校執行工讀及生活助學金情形 = new 學校執行工讀及生活助學金情形(FormType.Sum);
                    strSql = 學校執行工讀及生活助學金情形.SelectSql();
                    Model.Form = 學校執行工讀及生活助學金情形;
                    break;
                case "SchoolStuffAvgMonthlyExpensesOfAssistant01-1":
                    兼任助理平均每月支給金額人數統計表 兼任助理平均每月支給金額人數統計表 = new 兼任助理平均每月支給金額人數統計表(FormType.Sum);
                    strSql = 兼任助理平均每月支給金額人數統計表.SelectSql();
                    Model.Form = 兼任助理平均每月支給金額人數統計表;
                    break;
                case "SchoolStuffMonthlyOfQuotasForSpecialPersonnel01-1":
                    學校每月身心障礙進用員額暨繳交代金統計 學校每月身心障礙進用員額暨繳交代金統計 = new 學校每月身心障礙進用員額暨繳交代金統計(FormType.Sum);
                    strSql = 學校每月身心障礙進用員額暨繳交代金統計.SelectSql();
                    Model.Form = 學校每月身心障礙進用員額暨繳交代金統計;
                    break;
                #endregion
                #region 財務類SQL
                case "Finance01-1":
                    Finance1_1 Finance01_1 = new Finance1_1(FormType.Sum);
                    strSql = Finance01_1.SelectSql();
                    Model.Form = Finance01_1;
                    break;
                case "Finance02-1":
                    Finance2_1 Finance02_1 = new Finance2_1(FormType.Sum);
                    strSql = Finance02_1.SelectSql();
                    Model.Form = Finance02_1;
                    break;
                case "Finance03-1":
                    Finance3_1 Finance03_1 = new Finance3_1(FormType.Sum);
                    strSql = Finance03_1.SelectSql();
                    Model.Form = Finance03_1;
                    break;
                case "Finance04-1":
                    Finance4_1 Finance04_1 = new Finance4_1(FormType.Sum);
                    strSql = Finance04_1.SelectSql();
                    Model.Form = Finance04_1;
                    break;
                case "Finance20":
                    strSql = string.Format(@"SELECT
YEAR,UNIVERSITY_ID,UKIND,UTYPE,
D_1_COUNT,D_2_COUNT,D_3_COUNT,
SUM(ISNULL(D_4_COUNT,0)) AS D_4_COUNT,SUM(ISNULL(D_5_COUNT,0)) AS D_5_COUNT,SUM(ISNULL(D_6_COUNT,0)) AS D_6_COUNT,
SUM(ISNULL(D_7_COUNT,0)) AS D_7_COUNT,SUM(ISNULL(D_8_COUNT,0)) AS D_8_COUNT,SUM(ISNULL(D_9_COUNT,0)) AS D_9_COUNT,
SUM(ISNULL(D_10_COUNT,0)) AS D_10_COUNT,SUM(ISNULL(D_11_COUNT,0)) AS D_11_COUNT,SUM(ISNULL(D_12_COUNT,0)) AS D_12_COUNT,
SUM(ISNULL(D_13_COUNT,0)) AS D_13_COUNT,SUM(ISNULL(D_14_COUNT,0)) AS D_14_COUNT,SUM(ISNULL(D_15_COUNT,0)) AS D_15_COUNT,
SUM(ISNULL(D_16_COUNT,0)) AS D_16_COUNT,SUM(ISNULL(D_17_COUNT,0)) AS D_17_COUNT,SUM(ISNULL(D_18_COUNT,0)) AS D_18_COUNT,
SUM(ISNULL(D_19_COUNT,0)) AS D_19_COUNT,SUM(ISNULL(D_20_COUNT,0)) AS D_20_COUNT,SUM(ISNULL(D_21_COUNT,0)) AS D_21_COUNT,
SUM(ISNULL(D_22_COUNT,0)) AS D_22_COUNT,SUM(ISNULL(D_23_COUNT,0)) AS D_23_COUNT,SUM(ISNULL(D_24_COUNT,0)) AS D_24_COUNT,
SUM(ISNULL(D_25_COUNT,0)) AS D_25_COUNT,SUM(ISNULL(D_26_COUNT,0)) AS D_26_COUNT,SUM(ISNULL(D_27_COUNT,0)) AS D_27_COUNT,
SUM(ISNULL(D_28_COUNT,0)) AS D_28_COUNT,SUM(ISNULL(D_29_COUNT,0)) AS D_29_COUNT,SUM(ISNULL(D_30_COUNT,0)) AS D_30_COUNT,
SUM(ISNULL(D_31_COUNT,0)) AS D_31_COUNT,SUM(ISNULL(D_32_COUNT,0)) AS D_32_COUNT,SUM(ISNULL(D_33_COUNT,0)) AS D_33_COUNT,
SUM(ISNULL(D_34_COUNT,0)) AS D_34_COUNT,SUM(ISNULL(D_35_COUNT,0)) AS D_35_COUNT,SUM(ISNULL(D_36_COUNT,0)) AS D_36_COUNT,
SUM(ISNULL(D_37_COUNT,0)) AS D_37_COUNT,SUM(ISNULL(D_38_COUNT,0)) AS D_38_COUNT,SUM(ISNULL(D_39_COUNT,0)) AS D_39_COUNT,
SUM(ISNULL(D_40_COUNT,0)) AS D_40_COUNT,SUM(ISNULL(D_41_COUNT,0)) AS D_41_COUNT
FROM
(
SELECT
YEAR, U.UNIVERSITY_ID, U.UNIVERSITY_KIND AS UKIND
, CASE U.UNIVERSITY_TYPE WHEN 'Rel' THEN 'Reg' ELSE U.UNIVERSITY_TYPE END AS UTYPE
, SL.DATA_NAME AS D_1_COUNT
, CASE SL1.DATA_NAME WHEN '宗教研修學院' THEN '一般大學' ELSE SL1.DATA_NAME END AS D_2_COUNT,
 U.UNIVERSITY_NAME AS D_3_COUNT,
CASE WHEN ITEM_NAME = 'A1' THEN SUM(DOLLAR) END AS D_4_COUNT,
CASE WHEN ITEM_NAME = 'B1' THEN SUM(DOLLAR) END AS D_5_COUNT,
CASE WHEN ITEM_NAME = 'A2' THEN SUM(DOLLAR) END AS D_6_COUNT,
CASE WHEN ITEM_NAME = 'B2' THEN SUM(DOLLAR) END AS D_7_COUNT,
CASE WHEN ITEM_NAME = 'A3' THEN SUM(DOLLAR) END AS D_8_COUNT,
CASE WHEN ITEM_NAME = 'B3' THEN SUM(DOLLAR) END AS D_9_COUNT,
CASE WHEN ITEM_NAME = 'A4' THEN SUM(DOLLAR) END AS D_10_COUNT,
CASE WHEN ITEM_NAME = 'B4' THEN SUM(DOLLAR) END AS D_11_COUNT,
CASE WHEN ITEM_NAME = 'A5' THEN SUM(DOLLAR) END AS D_12_COUNT,
CASE WHEN ITEM_NAME = 'B5' THEN SUM(DOLLAR) END AS D_13_COUNT,
CASE WHEN ITEM_NAME = 'A6' THEN SUM(DOLLAR) END AS D_14_COUNT,
CASE WHEN ITEM_NAME = 'B6' THEN SUM(DOLLAR) END AS D_15_COUNT,
CASE WHEN ITEM_NAME = 'A7' THEN SUM(DOLLAR) END AS D_16_COUNT,
CASE WHEN ITEM_NAME = 'B7' THEN SUM(DOLLAR) END AS D_17_COUNT,
CASE WHEN ITEM_NAME = 'A8' THEN SUM(DOLLAR) END AS D_18_COUNT,
CASE WHEN ITEM_NAME = 'B8' THEN SUM(DOLLAR) END AS D_19_COUNT,
CASE WHEN ITEM_NAME = 'A9' THEN SUM(DOLLAR) END AS D_20_COUNT,
CASE WHEN ITEM_NAME = 'B9' THEN SUM(DOLLAR) END AS D_21_COUNT,
CASE WHEN ITEM_NAME = 'A10' THEN SUM(DOLLAR) END AS D_22_COUNT,
CASE WHEN ITEM_NAME = 'B10' THEN SUM(DOLLAR) END AS D_23_COUNT,
CASE WHEN ITEM_NAME = 'A11' THEN SUM(DOLLAR) END AS D_24_COUNT,
CASE WHEN ITEM_NAME = 'B11' THEN SUM(DOLLAR) END AS D_25_COUNT,
CASE WHEN ITEM_NAME = 'A12' THEN SUM(DOLLAR) END AS D_26_COUNT,
CASE WHEN ITEM_NAME = 'B12' THEN SUM(DOLLAR) END AS D_27_COUNT,
CASE WHEN ITEM_NAME = 'A13' THEN SUM(DOLLAR) END AS D_28_COUNT,
CASE WHEN ITEM_NAME = 'B13' THEN SUM(DOLLAR) END AS D_29_COUNT,
CASE WHEN ITEM_NAME = 'A14' THEN SUM(DOLLAR) END AS D_30_COUNT,
CASE WHEN ITEM_NAME = 'B14' THEN SUM(DOLLAR) END AS D_31_COUNT,
CASE WHEN ITEM_NAME = 'A15' THEN SUM(DOLLAR) END AS D_32_COUNT,
CASE WHEN ITEM_NAME = 'B15' THEN SUM(DOLLAR) END AS D_33_COUNT,
CASE WHEN ITEM_NAME = 'A16' THEN SUM(DOLLAR) END AS D_34_COUNT,
CASE WHEN ITEM_NAME = 'B16' THEN SUM(DOLLAR) END AS D_35_COUNT,
CASE WHEN ITEM_NAME = 'A17' THEN SUM(DOLLAR) END AS D_36_COUNT,
CASE WHEN ITEM_NAME = 'B17' THEN SUM(DOLLAR) END AS D_37_COUNT,
CASE WHEN ITEM_NAME = 'A18' THEN SUM(DOLLAR) END AS D_38_COUNT,
CASE WHEN ITEM_NAME = 'B18' THEN SUM(DOLLAR) END AS D_39_COUNT,
CASE WHEN ITEM_NAME = 'A19' THEN SUM(DOLLAR) END AS D_40_COUNT,
CASE WHEN ITEM_NAME = 'B19' THEN SUM(DOLLAR) END AS D_41_COUNT
FROM SYS_RPT_FINANCIAL8 S8
JOIN SYS_RPT_MST AS RM ON RM.RPT_MST_KEY = S8.RPT_MST_KEY
JOIN SYS_B_UNIVERSITY U ON S8.UNIVERSITY_KEY = U.UNIVERSITY_KEY
JOIN SSYS_COMBOBOX_LIST AS SL ON UPPER(U.UNIVERSITY_KIND) = SL.DATA_ID AND SL.DATA_TYPE = 'BUILD_TYPE'
JOIN SSYS_COMBOBOX_LIST AS SL1 ON U.UNIVERSITY_TYPE = SL1.DATA_ID AND SL1.DATA_TYPE = 'UNIVERSITY_TYPE'
WHERE U.ACTIVE = 'Y' and U.UNIVERSITY_TYPE NOT IN ('Air')
GROUP BY
YEAR, U.UNIVERSITY_ID, U.UNIVERSITY_KIND, U.UNIVERSITY_TYPE, SL.DATA_NAME, SL1.DATA_NAME, U.UNIVERSITY_NAME, ITEM_NAME
)
A
WHERE D_4_COUNT != 0 OR D_5_COUNT != 0 OR D_6_COUNT != 0 OR D_7_COUNT != 0 OR D_8_COUNT != 0 OR D_9_COUNT != 0 OR D_10_COUNT != 0 OR D_11_COUNT != 0
OR D_12_COUNT != 0 OR D_13_COUNT != 0 OR D_14_COUNT != 0 OR D_15_COUNT != 0 OR D_16_COUNT != 0 OR D_17_COUNT != 0 OR D_18_COUNT != 0
OR D_19_COUNT != 0 OR D_20_COUNT != 0 OR D_21_COUNT != 0 OR D_22_COUNT != 0 OR D_23_COUNT != 0 OR D_24_COUNT != 0 OR D_25_COUNT != 0
OR D_26_COUNT != 0 OR D_27_COUNT != 0 OR D_28_COUNT != 0 OR D_29_COUNT != 0 OR D_30_COUNT != 0 OR D_31_COUNT != 0 OR D_32_COUNT != 0
OR D_33_COUNT != 0 OR D_34_COUNT != 0 OR D_35_COUNT != 0 OR D_36_COUNT != 0 OR D_37_COUNT != 0 OR D_38_COUNT != 0 OR D_39_COUNT != 0
OR D_40_COUNT != 0 OR D_41_COUNT != 0
GROUP BY
YEAR,UNIVERSITY_ID,UKIND,UTYPE,D_1_COUNT,D_2_COUNT,D_3_COUNT
ORDER BY UNIVERSITY_ID,YEAR");
                    break;
                #endregion
                #region 綜合類SQL
                case "Composite01-1":
                    Composite1 Composite1 = new Composite1(FormType.Sum);
                    strSql = Composite1.SelectSql();
                    Model.Form = Composite1;
                    break;
                case "Composite02-1":
                    Composite2 Composite2 = new Composite2(FormType.Sum);
                    strSql = Composite2.SelectSql();
                    Model.Form = Composite2;
                    break;
                case "Composite03-1":
                    Composite3 Composite3 = new Composite3(FormType.Sum);
                    strSql = Composite3.SelectSql();
                    Model.Form = Composite3;
                    break;
                case "Composite04-1":
                    Composite4 Composite4 = new Composite4(FormType.Sum);
                    strSql = Composite4.SelectSql();
                    Model.Form = Composite4;
                    break;
                #endregion
            }
            sw1.Stop();
            string result1 = sw1.Elapsed.TotalMilliseconds.ToString();
            //DataSet ds = Client.ActiveucClient.GetDataSet(strSql, Model.TableEngName);
            
            //Model.MsterDataTable = ds.Tables[0];
        }

        Func<DataRow, string[], string, bool> GetResult = delegate(DataRow dr, string[] str, string FildName)
        {
            foreach (string s in str)
            {
                //將DataRow的UserName值轉為小寫去比較,如果存在就回傳true
                if (dr[FildName].ToString().Equals(s.ToString())) return true;
            }
            return false;
        };

        #region 篩選結果
        public ActionResult AjaxStatic(string tableEngName, string[] CheckDataActive, string[] CheckYEAR, string[] CheckSEMESTER, string[] CheckKind, string[] CheckType, string[] CheckSchool, string[] CheckClassName,
            string[] CheckGrade, string[] CheckDEP_DET, string[] CheckRace, string[] CheckStaticLV, string[] CheckStaticDNS,
            string[] CheckFilter1, string[] CheckFilter2, string[] CheckFilter3, string[] CheckFilter4, string[] CheckFilter5, string[] CheckFilter6
            ,string[] CheckState, string[] CheckNation, string[] CheckGroupby)
        {
            ///建立model
            DataTable dt = new DataTable();
            IP_Web.Models.BrowseViewModels Model = new BrowseViewModels();

            if (TempData[tableEngName] != null)
                Model = TempData[tableEngName] as BrowseViewModels;


            if (Model.Form == null)
            {
                SelectStaticSQL(Model, "");
            }

            if (Model.Form != null)
            {
                CurrentUserMgr IsHeipuser = new CurrentUserMgr();

                Model.Form.DataBind();

                if (IsHeipuser.IsHeipTeam("整合平台"))
                {
                    Model.Form.AddCondition("ACTIVE", CheckDataActive);
                }
                else
                {
                    CheckDataActive = new string[1];
                    CheckDataActive[0] = "Y";
                    Model.Form.AddCondition("ACTIVE", CheckDataActive);
                }
                //使用者不選年度/學期，若挑選到國立屏東大學/臺北市立大學，即帶出其合併前之校名
                if(tableEngName == "Student13-3")
                {
                    if(CheckYEAR == null & CheckSEMESTER == null & CheckSchool != null)
                    {
                        int checkFlag1 = 0;
                        int checkFlag2 = 0;
                        List<string> schoolID = CheckSchool.ToList();
                        foreach (var item in schoolID)
                        { 
                            if(item.Contains("3002"))
                              checkFlag1 = 1;
                            if (item.Contains("0052"))
                                checkFlag2 = 1;
                        }
                        if(checkFlag1 != 0)
                        {schoolID.Add("3001");
                        schoolID.Add("3102");
                        }
                        if (checkFlag2 != 0)
                        {
                            schoolID.Add("0040");
                            schoolID.Add("0136");
                        }
                        CheckSchool = schoolID.ToArray();                        
                    }
                }                

                Model.Form.ConditionList.Clear();
                Model.Form.AddCondition("YEAR", CheckYEAR);
                Model.Form.AddCondition("SEMESTER", CheckSEMESTER);
                Model.Form.AddCondition("UKIND", CheckKind);
                Model.Form.AddCondition("UTYPE", CheckType);
                Model.Form.AddCondition("UNIVERSITY_ID", CheckSchool);
                //Model.Form.AddCondition("CLASS_ID", CheckClassName);
                Model.Form.AddCondition("DEPARTMENT_ID", CheckClassName);
                Model.Form.AddCondition("GRADE", CheckGrade);
                Model.Form.AddCondition("DEP_DET_TYPE", CheckDEP_DET);
                Model.Form.AddCondition("FILTER1", CheckFilter1);
                Model.Form.AddCondition("FILTER2", CheckFilter2);
                Model.Form.AddCondition("FILTER3", CheckFilter3);
                Model.Form.AddCondition("FILTER4", CheckFilter4);
                Model.Form.AddCondition("FILTER5", CheckFilter5);
                Model.Form.AddCondition("FILTER6", CheckFilter6);
                Model.Form.AddCondition("STATE", CheckState);
                Model.Form.AddCondition("NATION", CheckNation);
                Model.Form.AddCondition("STATIC_DNS", CheckStaticDNS);
                Model.Form.AddCondition("STATIC_LV", CheckStaticLV);
                Model.Form.AddCondition("RACE", CheckRace);
                //Model.Form.AddGroupColumns(CheckGroupby);
                Model.Form.Filter();
                //Model.FilterDataTable = Model.Form.FilterDataTable;
            }
            else
            {
                var filter = Model.MsterDataTable.AsEnumerable();
                //filter = (from x in filter orderby x.Field<String>("UNIVERSITY_ID") ascending select x);
                CurrentUserMgr IsHeipuser = new CurrentUserMgr();
                if (IsHeipuser.IsHeipTeam("整合平台"))
                {
                    if (CheckDataActive != null && CheckDataActive[0] != "")
                    {
                        filter = (from x in filter where GetResult(x, CheckDataActive, "ACTIVE") select x);
                    }                    
                }
                else
                {
                    CheckDataActive = new string[1];
                    CheckDataActive[0] = "Y";
                    filter = (from x in filter where GetResult(x, CheckDataActive, "ACTIVE") select x);
                }
                
                if (CheckYEAR != null && CheckYEAR[0] != "")
                    filter = (from x in filter where GetResult(x, CheckYEAR, "YEAR") select x);
                if (CheckSEMESTER != null && CheckSEMESTER[0] != "")
                    filter = (from x in filter where GetResult(x, CheckSEMESTER, "SEMESTER") select x);
                if (CheckKind != null && CheckKind[0] != "")
                    filter = (from x in filter where GetResult(x, CheckKind, "UKIND") select x);
                if (CheckType != null && CheckType[0] != "")
                    filter = (from x in filter where GetResult(x, CheckType, "UTYPE") select x);
                if (CheckSchool != null && CheckSchool[0] != "")
                    filter = (from x in filter where GetResult(x, CheckSchool, "UNIVERSITY_ID") select x);
                //if (CheckClassName != null && CheckClassName[0] != "")
                    //filter = (from x in filter where GetResult(x, CheckClassName, "CLASS_ID") select x);
                if (CheckClassName != null && CheckClassName[0] != "")
                    filter = (from x in filter where GetResult(x, CheckClassName, "DEPARTMENT_ID") select x);
                if (CheckGrade != null && CheckGrade[0] != "")
                    filter = (from x in filter where GetResult(x, CheckGrade, "GRADE") select x);
                if (CheckDEP_DET != null && CheckDEP_DET[0] != "")
                    filter = (from x in filter where GetResult(x, CheckDEP_DET, "DEP_DET_TYPE") select x);
                if (CheckFilter1 != null && CheckFilter1[0] != "")
                    filter = (from x in filter where GetResult(x, CheckFilter1, "FILTER1") select x);
                if (CheckFilter2 != null && CheckFilter2[0] != "")
                    filter = (from x in filter where GetResult(x, CheckFilter2, "FILTER2") select x);
                if (CheckFilter3 != null && CheckFilter3[0] != "")
                    filter = (from x in filter where GetResult(x, CheckFilter3, "FILTER3") select x);
                if (CheckFilter4 != null && CheckFilter4[0] != "")
                    filter = (from x in filter where GetResult(x, CheckFilter4, "FILTER4") select x);
                if (CheckFilter5 != null && CheckFilter5[0] != "")
                    filter = (from x in filter where GetResult(x, CheckFilter5, "FILTER5") select x);
                if (CheckFilter6 != null && CheckFilter6[0] != "")
                    filter = (from x in filter where GetResult(x, CheckFilter6, "FILTER6") select x);
                if (CheckState != null && CheckState[0] != "")
                    filter = (from x in filter where GetResult(x, CheckState, "STATE") select x);
                if (CheckNation != null && CheckNation[0] != "")
                    filter = (from x in filter where GetResult(x, CheckNation, "NATION") select x);
                if (CheckStaticDNS != null && CheckStaticDNS[0].ToString() != "")
                    filter = (from x in filter where GetResult(x, CheckStaticDNS, "STATIC_DNS") select x);
                if (CheckStaticLV != null && CheckStaticLV[0].ToString() != "")
                    filter = (from x in filter where GetResult(x, CheckStaticLV, "STATIC_LV") select x);
                if (CheckRace != null && CheckRace[0].ToString() != "")
                    filter = (from x in filter where GetResult(x, CheckRace, "RACE") select x);

                if (filter.ToList().Count == 0)
                {
                    DataTable Dt = Model.MsterDataTable.Copy();
                    Dt.Rows.Clear();
                    Model.Form.FilterDataTable = Dt;
                }
                else
                    Model.Form.FilterDataTable = filter.CopyToDataTable();
            }
            //Model.TotalResult = filter;

            Model.CheckYEAR = CheckYEAR;
            Model.CheckSEMESTER = CheckSEMESTER;
            Model.CheckKind = CheckKind;
            Model.CheckType = CheckType;
            Model.CheckSchool = CheckSchool;            
            Model.CheckClass = CheckClassName;
            Model.CheckDEP_DET_ID = CheckDEP_DET;
            Model.CheckGrade = CheckGrade;
            Model.CheckState = CheckState;
            Model.CheckNation = CheckNation;
            Model.CheckStaticLV = CheckStaticLV;
            Model.CheckStaticDNS = CheckStaticDNS;
            Model.CheckRace = CheckRace;
            Model.CheckFilter1 = CheckFilter1;
            Model.CheckFilter2 = CheckFilter2;
            Model.CheckFilter3 = CheckFilter3;
            Model.CheckFilter4 = CheckFilter4;
            Model.CheckFilter5 = CheckFilter5;
            Model.CheckFilter6 = CheckFilter6;

            ViewData["page"] = 1;

            #region 計算總數
            MathTotal(Model);
            #endregion
                        
            //設定分頁            
            //SetPaging(ref Model, 1);
            SetFormPaging(ref Model, 1, OrgPageSize);
            //Pager customPager = new Pager { PageIndex = 1, PageSize = 10, ItemTotalCount = Model.TotalResult.Count() };
            IPPager customPager = new IPPager { PageIndex = 1, PageSize = 10, ItemTotalCount = Model.Form.FilterDataTable.Rows.Count };
            ViewData["customPager"] = customPager;

            TempData[tableEngName] = Model;

            //記錄查詢那一表冊            
            UsingFormsLog(User.UserData.ID, selectExportSource(Model.TableEngName, null, false, Model.TableChgName, null));

            return PartialView("Static_Table", Model);
        }
        //記錄查詢那一表冊
        private void UsingFormsLog(string UserID, string RptName)
        {
            ConnDB objConn = new ConnDB();
            string Download_Key = objConn.GetKey("SEQ_RPT");
            string strSql = string.Format(@"INSERT INTO SYS_DOWNLOAD_LOG (DOWNLOAD_LOG_KEY, DOWNLOAD_LOG_SERIAL_KEY, USER_ID, IP_ADR, RPT_NAME, ACTIVE, TRX_DATE, TRX_USER_KEY, TRX_USER_SERIAL_KEY)
                                                                 VALUES ('{0}','{1}','{2}','{3}','{4}','{5}','{6}','{7}','{8}')", Download_Key, 1, UserID, Request.UserHostAddress, "查詢 " + RptName, "Y", DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss"), "AP", 1);
            Client.ActiveucClient.SQLExec(strSql);
        }
        #endregion

        private DataTable RPTO001()
        {
            string Sql = string.Format(@"
SELECT 
SUM(D_1_COUNT) AS D_1_COUNT
,SUM(D_2_COUNT) AS D_2_COUNT
,SUM(D_3_COUNT) AS D_3_COUNT
,SUM(D_1_COUNT)+SUM(D_2_COUNT)+SUM(D_3_COUNT) AS D_4_COUNT
,SUM(D_4_COUNT) AS D_5_COUNT
,SUM(D_5_COUNT) AS D_6_COUNT
,SUM(D_6_COUNT) AS D_7_COUNT
,SUM(D_4_COUNT)+SUM(D_5_COUNT)+SUM(D_6_COUNT) AS D_8_COUNT
 FROM (
SELECT  
CASE WHEN UNIVERSITY_KIND='Public' AND UNIVERSITY_TYPE='Reg' THEN SUM(COUNT) END AS D_1_COUNT
,CASE WHEN UNIVERSITY_KIND='Public' AND UNIVERSITY_TYPE='Tech' THEN SUM(COUNT) END AS D_2_COUNT
,CASE WHEN UNIVERSITY_KIND='Public' AND UNIVERSITY_TYPE='Air' THEN SUM(COUNT) END AS D_3_COUNT
,CASE WHEN UNIVERSITY_KIND='Private' AND UNIVERSITY_TYPE='Reg' THEN SUM(COUNT) END AS D_4_COUNT
,CASE WHEN UNIVERSITY_KIND='Private' AND UNIVERSITY_TYPE='Tech' THEN SUM(COUNT) END AS D_5_COUNT
,CASE WHEN UNIVERSITY_KIND='Private' AND UNIVERSITY_TYPE='Rel' THEN SUM(COUNT) END AS D_6_COUNT
FROM (
SELECT     
U.UNIVERSITY_KIND,
u.UNIVERSITY_TYPE,
COUNT(*) AS COUNT
FROM         
dbo.SYS_B_UNIVERSITY AS U 
WHERE not U.UNIVERSITY_TYPE = 'Mil' AND U.ACTIVE = 'Y'
GROUP BY 
u.UNIVERSITY_KIND, 
u.UNIVERSITY_TYPE) A
GROUP BY UNIVERSITY_KIND,UNIVERSITY_TYPE) A", "");
            DataTable dt = Client.ActiveucClient.GetDataReader(Sql);
            return dt;
        }

        private DataTable RPTO004()
        {
            string Sql = string.Format(@"

SELECT 
ISNULL(SUM(D_1_COUNT),0) AS D_1_COUNT
,ISNULL(SUM(D_2_COUNT),0) AS D_2_COUNT
,ISNULL(SUM(D_3_COUNT),0) AS D_3_COUNT
,ISNULL(SUM(D_4_COUNT),0) AS D_4_COUNT
,ISNULL(SUM(D_5_COUNT),0) AS D_5_COUNT
,ISNULL(SUM(D_6_COUNT),0) AS D_6_COUNT
,ISNULL(SUM(D_7_COUNT),0) AS D_7_COUNT
,ISNULL(SUM(D_8_COUNT),0) AS D_8_COUNT
,ISNULL(SUM(D_9_COUNT),0) AS D_9_COUNT
,ISNULL(SUM(D_10_COUNT),0) AS D_10_COUNT
,ISNULL(SUM(D_11_COUNT),0) AS D_11_COUNT
,ISNULL(SUM(D_12_COUNT),0) AS D_12_COUNT
,ISNULL(SUM(D_13_COUNT),0) AS D_13_COUNT
,ISNULL(SUM(D_14_COUNT),0) AS D_14_COUNT
,ISNULL(SUM(D_15_COUNT),0) AS D_15_COUNT
,ISNULL(SUM(D_16_COUNT),0) AS D_16_COUNT
,ISNULL(SUM(D_17_COUNT),0) AS D_17_COUNT
,ISNULL(SUM(D_18_COUNT),0) AS D_18_COUNT
,ISNULL(SUM(D_19_COUNT),0) AS D_19_COUNT
,ISNULL(SUM(D_20_COUNT),0) AS D_20_COUNT
FROM (
SELECT 
A.UNIVERSITY_TYPE,A.SORTING_CODE
,CASE WHEN SL.DATA_ID='N' AND UNIVERSITY_TYPE='Reg' THEN COUNT(A.UNIVERSITY_ID) END AS D_1_COUNT
,CASE WHEN SL.DATA_ID='M' AND UNIVERSITY_TYPE='Reg'THEN COUNT(A.UNIVERSITY_ID) END AS D_2_COUNT
,CASE WHEN SL.DATA_ID='S' AND UNIVERSITY_TYPE='Reg'THEN COUNT(A.UNIVERSITY_ID) END AS D_3_COUNT
,CASE WHEN SL.DATA_ID='E' AND UNIVERSITY_TYPE='Reg'THEN COUNT(A.UNIVERSITY_ID) END AS D_4_COUNT
,CASE WHEN SL.DATA_ID='O' AND UNIVERSITY_TYPE='Reg'THEN COUNT(A.UNIVERSITY_ID) END AS D_5_COUNT 
,CASE WHEN SL.DATA_ID='N' AND UNIVERSITY_TYPE='Tech' THEN COUNT(A.UNIVERSITY_ID) END AS D_6_COUNT
,CASE WHEN SL.DATA_ID='M' AND UNIVERSITY_TYPE='Tech'THEN COUNT(A.UNIVERSITY_ID) END AS D_7_COUNT
,CASE WHEN SL.DATA_ID='S' AND UNIVERSITY_TYPE='Tech'THEN COUNT(A.UNIVERSITY_ID) END AS D_8_COUNT
,CASE WHEN SL.DATA_ID='E' AND UNIVERSITY_TYPE='Tech'THEN COUNT(A.UNIVERSITY_ID) END AS D_9_COUNT
,CASE WHEN SL.DATA_ID='O' AND UNIVERSITY_TYPE='Tech'THEN COUNT(A.UNIVERSITY_ID) END AS D_10_COUNT 
,CASE WHEN SL.DATA_ID='N' AND UNIVERSITY_TYPE='Rel' THEN COUNT(A.UNIVERSITY_ID) END AS D_11_COUNT
,CASE WHEN SL.DATA_ID='M' AND UNIVERSITY_TYPE='Rel'THEN COUNT(A.UNIVERSITY_ID) END AS D_12_COUNT
,CASE WHEN SL.DATA_ID='S' AND UNIVERSITY_TYPE='Rel'THEN COUNT(A.UNIVERSITY_ID) END AS D_13_COUNT
,CASE WHEN SL.DATA_ID='E' AND UNIVERSITY_TYPE='Rel'THEN COUNT(A.UNIVERSITY_ID) END AS D_14_COUNT
,CASE WHEN SL.DATA_ID='O' AND UNIVERSITY_TYPE='Rel'THEN COUNT(A.UNIVERSITY_ID) END AS D_15_COUNT 
,CASE WHEN SL.DATA_ID='N' AND UNIVERSITY_TYPE='Air' THEN COUNT(A.UNIVERSITY_ID) END AS D_16_COUNT
,CASE WHEN SL.DATA_ID='M' AND UNIVERSITY_TYPE='Air'THEN COUNT(A.UNIVERSITY_ID) END AS D_17_COUNT
,CASE WHEN SL.DATA_ID='S' AND UNIVERSITY_TYPE='Air'THEN COUNT(A.UNIVERSITY_ID) END AS D_18_COUNT
,CASE WHEN SL.DATA_ID='E' AND UNIVERSITY_TYPE='Air'THEN COUNT(A.UNIVERSITY_ID) END AS D_19_COUNT
,CASE WHEN SL.DATA_ID='O' AND UNIVERSITY_TYPE='Air'THEN COUNT(A.UNIVERSITY_ID) END AS D_20_COUNT 
FROM (
SELECT * FROM (
SELECT U.UNIVERSITY_ID,U.UNIVERSITY_TYPE
,SL.DATA_ID AS CITY_ID,SL1.SORTING_CODE
, ROW_NUMBER() OVER(PARTITION BY U.UNIVERSITY_NAME ORDER BY U.UNIVERSITY_ID) AS SEQ
FROM SYS_B_UNIVERSITY U
LEFT JOIN SYS_B_UNIVERSITY_AREA A ON U.UNIVERSITY_KEY=A.UNIVERSITY_KEY
LEFT JOIN SSYS_COMBOBOX_LIST SL ON A.COUNTY_ID=SL.DATA_ID AND DATA_TYPE='CITY'
LEFT JOIN SSYS_COMBOBOX_LIST SL1 ON U.UNIVERSITY_TYPE=SL1.DATA_ID AND SL1.DATA_TYPE='UNIVERSITY_TYPE'
WHERE --A.UNIVERSITY_TYPE IN (0) AND 
U.UNIVERSITY_TYPE NOT IN ('Mil') AND U.ACTIVE = 'Y'
GROUP BY U.UNIVERSITY_ID
,A.UNIVERSITY_TYPE,SL.DATA_NAME,SL.DATA_ID ,SL1.SORTING_CODE
,U.UNIVERSITY_TYPE,U.UNIVERSITY_NAME
 ) A
WHERE A.SEQ =1 ) A 
LEFT JOIN  SSYS_COMBOBOX_LIST SL ON SUBSTRING(A.CITY_ID,1,1)=SL.DATA_ID AND DATA_TYPE='AREA'
GROUP BY SL.DATA_ID,A.UNIVERSITY_TYPE,A.SORTING_CODE)A", "");
            DataTable dt = Client.ActiveucClient.GetDataReader(Sql);
            return dt;
        }

        private DataTable RptStudent1_4()
        {
            string Sql=string.Format(@"SELECT
YEAR,SEMESTER,UNIVERSITY_ID,UKIND,UTYPE,S1.CLASS_ID,DC.CLASS_NAME,
D_1_COUNT,D_2_COUNT,D_3_COUNT,
SUM(D_8_COUNT) AS D_8_COUNT,SUM(D_9_COUNT) AS D_9_COUNT,SUM(D_10_COUNT) AS D_10_COUNT
FROM SYS_RPT_S1_SUM_VIEW S1
JOIN SSYS_COMBOBOX_LIST SN ON S1.HEIP_EDU_SYSTEM = SN.DATA_ID AND SN.DATA_TYPE = 'EDU_SYSTEM'
INNER JOIN SYS_DEP_CODE DC ON S1.CLASS_ID=DC.CLASS_ID
GROUP BY YEAR,SEMESTER,UNIVERSITY_ID,UKIND,UTYPE,S1.CLASS_ID,DC.CLASS_NAME,D_1_COUNT,D_2_COUNT,D_3_COUNT
ORDER BY UNIVERSITY_ID,YEAR,SEMESTER,S1.CLASS_ID","");
             DataTable dt = Client.ActiveucClient.GetDataReader(Sql);
            return dt;
        }

        private DataTable RptStudent1_5()
        {
            string Sql = string.Format(@"SELECT
YEAR,SEMESTER,UNIVERSITY_ID,UKIND,UTYPE,S1.CLASS_ID,DC.CLASS_NAME,
D_1_COUNT,D_2_COUNT,D_3_COUNT,HEIP_EDU_SYSTEM_NAME AS D_5_COUNT,
SUM(D_8_COUNT) AS D_8_COUNT,SUM(D_9_COUNT) AS D_9_COUNT,SUM(D_10_COUNT) AS D_10_COUNT
FROM SYS_RPT_S1_SUM_VIEW S1
JOIN SSYS_COMBOBOX_LIST SN ON S1.HEIP_EDU_SYSTEM = SN.DATA_ID AND SN.DATA_TYPE = 'EDU_SYSTEM'
INNER JOIN SYS_DEP_CODE DC ON S1.CLASS_ID=DC.CLASS_ID
GROUP BY YEAR,SEMESTER,UNIVERSITY_ID,UKIND,UTYPE,S1.CLASS_ID,DC.CLASS_NAME,HEIP_EDU_SYSTEM_NAME,D_1_COUNT,D_2_COUNT,D_3_COUNT
ORDER BY UNIVERSITY_ID,YEAR,SEMESTER,S1.CLASS_ID,HEIP_EDU_SYSTEM_NAME", "");
            DataTable dt = Client.ActiveucClient.GetDataReader(Sql);
            return dt;
        }

        private DataTable RptStudent1_6()
        {
            string Sql = string.Format(@"SELECT
YEAR,SEMESTER,UNIVERSITY_ID,UKIND,UTYPE,S1.CLASS_ID,DC.CLASS_NAME,
D_1_COUNT,D_2_COUNT,D_3_COUNT,SL1.DATA_NAME AS D_5_COUNT,
SUM(D_8_COUNT) AS D_8_COUNT,SUM(D_9_COUNT) AS D_9_COUNT,SUM(D_10_COUNT) AS D_10_COUNT
FROM SYS_RPT_S1_SUM_VIEW S1
INNER JOIN SYS_HEIP_EDU_SYSTEM SHE ON SHE.HEIP_EDU_SYSTEM_NAME=S1.HEIP_EDU_SYSTEM_NAME
INNER JOIN SSYS_COMBOBOX_LIST SL1 ON SHE.LEVEL=SL1.DATA_ID AND SL1.DATA_TYPE = 'LEVEL'
INNER JOIN SYS_DEP_CODE DC ON S1.CLASS_ID=DC.CLASS_ID
GROUP BY YEAR,SEMESTER,UNIVERSITY_ID,UKIND,UTYPE,S1.CLASS_ID,DC.CLASS_NAME,SL1.DATA_NAME,D_1_COUNT,D_2_COUNT,D_3_COUNT
ORDER BY UNIVERSITY_ID,YEAR,SEMESTER,S1.CLASS_ID,SL1.DATA_NAME", "");
            DataTable dt = Client.ActiveucClient.GetDataReader(Sql);
            return dt;
        }

        private DataTable RptStudent1_7()
        {
            string Sql = string.Format(@"SELECT
YEAR,SEMESTER,UNIVERSITY_ID,UKIND,UTYPE,
D_1_COUNT,D_2_COUNT,D_3_COUNT,SL1.DATA_NAME AS D_5_COUNT,
SUM(D_8_COUNT) AS D_8_COUNT,SUM(D_9_COUNT) AS D_9_COUNT,SUM(D_10_COUNT) AS D_10_COUNT
FROM SYS_RPT_S1_SUM_VIEW S1
INNER JOIN SYS_HEIP_EDU_SYSTEM SHE ON SHE.HEIP_EDU_SYSTEM_NAME=S1.HEIP_EDU_SYSTEM_NAME
INNER JOIN SSYS_COMBOBOX_LIST SL1 ON SHE.LEVEL=SL1.DATA_ID AND SL1.DATA_TYPE = 'LEVEL'
GROUP BY YEAR,SEMESTER,UNIVERSITY_ID,UKIND,UTYPE,SL1.DATA_NAME,D_1_COUNT,D_2_COUNT,D_3_COUNT
ORDER BY UNIVERSITY_ID,YEAR,SEMESTER,SL1.DATA_NAME", "");
            DataTable dt = Client.ActiveucClient.GetDataReader(Sql);
            return dt;
        }
        //校務類.就學優待減免學雜費補助統計表(全檔下載語法)
        private DataTable RptSchool11()
        {
            string Sql = string.Format(@"SELECT 
YEAR, SEMESTER, UNIVERSITY_ID, UKIND, UTYPE, UNIVERSITY_KIND AS D_1_COUNT, UNIVERSITY_TYPE AS D_2_COUNT, UNIVERSITY_NAME AS D_3_COUNT,
SUM(ISNULL(A_IN_COUNT,0)) AS D_5_COUNT
, SUM(ISNULL(A_IN_DOLLAR,0)) AS D_6_COUNT
, SUM(ISNULL(A_FULL_COUNT,0)) AS D_7_COUNT
, SUM(ISNULL(A_FULL_DOLLAR,0)) AS D_8_COUNT
,SUM(ISNULL(B_COUNT,0)) AS D_9_COUNT, SUM(ISNULL(B_DOLLAR,0)) AS D_10_COUNT
,SUM(ISNULL(G_COUNT,0)) AS D_11_COUNT, SUM(ISNULL(G_DOLLAR,0)) AS D_12_COUNT
,SUM(ISNULL(C_H_COUNT,0)) AS D_13_COUNT, SUM(ISNULL(C_H_DOLLAR,0)) AS D_14_COUNT, SUM(ISNULL(C_M_COUNT,0)) AS D_15_COUNT, SUM(ISNULL(C_M_DOLLAR,0)) AS D_16_COUNT
,SUM(ISNULL(C_L_COUNT,0)) AS D_17_COUNT, SUM(ISNULL(C_L_DOLLAR,0)) AS D_18_COUNT, SUM(ISNULL(D_H_COUNT,0)) AS D_19_COUNT, SUM(ISNULL(D_H_DOLLAR,0)) AS D_20_COUNT
,SUM(ISNULL(D_M_COUNT,0)) AS D_21_COUNT, SUM(ISNULL(D_M_DOLLAR,0)) AS D_22_COUNT, SUM(ISNULL(D_L_COUNT,0)) AS D_23_COUNT, SUM(ISNULL(D_L_DOLLAR,0)) AS D_24_COUNT,
SUM(ISNULL(E_COUNT,0)) AS D_25_COUNT, SUM(ISNULL(E_DOLLAR,0)) AS D_26_COUNT,
SUM(ISNULL(F_COUNT,0)) AS D_27_COUNT, SUM(ISNULL(F_DOLLAR,0)) AS D_28_COUNT,
SUM(ISNULL(H_COUNT,0)) AS D_29_COUNT, SUM(ISNULL(H_DOLLAR,0)) AS D_30_COUNT
,SUM(ISNULL(A_IN_COUNT,0) + ISNULL(A_FULL_COUNT,0) + ISNULL(B_COUNT,0) + ISNULL(C_H_COUNT,0) + ISNULL(C_M_COUNT,0) + ISNULL(C_L_COUNT,0) + ISNULL(D_H_COUNT,0) + ISNULL(D_M_COUNT,0) + ISNULL(D_L_COUNT,0) +
ISNULL(E_COUNT,0) + ISNULL(F_COUNT,0) + ISNULL(H_COUNT,0) + ISNULL(G_COUNT,0)) AS D_31_COUNT,
SUM(ISNULL(A_IN_DOLLAR,0) + ISNULL(A_FULL_DOLLAR,0) + ISNULL(B_DOLLAR,0) + ISNULL(C_H_DOLLAR,0) + ISNULL(C_M_DOLLAR,0) + ISNULL(C_L_DOLLAR,0) +
ISNULL(D_H_DOLLAR,0) + ISNULL(D_M_DOLLAR,0) + ISNULL(D_L_DOLLAR,0) + ISNULL(E_DOLLAR,0) + ISNULL(F_DOLLAR,0) + ISNULL(H_DOLLAR,0) + ISNULL(G_DOLLAR,0)) AS D_32_COUNT
FROM
(
	SELECT
	RM.YEAR, RM.SEMESTER, U.UNIVERSITY_ID, U.UNIVERSITY_KIND AS UKIND
	, CASE U.UNIVERSITY_TYPE WHEN 'Rel' THEN 'Reg' ELSE U.UNIVERSITY_TYPE END AS UTYPE
	, SL.DATA_NAME AS UNIVERSITY_KIND
	--, SL1.DATA_NAME AS UNIVERSITY_TYPE
	, CASE SL1.DATA_NAME WHEN '宗教研修學院' THEN '一般大學' ELSE SL1.DATA_NAME END AS UNIVERSITY_TYPE
	, U.UNIVERSITY_NAME
	,CASE WHEN S8.KIND = 'A' AND S8.TYPE = 'IN' THEN SUM(COUNT) END AS A_IN_COUNT,
	CASE WHEN S8.KIND = 'A' AND S8.TYPE = 'IN' THEN SUM(DOLLAR) END AS A_IN_DOLLAR,
	CASE WHEN S8.KIND = 'A' AND S8.TYPE = 'FULL' THEN SUM(COUNT) END AS A_FULL_COUNT,
	CASE WHEN S8.KIND = 'A' AND S8.TYPE = 'FULL' THEN SUM(DOLLAR) END AS A_FULL_DOLLAR,
	CASE WHEN S8.KIND = 'B' THEN SUM(COUNT) END AS B_COUNT,
	CASE WHEN S8.KIND = 'B' THEN SUM(DOLLAR) END AS B_DOLLAR,
	CASE WHEN S8.KIND = 'G' THEN SUM(COUNT) END AS G_COUNT,
	CASE WHEN S8.KIND = 'G' THEN SUM(DOLLAR) END AS G_DOLLAR,
	CASE WHEN S8.KIND = 'C' AND S8.TYPE = 'HEAVY' THEN SUM(S8.COUNT) END AS C_H_COUNT,
	CASE WHEN S8.KIND = 'C' AND S8.TYPE = 'HEAVY' THEN SUM(S8.DOLLAR) END AS C_H_DOLLAR,
	CASE WHEN S8.KIND = 'C' AND S8.TYPE = 'MIDDLE' THEN SUM(S8.COUNT) END AS C_M_COUNT,
	CASE WHEN S8.KIND = 'C' AND S8.TYPE = 'MIDDLE' THEN SUM(S8.DOLLAR) END AS C_M_DOLLAR,
	CASE WHEN S8.KIND = 'C' AND S8.TYPE = 'LIGHT' THEN SUM(S8.COUNT) END AS C_L_COUNT,
	CASE WHEN S8.KIND = 'C' AND S8.TYPE = 'LIGHT' THEN SUM(S8.DOLLAR) END AS C_L_DOLLAR,
	CASE WHEN S8.KIND = 'D' AND S8.TYPE = 'HEAVY' THEN SUM(S8.COUNT) END AS D_H_COUNT,
	CASE WHEN S8.KIND = 'D' AND S8.TYPE = 'HEAVY' THEN SUM(S8.DOLLAR) END AS D_H_DOLLAR,
	CASE WHEN S8.KIND = 'D' AND S8.TYPE = 'MIDDLE' THEN SUM(S8.COUNT) END AS D_M_COUNT,
	CASE WHEN S8.KIND = 'D' AND S8.TYPE = 'MIDDLE' THEN SUM(S8.DOLLAR) END AS D_M_DOLLAR,
	CASE WHEN S8.KIND = 'D' AND S8.TYPE = 'LIGHT' THEN SUM(S8.COUNT) END AS D_L_COUNT,
	CASE WHEN S8.KIND = 'D' AND S8.TYPE = 'LIGHT' THEN SUM(S8.DOLLAR) END AS D_L_DOLLAR,
	CASE WHEN S8.KIND = 'E' THEN SUM(S8.COUNT) END AS E_COUNT,
	CASE WHEN S8.KIND = 'E' THEN SUM(S8.DOLLAR) END AS E_DOLLAR,
	CASE WHEN S8.KIND = 'F' THEN SUM(S8.COUNT) END AS F_COUNT,
	CASE WHEN S8.KIND = 'F' THEN SUM(S8.DOLLAR) END AS F_DOLLAR,
	CASE WHEN S8.KIND = 'H' THEN SUM(S8.COUNT) END AS H_COUNT,
	CASE WHEN S8.KIND = 'H' THEN SUM(S8.DOLLAR) END AS H_DOLLAR
	FROM SYS_RPT_SCHOOL8 AS S8
	JOIN SYS_RPT_MST AS RM ON RM.RPT_MST_KEY = S8.RPT_MST_KEY
	JOIN SYS_B_UNIVERSITY U ON S8.UNIVERSITY_KEY = U.UNIVERSITY_KEY
	JOIN SSYS_COMBOBOX_LIST AS SL ON UPPER(U.UNIVERSITY_KIND) = SL.DATA_ID AND SL.DATA_TYPE = 'BUILD_TYPE'
	JOIN SSYS_COMBOBOX_LIST AS SL1 ON U.UNIVERSITY_TYPE = SL1.DATA_ID AND SL1.DATA_TYPE = 'UNIVERSITY_TYPE'
	WHERE U.ACTIVE = 'Y'
	GROUP BY
	RM.YEAR, RM.SEMESTER, U.UNIVERSITY_ID, U.UNIVERSITY_KIND, U.UNIVERSITY_TYPE, SL.DATA_NAME, SL1.DATA_NAME, U.UNIVERSITY_NAME, S8.KIND
	,S8.TYPE
)A
GROUP BY
YEAR, SEMESTER, UNIVERSITY_ID, UKIND, UTYPE, UNIVERSITY_KIND, UNIVERSITY_TYPE, UNIVERSITY_NAME
ORDER BY UNIVERSITY_ID,YEAR", "");
            DataTable dt = Client.ActiveucClient.GetDataReader(Sql);
            return dt;
        }

        private DataTable RptFinance20()
        {
            string Sql = string.Format(@"SELECT
YEAR,UNIVERSITY_ID,UKIND,UTYPE,
D_1_COUNT,D_2_COUNT,D_3_COUNT,
SUM(ISNULL(D_4_COUNT,0)) AS D_4_COUNT,SUM(ISNULL(D_5_COUNT,0)) AS D_5_COUNT,SUM(ISNULL(D_6_COUNT,0)) AS D_6_COUNT,
SUM(ISNULL(D_7_COUNT,0)) AS D_7_COUNT,SUM(ISNULL(D_8_COUNT,0)) AS D_8_COUNT,SUM(ISNULL(D_9_COUNT,0)) AS D_9_COUNT,
SUM(ISNULL(D_10_COUNT,0)) AS D_10_COUNT,SUM(ISNULL(D_11_COUNT,0)) AS D_11_COUNT,SUM(ISNULL(D_12_COUNT,0)) AS D_12_COUNT,
SUM(ISNULL(D_13_COUNT,0)) AS D_13_COUNT,SUM(ISNULL(D_14_COUNT,0)) AS D_14_COUNT,SUM(ISNULL(D_15_COUNT,0)) AS D_15_COUNT,
SUM(ISNULL(D_16_COUNT,0)) AS D_16_COUNT,SUM(ISNULL(D_17_COUNT,0)) AS D_17_COUNT,SUM(ISNULL(D_18_COUNT,0)) AS D_18_COUNT,
SUM(ISNULL(D_19_COUNT,0)) AS D_19_COUNT,SUM(ISNULL(D_20_COUNT,0)) AS D_20_COUNT,SUM(ISNULL(D_21_COUNT,0)) AS D_21_COUNT,
SUM(ISNULL(D_22_COUNT,0)) AS D_22_COUNT,SUM(ISNULL(D_23_COUNT,0)) AS D_23_COUNT,SUM(ISNULL(D_24_COUNT,0)) AS D_24_COUNT,
SUM(ISNULL(D_25_COUNT,0)) AS D_25_COUNT,SUM(ISNULL(D_26_COUNT,0)) AS D_26_COUNT,SUM(ISNULL(D_27_COUNT,0)) AS D_27_COUNT,
SUM(ISNULL(D_28_COUNT,0)) AS D_28_COUNT,SUM(ISNULL(D_29_COUNT,0)) AS D_29_COUNT,SUM(ISNULL(D_30_COUNT,0)) AS D_30_COUNT,
SUM(ISNULL(D_31_COUNT,0)) AS D_31_COUNT,SUM(ISNULL(D_32_COUNT,0)) AS D_32_COUNT,SUM(ISNULL(D_33_COUNT,0)) AS D_33_COUNT,
SUM(ISNULL(D_34_COUNT,0)) AS D_34_COUNT,SUM(ISNULL(D_35_COUNT,0)) AS D_35_COUNT,SUM(ISNULL(D_36_COUNT,0)) AS D_36_COUNT,
SUM(ISNULL(D_37_COUNT,0)) AS D_37_COUNT,SUM(ISNULL(D_38_COUNT,0)) AS D_38_COUNT,SUM(ISNULL(D_39_COUNT,0)) AS D_39_COUNT,
SUM(ISNULL(D_40_COUNT,0)) AS D_40_COUNT,SUM(ISNULL(D_41_COUNT,0)) AS D_41_COUNT
FROM
(
SELECT
YEAR, U.UNIVERSITY_ID, U.UNIVERSITY_KIND AS UKIND
, CASE U.UNIVERSITY_TYPE WHEN 'Rel' THEN 'Reg' ELSE U.UNIVERSITY_TYPE END AS UTYPE
, SL.DATA_NAME AS D_1_COUNT
, CASE SL1.DATA_NAME WHEN '宗教研修學院' THEN '一般大學' ELSE SL1.DATA_NAME END AS D_2_COUNT,
 U.UNIVERSITY_NAME AS D_3_COUNT,
CASE WHEN ITEM_NAME = 'A1' THEN SUM(DOLLAR) END AS D_4_COUNT,
CASE WHEN ITEM_NAME = 'B1' THEN SUM(DOLLAR) END AS D_5_COUNT,
CASE WHEN ITEM_NAME = 'A2' THEN SUM(DOLLAR) END AS D_6_COUNT,
CASE WHEN ITEM_NAME = 'B2' THEN SUM(DOLLAR) END AS D_7_COUNT,
CASE WHEN ITEM_NAME = 'A3' THEN SUM(DOLLAR) END AS D_8_COUNT,
CASE WHEN ITEM_NAME = 'B3' THEN SUM(DOLLAR) END AS D_9_COUNT,
CASE WHEN ITEM_NAME = 'A4' THEN SUM(DOLLAR) END AS D_10_COUNT,
CASE WHEN ITEM_NAME = 'B4' THEN SUM(DOLLAR) END AS D_11_COUNT,
CASE WHEN ITEM_NAME = 'A5' THEN SUM(DOLLAR) END AS D_12_COUNT,
CASE WHEN ITEM_NAME = 'B5' THEN SUM(DOLLAR) END AS D_13_COUNT,
CASE WHEN ITEM_NAME = 'A6' THEN SUM(DOLLAR) END AS D_14_COUNT,
CASE WHEN ITEM_NAME = 'B6' THEN SUM(DOLLAR) END AS D_15_COUNT,
CASE WHEN ITEM_NAME = 'A7' THEN SUM(DOLLAR) END AS D_16_COUNT,
CASE WHEN ITEM_NAME = 'B7' THEN SUM(DOLLAR) END AS D_17_COUNT,
CASE WHEN ITEM_NAME = 'A8' THEN SUM(DOLLAR) END AS D_18_COUNT,
CASE WHEN ITEM_NAME = 'B8' THEN SUM(DOLLAR) END AS D_19_COUNT,
CASE WHEN ITEM_NAME = 'A9' THEN SUM(DOLLAR) END AS D_20_COUNT,
CASE WHEN ITEM_NAME = 'B9' THEN SUM(DOLLAR) END AS D_21_COUNT,
CASE WHEN ITEM_NAME = 'A10' THEN SUM(DOLLAR) END AS D_22_COUNT,
CASE WHEN ITEM_NAME = 'B10' THEN SUM(DOLLAR) END AS D_23_COUNT,
CASE WHEN ITEM_NAME = 'A11' THEN SUM(DOLLAR) END AS D_24_COUNT,
CASE WHEN ITEM_NAME = 'B11' THEN SUM(DOLLAR) END AS D_25_COUNT,
CASE WHEN ITEM_NAME = 'A12' THEN SUM(DOLLAR) END AS D_26_COUNT,
CASE WHEN ITEM_NAME = 'B12' THEN SUM(DOLLAR) END AS D_27_COUNT,
CASE WHEN ITEM_NAME = 'A13' THEN SUM(DOLLAR) END AS D_28_COUNT,
CASE WHEN ITEM_NAME = 'B13' THEN SUM(DOLLAR) END AS D_29_COUNT,
CASE WHEN ITEM_NAME = 'A14' THEN SUM(DOLLAR) END AS D_30_COUNT,
CASE WHEN ITEM_NAME = 'B14' THEN SUM(DOLLAR) END AS D_31_COUNT,
CASE WHEN ITEM_NAME = 'A15' THEN SUM(DOLLAR) END AS D_32_COUNT,
CASE WHEN ITEM_NAME = 'B15' THEN SUM(DOLLAR) END AS D_33_COUNT,
CASE WHEN ITEM_NAME = 'A16' THEN SUM(DOLLAR) END AS D_34_COUNT,
CASE WHEN ITEM_NAME = 'B16' THEN SUM(DOLLAR) END AS D_35_COUNT,
CASE WHEN ITEM_NAME = 'A17' THEN SUM(DOLLAR) END AS D_36_COUNT,
CASE WHEN ITEM_NAME = 'B17' THEN SUM(DOLLAR) END AS D_37_COUNT,
CASE WHEN ITEM_NAME = 'A18' THEN SUM(DOLLAR) END AS D_38_COUNT,
CASE WHEN ITEM_NAME = 'B18' THEN SUM(DOLLAR) END AS D_39_COUNT,
CASE WHEN ITEM_NAME = 'A19' THEN SUM(DOLLAR) END AS D_40_COUNT,
CASE WHEN ITEM_NAME = 'B19' THEN SUM(DOLLAR) END AS D_41_COUNT
FROM SYS_RPT_FINANCIAL8 S8
JOIN SYS_RPT_MST AS RM ON RM.RPT_MST_KEY = S8.RPT_MST_KEY
JOIN SYS_B_UNIVERSITY U ON S8.UNIVERSITY_KEY = U.UNIVERSITY_KEY
JOIN SSYS_COMBOBOX_LIST AS SL ON UPPER(U.UNIVERSITY_KIND) = SL.DATA_ID AND SL.DATA_TYPE = 'BUILD_TYPE'
JOIN SSYS_COMBOBOX_LIST AS SL1 ON U.UNIVERSITY_TYPE = SL1.DATA_ID AND SL1.DATA_TYPE = 'UNIVERSITY_TYPE'
WHERE U.ACTIVE = 'Y' and U.UNIVERSITY_TYPE NOT IN ('Air')
GROUP BY
YEAR, U.UNIVERSITY_ID, U.UNIVERSITY_KIND, U.UNIVERSITY_TYPE, SL.DATA_NAME, SL1.DATA_NAME, U.UNIVERSITY_NAME, ITEM_NAME
)
A
WHERE D_4_COUNT != 0 OR D_5_COUNT != 0 OR D_6_COUNT != 0 OR D_7_COUNT != 0 OR D_8_COUNT != 0 OR D_9_COUNT != 0 OR D_10_COUNT != 0 OR D_11_COUNT != 0
OR D_12_COUNT != 0 OR D_13_COUNT != 0 OR D_14_COUNT != 0 OR D_15_COUNT != 0 OR D_16_COUNT != 0 OR D_17_COUNT != 0 OR D_18_COUNT != 0
OR D_19_COUNT != 0 OR D_20_COUNT != 0 OR D_21_COUNT != 0 OR D_22_COUNT != 0 OR D_23_COUNT != 0 OR D_24_COUNT != 0 OR D_25_COUNT != 0
OR D_26_COUNT != 0 OR D_27_COUNT != 0 OR D_28_COUNT != 0 OR D_29_COUNT != 0 OR D_30_COUNT != 0 OR D_31_COUNT != 0 OR D_32_COUNT != 0
OR D_33_COUNT != 0 OR D_34_COUNT != 0 OR D_35_COUNT != 0 OR D_36_COUNT != 0 OR D_37_COUNT != 0 OR D_38_COUNT != 0 OR D_39_COUNT != 0
OR D_40_COUNT != 0 OR D_41_COUNT != 0
GROUP BY
YEAR,UNIVERSITY_ID,UKIND,UTYPE,D_1_COUNT,D_2_COUNT,D_3_COUNT
ORDER BY UNIVERSITY_ID,YEAR", "");
            DataTable dt = Client.ActiveucClient.GetDataReader(Sql);
            return dt;
        }
        
        #region 其他類        
        public ActionResult AccountSchoolKindTypeTable3()
        {
            return View();
        }

        public ActionResult AccountSchoolKindTypeTable4()
        {
            return View();
        }

        public ActionResult AccountSchoolAreaTypeTable3()
        {
            return View();
        }
        #endregion
        
        #endregion

        #region 繪圖區
        [CreateMenu]
        public ActionResult Composite_Chart(string ChartType, string tableEngName)
        {
            IP_Web.Models.ChartQueryViewModels Model = new ChartQueryViewModels();

            if (TempData["Composite_Chart"] != null)
            {
                Model = TempData["Composite_Chart"] as ChartQueryViewModels; ;
            }

            //針對refection使用
            tableEngName = tableEngName.Replace("-", "_");

            GetCompositeChartModelInterface ObjectChartMethod = new GetCompositeChartModelInterface(ChartType, Model, tableEngName);

            System.Web.UI.DataVisualization.Charting.Chart c = SelectS1_ChartFormat(Model, ChartType);

            TempData["Composite_Chart"] = Model;

            return Content(ChartModelHelperForComposite.ReturnChartView(c));
        }

        private System.Web.UI.DataVisualization.Charting.Chart SelectS1_ChartFormat(ChartQueryViewModels Model, string ChartType)
        {
            Stopwatch sw1 = new Stopwatch();
            sw1.Reset();
            sw1.Start();
            string ChartTitle = string.Empty;
            System.Web.UI.DataVisualization.Charting.Chart chart = ChartModelHelperForComposite.BuildSeriesChart(ChartType, ChartTitle);

            switch (ChartType)
            {
                case "Line":
                    #region 畫折線圖
                    var result = Model.TotalResult_Round1;

                    var filter = (from x in result select x.D_1_COUNT).Distinct();
                    foreach (var seriesName in filter)
                    {
                        Series AddNew = new Series(seriesName.ToString());
                        //隱藏預設的Legend Item
                        AddNew.IsVisibleInLegend = false;
                        chart.Series.Add(AddNew);
                    }


                    #region 自訂圖例
                    chart.Legends["圖例"].Docking = Docking.Right;
                    chart.Legends["圖例"].Alignment = StringAlignment.Center;
                    chart.Legends["圖例"].IsEquallySpacedItems = true;
                    // Disable auto-fitting of the legend text
                    chart.Legends["圖例"].IsTextAutoFit = false;
                    //// Set new legend text font
                    chart.Legends["圖例"].Font = new Font("Trebuchet MS", 10);


                    int markerstyleIndexForLegends = 0;
                    foreach (var seriesName in chart.Series)
                    {
                        LegendItem l_customItem = new LegendItem { Name = seriesName.Name };

                        l_customItem.Cells.Add(new LegendCell() { CellType = LegendCellType.SeriesSymbol });
                        l_customItem.Cells.Add(new LegendCell() { CellType = LegendCellType.Text, Text = seriesName.Name, Alignment = ContentAlignment.TopLeft });

                        l_customItem.Color = ChartModelHelperForComposite.ReturnColor(seriesName.Name);

                        l_customItem.ImageStyle = LegendImageStyle.Line;                        
                        //l_customItem.MarkerStyle = MarkerStyle.Circle;
                        //設定數列上的marker
                        l_customItem.MarkerStyle = ChartModelHelperForComposite.WhichMarker(markerstyleIndexForLegends);
                        l_customItem.MarkerSize = 10;

                        l_customItem.MarkerColor = ChartModelHelperForComposite.ReturnColor(seriesName.Name);
                        chart.Legends["圖例"].CustomItems.Add(l_customItem);

                        markerstyleIndexForLegends++;
                    }


                    #endregion


                    //針對每個Series塞值
                    foreach (var seriesName in chart.Series)
                    {
                        chart.Series[seriesName.Name].YValuesPerPoint = 3;
                        foreach (var item in result)
                        {
                            string ukindutype = item.D_1_COUNT;

                            //依據SeriesName填入相對應的值
                            if (seriesName.Name == ukindutype)
                            {
                                ArrayList a = new ArrayList();
                                if (item.SEMESTER == "0")
                                {
                                    a.Add(item.D_10_COUNT);
                                    a.Add(item.YEAR);
                                    a.Add(item.SEMESTER);
                                    chart.Series[ukindutype].Points.AddXY(item.YEAR, a.ToArray());
                                }
                                else
                                {
                                    a.Add(item.D_10_COUNT);
                                    a.Add(item.YEAR);
                                    a.Add(item.SEMESTER);

                                    chart.Series[ukindutype].Points.AddXY(item.SEMESTER, a.ToArray());
                                }
                                chart.Series[ukindutype].LabelFormat = "{0:#,##0.#####}";
                                //顯示圖的數據            
                                chart.Series[ukindutype].IsValueShownAsLabel = true;
                                chart.Series[ukindutype].ChartType = SeriesChartType.Line;
                                //chart.Series[ukindutype].MarkerStyle = MarkerStyle.Circle;                                
                            }
                        }
                    }

                    int markerstyleIndexForSeries = 0;
                    foreach (var seriesName in chart.Series)
                    {
                        //設定數列上的marker
                        chart.Series[seriesName.Name].MarkerStyle = ChartModelHelperForComposite.WhichMarker(markerstyleIndexForSeries);
                        chart.Series[seriesName.Name].MarkerSize = 10;
                        //設定折線圖的粗細
                        chart.Series[seriesName.Name].BorderWidth = 2;
                        markerstyleIndexForSeries++;
                    }

                    //string uniteForLine = "-" + new GetChartUnitForComposite().MethodGetChartUnitForComposite(Model.TableEngName) + "：";
                    foreach (var seriesName in chart.Series)
                    {                        
                        foreach (var item in result)
                        {
                            string ukindutype = item.D_1_COUNT;

                            //依據SeriesName設定相對應的ToolTip
                            if (seriesName.Name == ukindutype)
                            {
                                var points = seriesName.Points;
                                foreach (var p in points)
                                {
                                    switch (p.AxisLabel)
                                    {
                                        case "1":
                                            p.AxisLabel = p.YValues[1] + "." + p.YValues[2];
                                            break;
                                        case "2":
                                            p.AxisLabel = p.YValues[1] + "." + p.YValues[2];
                                            break;
                                    }
                                    p.ToolTip = p.AxisLabel + item.D_1_COUNT + "：#VALY{#,##0.#####}";
                                }
                            }
                        }
                        //chart.Series[seriesName.Name].SmartLabelStyle.Enabled = true;                                        
                        //chart.Series[seriesName.Name].SmartLabelStyle.AllowOutsidePlotArea = LabelOutsidePlotAreaStyle.No;
                        //chart.Series[seriesName.Name].SmartLabelStyle.MovingDirection = LabelAlignmentStyles.Top;
                    }
                    
                    #region 設定X,Y軸、Line Chart的標題

                    int indexSting = Model.TableChgName.IndexOf('.');
                    string tSting = Model.TableChgName.Substring(indexSting + 1);
                    if (tSting.Contains("("))
                    {
                        int endindexString = tSting.IndexOf('(');
                        string replaceString = tSting.Substring(endindexString);
                        tSting = tSting.Replace(replaceString, "");
                    }

                    string unitForLineTitle = new GetChartUnitForComposite().MethodGetChartUnitForComposite(Model.TableEngName);
                    chart.ChartAreas[0].AxisY.Title = "單位：" + unitForLineTitle;
                    chart.Titles[0].Text = "歷年" + tSting;
                    Model.LineChartTitle = chart.Titles[0].Text;

                    string SecondForLineTitle = new GetChartTitleForComposite().MethodGetChartTitle(Model.TableEngName, "Line");
                    chart.Titles[0].Text = "歷年" + tSting + "-\n" + SecondForLineTitle + "(單位：" + unitForLineTitle + ")";                    
                    
                    Model.LineChartTitle = chart.Titles[0].Text;

                    chart.ChartAreas[0].AxisY.TextOrientation = System.Web.UI.DataVisualization.Charting.TextOrientation.Stacked;
                    if (chart.Series[0].Points[0].AxisLabel.ToString().Contains("."))
                    {
                        chart.ChartAreas[0].AxisX.Title = "單位：學期";
                    }
                    else
                    {
                        chart.ChartAreas[0].AxisX.Title = "單位：學年度";
                    }

                    chart.ChartAreas[0].AxisX.TextOrientation = System.Web.UI.DataVisualization.Charting.TextOrientation.Horizontal;
                    #endregion

                    #region 自訂PointColor
                    int iLine = 0;
                    foreach (var seriesName in chart.Series)
                    {
                        foreach (var p in seriesName.Points)
                        {
                            p.Color = ChartModelHelperForComposite.ReturnColor(seriesName.Name);
                        }
                        iLine++;
                    }
                    #endregion

                    #endregion
                    break;
                case "Combine":
                    #region 畫折線&長條圖
                    var Combine = Model.TotalResult_Round1;

                    var filterCombine = (from x in Combine select x.D_1_COUNT).Distinct();
                    foreach (var seriesName in filterCombine)
                    {
                        Series AddNew = new Series(seriesName.ToString());
                        //隱藏預設的Legend Item
                        AddNew.IsVisibleInLegend = false;
                        chart.Series.Add(AddNew);
                    }


                    #region 自訂圖例
                    chart.Legends["圖例"].Docking = Docking.Right;
                    chart.Legends["圖例"].Alignment = StringAlignment.Center;
                    chart.Legends["圖例"].IsEquallySpacedItems = true;
                    // Disable auto-fitting of the legend text
                    chart.Legends["圖例"].IsTextAutoFit = false;
                    //// Set new legend text font
                    chart.Legends["圖例"].Font = new Font("Trebuchet MS", 9);

                    foreach (var seriesName in chart.Series)
                    {
                        LegendItem l_customItem = new LegendItem { Name = seriesName.Name };

                        l_customItem.Cells.Add(new LegendCell() { CellType = LegendCellType.SeriesSymbol });
                        l_customItem.Cells.Add(new LegendCell() { CellType = LegendCellType.Text, Text = seriesName.Name, Alignment = ContentAlignment.TopLeft });

                        l_customItem.Color = ChartModelHelperForComposite.ReturnColor(seriesName.Name);

                        if (seriesName.Name == "總比率")
                            l_customItem.ImageStyle = LegendImageStyle.Line;
                        else
                            l_customItem.ImageStyle = LegendImageStyle.Rectangle;

                        l_customItem.MarkerStyle = MarkerStyle.Circle;
                        l_customItem.MarkerSize = 9;
                        l_customItem.MarkerColor = ChartModelHelperForComposite.ReturnColor(seriesName.Name);
                        chart.Legends["圖例"].CustomItems.Add(l_customItem);
                    }
                    #endregion

                    //針對每個Series塞值
                    foreach (var seriesName in chart.Series)
                    {
                        chart.Series[seriesName.Name].YValuesPerPoint = 3;
                        foreach (var item in Combine)
                        {
                            string ukindutype = item.D_1_COUNT;

                            //依據SeriesName填入相對應的值
                            if (seriesName.Name == ukindutype)
                            {
                                ArrayList a = new ArrayList();
                                if (item.SEMESTER == "0")
                                {
                                    a.Add(item.D_10_COUNT);
                                    a.Add(item.YEAR);
                                    a.Add(item.SEMESTER);
                                    chart.Series[ukindutype].Points.AddXY(item.YEAR, a.ToArray());
                                }
                                else
                                {
                                    a.Add(item.D_10_COUNT);
                                    a.Add(item.YEAR);
                                    a.Add(item.SEMESTER);

                                    chart.Series[ukindutype].Points.AddXY(item.SEMESTER, a.ToArray());
                                }
                                chart.Series[ukindutype].LabelFormat = "{0:#,##0.#####}";
                                //顯示圖的數據            
                                chart.Series[ukindutype].IsValueShownAsLabel = true;
                                if (ukindutype == "總比率")
                                {
                                    chart.Series[ukindutype].ChartType = SeriesChartType.Line;
                                    chart.Series[ukindutype].MarkerStyle = MarkerStyle.Circle;
                                    chart.Series[ukindutype].MarkerSize = 10;
                                    //設定圖數據樣式
                                    chart.Series[ukindutype].Font = new Font("Trebuchet MS", 9);
                                    chart.Series[ukindutype].LabelForeColor = Color.Purple;
                                    //設定折線圖的粗細
                                    chart.Series[ukindutype].BorderWidth = 2;
                                }
                                else
                                    chart.Series[ukindutype].ChartType = SeriesChartType.Column;
                            }
                        }
                    }

                    //string uniteForLine = "-" + new GetChartUnitForComposite().MethodGetChartUnitForComposite(Model.TableEngName) + "：";
                    foreach (var seriesName in chart.Series)
                    {
                        foreach (var item in Combine)
                        {
                            string ukindutype = item.D_1_COUNT;

                            //依據SeriesName設定相對應的ToolTip
                            if (seriesName.Name == ukindutype)
                            {
                                var points = seriesName.Points;
                                foreach (var p in points)
                                {
                                    switch (p.AxisLabel)
                                    {
                                        case "1":
                                            p.AxisLabel = p.YValues[1] + "." + p.YValues[2];
                                            break;
                                        case "2":
                                            p.AxisLabel = p.YValues[1] + "." + p.YValues[2];
                                            break;
                                    }
                                    p.ToolTip = p.AxisLabel + item.D_1_COUNT + "：#VALY{#,##0.#####}";
                                    //設定數據僅呈現在數列的上方
                                    p["LabelStyle"] = "Top";
                                }
                            }
                        }
                        //chart.Series[seriesName.Name].SmartLabelStyle.Enabled = true;
                        //chart.Series[seriesName.Name].SmartLabelStyle.AllowOutsidePlotArea = LabelOutsidePlotAreaStyle.No;
                        //chart.Series[seriesName.Name].SmartLabelStyle.MovingDirection = LabelAlignmentStyles.Top;
                    }

                    #region 設定X,Y軸、Chart的標題

                    int indexStingForCombine = Model.TableChgName.IndexOf('.');
                    string tStingForCombine = Model.TableChgName.Substring(indexStingForCombine + 1);
                    if (tStingForCombine.Contains("("))
                    {
                        int endindexString = tStingForCombine.IndexOf('(');
                        string replaceString = tStingForCombine.Substring(endindexString);
                        tStingForCombine = tStingForCombine.Replace(replaceString, "");
                    }

                    string unitForCombineTitle = new GetChartUnitForComposite().MethodGetChartUnitForComposite(Model.TableEngName);
                    string ForCombineTitle = new GetChartTitleForComposite().MethodGetChartTitle(Model.TableEngName, "Combine");

                    chart.ChartAreas[0].AxisY.Title = "單位：" + unitForCombineTitle;
                    chart.Titles[0].Text = "歷年" + tStingForCombine;
                    Model.LineChartTitle = chart.Titles[0].Text;
                    chart.Titles[0].Text = "歷年" + tStingForCombine + "-\n" + ForCombineTitle + "(單位：" + unitForCombineTitle + ")";
                    Model.LineChartTitle = chart.Titles[0].Text;

                    chart.ChartAreas[0].AxisY.TextOrientation = System.Web.UI.DataVisualization.Charting.TextOrientation.Stacked;
                    if (chart.Series[0].Points[0].AxisLabel.ToString().Contains("."))
                    {
                        chart.ChartAreas[0].AxisX.Title = "單位：學期";
                    }
                    else
                    {
                        chart.ChartAreas[0].AxisX.Title = "單位：學年度";
                    }

                    chart.ChartAreas[0].AxisX.TextOrientation = System.Web.UI.DataVisualization.Charting.TextOrientation.Horizontal;
                    #endregion

                    #region 自訂PointColor
                    int iCombine = 0;
                    foreach (var seriesName in chart.Series)
                    {
                        foreach (var p in seriesName.Points)
                        {
                            p.Color = ChartModelHelperForComposite.ReturnColor(seriesName.Name);
                        }
                        iCombine++;
                    }
                    #endregion

                    #endregion
                    break;
                default:
                    #region 畫長條圖

                    chart.ChartAreas[0].Area3DStyle.Enable3D = false;
                    chart.ChartAreas[0].Area3DStyle.Inclination = 0;
                    // Set rotational angles
                    chart.ChartAreas[0].Area3DStyle.Rotation = 0;

                    chart.ChartAreas[0].Area3DStyle.LightStyle = LightStyle.None;

                    // Show chart with right-angled axes
                    chart.ChartAreas[0].Area3DStyle.IsRightAngleAxes = true;

                    IQueryable<ChartOutputFormat> result_Bar;
                    result_Bar = Model.TotalResult_Round1;


                    #region BAR存在多個數列
                    var Barfilter = (from x in result_Bar select x.D_1_COUNT).Distinct();
                    //建立多個數列
                    foreach (var seriesName in Barfilter)
                    {
                        Series AddNew = new Series(seriesName.ToString());
                        //隱藏預設的Legend Item
                        AddNew.IsVisibleInLegend = false;
                        chart.Series.Add(AddNew);
                    }
                    //針對多個Series塞值
                    foreach (var seriesName in chart.Series)
                    {
                        chart.Series[seriesName.Name].YValuesPerPoint = 3;

                        foreach (var item in result_Bar)
                        {
                            string SeriesKind = item.D_1_COUNT;
                            //依據SeriesName填入相對應的值
                            if (seriesName.Name == SeriesKind)
                            {
                                ArrayList a = new ArrayList();
                                if (item.SEMESTER == "0")
                                {
                                    a.Add(item.D_10_COUNT);
                                    a.Add(item.YEAR);
                                    a.Add(item.SEMESTER);
                                    chart.Series[seriesName.Name].Points.AddXY(item.YEAR, a.ToArray());
                                }
                                else
                                {
                                    a.Add(item.D_10_COUNT);
                                    a.Add(item.YEAR);
                                    a.Add(item.SEMESTER);

                                    chart.Series[seriesName.Name].Points.AddXY(item.SEMESTER, a.ToArray());
                                }

                                //chart.Series[seriesName.Name].Points.AddXY(item.YEAR, item.D_10_COUNT);

                                chart.Series[seriesName.Name].Label = "#VALY{#,##0.#####}";
                                //chart.Series[seriesName.Name].SmartLabelStyle.Enabled = true;
                                //chart.Series[seriesName.Name].SmartLabelStyle.AllowOutsidePlotArea = LabelOutsidePlotAreaStyle.No;
                                //chart.Series[seriesName.Name].SmartLabelStyle.MovingDirection = LabelAlignmentStyles.Top;

                                //顯示圖的數據            
                                chart.Series[seriesName.Name].IsValueShownAsLabel = true;
                                chart.Series[seriesName.Name].ChartType = SeriesChartType.StackedColumn100;
                                //設定bar的寬度
                                chart.Series[seriesName.Name]["PointWidth"] = "0.4";

                                //設定圖數據樣式
                                chart.Series[seriesName.Name].Font = new Font("Times New Roman", 20);
                            }

                        }
                    }

                    //string UnitForBarNSeries = "-" + new GetChartUnitForComposite().MethodGetChartUnitForComposite(Model.TableEngName) + "：";
                    //設定多個Series之ToolTip
                    //string uniteForLine = "-" + new GetChartUnitForComposite().MethodGetChartUnitForComposite(Model.TableEngName) + "：";
                    foreach (var seriesName in chart.Series)
                    {
                        foreach (var item in result_Bar)
                        {
                            string ukindutype = item.D_1_COUNT;

                            //依據SeriesName設定相對應的ToolTip
                            if (seriesName.Name == ukindutype)
                            {
                                var points = seriesName.Points;
                                foreach (var p in points)
                                {
                                    switch (p.AxisLabel)
                                    {
                                        case "1":
                                            p.AxisLabel = p.YValues[1] + "." + p.YValues[2];
                                            break;
                                        case "2":
                                            p.AxisLabel = p.YValues[1] + "." + p.YValues[2];
                                            break;
                                    }
                                    p.ToolTip = p.AxisLabel + item.D_1_COUNT + "：#VALY{#,##0.#####}";
                                }
                            }
                        }
                        //chart.Series[seriesName.Name].SmartLabelStyle.Enabled = true;
                        //chart.Series[seriesName.Name].SmartLabelStyle.AllowOutsidePlotArea = LabelOutsidePlotAreaStyle.No;
                        //chart.Series[seriesName.Name].SmartLabelStyle.MovingDirection = LabelAlignmentStyles.Left;
                    }

                    //foreach (var seriesName in chart.Series)
                    //{
                    //    var Tpoints = chart.Series[seriesName.Name].Points;

                    //    foreach (var p in Tpoints)
                    //    {
                    //        p.ToolTip = seriesName.Name + "：#VALY{#,##0.#####}";
                    //    }
                    //}

                    #region 自訂Bar(多數列)PointColor
                    foreach (var seriesName in chart.Series)
                    {
                        foreach (var p in seriesName.Points)
                        {
                            p.Color = ChartModelHelperForComposite.ReturnColor(seriesName.Name);                            
                        }
                        chart.Series[seriesName.Name].BackSecondaryColor = Color.White;
                        //漸層
                        //chart.Series[seriesName.Name].BackGradientStyle = GradientStyle.DiagonalLeft;
                    }
                    #endregion

                    #region 自訂Bar(多數列)圖例
                    chart.Legends["圖例"].Docking = Docking.Right;
                    chart.Legends["圖例"].Alignment = StringAlignment.Center;
                    chart.Legends["圖例"].IsEquallySpacedItems = true;
                    // Disable auto-fitting of the legend text
                    chart.Legends["圖例"].IsTextAutoFit = false;
                    //// Set new legend text font
                    chart.Legends["圖例"].Font = new Font("Trebuchet MS", 9);


                    foreach (var seriesName in chart.Series)
                    {
                        LegendItem l_customItem = new LegendItem { Name = seriesName.Name };

                        l_customItem.Cells.Add(new LegendCell() { CellType = LegendCellType.SeriesSymbol });
                        l_customItem.Cells.Add(new LegendCell() { CellType = LegendCellType.Text, Text = seriesName.Name, Alignment = ContentAlignment.TopLeft });
                        
                        l_customItem.Color = ChartModelHelperForComposite.ReturnColor(seriesName.Name);

                        //l_customItem.ImageStyle = LegendImageStyle.Marker;
                        //l_customItem.MarkerStyle = MarkerStyle.Square;
                        l_customItem.MarkerSize = 9;
                        l_customItem.MarkerColor = ChartModelHelperForComposite.ReturnColor(seriesName.Name);
                        //l_customItem.BackGradientStyle = GradientStyle.DiagonalLeft;
                        //l_customItem.BackSecondaryColor = Color.White;
                        chart.Legends["圖例"].CustomItems.Add(l_customItem);
                    }
                    chart.Legends["圖例"].Enabled = true;

                    #endregion
                    #endregion

                    #region 設定X,Y軸的標題

                    string unitForBar = new GetChartUnitForComposite().MethodGetChartUnitForComposite(Model.TableEngName);                    
                    string ForBarTitle = new GetChartTitleForComposite().MethodGetChartTitle(Model.TableEngName, "Bar");
                    
                    chart.ChartAreas[0].AxisY.Title = "單位：" + unitForBar;
                    //}
                    chart.ChartAreas[0].AxisY.TextOrientation = System.Web.UI.DataVisualization.Charting.TextOrientation.Stacked;

                    chart.ChartAreas[0].AxisX.Title = "單位：學年度";
                    chart.ChartAreas[0].AxisX.TextOrientation = System.Web.UI.DataVisualization.Charting.TextOrientation.Horizontal;
                    #endregion

                    //擷取ChartTitle
                    int indexStingForBar = Model.TableChgName.IndexOf('.');
                    string tStingForBar = Model.TableChgName.Substring(indexStingForBar + 1);

                    chart.Titles[0].Text = "歷年" + tStingForBar + "-\n" + ForBarTitle + "(單位：" + unitForBar + ")";
                    Model.LineChartTitle = chart.Titles[0].Text;
                    Model.BarPieChartTitle = chart.Titles[0].Text;

                    #endregion
                    break;
            }

            sw1.Stop();
            string result1 = sw1.Elapsed.TotalMilliseconds.ToString();
            return chart;
        }
        #endregion

        #region 表格For繪圖區
        public ActionResult Composite_Table(string ChartType, string tableEngName)
        {
            IP_Web.Models.BrowseViewModels Model1 = new BrowseViewModels();

            if (TempData[tableEngName] != null)
                Model1 = TempData[tableEngName] as BrowseViewModels;

            IP_Web.Models.ChartQueryViewModels Model2 = new ChartQueryViewModels();

            if (TempData["Composite_Chart"] != null)
            {
                Model2 = TempData["Composite_Chart"] as ChartQueryViewModels; ;
            }

            //Model1.PagerResult = Model2.TotalResult_Round1;
                        
            TempData[tableEngName] = Model1;

            TempData["Composite_Chart"] = Model2;

            switch (ChartType)
            {
                case "Line":
                    return PartialView("~/Views/Chart/TableForLineChart.cshtml", Model1);
                case "Bar":
                    return PartialView("~/Views/Chart/TableForBarChart.cshtml", Model1);
                default:
                    return PartialView("~/Views/Chart/TableForCombineChart.cshtml", Model1);
            }
            //return PartialView("TableForLineChart", Model);
        }
        #endregion

        #region 動態欄位測試匯出
        public ActionResult DynamicExport(string Department, string Depline, string DepKind, string Level, string System, string Grade, int PageIndex)
        {
            DynamicClass student1 = new DynamicClass(Department, Depline, DepKind, Level, System, Grade);
            DataTable Totaldt = new DataTable();
            Totaldt = student1.Bind();
            int totalRows = Totaldt.Rows.Count;
            int totalPages = (int)Math.Ceiling((double)totalRows / (double)10);
            DataTable PreDataTable = Totaldt.AsEnumerable().Skip((PageIndex-1) * PageSize).Take(PageSize).CopyToDataTable();
            //DataTable PreDataTable = Totaldt.AsEnumerable().Take(10).CopyToDataTable();
            DynamicExportModel datamodel = new DynamicExportModel();
            datamodel.header = student1.BandsList;
            datamodel.Predata = QueryModelHelper<Table>.GetQueryable(new Table(), PreDataTable);
            datamodel.TotalPage = totalPages;
            datamodel.TotalResultCount = string.Format("共有{0}項結果", totalRows);
            //datamodel.Totaldata = QueryModelHelper<Table>.GetQueryable(new Table(), Totaldt);

            return Content(JsonConvert.SerializeObject(datamodel), "application/json");
        }
        public ActionResult DynamicFileExport(string Department, string Depline, string DepKind, string Level, string System, string Grade)
        {
            DynamicClass student1 = new DynamicClass(Department, Depline, DepKind, Level, System, Grade);
            DataTable Totaldt = new DataTable();
            Totaldt = student1.Bind();
            FileExport.TableToExcelForXLS(Totaldt, student1.ExportHeaderList, "Student01-1");
            string fileName = "Student01-1.xls";
            string Date = string.Format("({0})", DateTime.Now.ToString("yyyy-MM-dd-HH-mm-ss"));
            return StartDownload(physicPath + fileName, string.Format(@"{0}{1}.xls", "Student01-1", Date), "Student01-1", true, FileExport.Ms);
        }


        #endregion
        #region 
        public ActionResult Chart()
        {
            return View();
        }
        public ActionResult Student14Chart()
        {
            return View();
        }
        #endregion

        #region 點資料匯出時，檢查頁面checkbox是否有勾選
        private class OrignAllFilter
        {
            public List<string> YEAR { get; set; }
            public List<string> SEMESTER { get; set; }
            public List<string> UKIND { get; set; }
            public List<string> UTYPE { get; set; }
            public List<string> UNIVERSITY_ID { get; set; }
            public List<string> CLASS_ID { get; set; }
            public List<string> GRADE { get; set; }
            public List<string> DEP_DET_TYPE { get; set; }
            public List<string> FILTER1 { get; set; }
            public List<string> FILTER2 { get; set; }
            public List<string> FILTER3 { get; set; }
            public List<string> FILTER4 { get; set; }
            public List<string> FILTER5 { get; set; }
            public List<string> NATION { get; set; }
            public List<string> STATIC_DNS { get; set; }
            public List<string> STATIC_LV { get; set; }
            public List<string> RACE { get; set; }

            public OrignAllFilter()
            {
            }
        }
        public class FilterItemClass
        {
            public string ItemName { get; set; }
            public List<string> ItemValue { get; set; }
        }
        //建立圖表篩選清單
        private List<FilterItemClass> ClassFilter(string[] filterElement)
        {
            OrignAllFilter Ofilter = new OrignAllFilter();
            Type t = Ofilter.GetType();

            foreach (PropertyInfo p in t.GetProperties(
    BindingFlags.Public | BindingFlags.NonPublic |
    BindingFlags.Instance | BindingFlags.Static))
            {
                List<string> TEMP = new List<string>();
                for (int i = 0; i < filterElement.Length; i++)
                {
                    string[] sep = filterElement[i].Split('-');

                    if (p.Name == sep[0])
                    {
                        p.GetValue(Ofilter, null);

                        TEMP.Add(sep[1]);
                        p.SetValue(Ofilter, TEMP, null);
                    }
                }
            }

            List<FilterItemClass> AllList = new List<FilterItemClass>();

            foreach (PropertyInfo p in t.GetProperties(
    BindingFlags.Public | BindingFlags.NonPublic |
    BindingFlags.Instance | BindingFlags.Static))
            {
                FilterItemClass temp = new FilterItemClass();
                temp.ItemName = p.Name;
                temp.ItemValue = (List<string>)p.GetValue(Ofilter, null);
                AllList.Add(temp);
            }

            return AllList;
        }

        //表篩選方法(Pool)
        public class FilterChartSource
        {
            public void YEAR(IP_Web.Models.BrowseViewModels Model, List<string> YEAR)
            {
                if (YEAR != null && YEAR[0] != "null")
                {
                    Model.Form.AddCondition("YEAR", YEAR.ToArray());
                }
            }

            public void SEMESTER(IP_Web.Models.BrowseViewModels Model, List<string> SEMESTER)
            {
                if (SEMESTER != null && SEMESTER[0] != "null")
                {
                    Model.Form.AddCondition("SEMESTER", SEMESTER.ToArray());
                }
            }

            public void UKIND(IP_Web.Models.BrowseViewModels Model, List<string> UKIND)
            {
                if (UKIND != null && UKIND[0] != "null")
                {
                    Model.Form.AddCondition("UKIND", UKIND.ToArray());
                }
            }

            public void UTYPE(IP_Web.Models.BrowseViewModels Model, List<string> UTYPE)
            {
                if (UTYPE != null && UTYPE[0] != "null")
                {
                    Model.Form.AddCondition("UTYPE", UTYPE.ToArray());
                }
            }

            public void UNIVERSITY_ID(IP_Web.Models.BrowseViewModels Model, List<string> UNIVERSITY_ID)
            {
                if (UNIVERSITY_ID != null && UNIVERSITY_ID[0] != "null")
                {
                    Model.Form.AddCondition("UNIVERSITY_ID", UNIVERSITY_ID.ToArray());
                }
            }

            public void CLASS_ID(IP_Web.Models.BrowseViewModels Model, List<string> CLASS_ID)
            {
                if (CLASS_ID != null && CLASS_ID[0] != "null")
                {
                    Model.Form.AddCondition("CLASS_ID", CLASS_ID.ToArray());
                }
            }

            public void GRADE(IP_Web.Models.BrowseViewModels Model, List<string> GRADE)
            {
                if (GRADE != null && GRADE[0] != "null")
                {
                    Model.Form.AddCondition("GRADE", GRADE.ToArray());
                }
            }

            public void DEP_DET_TYPE(IP_Web.Models.BrowseViewModels Model, List<string> DEP_DET_TYPE)
            {
                if (DEP_DET_TYPE != null && DEP_DET_TYPE[0] != "null")
                {
                    Model.Form.AddCondition("DEP_DET_TYPE", DEP_DET_TYPE.ToArray());
                }
            }

            public void FILTER1(IP_Web.Models.BrowseViewModels Model, List<string> FILTER1)
            {
                if (FILTER1 != null && FILTER1[0] != "null")
                {
                    Model.Form.AddCondition("FILTER1", FILTER1.ToArray());
                }
            }

            public void FILTER2(IP_Web.Models.BrowseViewModels Model, List<string> FILTER2)
            {
                if (FILTER2 != null && FILTER2[0] != "null")
                {
                    Model.Form.AddCondition("FILTER2", FILTER2.ToArray());
                }
            }

            public void FILTER3(IP_Web.Models.BrowseViewModels Model, List<string> FILTER3)
            {
                if (FILTER3 != null && FILTER3[0] != "null")
                {
                    Model.Form.AddCondition("FILTER3", FILTER3.ToArray());
                }
            }

            public void FILTER4(IP_Web.Models.BrowseViewModels Model, List<string> FILTER4)
            {
                if (FILTER4 != null && FILTER4[0] != "null")
                {
                    Model.Form.AddCondition("FILTER4", FILTER4.ToArray());
                }
            }

            public void FILTER5(IP_Web.Models.BrowseViewModels Model, List<string> FILTER5)
            {
                if (FILTER5 != null && FILTER5[0] != "null")
                {
                    Model.Form.AddCondition("FILTER5", FILTER5.ToArray());
                }
            }

            public void NATION(IP_Web.Models.BrowseViewModels Model, List<string> NATION)
            {
                if (NATION != null && NATION[0] != "null")
                {
                    Model.Form.AddCondition("NATION", NATION.ToArray());
                }
            }

            public void STATIC_DNS(IP_Web.Models.BrowseViewModels Model, List<string> STATIC_DNS)
            {
                if (STATIC_DNS != null && STATIC_DNS[0] != "null")
                {
                    Model.Form.AddCondition("STATIC_DNS", STATIC_DNS.ToArray());
                }
            }

            public void STATIC_LV(IP_Web.Models.BrowseViewModels Model, List<string> STATIC_LV)
            {
                if (STATIC_LV != null && STATIC_LV[0] != "null")
                {
                    Model.Form.AddCondition("STATIC_LV", STATIC_LV.ToArray());
                }
            }

            public void RACE(IP_Web.Models.BrowseViewModels Model, List<string> RACE)
            {
                if (RACE != null && RACE[0] != "null")
                {
                    Model.Form.AddCondition("RACE", RACE.ToArray());
                }
            }
        }

        //執行圖表篩選方法
        public class ReturnFilterChartSource
        {
            private void GetFilterChartSource(IP_Web.Models.BrowseViewModels model, List<FilterItemClass> FilterElements)
            {
                FilterChartSource FilterSource = new FilterChartSource();

                Type FilterSourceTypeObj = FilterSource.GetType();
                object classInstance = Activator.CreateInstance(FilterSourceTypeObj, null);

                foreach (FilterItemClass element in FilterElements)
                {
                    MethodInfo myMethodInfo = FilterSourceTypeObj.GetMethod(element.ItemName);
                    object[] mParam = new object[] { model, element.ItemValue };
                    myMethodInfo.Invoke(classInstance, mParam);
                }                
            }

            public ReturnFilterChartSource(IP_Web.Models.BrowseViewModels model, List<FilterItemClass> FilterElements)
            {
                GetFilterChartSource(model, FilterElements);
            }
        }
        #endregion

        #region 匯出
        private bool GenerateExcel(DataTable data, string Path, string FileName)
        {
            HSSFWorkbook workbook;
            ISheet sheet;
            workbook = new HSSFWorkbook();
            sheet = workbook.CreateSheet("data");
            int startColPosition = 0;


            foreach (DataColumn c in data.Columns)
            {
                if (sheet.GetRow(0) != null)
                {
                    sheet.GetRow(0).CreateCell(startColPosition).SetCellValue(c.Caption);
                }
                else
                {
                    sheet.CreateRow(0).CreateCell(startColPosition).SetCellValue(c.Caption);
                }
                startColPosition++;
            }
            int startRowCnt = 1;
            foreach (DataRow dr in data.Rows)
            {
                startColPosition = 0;
                foreach (string obj in dr.ItemArray)
                {
                    if (sheet.GetRow(startRowCnt) != null)
                    {
                        sheet.GetRow(startRowCnt).CreateCell(startColPosition).SetCellValue(obj);
                    }
                    else
                    {
                        sheet.CreateRow(startRowCnt).CreateCell(startColPosition).SetCellValue(obj);
                    }
                    startColPosition++;
                }
                startRowCnt++;
            }
            FileStream file = new FileStream(Path + FileName, FileMode.Create);
            workbook.Write(file);
            file.Close();
            workbook = null;
            file = null;
            return true;
        }
        private string selectExportSource(string ReportName, BrowseViewModels model, bool IsIndex, string SheetName, string filterElement)
        {            
            if(model != null)
            {
                if (model.Form == null)
                {
                    SelectStaticSQL(model, ReportName);                
                }

                CurrentUserMgr IsHeipuser = new CurrentUserMgr();
                model.Form.DataBind();

                #region 表冊條件篩選(檢查使用者在表冊查詢頁(SchoolStuffIndex)，是否有勾選checkbox)
                if (filterElement != null)
                {
                    //執行checkbox分類，以符合FilterItemClass的格式
                    if (!IsHeipuser.IsHeipTeam("整合平台"))
                    {
                        filterElement = filterElement + ",ACTIVE-Y";
                    }

                    string[] sep = filterElement.Split(',');

                    List<FilterItemClass> AllFilter = new List<FilterItemClass>();
                    AllFilter = ClassFilter(sep);
                    //執行篩選動作
                    ReturnFilterChartSource afterfilter = new ReturnFilterChartSource(model, AllFilter);
                    model.Form.Filter();
                }
                #endregion

                #region 非整合的人員只能拿到Active = Y的資料
                if (!IsHeipuser.IsHeipTeam("整合平台"))
                {
                    string[] CheckDataActive = new string[1];
                    CheckDataActive[0] = "Y";
                    model.Form.AddCondition("ACTIVE", CheckDataActive);
                }            
                model.Form.ConditionList.Clear();
                model.Form.Filter();
                #endregion
            }

            string tempSheetName = ParameterHelper.Parameters.ReturnFormName(ReportName);
            int wordindex;
                                    
            if (tempSheetName.Contains("("))
            {
                wordindex = tempSheetName.LastIndexOf("(");
                SheetName = tempSheetName.Remove(wordindex);
            }
            else
                SheetName = tempSheetName;
            

            if (SheetName.Contains("："))
            {
                wordindex = SheetName.IndexOf("：");
                SheetName = SheetName.Substring(wordindex + 1);
            }

            string[] target = new string[] { "Student", "Teacher", "Research", "SchoolStuff", "Finance", "Composite" };            
            string replaceTarget = string.Empty;
            foreach (string s in target)
            {
                if (ReportName.Contains(s))
                {
                    replaceTarget = ReportName.Replace(s,"");
                }                
            }

            if (replaceTarget != "")
            {
                ReportName = ReportName.Replace(replaceTarget, "");
                ReportName = ParameterHelper.Parameters.ReturnFormName(ReportName);
            }
            else
                ReportName = "基本資料";
            
            SheetName = ReportName + "-" + SheetName;
                        
            return SheetName;
        }
        [ FileDownload]
        public ActionResult Export(string Tempdataname, string FileName, bool ShowDetail, bool IsIndex, string Which, string filterElement)
        {
             BrowseViewModels model = new BrowseViewModels();

             if (TempData[Tempdataname] != null)
                 model = TempData[Tempdataname] as BrowseViewModels;
            //string fileName = Guid.NewGuid() + ".xls"; //產生一個臨時檔案
            FileName = FileName.Replace(" ", "");
            string Inputpath = System.AppDomain.CurrentDomain.BaseDirectory + string.Format(@"Temp\{0}", FileName);
            string fileName = FileName;
            string SheetName = string.Empty;
            bool Login = false;            
            //if (User.Identity.IsAuthenticated)
            if (ShowDetail == true)
                Login = true;
            //int UnderLine =Tempdataname.IndexOf('_');
            string ReportName=string.Empty;
            //if(UnderLine<0)
                ReportName=Tempdataname;
            //else
            //    ReportName=Tempdataname.Substring(0,UnderLine);

            if (Tempdataname.Contains("RPT"))
            {                
                SheetName = ChooseSheetName(ReportName);

                if (model.TotalResult == null)
                {
                    switch (ReportName)
                    {
                        case "RPTFinance20":
                            model.FilterDataTable = RptFinance20();
                            break;
                        case "RPTSchoolStuff08-FULL":
                            model.FilterDataTable = RptSchool11();
                            break;
                        default:
                            model.FilterDataTable = RPTO001();
                            break;
                    }
                }
                    
            }
            else
            {
                SheetName = selectExportSource(ReportName, model, IsIndex, SheetName, filterElement);
            }

            if (!Tempdataname.Contains("RPT"))
            {
                if (model.Form.FilterDataTable.Rows.Count == 0)
                {
                    TempData[Tempdataname] = model;
                    return new EmptyDownloadResult { };
                }
            }
                        
            FileExport.Generate(model, physicPath, fileName, Inputpath, SheetName);
            
            TempData[Tempdataname] = model;
            string Date = string.Format("({0})", DateTime.Now.ToString("yyyy-MM-dd-HH-mm-ss"));

            return StartDownload(physicPath + fileName, string.Format(@"{0}{1}.xls", FileName, Date), SheetName, Login, FileExport.Ms);            
        }

        private string ChooseSheetName(string ReportName)
        {
            string SheetName = string.Empty;
            #region 表冊名稱
            switch (ReportName)
            {
                case "RPTO001":                    
                    SheetName = "基本資料1.大專校院校數統計表－按公私立、體系別";
                    break;
                case "RPTO002":                    
                    SheetName = "基本資料2.大專校院校數統計表－按學校類型";
                    break;
                case "RPTO003":                    
                    SheetName = "基本資料3.大專校院校數統計表－按區域統計";
                    break;
                case "RPTO004":                    
                    SheetName = "基本資料4.大專校院校名變更明細表";
                    break;
                case "RPTO005":                    
                    SheetName = "基本資料6.大專校院校數統計表－按縣市別統計";
                    break;
                case "RPT0020-Type":                    
                    SheetName = "教職類1.專、兼任教師表-以「學校體系」統計";
                    break;
                case "RPT0020-Type-100_1":                    
                    SheetName = "教職類1.專、兼任教師表-以「學校體系」統計";
                    break;
                case "RPT0020-Type-100_2":                    
                    SheetName = "教職類1.專、兼任教師表-以「學校體系」統計";
                    break;
                case "RPT0020-Type-101_1":                    
                    SheetName = "教職類1.專、兼任教師表-以「學校體系」統計";
                    break;
                case "RPT0020-Type-101_2":                    
                    SheetName = "教職類1.專、兼任教師表-以「學校體系」統計";
                    break;
                case "RPT0020-Type-102_1":                    
                    SheetName = "教職類1.專、兼任教師表-以「學校體系」統計";
                    break;
                case "RPT0020-Type-102_2":                    
                    SheetName = "教職類1.專、兼任教師表-以「學校體系」統計";
                    break;
                case "RPT0020-Type-103_1":                    
                    SheetName = "教職類1.專、兼任教師表-以「學校體系」統計";
                    break;
                case "RPT0020-Type-103_2":                    
                    SheetName = "教職類1.專、兼任教師表-以「學校體系」統計";
                    break;
                case "RPT0020-Type-104_1":                    
                    SheetName = "教職類1.專、兼任教師表-以「學校體系」統計";
                    break;
                case "RPT0020-Type-104_2":                    
                    SheetName = "教職類1.專、兼任教師表-以「學校體系」統計";
                    break;
                case "RPT0020-Type-105_1":                    
                    SheetName = "教職類1.專、兼任教師表-以「學校體系」統計";
                    break;
                case "RPT0020-Type-106_1":
                    SheetName = "教職類1.專、兼任教師表-以「學校體系」統計";
                    break;
                case "RPT0020-Kind":                    
                    SheetName = "教職類2.專、兼任教師表-以「學校類別」統計";
                    break;
                case "RPT0020-Kind-100_1":                    
                    SheetName = "教職類2.大專校院專、兼任教師表-以「學校類型」統計";
                    break;
                case "RPT0020-Kind-100_2":                    
                    SheetName = "教職類2.大專校院專、兼任教師表-以「學校類型」統計";
                    break;
                case "RPT0020-Kind-101_1":                    
                    SheetName = "教職類2.大專校院專、兼任教師表-以「學校類型」統計";
                    break;
                case "RPT0020-Kind-101_2":                    
                    SheetName = "教職類2.大專校院專、兼任教師表-以「學校類型」統計";
                    break;
                case "RPT0020-Kind-102_1":                    
                    SheetName = "教職類2.大專校院專、兼任教師表-以「學校類型」統計";
                    break;
                case "RPT0020-Kind-102_2":                    
                    SheetName = "教職類2.大專校院專、兼任教師表-以「學校類型」統計";
                    break;
                case "RPT0020-Kind-103_1":                    
                    SheetName = "教職類2.大專校院專、兼任教師表-以「學校類型」統計";
                    break;
                case "RPT0020-Kind-103_2":                    
                    SheetName = "教職類2.大專校院專、兼任教師表-以「學校類型」統計";
                    break;
                case "RPT0020-Kind-104_1":                    
                    SheetName = "教職類2.大專校院專、兼任教師表-以「學校類型」統計";
                    break;
                case "RPT0020-Kind-104_2":
                    SheetName = "教職類2.大專校院專、兼任教師表-以「學校類型」統計";
                    break;
                case "RPT0020-Kind-105_1":                    
                    SheetName = "教職類2.大專校院專、兼任教師表-以「學校類型」統計";
                    break;
                case "RPT0020-Kind-105_2":
                    SheetName = "教職類2.大專校院專、兼任教師表-以「學校類型」統計";
                    break;
                case "RPT0020-Kind-106_1":
                    SheetName = "教職類2.大專校院專、兼任教師表-以「學校類型」統計";
                    break;
                //case "RPTStudent13_1":                    
                    //SheetName = "30.大學校院「一般生及原住民生」休、退學學生統計表";
                    //break;
                case "RPTStudent51":                    
                    SheetName = "博士畢業生畢業於23學門之統計表-以「學校體系」統計";
                    break;
                case "RPTStudent52":                    
                    SheetName = "畢業於獲得頂尖大學之「博士學位」統計表-以23學門區分";
                    break;
                //case "RPTStudent53":
                //    if (model.TotalResult == null)                            
                //        model.FilterDataTable = RPTO001();
                //    SheetName = "53.各頂尖大學於23個學門之「博士班」總量內核定招生名額表";
                //    break;
                case "RPTStudent54":                    
                    SheetName = "各頂尖大學於23個學門之「博士班」總量內核定招生名額表";
                    break;
                case "RPTTeacher01_3":                    
                    SheetName = "11.專任教師數-按單齡資料分布-以「學校體系」統計";
                    break;
                case "RPTTeacher01_3-100":                    
                    SheetName = "11.專任教師數-按單齡資料分布-以「學校體系」統計";
                    break;
                case "RPTTeacher01_3-101":                    
                    SheetName = "11.專任教師數-按單齡資料分布-以「學校體系」統計";
                    break;
                case "RPTTeacher01_3-102":                    
                    SheetName = "11.專任教師數-按單齡資料分布-以「學校體系」統計";
                    break;
                case "RPTTeacher01_3-103":                    
                    SheetName = "11.專任教師數-按單齡資料分布-以「學校體系」統計";
                    break;
                case "RPTTeacher01_3-104":                    
                    SheetName = "11.專任教師數-按單齡資料分布-以「學校體系」統計";
                    break;
                case "RPTTeacher01_3-105":                    
                    SheetName = "11.專任教師數-按單齡資料分布-以「學校體系」統計";
                    break;
                case "RPTTeacher01_3-106":
                    SheetName = "11.專任教師數-按單齡資料分布-以「學校體系」統計";
                    break;
                case "RPTTeacher01_4":                    
                    SheetName = "畢業於頂大及其他學校具博士學位且第1次受聘為專任助理教授人數統計表-以「學校體系」統計";
                    break;
                case "RPTTeacher01_4-101":
                    SheetName = "畢業於頂大及其他學校具博士學位且第1次受聘為專任助理教授人數統計表-以「學校體系」統計";
                    break;
                case "RPTTeacher01_4-102":
                    SheetName = "畢業於頂大及其他學校具博士學位且第1次受聘為專任助理教授人數統計表-以「學校體系」統計";
                    break;
                case "RPTTeacher01_4-103":                    
                    SheetName = "畢業於頂大及其他學校具博士學位且第1次受聘為專任助理教授人數統計表-以「學校體系」統計";
                    break;
                case "RPTTeacher01_4-104":                    
                    SheetName = "畢業於頂大及其他學校具博士學位且第1次受聘為專任助理教授人數統計表-以「學校體系」統計";
                    break;
                case "RPTTeacher01_5":                    
                    SheetName = "畢業於頂尖大學之助理教授受聘於全國大學23個學門";
                    break;
                case "RPTTeacher01_5-103":                    
                    SheetName = "畢業於頂尖大學之助理教授受聘於全國大學23個學門";
                    break;
                case "RPTTeacher01_5-104":                    
                    SheetName = "畢業於頂尖大學之助理教授受聘於全國大學23個學門";
                    break;
                case "RPTTeacher01_6":                    
                    SheetName = "畢業於頂尖大學之助理教授受聘於全國大學23個學門-以「學校體系」統計";
                    break;
                case "RPTTeacher01_6-103":                    
                    SheetName = "畢業於頂尖大學之助理教授受聘於全國大學23個學門-以「學校體系」統計";
                    break;
                case "RPTTeacher01_6-104":                    
                    SheetName = "畢業於頂尖大學之助理教授受聘於全國大學23個學門-以「學校體系」統計";
                    break;
                case "RPTTeacher01_7":                    
                    SheetName = "聘任「第1次擔任專任助理教授」之統計表-以「學校體系」統計";
                    break;
                case "RPTTeacher01_7-101":
                    SheetName = "聘任「第1次擔任專任助理教授」之統計表-以「學校體系」統計";
                    break;
                case "RPTTeacher01_7-102":
                    SheetName = "聘任「第1次擔任專任助理教授」之統計表-以「學校體系」統計";
                    break;
                case "RPTTeacher01_7-103":                    
                    SheetName = "聘任「第1次擔任專任助理教授」之統計表-以「學校體系」統計";
                    break;
                case "RPTTeacher01_7-104":                    
                    SheetName = "聘任「第1次擔任專任助理教授」之統計表-以「學校體系」統計";
                    break;
                case "RPTTeacher01_7-105":                    
                    SheetName = "聘任「第1次擔任專任助理教授」之統計表-以「學校體系」統計";
                    break;
                case "RPTTeacher01_7-106":
                    SheetName = "聘任「第1次擔任專任助理教授」之統計表-以「學校體系」統計";
                    break;
                case "RPTTopSchool6":                    
                    SheetName = "各頂尖大學聘任「第1次擔任專任助理教授」之統計表";
                    break;
                case "RPTTopSchool7":                    
                    SheetName = "各頂尖大學與非頂尖大學之正式學籍在學學生人數統計表";
                    break;
                case "RPTTopSchool8":                    
                    SheetName = "各頂尖大學與非頂尖大學之專任教師統計表";
                    break;
                case "RPTTopSchool9":                    
                    SheetName = "各頂尖大學與非頂尖大學之兼任教師統計表";
                    break;
                case "RPTStudent1X4":                    
                    SheetName = "1-1-1.正式學籍在學學生人數統計表以「學類」區分";
                    break;
                case "RPTStudent1X5":                    
                    SheetName = "1-1-1.正式學籍在學學生人數統計表以「學類、學制」區分";
                    break;
                case "RPTStudent1X6":                    
                    SheetName = "1-1-1.正式學籍在學學生人數統計表以「學類、學位」區分";
                    break;
                case "RPTStudent1X7":                    
                    SheetName = "1-1-1.正式學籍在學學生人數統計表以「學位」區分";
                    break;
                case "RPTSchoolStuff08-FULL":                    
                    SheetName = "11.就學優待減免學雜費補助統計表";
                    break;
                case "RPTFinance20":                    
                    SheetName = "財務類-教育經費收支預、決算統計表";
                    break;
            }
            #endregion

            return SheetName;
        }

        private string GetEmail(string Name)
        {
            string Email=string.Empty ;
            string Sql = string.Format(@"SELECT E_MAIL FROM SYS_RPT_USER WHERE USER_ID='{0}'", Name);
            DataTable dt = objConn.GetDataReader(Sql, "");
            if (dt.Rows.Count > 0)
                Email = dt.Rows[0]["E_MAIL"].ToString();
            return Email;
        }

        public ActionResult FileDownload(string Path, string FileName)
        {
            return new ExcelResult { Path =  Path, FileName = FileName };
        }

        public ActionResult StartDownload(string Path, string FileName, string RptName, bool Login, MemoryStream ms)
        {
            ZipFile zip = new ZipFile();
            ConnDB objConn = new ConnDB();
            RandomPassword PassWord = new RandomPassword();
            string key = PassWord.GetRandomPassword(8);
            zip.Password = key;
            zip.AddFile(Path, "files");
            string ZipFileName = FileName.Replace(".xls", ".zip");
            zip.Save(@"C:\TEMP\" + ZipFileName);
            ContactUs view = new ContactUs();
            view.Name = "高等教育校務資訊整合平台";
            view.Subject = RptName ;
            view.Message =  ZipFileName;
            view.PassWord = key;
            view.Email = GetEmail(User.Identity.Name);
            try
            {
                string Download_Key = objConn.GetKey("SEQ_RPT");
                string strSql = string.Format(@"INSERT INTO SYS_DOWNLOAD_LOG (DOWNLOAD_LOG_KEY, DOWNLOAD_LOG_SERIAL_KEY, USER_ID, IP_ADR, RPT_NAME, ACTIVE, TRX_DATE, TRX_USER_KEY, TRX_USER_SERIAL_KEY) 
                                                                 VALUES ('{0}','{1}','{2}','{3}','{4}','{5}','{6}','{7}','{8}')", Download_Key, 1, User.UserData.ID, Request.UserHostAddress, RptName, "Y", DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss"), "AP", 1);
                Client.ActiveucClient.SQLExec(strSql);

                INotificationService notificationService = new EmailNotificationService(new EmailNotification(view));
                notificationService.Send("File");
            }
            catch (Exception ex)
            {                
                string errorMessage  = ex.Message.Replace("'", "");
                string Download_Key = objConn.GetKey("SEQ_RPT");
                string strSql = string.Format(@"INSERT INTO SYS_DOWNLOAD_LOG (DOWNLOAD_LOG_KEY, DOWNLOAD_LOG_SERIAL_KEY, USER_ID, IP_ADR, RPT_NAME, ACTIVE, TRX_DATE, TRX_USER_KEY, TRX_USER_SERIAL_KEY) 
                                                                 VALUES ('{0}','{1}','{2}','{3}','{4}','{5}','{6}','{7}','{8}')", Download_Key, 1, User.UserData.ID, Request.UserHostAddress, errorMessage, "Y", DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss"), "AP", 1);
                Client.ActiveucClient.SQLExec(strSql);
            }
                        
            return new DownloadResult { VirtualPath = physicPath + ZipFileName, FileDownloadName = ZipFileName };            
            //return new DownloadResult { Ms = ms, FileDownloadName = ZipFileName };
        }
        
        public ActionResult StartZipDownload(string Path, string FileName, string RptName)
        {
            return new DownloadZipResult { VirtualPath = Path, FileDownloadName = FileName };
        }
                
        [HttpGet]
        public virtual ActionResult Download(string fullPath,string file)
        {
            //string fullPath = Path.Combine(Server.MapPath("~/TEMP"), file);
            return File(fullPath, "application/vnd.ms-excel", file);
        }

        private int GetFirstRowData(ref ISheet st)
        {
            int row = 0;
            for (int i = (st.FirstRowNum + 1); i < st.LastRowNum; i++)
            {
                IRow crow = st.GetRow(i);
                if (crow != null && crow.GetCell(0).ToString() != "START")
                {
                    return i;
                }
            }
            return row;
        }
        #endregion

        private void BindComboBox(ref BrowseViewModels Model)
        {
            #region 建立篩選學校體系清單

            BaseBag PubRegSchool = new BaseBag(@"SELECT 
U.UNIVERSITY_ID,
U.UNIVERSITY_NAME
FROM 
SYS_B_UNIVERSITY U
WHERE
U.UNIVERSITY_KIND = 'PUBLIC'
AND 
U.UNIVERSITY_TYPE = 'REG'
AND
U.ACTIVE = 'Y'", "", "UNIVERSITY_ID", "UNIVERSITY_NAME");
            PubRegSchool.Bind();
            Model.Check_PubReg_School = PubRegSchool.FecthListItem().ToList();

            BaseBag PriRegSchool = new BaseBag(@"SELECT 
U.UNIVERSITY_ID,
U.UNIVERSITY_NAME
FROM 
SYS_B_UNIVERSITY U
WHERE
U.UNIVERSITY_KIND = 'PRIVATE'
AND 
U.UNIVERSITY_TYPE in ('REG','REL')
AND 
U.ACTIVE = 'Y'
ORDER BY UNIVERSITY_ID", "", "UNIVERSITY_ID", "UNIVERSITY_NAME");
            PriRegSchool.Bind();
            Model.Check_PriReg_School = PriRegSchool.FecthListItem().ToList();

            BaseBag PubTechSchool = new BaseBag(@"SELECT 
U.UNIVERSITY_ID,
U.UNIVERSITY_NAME
FROM 
SYS_B_UNIVERSITY U
WHERE
U.UNIVERSITY_KIND = 'PUBLIC'
AND 
U.UNIVERSITY_TYPE = 'TECH'
AND 
U.ACTIVE = 'Y'", "", "UNIVERSITY_ID", "UNIVERSITY_NAME");
            PubTechSchool.Bind();
            Model.Check_PubTech_School = PubTechSchool.FecthListItem().ToList();

            BaseBag PriTechSchool = new BaseBag(@"SELECT 
U.UNIVERSITY_ID,
U.UNIVERSITY_NAME
FROM 
SYS_B_UNIVERSITY U
WHERE
U.UNIVERSITY_KIND = 'PRIVATE'
AND 
U.UNIVERSITY_TYPE = 'TECH'
AND 
U.ACTIVE = 'Y'", "", "UNIVERSITY_ID", "UNIVERSITY_NAME");
            PriTechSchool.Bind();
            Model.Check_PriTech_School = PriTechSchool.FecthListItem().ToList();

//            BaseBag RelSchool = new BaseBag(@"SELECT 
//U.UNIVERSITY_ID,
//U.UNIVERSITY_NAME
//FROM 
//SYS_B_UNIVERSITY U
//WHERE
//U.UNIVERSITY_TYPE = 'Rel' AND U.ACTIVE = 'Y'", "", "UNIVERSITY_ID", "UNIVERSITY_NAME");
//            RelSchool.Bind();
//            Model.Check_Rel_School = RelSchool.FecthListItem().ToList();

            BaseBag AirSchool = new BaseBag(@"SELECT 
U.UNIVERSITY_ID,
U.UNIVERSITY_NAME
FROM 
SYS_B_UNIVERSITY U
WHERE
U.UNIVERSITY_NAME in ('國立政治大學','國立清華大學','國立交通大學','國立成功大學','國立陽明大學','國立中央大學','國立中興大學'
,'國立中山大學','國立臺灣大學','國立臺灣師範大學','國立臺灣科技大學','長庚大學')
and u.ACTIVE = 'y'", "", "UNIVERSITY_ID", "UNIVERSITY_NAME");
            AirSchool.Bind();
            Model.Check_Air_School = AirSchool.FecthListItem().ToList();

//            BaseBag MilSchool = new BaseBag(@"SELECT 
//U.UNIVERSITY_ID,
//U.UNIVERSITY_NAME
//FROM 
//SYS_B_UNIVERSITY U
//WHERE
//U.UNIVERSITY_TYPE = 'Mil' and u.ACTIVE = 'y'", "", "UNIVERSITY_ID", "UNIVERSITY_NAME");
//            MilSchool.Bind();
//            Model.Check_Mil_School = MilSchool.FecthListItem().ToList();
            #endregion
        }

        private void BindStateComboBox(ref BrowseViewModels Model)
        {
            #region 建立篩選國別清單
            //北美
            BaseBag State1Nation = new BaseBag(@"SELECT
dbo.Padleft( NATION_ID,'0',3) AS NATION_ID, NAME
--, DATA_NAME
FROM SYS_NATION SN
JOIN SSYS_COMBOBOX_LIST SL ON SN.STATE = SL.DATA_ID AND SL.DATA_TYPE = 'STATE'
WHERE STATE = '1'", "", "NATION_ID", "NAME");
            State1Nation.Bind();
            Model.Check_State1_Nation = State1Nation.FecthListItem().ToList();
            //非洲
            BaseBag State3Nation = new BaseBag(@"SELECT
dbo.Padleft( NATION_ID,'0',3) AS NATION_ID, NAME
--, DATA_NAME
FROM SYS_NATION SN
JOIN SSYS_COMBOBOX_LIST SL ON SN.STATE = SL.DATA_ID AND SL.DATA_TYPE = 'STATE'
WHERE STATE = '3'", "", "NATION_ID", "NAME");
            State3Nation.Bind();
            Model.Check_State3_Nation = State3Nation.FecthListItem().ToList();
            //歐洲
            BaseBag State4Nation = new BaseBag(@"SELECT
dbo.Padleft( NATION_ID,'0',3) AS NATION_ID, NAME
--, DATA_NAME
FROM SYS_NATION SN
JOIN SSYS_COMBOBOX_LIST SL ON SN.STATE = SL.DATA_ID AND SL.DATA_TYPE = 'STATE'
WHERE STATE = '4'", "", "NATION_ID", "NAME");
            State4Nation.Bind();
            Model.Check_State4_Nation = State4Nation.FecthListItem().ToList();
            //亞洲
            BaseBag State7Nation = new BaseBag(@"SELECT
dbo.Padleft( NATION_ID,'0',3) AS NATION_ID, NAME
--, DATA_NAME
FROM SYS_NATION SN
JOIN SSYS_COMBOBOX_LIST SL ON SN.STATE = SL.DATA_ID AND SL.DATA_TYPE = 'STATE'
WHERE STATE = '7'", "", "NATION_ID", "NAME");
            State7Nation.Bind();
            Model.Check_State7_Nation = State7Nation.FecthListItem().ToList();
            //大洋洲
            BaseBag State8Nation = new BaseBag(@"SELECT
dbo.Padleft( NATION_ID,'0',3) AS NATION_ID, NAME
--, DATA_NAME
FROM SYS_NATION SN
JOIN SSYS_COMBOBOX_LIST SL ON SN.STATE = SL.DATA_ID AND SL.DATA_TYPE = 'STATE'
WHERE STATE = '8'", "", "NATION_ID", "NAME");
            State8Nation.Bind();
            Model.Check_State8_Nation = State8Nation.FecthListItem().ToList();
            //南美
            BaseBag State9Nation = new BaseBag(@"SELECT
dbo.Padleft( NATION_ID,'0',3) AS NATION_ID, NAME
--, DATA_NAME
FROM SYS_NATION SN
JOIN SSYS_COMBOBOX_LIST SL ON SN.STATE = SL.DATA_ID AND SL.DATA_TYPE = 'STATE'
WHERE STATE = '9'", "", "NATION_ID", "NAME");
            State9Nation.Bind();
            Model.Check_State9_Nation = State9Nation.FecthListItem().ToList();                        
            #endregion
        }

        private void BindAreaComboBox(ref BrowseViewModels Model)
        {
            #region 建立篩選台灣地區清單
            BaseBag TAKE;
            //北部
            TAKE = new BaseBag(@"SELECT DATA_ID, DATA_NAME FROM SSYS_COMBOBOX_LIST WHERE DATA_TYPE = 'CITY' AND DATA_ID LIKE 'N%' ORDER BY SORTING_CODE", "", "DATA_ID", "DATA_NAME");
            TAKE.Bind();
            Model.Check_NArea_City = TAKE.FecthListItem().ToList();
            //中部
            TAKE = new BaseBag(@"SELECT DATA_ID, DATA_NAME FROM SSYS_COMBOBOX_LIST WHERE DATA_TYPE = 'CITY' AND DATA_ID LIKE 'M%' ORDER BY SORTING_CODE", "", "DATA_ID", "DATA_NAME");
            TAKE.Bind();
            Model.Check_MArea_City = TAKE.FecthListItem().ToList();
            //南部
            TAKE = new BaseBag(@"SELECT DATA_ID, DATA_NAME FROM SSYS_COMBOBOX_LIST WHERE DATA_TYPE = 'CITY' AND DATA_ID LIKE 'S%' ORDER BY SORTING_CODE", "", "DATA_ID", "DATA_NAME");
            TAKE.Bind();
            Model.Check_SArea_City = TAKE.FecthListItem().ToList();
            //東部
            TAKE = new BaseBag(@"SELECT DATA_ID, DATA_NAME FROM SSYS_COMBOBOX_LIST WHERE DATA_TYPE = 'CITY' AND DATA_ID LIKE 'E%' ORDER BY SORTING_CODE", "", "DATA_ID", "DATA_NAME");
            TAKE.Bind();
            Model.Check_EArea_City = TAKE.FecthListItem().ToList();
            //離島
            TAKE = new BaseBag(@"SELECT DATA_ID, DATA_NAME FROM SSYS_COMBOBOX_LIST WHERE DATA_TYPE = 'CITY' AND DATA_ID LIKE 'O%' ORDER BY SORTING_CODE", "", "DATA_ID", "DATA_NAME");
            TAKE.Bind();
            Model.Check_OArea_City = TAKE.FecthListItem().ToList();
            #endregion
        }

        public DataTable DataTable_School()
        {
            string Sql = string.Format(@"SELECT UNIVERSITY_KIND, UNIVERSITY_TYPE, UNIVERSITY_NAME, UNIVERSITY_ID FROM SYS_B_UNIVERSITY WHERE ACTIVE='Y' AND UNIVERSITY_TYPE NOT IN('Mil') ORDER BY UNIVERSITY_ID", "");
            DataTable dt = objConn.GetDataReader(Sql, "");
            //DataTable dt = Client.ActiveucClient.GetDataReader(Sql);
            return dt;
        }

        #region ComboList School
        public ActionResult CheckBoxListSchool(string tableEngName, string[] UNIVERSITY_KIND, string[] UNIVERSITY_TYPE, string[] CheckYEAR, string[] CheckSEMESTER)
        {
            #region 不使用
           // IP_Web.Models.BrowseViewModels Model = new BrowseViewModels();
           // if (TempData["School_List"] != null)
           //     Model = TempData["School_List"] as BrowseViewModels;
           // DataTable dt = new DataTable();

           // if (Model.Orgin_School_List_Model == null)
           // {
           //     dt = DataTable_School();
           //     Model.Orgin_School_List_Model = QueryModelHelper<UniversityClass>.GetQueryable(new UniversityClass(), dt);                
           // }


           // ///使用linq過濾OrginResult取得資料
           // var filter = Model.Orgin_School_List_Model;

           // if (UNIVERSITY_KIND !=null && UNIVERSITY_KIND[0].ToString() != "")
           //     filter = (from x in filter where UNIVERSITY_KIND.Contains(x.UNIVERSITY_KIND.ToUpper()) select x);
           // if (UNIVERSITY_TYPE != null && UNIVERSITY_TYPE[0].ToString() != "")
           //     filter = (from x in filter where UNIVERSITY_TYPE.Contains(x.UNIVERSITY_TYPE) select x);

           // Model.Filter_School_List_Model = filter;

            
           // List<SelectListItem> listItems = Model.Filter_School_List_Model.Select(
           //    userGroup => new SelectListItem()
           //    {
           //        Text = userGroup.UNIVERSITY_NAME,
           //        Value = userGroup.UNIVERSITY_ID
           //}).ToList();



           // Model.CheckBoxList_School_Model = listItems;

           // ViewData["School"] = Model.CheckBoxList_School_Model;

           // TempData["School_List"] = Model;
            #endregion

            
            string subSql = "";

            if (UNIVERSITY_KIND !=null && UNIVERSITY_KIND[0].ToString() != "")
            {
                string subqueryUNIVERSITY_KIND = "";

                foreach (var item in UNIVERSITY_KIND)
                {

                    subqueryUNIVERSITY_KIND += " OR UNIVERSITY_KIND = '" + item + "'";
                }

                subqueryUNIVERSITY_KIND = " AND (" + subqueryUNIVERSITY_KIND.Substring(4) + ")";

                subSql += subqueryUNIVERSITY_KIND;
            }

            if (UNIVERSITY_TYPE !=null && UNIVERSITY_TYPE[0].ToString() != "")
            {                
                string subqueryUNIVERSITY_TYPE = "";

                foreach (var item in UNIVERSITY_TYPE)
                {
                    if (item == "Reg")
                        subqueryUNIVERSITY_TYPE += " OR UNIVERSITY_TYPE = 'Rel'";
                    subqueryUNIVERSITY_TYPE += " OR UNIVERSITY_TYPE = '" + item + "'";
                }


                subqueryUNIVERSITY_TYPE = " AND (" + subqueryUNIVERSITY_TYPE.Substring(4) + ")";

                subSql += subqueryUNIVERSITY_TYPE;
            }
            
            switch (tableEngName)
            {
                case "Finance01-1":
                    subSql += " AND UNIVERSITY_KIND = 'public'";
                    break;                
                case "Finance02-1":
                    subSql += " AND UNIVERSITY_KIND = 'public'";
                    break;                
                case "Finance03-1":
                    subSql += " AND UNIVERSITY_KIND = 'private'";
                    break;                
                case "Finance04-1":
                    subSql += " AND UNIVERSITY_KIND = 'private'";
                    break;                
            }


            if (!string.IsNullOrEmpty(subSql))
            {
                subSql = "WHERE " + subSql.Substring(4) + " AND IS_OLD = 'N'";
            }else
                subSql = "WHERE IS_OLD = 'N'";

            IP_Web.Models.BrowseViewModels CheckBoxList = new Models.BrowseViewModels();
            
            BaseBag School = new BaseBag(@"SELECT UNIVERSITY_ID, UNIVERSITY_NAME FROM SYS_B_UNIVERSITY " + subSql, " ORDER BY UNIVERSITY_ID", "UNIVERSITY_ID", "UNIVERSITY_NAME");
            School.Bind();
            IP_Web.Models.BrowseViewModels Model = new BrowseViewModels();
            Model.CheckBoxList_School_Model = School.FecthListItem().ToList();

            

            #region 建立篩選學校體系清單

            BindComboBox(ref Model);
//            BaseBag PubRegSchool = new BaseBag(@"SELECT 
//            U.UNIVERSITY_ID,
//            U.UNIVERSITY_NAME
//            FROM 
//            SYS_B_UNIVERSITY U
//            WHERE
//            U.UNIVERSITY_KIND = 'PUBLIC'
//            AND 
//            U.UNIVERSITY_TYPE = 'REG'
//            and u.ACTIVE = 'y'", "", "UNIVERSITY_ID", "UNIVERSITY_NAME");
//            PubRegSchool.Bind();
//            Model.Check_PubReg_School = PubRegSchool.FecthListItem().ToList();

//            BaseBag PriRegSchool = new BaseBag(@"SELECT 
//            U.UNIVERSITY_ID,
//            U.UNIVERSITY_NAME
//            FROM 
//            SYS_B_UNIVERSITY U
//            WHERE
//            U.UNIVERSITY_KIND = 'PRIVATE'
//            AND 
//            U.UNIVERSITY_TYPE = 'REG'
//            and u.ACTIVE = 'y'", "", "UNIVERSITY_ID", "UNIVERSITY_NAME");
//            PriRegSchool.Bind();
//            Model.Check_PriReg_School = PriRegSchool.FecthListItem().ToList();

//            BaseBag PubTechSchool = new BaseBag(@"SELECT 
//            U.UNIVERSITY_ID,
//            U.UNIVERSITY_NAME
//            FROM 
//            SYS_B_UNIVERSITY U
//            WHERE
//            U.UNIVERSITY_KIND = 'PUBLIC'
//            AND 
//            U.UNIVERSITY_TYPE = 'TECH'
//            and u.ACTIVE = 'y'", "", "UNIVERSITY_ID", "UNIVERSITY_NAME");
//            PubTechSchool.Bind();
//            Model.Check_PubTech_School = PubTechSchool.FecthListItem().ToList();

//            BaseBag PriTechSchool = new BaseBag(@"SELECT 
//            U.UNIVERSITY_ID,
//            U.UNIVERSITY_NAME
//            FROM 
//            SYS_B_UNIVERSITY U
//            WHERE
//            U.UNIVERSITY_KIND = 'PRIVATE'
//            AND 
//            U.UNIVERSITY_TYPE = 'TECH'
//            and u.ACTIVE = 'y'", "", "UNIVERSITY_ID", "UNIVERSITY_NAME");
//            PriTechSchool.Bind();
//            Model.Check_PriTech_School = PriTechSchool.FecthListItem().ToList();

//            BaseBag RelSchool = new BaseBag(@"SELECT 
//            U.UNIVERSITY_ID,
//            U.UNIVERSITY_NAME
//            FROM 
//            SYS_B_UNIVERSITY U
//            WHERE
//            U.UNIVERSITY_TYPE = 'Rel' and u.ACTIVE = 'y'", "", "UNIVERSITY_ID", "UNIVERSITY_NAME");
//            RelSchool.Bind();
//            Model.Check_Rel_School = RelSchool.FecthListItem().ToList();

//            BaseBag AirSchool = new BaseBag(@"SELECT 
//            U.UNIVERSITY_ID,
//            U.UNIVERSITY_NAME
//            FROM 
//            SYS_B_UNIVERSITY U
//            WHERE
//            U.UNIVERSITY_TYPE = 'Air' and u.ACTIVE = 'y'", "", "UNIVERSITY_ID", "UNIVERSITY_NAME");
//            AirSchool.Bind();
//            Model.Check_Air_School = AirSchool.FecthListItem().ToList();

//            BaseBag MilSchool = new BaseBag(@"SELECT 
//            U.UNIVERSITY_ID,
//            U.UNIVERSITY_NAME
//            FROM 
//            SYS_B_UNIVERSITY U
//            WHERE
//            U.UNIVERSITY_TYPE = 'Mil' and u.ACTIVE = 'y'", "", "UNIVERSITY_ID", "UNIVERSITY_NAME");
//            MilSchool.Bind();
//            Model.Check_Mil_School = MilSchool.FecthListItem().ToList();
            #endregion

            ViewData["School"] = Model.CheckBoxList_School_Model;
                                    
            return PartialView("CheckBoxListSchool", Model);
        }
        #endregion

        #region ComboList Nation
        public ActionResult CheckBoxListNation(string[] STATE)
        {            
            string subSql = "";

            if (STATE != null && STATE[0].ToString() != "")
            {
                string subquerySTATE = "";

                foreach (var item in STATE)
                {

                    subquerySTATE += " OR STATE = '" + item + "'";
                }

                subquerySTATE = " AND (" + subquerySTATE.Substring(4) + ")";

                subSql += subquerySTATE;
            }

            if (!string.IsNullOrEmpty(subSql))
            {
                subSql = "WHERE " + subSql.Substring(4);
            }            

            IP_Web.Models.BrowseViewModels CheckBoxList = new Models.BrowseViewModels();

            BaseBag NATION = new BaseBag(@"SELECT dbo.Padleft( NATION_ID,'0',3) AS NATION_ID, NAME FROM SYS_NATION " + subSql, " ORDER BY NATION_ID", "NATION_ID", "NAME");
            NATION.Bind();
            IP_Web.Models.BrowseViewModels Model = new BrowseViewModels();
            Model.CheckBoxList_Nation_Model = NATION.FecthListItem().ToList();



            #region 建立篩選國別清單

            BindStateComboBox(ref Model);
            
            #endregion

            ViewData["Nation"] = Model.CheckBoxList_Nation_Model;

            return PartialView("CheckBoxListStateNation", Model);
        }
        #endregion
    }
}
