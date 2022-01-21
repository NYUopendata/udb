using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web.Mvc;
using IP_Web.DataAccess.IP;
using IP_Web.Domain.Report;
using IP_Web.Service.ReportBase;
using IP_Web.Service.ReportBase.Interface;
using OpenData.Models;

namespace OpenData.Controllers
{
    public class DownloadController : Controller
    {
        private IPEntities IPContext = new IPEntities();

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
 
        public ActionResult StaticDownload(string ReportID, string FileType)
        {

            var filename = IPContext.SBR_REPORT_DISPLAY.Where(x => x.REPORT_ID.Equals(ReportID)).Select(x => x.REPORT_NAME).FirstOrDefault(); 
            
            string filepath = AppDomain.CurrentDomain.BaseDirectory + @"Download\staticFile";
            if (!Directory.Exists(filepath))
                Directory.CreateDirectory(filepath);         
            var file =$@"{filepath}\{filename}.{FileType}";
            string contentType = MimeMapping.GetMimeMapping(file);        
            //string contentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
            //Stream stream = new FileStream(filepath, FileMode.Open, FileAccess.Read, FileShare.Read);

            return File(file, contentType);          
        }
    }
}