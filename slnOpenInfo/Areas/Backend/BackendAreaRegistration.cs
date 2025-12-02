using System.Web.Mvc;

namespace OpenData.Areas.Backend
{
    public class BackendAreaRegistration : AreaRegistration 
    {
        public override string AreaName 
        {
            get 
            {
                return "Backend";
            }
        }

        public override void RegisterArea(AreaRegistrationContext context) 
        {
            // 最具體的路由要放在前面 - Report Controllers的各種Action
            context.MapRoute(
                "Backend_default",
                "Backend/{controller}/{action}/{id}",
                new { action = "Index", id = UrlParameter.Optional }
            );

            // 新增：後端報表資料讀取路由（含分頁）
            context.MapRoute(
                name: "BackendReportRead",
                url: "Backend/{controller}/Read",
                defaults: new { action = "Read", id = UrlParameter.Optional },
                constraints: new { action = "(Read)" },
                namespaces: new[] { "OpenData.Controllers.Report.Student", "OpenData.Controllers.Report.Teacher", "OpenData.Controllers.Report.School", "OpenData.Controllers.Report.Research", "OpenData.Controllers.Report.Finance" }
            );

            // 新增：後端報表部分讀取路由（分頁用）
            context.MapRoute(
                name: "BackendReportPartialRead",
                url: "Backend/{controller}/PartialRead",
                defaults: new { action = "PartialRead", id = UrlParameter.Optional },
                constraints: new { action = "(PartialRead)" },
                namespaces: new[] { "OpenData.Controllers.Report.Student", "OpenData.Controllers.Report.Teacher", "OpenData.Controllers.Report.School", "OpenData.Controllers.Report.Research", "OpenData.Controllers.Report.Finance" }
            );

            // 新增：後端報表匯出路由
            context.MapRoute(
                name: "BackendReportExport",
                url: "Backend/{controller}/Export",
                defaults: new { action = "Export", id = UrlParameter.Optional },
                constraints: new { action = "(Export)" },
                namespaces: new[] { "OpenData.Controllers.Report.Student", "OpenData.Controllers.Report.Teacher", "OpenData.Controllers.Report.School", "OpenData.Controllers.Report.Research", "OpenData.Controllers.Report.Finance" }
            );

            // 新增：後端報表下載路由
            context.MapRoute(
                name: "BackendReportDownload",
                url: "Backend/{controller}/Download",
                defaults: new { action = "Download", id = UrlParameter.Optional },
                constraints: new { action = "(Download)" },
                namespaces: new[] { "OpenData.Controllers.Report.Student", "OpenData.Controllers.Report.Teacher", "OpenData.Controllers.Report.School", "OpenData.Controllers.Report.Research", "OpenData.Controllers.Report.Finance" }
            );

            // 保留原始的前端路由（不含Backend前綴）
            context.MapRoute(
                "AuditReportPaging",
                "{controller}/Read",
                new { action = "Read", id = UrlParameter.Optional }
                , constraints: new{action = "(Read)" }
                , namespaces: new[] { "OpenData.Controllers.Report.Student", "OpenData.Controllers.Report.Teacher", "OpenData.Controllers.Report.School", "OpenData.Controllers.Report.Research", "OpenData.Controllers.Report.Finance" }
            );

            ///表冊下載
            context.MapRoute(
                name: "AuditReportExport",
                url: "Backend/{controller}/Export",
                defaults: new { action = "Export", id = UrlParameter.Optional }, constraints: new
                {
                    action = "(Export)"
                }
                , namespaces: new[] { "OpenData.Controllers.Report.Student", "OpenData.Controllers.Report.Teacher", "OpenData.Controllers.Report.School", "OpenData.Controllers.Report.Research", "OpenData.Controllers.Report.Finance" });

            ///表冊下載
            context.MapRoute(
                name: "AuditReportDownloadFile",
                url: "Backend/{controller}/Download",
                defaults: new { action = "Download", id = UrlParameter.Optional }, constraints: new
                {
                    action = "(Download)"
                }
                , namespaces: new[] { "OpenData.Controllers.Report.Student", "OpenData.Controllers.Report.Teacher", "OpenData.Controllers.Report.School", "OpenData.Controllers.Report.Research", "OpenData.Controllers.Report.Finance" });
        }
    }
}