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
            context.MapRoute(
                "Backend_default",
                "Backend/{controller}/{action}/{id}",
                new { action = "Index", id = UrlParameter.Optional }

            );

            context.MapRoute(
                "AuditReportPaging",
                "{controller}/Read",
                new { action = "Read", id = UrlParameter.Optional }
                , constraints: new{action = "(Read)" }
                , namespaces: new[] { "OpenData.Controllers.Report.Student", "OpenData.Controllers.Report.Teahcer", "OpenData.Controllers.Report.School", "OpenData.Controllers.Report.Research", "OpenData.Controllers.Report.Finance" }

            );

            ///表冊下載
            context.MapRoute(
                name: "AuditReportExport",
                url: "{controller}/Export",
                defaults: new { action = "Export", id = UrlParameter.Optional }, constraints: new
                {
                    action = "(Export)"
                }
                , namespaces: new[] { "OpenData.Controllers.Report.Student", "OpenData.Controllers.Report.Teahcer", "OpenData.Controllers.Report.School", "OpenData.Controllers.Report.Research", "OpenData.Controllers.Report.Finance" });

            ///表冊下載
            context.MapRoute(
                name: "AuditReportDownloadFile",
                url: "{controller}/Download",
                defaults: new { action = "Download", id = UrlParameter.Optional }, constraints: new
                {
                    action = "(Download)"
                }
                , namespaces: new[] { "OpenData.Controllers.Report.Student", "OpenData.Controllers.Report.Teahcer", "OpenData.Controllers.Report.School", "OpenData.Controllers.Report.Research", "OpenData.Controllers.Report.Finance" });

        }
    }
}