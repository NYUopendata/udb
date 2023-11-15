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
using OpenData.Areas.Backend.Models;
using IP_Web.Service.ReportVerification.Interface;
using IP_Web.Service.ReportVerification.ViewModel;

namespace OpenData.Areas.Backend.Controllers
{
    public class HomeController : Controller
    {
        private readonly IQaOpenDataCurrentStatusService _qaOpenDataCurrentService;
        public HomeController(IQaOpenDataCurrentStatusService qaOpenDataCurrentService)
        {
            _qaOpenDataCurrentService = qaOpenDataCurrentService;
        }
        // GET: Backend/Home
        [CreateMenu]
        [HttpGet]
        public ActionResult Index()
        {
            VerifyNotificatoinViewModel verifyNotification = new VerifyNotificatoinViewModel();
            if (User.IsUniversity())
            {
                string universityKey = User.GetUserGroupUniversity();
                QaOpenDataCurrentStatusViewModel qaOpendataCurrentStatus=_qaOpenDataCurrentService.GetAll(x => x.UNIVERSITY_KEY== universityKey).FirstOrDefault();
                verifyNotification.FinlishedCount = qaOpendataCurrentStatus.FINISH_COUNT;
                verifyNotification.UnFinlishedCount = qaOpendataCurrentStatus.UNDONE_COUNT;
            }
            return View(verifyNotification);
        }

        [HttpGet]
        public ActionResult OperationManualDownload(string FileName,string FileType)
        {
            if (string.IsNullOrEmpty(FileName))
                return View("Index");
            FileName =$"{FileName}.{FileType}";
            string Path = "Download\\staticFile\\OperationManual\\";

            Path = Path + FileName;

            return new ExcelResult { Path = Path, FileName = FileName, ContentType = FileType };
        }
    }
}