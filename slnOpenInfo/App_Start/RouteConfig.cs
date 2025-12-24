using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.Mvc;
using System.Web.Routing;

namespace OpenData
{
    public sealed class RouteConfig
    {
        public static void UdataRegisterRoutes(RouteCollection routes)
        {
            routes.IgnoreRoute("{resource}.axd/{*pathInfo}");
            routes.MapMvcAttributeRoutes();

            //放最上面的規則,會優先執行,而不是看name:Default才優先執行
            //一開始只有網址https://udb.moe.edu.tw時,沒有Controller和action
            //就會載入下面第一條規則

            ///首頁、資訊介紹
            routes.MapRoute(
                name: "OpenData",
                url: "udata/{action}",
                defaults: new { controller = "OpenData", action = "Index", id = UrlParameter.Optional }, constraints: new { action = "(Index)" },
                namespaces: new[] { "OpenData.Controllers" });

            ///相關連結、計畫緣起、網站導覽、聯絡我們、公告
            routes.MapRoute(
                name: "Home",
                url: "udata/{action}",
                defaults: new { controller = "Home", action = "Index", id = UrlParameter.Optional }, constraints: new { action = "(RelationLink|AboutProject|Sitemap|Contact|Notice|DataDownload|Introduction)" }, namespaces: new[] { "OpenData.Controllers" });

            ///快速查詢
            routes.MapRoute(
                name: "QuickSearch",
                url: "udata/OpenData/QuickSearch/{KeyWord}",
                defaults: new { controller = "OpenData", action = "QuickSearch", KeyWord = UrlParameter.Optional }, constraints: new { action = "(QuickSearch)" }, namespaces: new[] { "OpenData.Controllers" });

            ///以地區查詢
            routes.MapRoute(
                name: "FindUniversityByArea",
                url: "udata/Area/{City_name}/{City_id}",
                defaults: new { controller = "OpenData", action = "FindUniversityByArea", id = UrlParameter.Optional }, constraints: new { }, namespaces: new[] { "OpenData.Controllers" });

            ///以學制查詢
            routes.MapRoute(
                name: "FindUniversityByEduSystem",
                url: "udata/EduSystem/{HEIP_SYSTEM_NAME}/{HEIP_SYSTEM_ID}",
                defaults: new { controller = "OpenData", action = "FindUniversityByEduSystem", id = UrlParameter.Optional }, constraints: new { }, namespaces: new[] { "OpenData.Controllers" });

            ///以領域查詢
            routes.MapRoute(
                name: "ISCED",
                url: "udata/ISCED/{ISCEDId}",
                defaults: new { controller = "OpenData", action = "ISCEDDetailedList", id = UrlParameter.Optional }
                , constraints: new
                {
                    ISCEDId = new ISCEDConstraint(),
                    action = "(ISCEDDetailedList)"
                }
                , namespaces: new[] { "OpenData.Controllers" });

            ///細學類查詢
            routes.MapRoute(
                name: "FindUniversityByISCED",
                url: "udata/{ISCED}/{DiscplineName}/{DiscplineId}/{ClassName}/{ClassId}",
                defaults: new { controller = "OpenData", action = "FindUniversityByISCED", id = UrlParameter.Optional }
                , constraints: new { ISCED = "ISCED" }
                , namespaces: new[] { "OpenData.Controllers" });

            ///學校、地區=>統計卡片
            routes.MapRoute(
                name: "StatCardList",
                url: "udata/StatCardList/{CardType}/{UNIVERSITY_KEY}/{UNIVERSITY_ID}/{UNIVERSITY_NAME}",
                defaults: new { controller = "OpenData", action = "StatCardList", id = UrlParameter.Optional }, constraints: new
                {
                    CardType = "University",
                }, namespaces: new[] { "OpenData.Controllers" });

            ///地區=>統計卡片
            routes.MapRoute(
                name: "AreaStatCardList",
                url: "udata/StatCardList/{CardType}/{UNIVERSITY_KEY}/{UNIVERSITY_ID}/{UNIVERSITY_NAME}/{AREA_ID}/{AREA_NAME}",
                defaults: new { controller = "OpenData", action = "StatCardList", id = UrlParameter.Optional }, constraints: new
                {
                    CardType = "Area",
                    action = "StatCardList"
                }, namespaces: new[] { "OpenData.Controllers" });

            ///學制=>統計卡片
            routes.MapRoute(
                name: "EduSystemStatCardList",
                url: "udata/StatCardList/{CardType}/{UNIVERSITY_KEY}/{UNIVERSITY_ID}/{UNIVERSITY_NAME}/{HEIP_SYSTEM_ID}/{HEIP_SYSTEM_NAME}",
                defaults: new { controller = "OpenData", action = "StatCardList", id = UrlParameter.Optional }, constraints: new
                {
                    CardType = "EduSystem",
                    HEIP_SYSTEM_ID = "(2R|2T|2TA|5|4R|4T|4TA|MR|MT|D)"
                    ,
                    action = "StatCardList"
                }, namespaces: new[] { "OpenData.Controllers" });
            ///學門、學類=>統計卡片
            routes.MapRoute(
                name: "ISCEDStatCardList",
                url: "udata/StatCardList/{CardType}/{UNIVERSITY_KEY}/{UNIVERSITY_ID}/{UNIVERSITY_NAME}/{ISCED_ID}/{ISCED_NAME}",
                defaults: new { controller = "OpenData", action = "StatCardList", id = UrlParameter.Optional }, constraints: new
                {
                    CardType = "ISCED",
                    ISCED_ID = new ISCEDConstraint()
                }, namespaces: new[] { "OpenData.Controllers" });

            ///表冊下載
            routes.MapRoute(
               name: "ReportDownload",
               url: "udata/{controller}/{ClassName}/{FileName}",
               defaults: new { controller = "Download", action = "StartDownload", id = UrlParameter.Optional }
               , constraints: new
               {
               }
               , namespaces: new[] { "OpenData.Controllers" });

            ///表冊分類
            routes.MapRoute(
                name: "ReportCategories",
                url: "udata/{action}/{id}",
                defaults: new { controller = "Report", action = "ReportCategories", id = UrlParameter.Optional }, constraints: new
                {
                    action = "ReportCategories"
                }, namespaces: new[] { "OpenData.Controllers.Report" }
                );
            ///表冊初始
            routes.MapRoute(
                name: "Report",
                url: "udata/DetailReportList/{RptType}/{controller}/Index",
                defaults: new { action = "Index", id = UrlParameter.Optional }, constraints: new { RptType = "(學生類|教職類|校務類|研究類|財務類|校務評鑑)" }, namespaces: new[] { "OpenData.Controllers.Report.Student", "OpenData.Controllers.Report.Teahcer", "OpenData.Controllers.Report.School", "OpenData.Controllers.Report.Research", "OpenData.Controllers.Report.Finance", "OpenData.Controllers.Report.Evaluation" });

            ///下拉選單更新
            routes.MapRoute(
                name: "CreateUniversityList",
                url: "udata/DetailReportList/{RptType}/{controller}/CreateUniversityList",
                defaults: new { action = "CreateUniversityList", id = UrlParameter.Optional }, constraints: new
                {
                    RptType = "(學生類|教職類|校務類|研究類|財務類|校務評鑑)"
                    ,
                    action = "(CreateUniversityList)"
                }
                , namespaces: new[] { "OpenData.Controllers.Report.Student", "OpenData.Controllers.Report.Teahcer", "OpenData.Controllers.Report.School", "OpenData.Controllers.Report.Research", "OpenData.Controllers.Report.Finance", "OpenData.Controllers.Report.Evaluation" });

            ///表冊查詢
            routes.MapRoute(
                name: "ReportFilter",
                url: "udata/DetailReportList/{RptType}/{controller}/Filter",
                defaults: new { action = "Filter", id = UrlParameter.Optional }, constraints: new { RptType = "(學生類|教職類|校務類|研究類|財務類|校務評鑑)" }, namespaces: new[] { "OpenData.Controllers.Report.Student", "OpenData.Controllers.Report.Teahcer", "OpenData.Controllers.Report.School", "OpenData.Controllers.Report.Research", "OpenData.Controllers.Report.Finance", "OpenData.Controllers.Report.Evaluation" });
            ///表冊分頁
            routes.MapRoute(
                name: "ReportPaging",
                url: "udata/DetailReportList/{RptType}/{controller}/Page",
                defaults: new { action = "Read", id = UrlParameter.Optional }, constraints: new { RptType = "(學生類|教職類|校務類|研究類|財務類|校務評鑑)" }, namespaces: new[] { "OpenData.Controllers.Report.Student", "OpenData.Controllers.Report.Teahcer", "OpenData.Controllers.Report.School", "OpenData.Controllers.Report.Research", "OpenData.Controllers.Report.Finance", "OpenData.Controllers.Report.Evaluation" });

            ///表冊下載
            routes.MapRoute(
                name: "ReportExport",
                url: "udata/DetailReportList/{RptType}/{controller}/Export",
                defaults: new { action = "Export", id = UrlParameter.Optional }, constraints: new
                {
                    RptType = "(學生類|教職類|校務類|研究類|財務類|校務評鑑)"
                    ,
                    action = "(Export)"
                }
                , namespaces: new[] { "OpenData.Controllers.Report.Student", "OpenData.Controllers.Report.Teahcer", "OpenData.Controllers.Report.School", "OpenData.Controllers.Report.Research", "OpenData.Controllers.Report.Finance", "OpenData.Controllers.Report.Evaluation" });

            ///表冊下載
            routes.MapRoute(
                name: "ReportDownloadFile",
                url: "udata/DetailReportList/{RptType}/{controller}/Download/",
                defaults: new { action = "Download", id = UrlParameter.Optional }, constraints: new
                {
                    RptType = "(學生類|教職類|校務類|研究類|財務類|校務評鑑)"
                    ,
                    action = "(Download)"
                }
                , namespaces: new[] { "OpenData.Controllers.Report.Student", "OpenData.Controllers.Report.Teahcer", "OpenData.Controllers.Report.School", "OpenData.Controllers.Report.Research", "OpenData.Controllers.Report.Finance", "OpenData.Controllers.Report.Evaluation"});

            // 前台偵錯方法支援
            routes.MapRoute(
                name: "Report校務評鑑Export",
                url: "udata/DetailReportList/{RptType}/{controller}/校務評鑑Export",
                defaults: new { action = "校務評鑑Export", id = UrlParameter.Optional }, 
                constraints: new { RptType = "(學生類|教職類|校務類|研究類|財務類|校務評鑑)", action = "(校務評鑑Export)" },
                namespaces: new[] { "OpenData.Controllers.Report.Student", "OpenData.Controllers.Report.Teahcer", "OpenData.Controllers.Report.School", "OpenData.Controllers.Report.Research", "OpenData.Controllers.Report.Finance", "OpenData.Controllers.Report.Evaluation"});

            routes.MapRoute(
                name: "ReportDebugExportInfo", 
                url: "udata/DetailReportList/{RptType}/{controller}/DebugExportInfo",
                defaults: new { action = "DebugExportInfo", id = UrlParameter.Optional },
                constraints: new { RptType = "(學生類|教職類|校務類|研究類|財務類|校務評鑑)", action = "(DebugExportInfo)" },
                namespaces: new[] { "OpenData.Controllers.Report.Student", "OpenData.Controllers.Report.Teahcer", "OpenData.Controllers.Report.School", "OpenData.Controllers.Report.Research", "OpenData.Controllers.Report.Finance", "OpenData.Controllers.Report.Evaluation"});

            routes.MapRoute(
                name: "ReportDebugDataInfo",
                url: "udata/DetailReportList/{RptType}/{controller}/DebugDataInfo", 
                defaults: new { action = "DebugDataInfo", id = UrlParameter.Optional },
                constraints: new { RptType = "(學生類|教職類|校務類|研究類|財務類|校務評鑑)", action = "(DebugDataInfo)" },
                namespaces: new[] { "OpenData.Controllers.Report.Student", "OpenData.Controllers.Report.Teahcer", "OpenData.Controllers.Report.School", "OpenData.Controllers.Report.Research", "OpenData.Controllers.Report.Finance", "OpenData.Controllers.Report.Evaluation"});

            ///歷史資訊
            routes.MapRoute(
            name: "DataDownload"
                , url: "udata/{action}/{Year}"
                , defaults: new { controller = "Historical", action = "DataDownload", id = UrlParameter.Optional }
                , constraints: new
                {
                    Year = new PeriodConstraint()
                }
                , namespaces: new[] { "OpenData.Controllers" });

            routes.MapRoute(
            name: "FileDownload"
                , url: "udata/{action}/{sFileCode}"
                , defaults: new { controller = "Historical", action = "FileDownload", id = UrlParameter.Optional }
                , constraints: new
                {
                    sFileCode = new FileCodeConstraint(),
                    action = "(FileDownload)"
                }
                , namespaces: new[] { "OpenData.Controllers" });

            //2017/03/30 資料下載
            //public ActionResult FileDownload(string sDir_1, string sDir_2, string sFileName)
            //注意副檔名,也會影響Route
            //routes.MapRoute(
            //	name: "FileDownloadx",
            //	url: "Home/FileDownload/{sFileCode}",
            //	defaults: new
            //	{
            //		controller = "Home",
            //		action = "FileDownload",
            //		sFileCode = ""
            //	});

            //routes.MapRoute(
            //   name: "HistoricalDataDownload",
            //   url: "{action}/{year}",
            //   defaults: new { controller = "Historical", action = "DataDownload", id = UrlParameter.Optional }, constraints: new
            //   {
            //	   action = "DataDownload"
            //   }, namespaces: new[] { "OpenData.Controllers.Historical" }
            //   );

            ///
            //       routes.MapRoute(
            //name: "CardExport",
            //url: "{controller}/Export",
            //defaults: new { action = "Export", id = UrlParameter.Optional }, constraints: new
            //{
            //    FileType = "(xlsx|ods|csv)"
            //    ,
            //    action = "(Export)"
            //}
            //, namespaces: new[] { "OpenData.Controllers.Report.Student", "OpenData.Controllers.Report.Teahcer", "OpenData.Controllers.Report.School", "OpenData.Controllers.Report.Research", "OpenData.Controllers.Report.Finance" });

            ///Card下載
            routes.MapRoute(
                name: "CardExport",
                url: "udata/DetailReport/{controller}/{action}/{FileType}/Parameter",
                defaults: new { action = "Export", id = UrlParameter.Optional }, constraints: new
                {
                    FileType = "(xlsx|ods|csv)"
                    ,
                    action = "(Export)"
                }
                , namespaces: new[] { "OpenData.Controllers.Report.Student", "OpenData.Controllers.Report.Teahcer", "OpenData.Controllers.Report.School", "OpenData.Controllers.Report.Research", "OpenData.Controllers.Report.Finance" });

            /// Card下載
            routes.MapRoute(
                name: "CardDownloadFile",
                url: "udata/DetailReport/{controller}/Download/{fileGuid}",
                defaults: new
                {
                    action = "Download",
                    id = UrlParameter.Optional,
                    httproute = true
                }, constraints: new
                {
                    fileGuid = "(-)",
                    action = "(Download)"
                }
                , namespaces: new[] { "OpenData.Controllers.Report.Student", "OpenData.Controllers.Report.Teahcer", "OpenData.Controllers.Report.School", "OpenData.Controllers.Report.Research", "OpenData.Controllers.Report.Finance" });

            ///TourCard
            routes.MapRoute(
             name: "ReportTourCard",
             url: "udata/DetailReport/{controller}/TourCard/{Card}",
             defaults: new { action = "TourCard", id = UrlParameter.Optional }, constraints: new
             {
                 //controller="StatStudent",
                 Card = "(Parameter|UniversityKey|UniversityId|UniversityName|IscedId|IscedName|EduSystemId|EduSystemName)",
                 action = "(TourCard)"
             }, namespaces: new[] { "OpenData.Controllers.Report" });
            //           routes.MapRoute(
            //name: "ReportTourCard",
            //url: "DetailReport/{controller}/{action}/{Parameter}",
            //defaults: new { action = "TourCard", id = UrlParameter.Optional }, constraints: new
            //{
            //    Parameter = "(Parameter|UniversityKey|UniversityId|UniversityName|IscedId|IscedName|EduSystemId|EduSystemName)",
            //    action = "(TourCard)"
            //}, namespaces: new[] { "OpenData.Controllers.Report" });
            ///CardList 詳細查詢
            routes.MapRoute(
                name: "ReportTourFilter",
                url: "udata/DetailReport/{controller}/TourFilter/Parameter",
                defaults: new { action = "TourFilter", id = UrlParameter.Optional }, constraints: new
                {
                    action = "(TourFilter)"
                }, namespaces: new[] { "OpenData.Controllers.Report" });
            ///CardList 詳細查詢分頁
            routes.MapRoute(
                name: "ReportTourRead",
                url: "udata/DetailReport/{controller}/TourRead/Parameter",
                defaults: new { action = "TourRead", id = UrlParameter.Optional }, constraints: new
                {
                    action = "(TourRead)"
                }, namespaces: new[] { "OpenData.Controllers.Report" });

            //routes.MapRoute(
            //  name: "Error",
            //  url: "{controller}/{action}/{status}",
            //  defaults: new { controller = "Error", action = "Index", id = UrlParameter.Optional }, constraints: new
            //  {
            //      status = "(401|403|404|500)",
            //      action = "(Index)"
            //  }, namespaces: new[] { "OpenData.Controllers" });
            routes.MapRoute(
                name: "RouteError",
                url: "udata/{controller}/{status}",
                defaults: new { controller = "Error", action = "ErrorPage", message = UrlParameter.Optional }, constraints: new
                {
                    //message = "Error",
                    status = "(401|402|403|404|500|503)",
                    action = "(ErrorPage)"
                }, namespaces: new[] { "OpenData.Controllers" });
            //  routes.MapRoute(
            //    name: "Default",
            //    url: "{controller}/{action}/{id}",
            //    defaults: new { controller = "Error", action = "Error", id = UrlParameter.Optional }
            //);

            ///登入
            routes.MapRoute(
                name: "Login",
                url: "udata/Login",
                defaults: new { controller = "Account", action = "Login", id = UrlParameter.Optional }, constraints: new { controller = "Account", action = "Login" },
                namespaces: new[] { "OpenData.Controllers.Account" });

            routes.MapRoute(
              name: "Default",
              url: "udata/{controller}/{action}/{id}",
              defaults: new { controller = "OpenData", action = "Index", id = UrlParameter.Optional });

            //  routes.MapRoute(
            //      name: "Query",
            //      url: "{controller}/{action}/{id}",
            //      defaults: new { controller = "Query", action = "Index", id = UrlParameter.Optional }
            //  );

            routes.MapRoute("Catch All", "{*path}", new { controller = "Error", action = "Index" });
        }
        public static void RegisterRoutes(RouteCollection routes)
        {
            routes.IgnoreRoute("{resource}.axd/{*pathInfo}");
            routes.MapMvcAttributeRoutes();

            //放最上面的規則,會優先執行,而不是看name:Default才優先執行
            //一開始只有網址https://udb.moe.edu.tw時,沒有Controller和action
            //就會載入下面第一條規則

            ///首頁、資訊介紹
            routes.MapRoute(
                name: "OpenData",
                url: "{action}",
                defaults: new { controller = "OpenData", action = "Index", id = UrlParameter.Optional }, constraints: new { action = "(Index)" },
                namespaces: new[] { "OpenData.Controllers" });

            ///相關連結、計畫緣起、網站導覽、聯絡我們、公告
            routes.MapRoute(
                name: "Home",
                url: "{action}",
                defaults: new { controller = "Home", action = "Index", id = UrlParameter.Optional }, constraints: new { action = "(RelationLink|AboutProject|Sitemap|Contact|Notice|DataDownload|Introduction)" }, namespaces: new[] { "OpenData.Controllers" });

            ///快速查詢
            routes.MapRoute(
                name: "QuickSearch",
                url: "OpenData/QuickSearch/{KeyWord}",
                defaults: new { controller = "OpenData", action = "QuickSearch", KeyWord = UrlParameter.Optional }, constraints: new { action = "(QuickSearch)" }, namespaces: new[] { "OpenData.Controllers" });

            ///以地區查詢
            routes.MapRoute(
                name: "FindUniversityByArea",
                url: "Area/{City_name}/{City_id}",
                defaults: new { controller = "OpenData", action = "FindUniversityByArea", id = UrlParameter.Optional }, constraints: new { }, namespaces: new[] { "OpenData.Controllers" });

            ///以學制查詢
            routes.MapRoute(
                name: "FindUniversityByEduSystem",
                url: "EduSystem/{HEIP_SYSTEM_NAME}/{HEIP_SYSTEM_ID}",
                defaults: new { controller = "OpenData", action = "FindUniversityByEduSystem", id = UrlParameter.Optional }, constraints: new { }, namespaces: new[] { "OpenData.Controllers" });

            ///以領域查詢
            routes.MapRoute(
                name: "ISCED",
                url: "ISCED/{ISCEDId}",
                defaults: new { controller = "OpenData", action = "ISCEDDetailedList", id = UrlParameter.Optional }
                , constraints: new
                {
                    ISCEDId = new ISCEDConstraint(),
                    action = "(ISCEDDetailedList)"
                }
                , namespaces: new[] { "OpenData.Controllers" });

            ///細學類查詢
            routes.MapRoute(
                name: "FindUniversityByISCED",
                url: "{ISCED}/{DiscplineName}/{DiscplineId}/{ClassName}/{ClassId}",
                defaults: new { controller = "OpenData", action = "FindUniversityByISCED", id = UrlParameter.Optional }
                , constraints: new { ISCED = "ISCED" }
                , namespaces: new[] { "OpenData.Controllers" });

            ///學校、地區=>統計卡片
            routes.MapRoute(
                name: "StatCardList",
                url: "StatCardList/{CardType}/{UNIVERSITY_KEY}/{UNIVERSITY_ID}/{UNIVERSITY_NAME}",
                defaults: new { controller = "OpenData", action = "StatCardList", id = UrlParameter.Optional }, constraints: new
                {
                    CardType = "University",
                }, namespaces: new[] { "OpenData.Controllers" });

            ///地區=>統計卡片
            routes.MapRoute(
                name: "AreaStatCardList",
                url: "StatCardList/{CardType}/{UNIVERSITY_KEY}/{UNIVERSITY_ID}/{UNIVERSITY_NAME}/{AREA_ID}/{AREA_NAME}",
                defaults: new { controller = "OpenData", action = "StatCardList", id = UrlParameter.Optional }, constraints: new
                {
                    CardType = "Area",
                    action = "StatCardList"
                }, namespaces: new[] { "OpenData.Controllers" });

            ///學制=>統計卡片
            routes.MapRoute(
                name: "EduSystemStatCardList",
                url: "StatCardList/{CardType}/{UNIVERSITY_KEY}/{UNIVERSITY_ID}/{UNIVERSITY_NAME}/{HEIP_SYSTEM_ID}/{HEIP_SYSTEM_NAME}",
                defaults: new { controller = "OpenData", action = "StatCardList", id = UrlParameter.Optional }, constraints: new
                {
                    CardType = "EduSystem",
                    HEIP_SYSTEM_ID = "(2R|2T|2TA|5|4R|4T|4TA|MR|MT|D)"
                    ,
                    action = "StatCardList"
                }, namespaces: new[] { "OpenData.Controllers" });
            ///學門、學類=>統計卡片
            routes.MapRoute(
                name: "ISCEDStatCardList",
                url: "StatCardList/{CardType}/{UNIVERSITY_KEY}/{UNIVERSITY_ID}/{UNIVERSITY_NAME}/{ISCED_ID}/{ISCED_NAME}",
                defaults: new { controller = "OpenData", action = "StatCardList", id = UrlParameter.Optional }, constraints: new
                {
                    CardType = "ISCED",
                    ISCED_ID = new ISCEDConstraint()
                }, namespaces: new[] { "OpenData.Controllers" });

            ///表冊下載
            routes.MapRoute(
               name: "ReportDownload",
               url: "{controller}/{ClassName}/{FileName}",
               defaults: new { controller = "Download", action = "StartDownload", id = UrlParameter.Optional }
               , constraints: new
               {
               }
               , namespaces: new[] { "OpenData.Controllers" });

            ///表冊分類
            routes.MapRoute(
                name: "ReportCategories",
                url: "{action}/{id}",
                defaults: new { controller = "Report", action = "ReportCategories", id = UrlParameter.Optional }, constraints: new
                {
                    action = "ReportCategories"
                }, namespaces: new[] { "OpenData.Controllers.Report" }
                );
            ///表冊細項
            routes.MapRoute(
                name: "DetailReportList"
                , url: "{action}/{RptType}"
                , defaults: new { controller = "Report", action = "DetailReportList", id = UrlParameter.Optional }, constraints: new { RptType = "(學生類|教職類|校務類|研究類|財務類|校務評鑑)" }, namespaces: new[] { "OpenData.Controllers.Report" });
            ///表冊初始
            routes.MapRoute(
                name: "Report",
                url: "DetailReportList/{RptType}/{controller}/Index",
                defaults: new { action = "Index", id = UrlParameter.Optional }, constraints: new { RptType = "(學生類|教職類|校務類|研究類|財務類|校務評鑑)" }, namespaces: new[] { "OpenData.Controllers.Report.Student", "OpenData.Controllers.Report.Teahcer", "OpenData.Controllers.Report.School", "OpenData.Controllers.Report.Research", "OpenData.Controllers.Report.Finance","OpenData.Controllers.Report.Evaluation" });

            ///下拉選單更新
            routes.MapRoute(
                name: "CreateUniversityList",
                url: "DetailReportList/{RptType}/{controller}/CreateUniversityList",
                defaults: new { action = "CreateUniversityList", id = UrlParameter.Optional }, constraints: new
                {
                    RptType = "(學生類|教職類|校務類|研究類|財務類|校務評鑑)"
                    ,
                    action = "(CreateUniversityList)"
                }
                , namespaces: new[] { "OpenData.Controllers.Report.Student", "OpenData.Controllers.Report.Teahcer", "OpenData.Controllers.Report.School", "OpenData.Controllers.Report.Research", "OpenData.Controllers.Report.Finance","OpenData.Controllers.Report.Evaluation" });

            ///表冊查詢
            routes.MapRoute(
                name: "ReportFilter",
                url: "DetailReportList/{RptType}/{controller}/Filter",
                defaults: new { action = "Filter", id = UrlParameter.Optional }, constraints: new { RptType = "(學生類|教職類|校務類|研究類|財務類|校務評鑑)" }, namespaces: new[] { "OpenData.Controllers.Report.Student", "OpenData.Controllers.Report.Teahcer", "OpenData.Controllers.Report.School", "OpenData.Controllers.Report.Research", "OpenData.Controllers.Report.Finance", "OpenData.Controllers.Report.Evaluation" });
            ///表冊分頁
            routes.MapRoute(
                name: "ReportPaging",
                url: "DetailReportList/{RptType}/{controller}/Page",
                defaults: new { action = "Read", id = UrlParameter.Optional }, constraints: new { RptType = "(學生類|教職類|校務類|研究類|財務類|校務評鑑)" }, namespaces: new[] { "OpenData.Controllers.Report.Student", "OpenData.Controllers.Report.Teahcer", "OpenData.Controllers.Report.School", "OpenData.Controllers.Report.Research", "OpenData.Controllers.Report.Finance", "OpenData.Controllers.Report.Evaluation" });

            ///表冊下載
            routes.MapRoute(
                name: "ReportExport",
                url: "DetailReportList/{RptType}/{controller}/Export",
                defaults: new { action = "Export", id = UrlParameter.Optional }, constraints: new
                {
                    RptType = "(學生類|教職類|校務類|研究類|財務類|校務評鑑)"
                    ,
                    action = "(Export)"
                }
                , namespaces: new[] { "OpenData.Controllers.Report.Student", "OpenData.Controllers.Report.Teahcer", "OpenData.Controllers.Report.School", "OpenData.Controllers.Report.Research", "OpenData.Controllers.Report.Finance", "OpenData.Controllers.Report.Evaluation"});

            ///表冊下載
            routes.MapRoute(
                name: "ReportDownloadFile",
                url: "DetailReportList/{RptType}/{controller}/Download",
                defaults: new { action = "Download", id = UrlParameter.Optional }, constraints: new
                {
                    RptType = "(學生類|教職類|校務類|研究類|財務類|校務評鑑)"
                    ,
                    action = "(Download)"
                }
                , namespaces: new[] { "OpenData.Controllers.Report.Student", "OpenData.Controllers.Report.Teahcer", "OpenData.Controllers.Report.School", "OpenData.Controllers.Report.Research", "OpenData.Controllers.Report.Finance","OpenData.Controllers.Report.Evaluation" });

            ///歷史資訊
            routes.MapRoute(
            name: "DataDownload"
                , url: "{action}/{Year}"
                , defaults: new { controller = "Historical", action = "DataDownload", id = UrlParameter.Optional }
                , constraints: new
                {
                    Year = new PeriodConstraint()
                }
                , namespaces: new[] { "OpenData.Controllers" });

            routes.MapRoute(
            name: "FileDownload"
                , url: "{action}/{sFileCode}"
                , defaults: new { controller = "Historical", action = "FileDownload", id = UrlParameter.Optional }
                , constraints: new
                {
                    sFileCode = new FileCodeConstraint(),
                    action = "(FileDownload)"
                }
                , namespaces: new[] { "OpenData.Controllers" });

            //2017/03/30 資料下載
            //public ActionResult FileDownload(string sDir_1, string sDir_2, string sFileName)
            //注意副檔名,也會影響Route
            //routes.MapRoute(
            //	name: "FileDownloadx",
            //	url: "Home/FileDownload/{sFileCode}",
            //	defaults: new
            //	{
            //		controller = "Home",
            //		action = "FileDownload",
            //		sFileCode = ""
            //	});

            //routes.MapRoute(
            //   name: "HistoricalDataDownload",
            //   url: "{action}/{year}",
            //   defaults: new { controller = "Historical", action = "DataDownload", id = UrlParameter.Optional }, constraints: new
            //   {
            //	   action = "DataDownload"
            //   }, namespaces: new[] { "OpenData.Controllers.Historical" }
            //   );

            ///
            //       routes.MapRoute(
            //name: "CardExport",
            //url: "{controller}/Export",
            //defaults: new { action = "Export", id = UrlParameter.Optional }, constraints: new
            //{
            //    FileType = "(xlsx|ods|csv)"
            //    ,
            //    action = "(Export)"
            //}
            //, namespaces: new[] { "OpenData.Controllers.Report.Student", "OpenData.Controllers.Report.Teahcer", "OpenData.Controllers.Report.School", "OpenData.Controllers.Report.Research", "OpenData.Controllers.Report.Finance" });

            ///Card下載
            routes.MapRoute(
                name: "CardExport",
                url: "DetailReport/{controller}/{action}/{FileType}/Parameter",
                defaults: new { action = "Export", id = UrlParameter.Optional }, constraints: new
                {
                    FileType = "(xlsx|ods|csv)"
                    ,
                    action = "(Export)"
                }
                , namespaces: new[] { "OpenData.Controllers.Report.Student", "OpenData.Controllers.Report.Teahcer", "OpenData.Controllers.Report.School", "OpenData.Controllers.Report.Research", "OpenData.Controllers.Report.Finance" });

            /// Card下載
            routes.MapRoute(
                name: "CardDownloadFile",
                url: "DetailReport/{controller}/Download/{fileGuid}",
                defaults: new
                {
                    action = "Download",
                    id = UrlParameter.Optional,
                    httproute = true
                }, constraints: new
                {
                    fileGuid = "(-)",
                    action = "(Download)"
                }
                , namespaces: new[] { "OpenData.Controllers.Report.Student", "OpenData.Controllers.Report.Teahcer", "OpenData.Controllers.Report.School", "OpenData.Controllers.Report.Research", "OpenData.Controllers.Report.Finance" });

            ///TourCard
            routes.MapRoute(
             name: "ReportTourCard",
             url: "DetailReport/{controller}/TourCard/{Card}",
             defaults: new { action = "TourCard", id = UrlParameter.Optional }, constraints: new
             {
                 //controller="StatStudent",
                 Card = "(Parameter|UniversityKey|UniversityId|UniversityName|IscedId|IscedName|EduSystemId|EduSystemName)",
                 action = "(TourCard)"
             }, namespaces: new[] { "OpenData.Controllers.Report" });
            //           routes.MapRoute(
            //name: "ReportTourCard",
            //url: "DetailReport/{controller}/{action}/{Parameter}",
            //defaults: new { action = "TourCard", id = UrlParameter.Optional }, constraints: new
            //{
            //    Parameter = "(Parameter|UniversityKey|UniversityId|UniversityName|IscedId|IscedName|EduSystemId|EduSystemName)",
            //    action = "(TourCard)"
            //}, namespaces: new[] { "OpenData.Controllers.Report" });
            ///CardList 詳細查詢
            routes.MapRoute(
                name: "ReportTourFilter",
                url: "DetailReport/{controller}/TourFilter/Parameter",
                defaults: new { action = "TourFilter", id = UrlParameter.Optional }, constraints: new
                {
                    action = "(TourFilter)"
                }, namespaces: new[] { "OpenData.Controllers.Report" });
            ///CardList 詳細查詢分頁
            routes.MapRoute(
                name: "ReportTourRead",
                url: "DetailReport/{controller}/TourRead/Parameter",
                defaults: new { action = "TourRead", id = UrlParameter.Optional }, constraints: new
                {
                    action = "(TourRead)"
                }, namespaces: new[] { "OpenData.Controllers.Report" });

            //routes.MapRoute(
            //  name: "Error",
            //  url: "{controller}/{action}/{status}",
            //  defaults: new { controller = "Error", action = "Index", id = UrlParameter.Optional }, constraints: new
            //  {
            //      status = "(401|403|404|500)",
            //      action = "(Index)"
            //  }, namespaces: new[] { "OpenData.Controllers" });
            routes.MapRoute(
                name: "RouteError",
                url: "{controller}/{status}",
                defaults: new { controller = "Error", action = "ErrorPage", message = UrlParameter.Optional }, constraints: new
                {
                    //message = "Error",
                    status = "(401|402|403|404|500|503)",
                    action = "(ErrorPage)"
                }, namespaces: new[] { "OpenData.Controllers" });
            //  routes.MapRoute(
            //    name: "Default",
            //    url: "{controller}/{action}/{id}",
            //    defaults: new { controller = "Error", action = "Error", id = UrlParameter.Optional }
            //);

            ///登入
            routes.MapRoute(
                name: "Login",
                url: "Login",
                defaults: new { controller = "Account", action = "Login", id = UrlParameter.Optional }, constraints: new { controller = "Account", action = "Login" },
                namespaces: new[] { "OpenData.Controllers.Account" });

            routes.MapRoute(
              name: "Default",
              url: "udata/{controller}/{action}/{id}",
              defaults: new { controller = "OpenData", action = "Index", id = UrlParameter.Optional });

            //  routes.MapRoute(
            //      name: "Query",
            //      url: "{controller}/{action}/{id}",
            //      defaults: new { controller = "Query", action = "Index", id = UrlParameter.Optional }
            //  );

            routes.MapRoute("Catch All", "{*path}", new { controller = "Error", action = "Index" });
        }

        public class ISCEDConstraint : IRouteConstraint
        {
            private readonly string[] _values;

            public ISCEDConstraint(params string[] values)
            {
                this._values = values;
            }

            public bool Match(HttpContextBase httpContext, Route route, string parameterName, RouteValueDictionary values,
                                RouteDirection routeDirection)
            {
                string ISCEDPattern = "^[0-9]";
                Regex ISCEDRegex = new Regex(ISCEDPattern, RegexOptions.IgnoreCase);

                if (values.ContainsKey(parameterName))
                {
                    string condition = values[parameterName].ToString();
                    bool isISCED = false;

                    if (condition.Length.Equals(5) || ISCEDRegex.IsMatch(condition))
                        isISCED = true;
                    return isISCED;
                }
                return false;
            }
        }

        public class PeriodConstraint : IRouteConstraint
        {
            public bool Match(HttpContextBase httpContext, Route route, string parameterName, RouteValueDictionary values, RouteDirection routeDirection)
            {
                //string pattern = @"^\s*[";
                //Regex regex = new Regex(pattern, RegexOptions.IgnoreCase);

                bool isPeriod = false;
                if (values.ContainsKey(parameterName))
                {
                    string condition = values[parameterName].ToString();
                    int number;
                    if (int.TryParse(condition, out number))
                        isPeriod = true;

                    //isPeriod = false;
                    //if (regex.IsMatch(condition))
                    //	isPeriod = true;
                }
                return isPeriod;
            }
        }

        public class FileCodeConstraint : IRouteConstraint
        {
            public bool Match(HttpContextBase httpContext, Route route, string parameterName, RouteValueDictionary values, RouteDirection routeDirection)
            {
                string pattern = @"[A-Za-z]";
                Regex regex = new Regex(pattern, RegexOptions.IgnoreCase);
                bool isPeriod = false;
                if (values.ContainsKey(parameterName))
                {
                    string condition = values[parameterName].ToString();

                    if (regex.IsMatch(condition))
                    {
                        isPeriod = true;
                    }
                    //int number;
                    //if (int.TryParse(condition, out number))
                    //	isPeriod = true;

                    //isPeriod = false;
                    //if (regex.IsMatch(condition))
                    //	isPeriod = true;
                }
                return isPeriod;
            }
        }
    }
}