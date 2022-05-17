using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web.Mvc;
using Infrastructure.Helper.Log;
using IP_Web.DataAccess.IP;
using IP_Web.Domain.Report;
using IP_Web.Service.ReportBase;
using IP_Web.Service.ReportBase.Interface;
using OpenData.ActionFilter;
using OpenData.Models;

namespace OpenData.Controllers
{
    public class DownloadController : Controller
    {
        private IPEntities IPContext = new IPEntities();
        public int clickCount = 0;

        // GET: Download
        public ActionResult StartDownload(string ClassName, string FileName)
        {
            if (string.IsNullOrEmpty(FileName))
                return RedirectToAction("ReportCategories", "Report");
            FileName = string.Format("{0}.pdf", FileName);
            string Path = "Download\\" + ClassName + "\\";

            Path = Path + FileName;

            return new ExcelResult { Path = Path, FileName = FileName, ContentType = "pdf" };
        }

        [LogDownloadFilterAttribute(UserID = "Guest")]
        public ActionResult StaticDownload(string ReportID, string FileType)
        {                
            var filename = $"{ IPContext.SBR_REPORT_DISPLAY.Where(x => x.REPORT_ID.Equals(ReportID)).Select(x => x.REPORT_NAME).FirstOrDefault() }.{ FileType}";
            ViewData["fileName"] = filename;
            
            string filepath = AppDomain.CurrentDomain.BaseDirectory + $@"Download\staticFile\{FileType}\";
            string FiletypeRegex = "(xlsx)|(csv)|(ods)";

            if (Regex.IsMatch(FileType, FiletypeRegex))
            {
                if (!Directory.Exists(filepath))
                    Directory.CreateDirectory(filepath);
                var file = $@"{filepath}\{filename}";
                string contentType = MimeMapping.GetMimeMapping(file);

                if (!System.IO.File.Exists(file))
                    return Content("檔案不存在，請與管理者連絡確認");
                else
                    return File(file, contentType, filename);

            }
            else
                return Content("檔案格式錯誤");


        }
    }
}