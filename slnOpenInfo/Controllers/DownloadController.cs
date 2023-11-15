using System;
using System.Collections.Generic;
using System.Configuration;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Security;
using System.Security.Cryptography.X509Certificates;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Web.Mvc;
using Infrastructure.Helper.Log;
using IP_Web.DataAccess.IP;
using IP_Web.Domain.Report;
using IP_Web.Service.ReportBase;
using IP_Web.Service.ReportBase.Interface;
using OpenData.ActionFilter;
using OpenData.Helpers.Config;
using OpenData.Models;

namespace OpenData.Controllers
{
    public class DownloadController : Controller
    {
        private IPEntities IPContext = new IPEntities();
        public int clickCount = 0;

   
        public static bool ValidateServerCertificate(Object sender, X509Certificate certificate, X509Chain chain, SslPolicyErrors sslPolicyErrors)
        {
            return true;
        }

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

        public async Task<ActionResult> ResoureApiDownload(string FileID, string FileType)
        {
            string FiletypeRegex = "(xlsx)|(csv)|(ods)";
            if (Regex.IsMatch(FileType, FiletypeRegex))
            {               
                ServicePointManager.ServerCertificateValidationCallback = new RemoteCertificateValidationCallback(ValidateServerCertificate);
                var resource_api = ConfigurationSettings.AppSettings["resource_api"];
                var apiUri = $@"{resource_api}?app=udata&name={FileID}&category={FileType}";
                var filename = $"{ IPContext.SBR_REPORT_DISPLAY.Where(x => x.REPORT_ID.Equals(FileID)).Select(x => x.REPORT_NAME).FirstOrDefault() }.{ FileType}";
                ViewData["fileName"] = filename;
                string contentType = MimeMapping.GetMimeMapping($"{FileID}.{FileType}");              
                var client = new HttpClient();
                var response = await client.GetAsync(apiUri).ConfigureAwait(false);
                
                if (response.IsSuccessStatusCode)
                {
                    var stream = await response.Content.ReadAsStreamAsync().ConfigureAwait(false);                   
                    return File(stream, contentType,filename);
                }
                else
                    return Content(response.StatusCode.ToString());                    
            }
            else
            {
                return Content("檔案格式錯誤");
            }       
        }

        [LogDownloadFilterAttribute(UserID = "Guest")]
        public ActionResult StaticDownload(string ReportID, string FileType)
        {                
            var filename = $"{ IPContext.SBR_REPORT_DISPLAY.Where(x => x.REPORT_ID.Equals(ReportID)).Select(x => x.REPORT_NAME).FirstOrDefault() }.{ FileType}";
            ViewData["fileName"] = filename;
            
            string filepath = AppDomain.CurrentDomain.BaseDirectory + $@"Download\staticFile";
            string FiletypeRegex = "(xlsx)|(csv)|(ods)";

            if (Regex.IsMatch(FileType, FiletypeRegex))
            {
                if (!Directory.Exists(filepath))
                    Directory.CreateDirectory(filepath);
                var file = $@"{filepath}\{filename}";
                string contentType = MimeMapping.GetMimeMapping(file);

                if (!System.IO.File.Exists(file))
                    return Content($"檔案不存在，請與管理者連絡確認{file}");
                else
                    return File(file, contentType, filename);

            }
            else
                return Content("檔案格式錯誤");

        }
    }
}