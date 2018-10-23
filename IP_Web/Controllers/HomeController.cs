using IP_Web.Models;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace IP_Web.Controllers
{
    [RequiresSSL]
    [SwitchSsl(Redirect = true, Mode = SwitchSsl.Protocol.https)]
    //[Authorize]
    [CheckSessionFilterAttribute]
    public class HomeController : BaseController
    {
        public IFormsAuthenticationService FormsService { get; set; }
        public const int OrgPageSize = 10;
        private BaseForm FrmBaseForm;
        private ConnDB objconn = new ConnDB();

        public HomeController()
        {
            ViewData["SiteTitle"] = SiteBase.HEIP;

            //FrmBaseForm = new BaseForm();
        }

        public UPrincipal User
        {
            get { return HttpContext.User as UPrincipal; }
        }

        public IEnumerable<RssFeedItemModel> GetPosts()
        {
            List<RssFeedItemModel> rssList = new List<RssFeedItemModel>();
            string Sql = @"
SELECT CONVERT(VARCHAR(10) , TRX_DATE, 111 ) AS TRX_DATE
,NOTICE_KEY,NOTICE_SERIAL_KEY,
NOTICE_TITLE,NOTICE_CONTENT
,NOTICE_GROUP,ACTIVE
,TRX_USER_KEY
,TRX_USER_SERIAL_KEY
 FROM SYS_NOTICE_BORAD
WHERE ACTIVE='Y'";
            DataTable dt = objconn.GetDataReader(Sql, "");
            List<Notice> noticeList = QueryModelHelper<Notice>.GetModel(new Notice(), dt);
            IEnumerable<Notice> notices = noticeList;
            foreach (Notice n in notices)
            {
                RssFeedItemModel Rss = new RssFeedItemModel();
                Rss.Type = "[系統公告]";
                Rss.title = string.Format(@"{0}", n.NOTICE_TITLE);
                Rss.link = n.NOTICE_KEY;
                Rss.pubDate = DateTime.Parse(n.TRX_DATE).ToString("yyyy/MM/dd");
                rssList.Add(Rss);
            }
            //int RssCount = 5 - rssList.Count;
            //try
            //{
            //    XDocument feedXml = XDocument.Load("http://www.edu.tw/rss_news.aspx");
            //    IEnumerable<XElement> elements = feedXml.Descendants("item").Skip(0).Take(10);
            //    foreach (XElement element in elements)
            //    {
            //        RssFeedItemModel Rss = new RssFeedItemModel();
            //        Rss.Type = "[最新消息]";
            //        Rss.title = string.Format(@"{0}", element.Element("title").Value);
            //        Rss.link = element.Element("link").Value;
            //        Rss.pubDate = DateTime.Parse(element.Element("pubDate").Value).ToString("yyyy/MM/dd");
            //        rssList.Add(Rss);
            //    }
            //}
            //catch (Exception ex)
            //{
            //}
            var OrderBy = rssList.AsQueryable(); ;
            OrderBy = (from x in OrderBy orderby x.pubDate descending select x);
            OrderBy = OrderBy.Skip(0).Take(8);
            rssList = OrderBy.ToList();
            return rssList;
        }

        public List<SYS_DEP_CODE> GetArea()
        {
            string strSql = string.Empty;
            strSql = @"SELECT DATA_ID AS CITY_ID,DATA_NAME AS CITY
FROM SSYS_COMBOBOX_LIST WHERE DATA_TYPE='AREA'";
            DataTable Area = objconn.GetDataReader(strSql, "");
            return QueryModelHelper<SYS_DEP_CODE>.GetModel(new SYS_DEP_CODE(), Area);
        }

        public List<SYS_DEP_CODE> GetDiscipline()
        {
            string strSql = string.Empty;
            strSql = @"
SELECT DISTINCT DISCIPLINE_NAME, DISCIPLINE_ID
FROM SYS_DEP_CODE
WHERE DISCIPLINE_NAME NOT IN ('其他') ORDER BY DISCIPLINE_ID";
            DataTable Discipline = objconn.GetDataReader(strSql, "");
            return QueryModelHelper<SYS_DEP_CODE>.GetModel(new SYS_DEP_CODE(), Discipline);
        }

        #region 首頁

        [CreateMenu]
        [AcceptVerbs(HttpVerbs.Get)]
        public ActionResult Index()
        {
            int currentPage = 1;
            int pageSize = OrgPageSize;
            BaseBag QUERYITEM = new BaseBag(@"SELECT DATA_ID,DATA_NAME FROM SSYS_COMBOBOX_LIST WHERE DATA_TYPE='SIMPLEQUERY' AND ACTIVE='Y'", "", "DATA_ID", "DATA_NAME");
            QUERYITEM.Bind();
            ViewData["QUERYITEM"] = QUERYITEM.FecthListItem();
            ViewData["currentPage"] = currentPage;
            ViewData["pageSize"] = pageSize;

            return Index(currentPage, pageSize, null);
        }

        [AcceptVerbs(HttpVerbs.Post)]
        [CreateMenu]
        public ActionResult Index(int currentPage, int pageSize, string gridAction)
        {
            BaseBag QUERYITEM = new BaseBag(@"SELECT DATA_ID,DATA_NAME FROM SSYS_COMBOBOX_LIST WHERE DATA_TYPE='SIMPLEQUERY' AND ACTIVE='Y'", "", "DATA_ID", "DATA_NAME");
            QUERYITEM.Bind();
            ViewData["QUERYITEM"] = QUERYITEM.FecthListItem();

            //string NormalSql = @"SELECT * FROM SYS_RPT_INDEX WHERE INDEX_TYPE='NORMAL' ORDER BY KIND,SORT,SEQ";
            //string TechSql = @"SELECT * FROM SYS_RPT_INDEX WHERE INDEX_TYPE='TECH'ORDER BY KIND,SORT,SEQ";
            //string TotalSql = @"SELECT * FROM SYS_RPT_INDEX WHERE INDEX_TYPE='TOTAL' ORDER BY KIND,SORT,SEQ";
            //List<StatisticsTable> Normal = QueryModelHelper<StatisticsTable>.GetModel(new StatisticsTable(), objconn.GetDataReader(NormalSql, ""));
            //List<StatisticsTable> Tech = QueryModelHelper<StatisticsTable>.GetModel(new StatisticsTable(), objconn.GetDataReader(TechSql, ""));
            //List<StatisticsTable> Total = QueryModelHelper<StatisticsTable>.GetModel(new StatisticsTable(), objconn.GetDataReader(TotalSql, ""));
            Index index = new Index();
            //index.Normal = Normal;
            //index.Tech = Tech;
            //index.Total = Total;
            index.Notice = GetPosts();
            index.Area = GetArea();
            index.Discipline = GetDiscipline();

            string SchoolCountSql = @"SELECT
U.UNIVERSITY_KIND,
u.UNIVERSITY_TYPE,
COUNT(*) AS COUNT
FROM
dbo.SYS_B_UNIVERSITY AS U
WHERE not U.UNIVERSITY_TYPE = 'Mil' AND IS_OLD='N'
GROUP BY
u.UNIVERSITY_KIND,
u.UNIVERSITY_TYPE";

            DataTable dt = objconn.GetDataReader(SchoolCountSql, "");
            DataRow[] drPubRegCount = dt.Select(string.Format("UNIVERSITY_KIND='{0}' AND UNIVERSITY_TYPE='{1}'", "Public", "Reg"));
            ViewData["PubRegCount"] = drPubRegCount[0]["COUNT"].ToString();

            DataRow[] drPriRegCount = dt.Select(string.Format("UNIVERSITY_KIND='{0}' AND UNIVERSITY_TYPE='{1}'", "Private", "Reg"));
            ViewData["PriRegCount"] = drPriRegCount[0]["COUNT"].ToString();

            DataRow[] drPriRelCount = dt.Select(string.Format("UNIVERSITY_KIND='{0}' AND UNIVERSITY_TYPE='{1}'", "Private", "Rel"));
            ViewData["PriRelCount"] = drPriRelCount[0]["COUNT"].ToString();

            DataRow[] drPubTechCount = dt.Select(string.Format("UNIVERSITY_KIND='{0}' AND UNIVERSITY_TYPE='{1}'", "Public", "Tech"));
            ViewData["PubTechCount"] = drPubTechCount[0]["COUNT"].ToString();

            DataRow[] drPriTechCount = dt.Select(string.Format("UNIVERSITY_KIND='{0}' AND UNIVERSITY_TYPE='{1}'", "Private", "Tech"));
            ViewData["PriTechCount"] = drPriTechCount[0]["COUNT"].ToString();

            DataRow[] drAirCount = dt.Select(string.Format("UNIVERSITY_KIND='{0}' AND UNIVERSITY_TYPE='{1}'", "Public", "Air"));
            ViewData["AirCount"] = drAirCount[0]["COUNT"].ToString();

            string StudentCountSql = @"SELECT 
SUM(ISNULL(PubRegSCount, 0)) AS PubRegSCount,
SUM(ISNULL(PriRegSCount, 0)) AS PriRegSCount,
SUM(ISNULL(PriRelSCount, 0)) AS PriRelSCount,
SUM(ISNULL(PubTechSCount, 0)) AS PubTechSCount,
SUM(ISNULL(PriTechSCount, 0)) AS PriTechSCount,
SUM(ISNULL(AirSCount, 0)) AS AirSCount
FROM(
SELECT 
CASE WHEN S1.UKIND='Public' and S1.UTYPE='Reg' then SUM(CONVERT(INT,S1.D_10_COUNT)) end as PubRegSCount,
CASE WHEN S1.UKIND='Private' and S1.UTYPE='Reg' then SUM(CONVERT(INT,S1.D_10_COUNT)) end as PriRegSCount,
CASE WHEN S1.UKIND='Private' and S1.UTYPE='Rel' then SUM(CONVERT(INT,S1.D_10_COUNT)) end as PriRelSCount,
CASE WHEN S1.UKIND='Public' and S1.UTYPE='Tech' then SUM(CONVERT(INT,S1.D_10_COUNT)) end as PubTechSCount,
CASE WHEN S1.UKIND='Private' and S1.UTYPE='Tech' then SUM(CONVERT(INT,S1.D_10_COUNT)) end as PriTechSCount,
CASE WHEN S1.UKIND='Public' and S1.UTYPE='Air' then SUM(CONVERT(INT,S1.D_10_COUNT)) end as AirSCount
FROM SYS_RPT_S1_SUM_VIEW S1
WHERE S1.YEAR=106 AND S1.SEMESTER=1 and DEP_DET_TYPE NOT IN ('TNB1', 'TNB4')
GROUP BY 
S1.UKIND, S1.UTYPE) A";

            DataTable dt1 = objconn.GetDataReader(StudentCountSql, "");
            DataRow[] drPubRegSCount = dt1.Select();
            ViewData["PubRegSCount"] = int.Parse(drPubRegSCount[0]["PubRegSCount"].ToString());

            DataRow[] drPriRegSCount = dt1.Select();
            ViewData["PriRegSCount"] = int.Parse(drPriRegSCount[0]["PriRegSCount"].ToString());

            DataRow[] drPriRelSCount = dt1.Select();
            ViewData["PriRelSCount"] = int.Parse(drPriRelSCount[0]["PriRelSCount"].ToString());

            DataRow[] drPubTechSCount = dt1.Select();
            ViewData["PubTechSCount"] = int.Parse(drPubTechSCount[0]["PubTechSCount"].ToString());

            DataRow[] drPriTechSCount = dt1.Select();
            ViewData["PriTechSCount"] = int.Parse(drPriTechSCount[0]["PriTechSCount"].ToString());

            DataRow[] drAirSCount = dt1.Select();
            ViewData["AirSCount"] = int.Parse(drAirSCount[0]["AirSCount"].ToString());

            return View(index);
            //return View();
        }

        public ActionResult NoticeDetial(string key)
        {
            DataTable dt = Client.ActiveucClient.GetDataReader(string.Format(@"SELECT * FROM SYS_NOTICE_BORAD WHERE NOTICE_KEY='{0}'", key), "");
            if (dt.Rows.Count > 0)
            {
                ViewData["Title"] = dt.Rows[0]["NOTICE_TITLE"].ToString();
                ViewData["Content"] = dt.Rows[0]["NOTICE_CONTENT"].ToString();
            }
            return View();
        }

        public BaseForm NoticeData()
        {
            FrmBaseForm = new BaseForm();
            FrmBaseForm.SQLMasterQuery = @"
SELECT CONVERT(VARCHAR(10) , TRX_DATE, 111 ) AS TRX_DATE
,NOTICE_KEY,NOTICE_SERIAL_KEY,
NOTICE_TITLE,NOTICE_CONTENT
,NOTICE_GROUP,ACTIVE
,TRX_USER_KEY
,TRX_USER_SERIAL_KEY
 FROM SYS_NOTICE_BORAD
WHERE ACTIVE='Y'";
            FrmBaseForm.SQLLogQuery = @"
SELECT CONVERT(VARCHAR(10) , TRX_DATE, 111 ) AS TRX_DATE
,NOTICE_KEY,NOTICE_SERIAL_KEY,
NOTICE_TITLE,NOTICE_CONTENT
,NOTICE_GROUP,ACTIVE
,TRX_USER_KEY,TRX_USER_SERIAL_KEY
 FROM SYS_NOTICE_BORAD
WHERE ACTIVE='Y'";
            FrmBaseForm.SQLHideDataQuery = @"
SELECT CONVERT(VARCHAR(10) , TRX_DATE, 111 ) AS TRX_DATE
,NOTICE_KEY,NOTICE_SERIAL_KEY,
NOTICE_TITLE,NOTICE_CONTENT
,NOTICE_GROUP,ACTIVE
,TRX_USER_KEY,TRX_USER_SERIAL_KEY
 FROM SYS_NOTICE_BORAD
WHERE ACTIVE='Y'";
            FrmBaseForm.MasterSQLConst = @"ORDER BY TRX_DATE DESC";
            FrmBaseForm.LogSQLConst = @"ORDER BY TRX_DATE DESC";
            FrmBaseForm.MasterKeyColumnName = @"NOTICE_KEY";
            FrmBaseForm.MasterSerialKeyColumnName = @"NOTICE_KEY_SERIAL_KEY";
            FrmBaseForm.MasterTableName = "SYS_NOTICE_BORAD";
            FrmBaseForm.LogTableName = "SYS_NOTICE_BORAD_LOG";
            FrmBaseForm.ShowFilter = "N";
            FrmBaseForm.EditForm = "_UserEdit";
            FrmBaseForm.MasterForm = "UserList";
            FrmBaseForm.Load();

            return FrmBaseForm;
        }

        #endregion 首頁

        #region 整合平台首頁

        [CreateMenu]
        [AcceptVerbs(HttpVerbs.Get)]
        public ActionResult HEIPIndex()
        {
            int currentPage = 1;
            int pageSize = OrgPageSize;
            ViewData["currentPage"] = currentPage;
            ViewData["pageSize"] = pageSize;
            return Index(currentPage, pageSize, null);
        }

        [AcceptVerbs(HttpVerbs.Post)]
        public ActionResult HEIPIndex(int currentPage, int pageSize, string gridAction)
        {
            Index index = new Index();
            index.Notice = GetPosts();
            return View(index);
        }

        #endregion 整合平台首頁

        #region 影音教學

        [CreateMenu]
        public ActionResult Tutor()
        {
            return View();
        }

        public ActionResult FileDownload(string Path, string FileName)
        {
            return new ExcelResult { Path = Path, FileName = FileName };
        }

        #endregion 影音教學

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
                stats = "第 " + firstRow + " 筆  總筆數：" + totalRows;
            else
                stats = "第 " + firstRow + "-" + lastRow + " 筆 總筆數：" + totalRows;

            return stats;
        }

        public static SelectList PageSizeSelectList()
        {
            var pageSizes = new List<string> { "1", "2", "5", "10", "100" };
            return new SelectList(pageSizes, "Value");
        }

        #endregion 分頁功能

        [CreateMenu]
        public ActionResult SimpleQueryindex(string UnivertyName, string DepartmentName)
        {
            SimpleQueryViewModels obj = new SimpleQueryViewModels();
            obj.Queryitem = UnivertyName;
            obj.Keyword = DepartmentName;
            return View("SimpleQuery", obj);
        }

        [CreateMenu]
        public void ComplexQueryControlBind()
        {
            BaseBag Area = new BaseBag(@"SELECT DATA_ID,DATA_NAME
FROM SSYS_COMBOBOX_LIST WHERE DATA_TYPE='AREA' AND ACTIVE='Y'", "", "DATA_ID", "DATA_NAME");
            Area.Bind();
            ViewData["Area"] = Area.FecthListItem();

            BaseBag City = new BaseBag(@"SELECT DATA_ID,DATA_NAME
FROM SSYS_COMBOBOX_LIST WHERE DATA_TYPE='CITY' AND ACTIVE='Y'", "", "DATA_ID", "DATA_NAME");
            City.Bind();
            ViewData["City"] = City.FecthListItem();

            BaseBag BuildType = new BaseBag(@"SELECT DATA_ID,DATA_NAME
FROM SSYS_COMBOBOX_LIST WHERE DATA_TYPE='BUILD_TYPE' AND ACTIVE='Y'", "", "DATA_ID", "DATA_NAME");
            BuildType.Bind();
            ViewData["BuildType"] = BuildType.FecthListItem();

            BaseBag UnivertyType = new BaseBag(@"SELECT DATA_ID,DATA_NAME
FROM SSYS_COMBOBOX_LIST WHERE DATA_TYPE='UNIVERSITY_TYPE' AND ACTIVE='Y'", "", "DATA_ID", "DATA_NAME");
            UnivertyType.Bind();
            ViewData["UnivertyType"] = UnivertyType.FecthListItem();

            BaseBag Level = new BaseBag(@"SELECT DATA_ID,DATA_NAME
FROM SSYS_COMBOBOX_LIST WHERE DATA_TYPE='Level' AND ACTIVE='Y'", "", "DATA_ID", "DATA_NAME");
            Level.Bind();
            ViewData["Level"] = Level.FecthListItem();
        }

        [CreateMenu]
        public ActionResult Links()
        {
            return View();
        }

        [CreateMenu]
        public ActionResult Link()
        {
            return View();
        }

        [CreateMenu]
        [AcceptVerbs(HttpVerbs.Get)]
        public ActionResult SiteMap()
        {
            return View();
        }

        [CreateMenu]
        public ActionResult SiteMapbyQuery()
        {
            return View();
        }

        [CreateMenu]
        public ActionResult QA()
        {
            return View();
        }

        [CreateMenu]
        public ActionResult ContactUs()
        {
            ContactUs view = new ContactUs();
            return View(view);
        }

        [CreateMenu]
        [HttpPost, ValidateAntiForgeryToken, ValidateInput(true)]
        public ActionResult ContactUs(ContactUs view)
        {
            ViewData["Title"] = "聯絡我們";
            if (!ModelState.IsValid)
            {
                if (Request.IsAjaxRequest())
                    return Json(new { status = "error", message = "All fields are required." });

                return View(view);
            }
            string Error = string.Empty;
            try
            {
                INotificationService notificationService = new EmailNotificationService(new EmailNotification(view));
                notificationService.Send("Contact");
            }
            catch (NotificationException ex)
            {
                Error = ex.TestMessage;
                ModelState.AddModelError("notifyerror", "無法連接至遠端伺服器。");
            }

            if (Request.IsAjaxRequest())
                return ModelState.IsValid ? Json(new { status = "Success", message = "傳送成功。" }) : Json(new { status = "error", message = Error });

            return ModelState.IsValid ? Success(view) : View(view);
        }

        [CreateMenu]
        public ActionResult ContactUsbyQuery()
        {
            ViewData["Title"] = "聯絡我們";
            return View();
        }

        public MapModel GetMapModel()
        {
            string Sql = string.Format(@"SELECT * FROM (
SELECT U.UNIVERSITY_ID,U.UNIVERSITY_KIND,U.UNIVERSITY_KEY,U.UNIVERSITY_TYPE,U.UNIVERSITY_NAME,U.WEB_ADDRESS
,SL.DATA_NAME AS CITY_NAME,SL.DATA_ID AS CITY_ID,SL.SORTING_CODE
, ROW_NUMBER() OVER(PARTITION BY U.UNIVERSITY_NAME ORDER BY U.UNIVERSITY_ID) AS SEQ
FROM SYS_B_UNIVERSITY U
INNER JOIN SYS_B_UNIVERSITY_AREA A ON U.UNIVERSITY_KEY=A.UNIVERSITY_KEY
INNER JOIN SSYS_COMBOBOX_LIST SL ON A.COUNTY_ID=SL.DATA_ID AND DATA_TYPE='CITY'
WHERE A.UNIVERSITY_TYPE=0 AND U.IS_OLD = 'N' AND U.UNIVERSITY_TYPE not in ('air','mil')
GROUP BY U.UNIVERSITY_ID,U.UNIVERSITY_KEY,U.UNIVERSITY_NAME,A.AREA_NAME
,A.UNIVERSITY_TYPE,SL.DATA_NAME,SL.DATA_ID ,SL.SORTING_CODE
,U.UNIVERSITY_TYPE,U.WEB_ADDRESS,U.UNIVERSITY_KIND
 ) A
WHERE A.SEQ =1
ORDER BY A.SORTING_CODE ,A.UNIVERSITY_ID,A.UNIVERSITY_KIND", "");
            DataTable dt = objconn.GetDataReader(Sql, "");
            string CitySql = string.Format(@"
SELECT DATA_ID,DATA_NAME
FROM SSYS_COMBOBOX_LIST SL WHERE SL.DATA_TYPE='CITY' and data_id <> 'O4'
ORDER BY SORTING_CODE", "");
            DataTable city = objconn.GetDataReader(CitySql, "");
            string Typesql = string.Format(@"
SELECT DATA_ID,DATA_NAME
FROM SSYS_COMBOBOX_LIST SL WHERE SL.DATA_TYPE='UNIVERSITY_TYPE' and DATA_ID not in ('air','mil')
ORDER BY SORTING_CODE", "");
            DataTable Type = objconn.GetDataReader(Typesql, "");
            MapModel map = new MapModel();
            map.UniversityType = QueryModelHelper<UniversityType>.GetQueryable(new UniversityType(), Type);
            map.CityList = QueryModelHelper<City>.GetQueryable(new City(), city);
            map.MapList = QueryModelHelper<Map>.GetQueryable(new Map(), dt);
            return map;
        }

        [CreateMenu]
        public ActionResult UniversityList()
        {
            return View(GetMapModel());
        }

        [CreateMenu]
        public ActionResult StartDownload(string Path, string FileName)
        {
            return new ExcelResult { Path = Path, FileName = FileName };
        }

        [CreateMenu]
        public ActionResult UniversityMap()
        {
            return View(GetMapModel());
        }

        [CreateMenu]
        public ActionResult About()
        {
            return View();
        }

        [CreateMenu]
        public ActionResult AboutbyQuery()
        {
            return View();
        }

        [CreateMenu]
        public ActionResult Main()
        {
            return View();
        }

        //
        // GET: /BaseForm/Details/5
        public ActionResult getAjaxTab(int id)
        {
            string viewName = string.Empty;
            tabTextService serv = new tabTextService();
            tabViewModel myModel = serv.getTabViewModel();
            switch (id)
            {
                case 1:
                    viewName = "_tab1";
                    break;

                case 2:
                    viewName = "_tab2";
                    break;

                case 3:
                    viewName = "_tab3";
                    break;

                default:
                    viewName = "_error";
                    break;
            }
            System.Threading.Thread.Sleep(1000);
            return PartialView(viewName, myModel);
        }

        public ActionResult Details(int id)
        {
            return View();
        }
    }
}