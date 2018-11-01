using IP_Web.DataAccess.IP;
using IP_Web.DataAccess.Repository.DbContextFactory;
using OpenData.ActionFilter;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using OpenData.Models;

namespace OpenData.Areas.Backend.Controllers
{
    public class HomeController : Controller
    {
        // GET: Backend/Home
        [CreateMenu]
        public ActionResult Index()
        {
            if (User.IsUniversity())
            {
                using (IPEntities db = (IPEntities)ContextManager.GetObjectContext(ContextManager.DataAccessIP))
                {
                    string universityKey = User.GetUserGroupUniversity();
                    var query = (from qaOpendataStatFormCurrentStatus in db.QA_OPENDATA_STAT_FORM_CURRENT_STATUS.Where(x => x.UNIVERSITY_KEY.Equals(universityKey))
                                 select new
                                 {
                                     FINISH_COUNT = qaOpendataStatFormCurrentStatus.FINISH_COUNT,
                                     UNDONE_COUNT = qaOpendataStatFormCurrentStatus.UNDONE_COUNT
                                 }).AsNoTracking().ToList();
                    ViewData["FINISH_COUNT"] = query.FirstOrDefault().FINISH_COUNT;
                    ViewData["UNDONE_COUNT"] = query.FirstOrDefault().UNDONE_COUNT; ;
                    db.Dispose();
                }
            }
            return View();
        }

        public ActionResult OperationManualDownload(string FileName)
        {
            if (string.IsNullOrEmpty(FileName))
                return View("Index");
            FileName = string.Format("{0}.pptx", FileName);
            string Path = "Download\\OperationManual\\";

            Path = Path + FileName;

            return new ExcelResult { Path = Path, FileName = FileName, ContentType = "pptx" };
        }
    }
}