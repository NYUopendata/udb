using System;
using System.Web.Mvc;
using WijmoMvcQuery.Models;

namespace WijmoMvcQuery.Controllers
{
    //[RequireHttps]
    public class DownloadController : Controller
    {
        private QueryEntities db = new QueryEntities();

        // GET: Download
        [ValidateInput(false)]
        public ActionResult FileDownload()
        {
            return View();
        }

        [ValidateInput(false)]
        public ActionResult StartDownload(string FileName)
        {
            if (string.IsNullOrEmpty(FileName))
                return RedirectToAction("FileDownload", "Download");
            string Path = "FileDownload\\基本資料\\";

            FileName = CheckFileName(FileName);
            Path = Path + FileName;

            string Download_Key = QueryEntities.GetsysKey("SEQ_RPT");
            string strSql = string.Format(@"INSERT INTO SYS_B_DOWNLOAD (DOWNLOAD_KEY, DOWNLOAD_SERIAL_KEY, USER_ID, IP_ADR, RPT_NAME, ACTIVE, TRX_DATE, TRX_USER_KEY, TRX_USER_SERIAL_KEY)
                                                                 VALUES ('{0}','{1}','{2}','{3}','{4}','{5}','{6}','{7}','{8}')", Download_Key, 1, "GUEST", Request.UserHostAddress, FileName, "Y", DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss"), "AP", 1);
            db.Database.ExecuteSqlCommand(strSql);

            return new ExcelResult { Path = Path, FileName = FileName };
        }

        //檢查檔名
        private string CheckFileName(string param)
        {
            if (param != null)
            {
                param = param.Replace("'", "''");
                param = param.Replace("--", "''");
                param = param.Replace("=", "''");
                param = param.Replace("/", "''");
                param = param.Replace("\\", "''");
                param = param.ToString().ToUpper().Replace("AND", "''");
            }

            return param;
        }
    }
}