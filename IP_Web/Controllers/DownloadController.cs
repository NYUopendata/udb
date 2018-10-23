using IP_Web.Models;
using System.Data;
using System.Web.Mvc;

namespace IP_Web.Controllers
{
    [CreateMenu]
    public class DownloadController : BaseController
    {
        public DownloadController()
        {
            ViewData["SiteTitle"] = SiteBase.QUERY;
        }

        public ActionResult Statistics()
        {
            ViewData["Title"] = "統計分析下載";
            return View(GetModel());
        }

        public ActionResult StatisticsDownload(string COMBOBOX_KEY, string DATA_NAME)
        {
            ViewData["Title"] = DATA_NAME;
            DownloadViewModels download = new DownloadViewModels();
            download.PathName = DATA_NAME;
            return View(download);
        }

        public ActionResult DownLoad()
        {
            ViewData["Title"] = "表冊下載";
            return View(GetModel());
        }

        public ActionResult DocumentDownload(string COMBOBOX_KEY, string DATA_NAME)
        {
            ViewData["Title"] = DATA_NAME;
            return View();
        }

        public StatisticsViewModels GetModel()
        {
            string Sql = "  SELECT * FROM SSYS_COMBOBOX_LIST WHERE DATA_TYPE='FORM_CLASS' AND ACTIVE='Y'";
            DataTable dt = Client.ActiveucClient.GetDataReader(Sql);
            StatisticsViewModels obj = new StatisticsViewModels();
            obj.Statistic_Model = QueryModelHelper<Statistics>.GetQueryable(new Statistics(), dt);
            return obj;
        }

        public ActionResult StartDownload(string Path, string FileName)
        {
            return new ExcelResult { Path = Path, FileName = FileName };
        }

        public ActionResult FileDownload()
        {
            DownloadViewModels download = new DownloadViewModels();
            download.PathName = "基本資料";
            return View(download);
        }

        public ActionResult StudentDownload()
        {
            return View();
        }
    }
}