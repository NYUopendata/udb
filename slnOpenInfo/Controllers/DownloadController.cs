using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using OpenData.Models;

namespace OpenData.Controllers
{
    public class DownloadController : Controller
    {
        // GET: Download
        public ActionResult StartDownload(string ClassName, string FileName)
        {
            if (string.IsNullOrEmpty(FileName))
                return RedirectToAction("ReportCategories", "Report");
            FileName = string.Format("{0}.pdf", FileName);
            string Path = "Download\\" + ClassName + "\\";
            
            Path = Path + FileName;
            
            return new ExcelResult { Path = Path, FileName = FileName ,ContentType= "pdf"};
            }
    }
}