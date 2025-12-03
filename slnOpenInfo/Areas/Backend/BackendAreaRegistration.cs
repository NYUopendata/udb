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
            // Backend默認路由 - 必須放在最前面
            context.MapRoute(
                "Backend_default",
                "Backend/{controller}/{action}/{id}",
                new { action = "Index", id = UrlParameter.Optional },
                namespaces: new[] { 
                    "OpenData.Areas.Backend.Controllers.Verification",
                    "OpenData.Areas.Backend.Controllers.Account", 
                    "OpenData.Areas.Backend.Controllers.System",
                    "OpenData.Areas.Backend.Controllers.ReportBaseSet",
                    "OpenData.Areas.Backend.Controllers",
                    "OpenData.Controllers.ReportBase",
                    "OpenData.Controllers.Report.Student", 
                    "OpenData.Controllers.Report.Teahcer", 
                    "OpenData.Controllers.Report.School", 
                    "OpenData.Controllers.Report.Research", 
                    "OpenData.Controllers.Report.Finance",
                    "OpenData.Controllers.Report.Evaluation"
                }
            );

            // Report Controllers的特殊路由
            context.MapRoute(
                "AuditReportPaging",
                "Backend/{controller}/Read",
                new { action = "Read", id = UrlParameter.Optional },
                constraints: new{action = "(Read)" },
                namespaces: new[] { "OpenData.Controllers.Report.Student", "OpenData.Controllers.Report.Teahcer", "OpenData.Controllers.Report.School", "OpenData.Controllers.Report.Research", "OpenData.Controllers.Report.Finance", "OpenData.Controllers.Report.Evaluation" }
            );

            context.MapRoute(
                "AuditReportPartialPaging",
                "Backend/{controller}/PartialRead",
                new { action = "PartialRead", id = UrlParameter.Optional },
                constraints: new{action = "(PartialRead)" },
                namespaces: new[] { "OpenData.Controllers.Report.Student", "OpenData.Controllers.Report.Teahcer", "OpenData.Controllers.Report.School", "OpenData.Controllers.Report.Research", "OpenData.Controllers.Report.Finance", "OpenData.Controllers.Report.Evaluation" }
            );

            ///表冊下載
            context.MapRoute(
                name: "AuditReportExport",
                url: "Backend/{controller}/Export",
                defaults: new { action = "Export", id = UrlParameter.Optional }, 
                constraints: new { action = "(Export)" },
                namespaces: new[] { "OpenData.Controllers.Report.Student", "OpenData.Controllers.Report.Teahcer", "OpenData.Controllers.Report.School", "OpenData.Controllers.Report.Research", "OpenData.Controllers.Report.Finance", "OpenData.Controllers.Report.Evaluation", "OpenData.Controllers.ReportBase" }
            );

            ///表冊下載
            context.MapRoute(
                name: "AuditReportDownloadFile",
                url: "Backend/{controller}/Download",
                defaults: new { action = "Download", id = UrlParameter.Optional }, 
                constraints: new { action = "(Download)" },
                namespaces: new[] { "OpenData.Controllers.Report.Student", "OpenData.Controllers.Report.Teahcer", "OpenData.Controllers.Report.School", "OpenData.Controllers.Report.Research", "OpenData.Controllers.Report.Finance", "OpenData.Controllers.Report.Evaluation", "OpenData.Controllers.ReportBase" }
            );

            // 偵錯方法支援
            context.MapRoute(
                name: "AuditReportTestExport", 
                url: "Backend/{controller}/TestExport",
                defaults: new { action = "TestExport", id = UrlParameter.Optional },
                constraints: new { action = "(TestExport)" },
                namespaces: new[] { "OpenData.Controllers.Report.Student", "OpenData.Controllers.Report.Teahcer", "OpenData.Controllers.Report.School", "OpenData.Controllers.Report.Research", "OpenData.Controllers.Report.Finance", "OpenData.Controllers.Report.Evaluation", "OpenData.Controllers.ReportBase" }
            );

            context.MapRoute(
                name: "AuditReportDebugExportInfo",
                url: "Backend/{controller}/DebugExportInfo", 
                defaults: new { action = "DebugExportInfo", id = UrlParameter.Optional },
                constraints: new { action = "(DebugExportInfo)" },
                namespaces: new[] { "OpenData.Controllers.Report.Student", "OpenData.Controllers.Report.Teahcer", "OpenData.Controllers.Report.School", "OpenData.Controllers.Report.Research", "OpenData.Controllers.Report.Finance", "OpenData.Controllers.Report.Evaluation", "OpenData.Controllers.ReportBase" }
            );

            context.MapRoute(
                name: "AuditReportDebugDataInfo",
                url: "Backend/{controller}/DebugDataInfo",
                defaults: new { action = "DebugDataInfo", id = UrlParameter.Optional },
                constraints: new { action = "(DebugDataInfo)" },
                namespaces: new[] { "OpenData.Controllers.Report.Student", "OpenData.Controllers.Report.Teahcer", "OpenData.Controllers.Report.School", "OpenData.Controllers.Report.Research", "OpenData.Controllers.Report.Finance", "OpenData.Controllers.Report.Evaluation", "OpenData.Controllers.ReportBase" }
            );
        }
    }
}