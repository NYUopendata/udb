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
                "AuditReportPaging",
                "Backend/{controller}/Read",
                new { action = "Read", id = UrlParameter.Optional }
                , constraints: new{action = "(Read)" }
                , namespaces: new[] { "OpenData.Controllers.Report.Student", "OpenData.Controllers.Report.Teahcer", "OpenData.Controllers.Report.School", "OpenData.Controllers.Report.Research", "OpenData.Controllers.Report.Finance" }

            );

            context.MapRoute(
                "AuditReportPartialPaging",
                "Backend/{controller}/PartialRead",
                new { action = "PartialRead", id = UrlParameter.Optional }
                , constraints: new{action = "(PartialRead)" }
                , namespaces: new[] { "OpenData.Controllers.Report.Student", "OpenData.Controllers.Report.Teahcer", "OpenData.Controllers.Report.School", "OpenData.Controllers.Report.Research", "OpenData.Controllers.Report.Finance" }

            );

            ///表冊下載
            context.MapRoute(
                name: "AuditReportExport",
                url: "Backend/{controller}/Export",
                defaults: new { action = "Export", id = UrlParameter.Optional }, constraints: new
                {
                    action = "(Export)"
                }
                , namespaces: new[] { "OpenData.Controllers.Report.Student", "OpenData.Controllers.Report.Teahcer", "OpenData.Controllers.Report.School", "OpenData.Controllers.Report.Research", "OpenData.Controllers.Report.Finance" });

            ///表冊下載
            context.MapRoute(
                name: "AuditReportDownloadFile",
                url: "Backend/{controller}/Download",
                defaults: new { action = "Download", id = UrlParameter.Optional }, constraints: new
                {
                    action = "(Download)"
                }
                , namespaces: new[] { "OpenData.Controllers.Report.Student", "OpenData.Controllers.Report.Teahcer", "OpenData.Controllers.Report.School", "OpenData.Controllers.Report.Research", "OpenData.Controllers.Report.Finance" });

            // Backend默認路由 - 放在最後
            context.MapRoute(
                "Backend_default",
                "Backend/{controller}/{action}/{id}",
                new { action = "Index", id = UrlParameter.Optional }

            );

        }
    }
}