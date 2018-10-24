using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web.Mvc;
using WijmoMvcQuery.Models;

namespace WijmoMvcQuery.Controllers
{
    //[RequireHttps]
    public class HomeController : Controller
    {
        private QueryEntities db = new QueryEntities();

        [ValidateInput(false)]
        public ActionResult Index()
        {
            QueryService Query = new QueryService();
            Query.Initial("Index");
            //CarsRESTService t = new CarsRESTService();
            //List<string> Result = new List<string>();
            //string unisql = @"SELECT DISTINCT IP_ADR FROM SYS_DOWNLOAD_LOG WHERE IP_ADR NOT IN ('140.125.235.187','140.125.235.184','140.125.235.193','140.125.235.183')";
            //Result = db.Database.SqlQuery<string>(unisql).ToList();
            //foreach (string ip in Result)
            //{
            //    ipInfo obj = t.GetIplocation(ip);

            //    SYS_DOWNLOAD_DETAIL_LOG log = new SYS_DOWNLOAD_DETAIL_LOG();
            //    log.DETAIL_LOG_KEY = QueryEntities.GetsysKey("SEQ_RPT");
            //    log.DETAIL_LOG_SERIAL_KEY = 1;
            //    log.IP_ADR = ip;
            //    log.COUNTRY_CODE = obj.country_code;
            //    log.COUNTRY_NAME = obj.country_name;
            //    log.REGION_CODE = obj.region_code;
            //    log.REGION_NAME = obj.region_name;
            //    log.CITY = obj.city;
            //    log.ACTIVE = "Y";
            //    log.TRX_DATE = QueryEntities.GetSysDateTime();
            //    log.TRX_USER_KEY = "auto";
            //    log.TRX_USER_SERIAL_KEY = 1;
            //    db.DetailLog.Add(log);
            //    db.SaveChanges();
            //}

            //string a = t.Getkey();
            return View(Query.layout);
        }

        public class ipInfo
        {
            public string ip;
            public string country_code;
            public string country_name;
            public string region_code;
            public string region_name;
            public string city;
            public string zip_code;
            public string time_zone;
        }

        //public class CarsRESTService
        //{
        //    private readonly string baseUri = "http://140.125.243.77/api/Values/SEQ_RPT";

        //    public string Getkey()
        //    {
        //        string uri = baseUri;
        //        using (HttpClient httpClient = new HttpClient())
        //        {
        //            Task<String> response = httpClient.GetStringAsync(uri);
        //            return JsonConvert.DeserializeObjectAsync<string>(response.Result).Result;
        //        }
        //    }

        //    public ipInfo GetIplocation(string ip)
        //    {
        //        string ipUri = string.Format("http://freegeoip.net/json/{0}", ip);
        //        using (HttpClient httpClient = new HttpClient())
        //        {
        //            Task<String> response = httpClient.GetStringAsync(ipUri);
        //            return JsonConvert.DeserializeObjectAsync<ipInfo>(response.Result).Result;
        //        }
        //    }
        //}

        [HttpGet]
        [Route("Home/GetNotice")]
        [ValidateInput(false)]
        public async Task<ActionResult> GetNotice(string key)
        {
            if (string.IsNullOrEmpty(key))
                return RedirectToAction("Index", "Home");
            SYS_B_NOTICE N = await Task.Run(() => db.NoticeList.Where(n => n.NOTICE_KEY == key).SingleOrDefault());
            return PartialView("_GetNotice", N);
        }

        [Route("Home/About")]
        [ValidateInput(false)]
        public ActionResult About()
        {
            return View();
        }

        [Route("Home/SiteMap")]
        [ValidateInput(false)]
        public ActionResult SiteMap()
        {
            return View();
        }

        [Route("Home/Contact")]
        [ValidateInput(false)]
        public ActionResult Contact()
        {
            return View();
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}