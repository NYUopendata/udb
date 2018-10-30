using IP_Web.DataAccess.Heip;
using IP_Web.DataAccess.IP;
using IP_Web.DataAccess.Repository.DbContextFactory;
using IP_Web.Service.System;
using IP_Web.Service.System.ViewModel;
using OpenData.ActionFilter;
using OpenData.Helpers;
using OpenData.Models;
using OpenData.Models.ViewModel;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Data.Entity.Infrastructure;
using System.IO;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;
using BrowseViewModels = OpenData.Models.BrowseViewModels;

namespace OpenData.Controllers
{
    public class HomeController : Controller
    {
        //private HeipEntities HeipDb = new HeipEntities();
		private HEIPEntities HeipDb = new HEIPEntities();
		private ProjectEntities db = new ProjectEntities();
        
        private BrowseViewModels BrowseView = new BrowseViewModels();	

		[CreateMenu]
            public ActionResult Index()
            {
                return View();
            }

            public async Task<ActionResult> Notice()
        {
			//公告,日期最大放上面
			//var vNotice_List = await db.NOTICE.OrderByDescending(p => p.TRX_DATE).AsNoTracking().ToListAsync();
			////var vNotice_List = await HeipDb.SYS_OPENINFO_NOTICE_BOARD.OrderByDescending(p => p.TRX_Date).AsNoTracking().ToListAsync();

			//var vNotice_List = await HeipDb.SYS_OPENINFO_NOTICE_BOARD.OrderByDescending(p => p.TRX_DATE).AsNoTracking().ToListAsync();

			
			SysNoticeService sysNotice = new SysNoticeService();

			IQueryable<SysNoticeViewModel> sysNoticeList = sysNotice.GetAll().Where(x => x.WEB_SITE.ToUpper().Contains("OPENDATA")).AsQueryable();

			var vNotice_List = await (from stat in HeipDb.SYS_OPENINFO_NOTICE_BOARD
									  select new SYS_NOTICE_BOARD
									  {
										  NOTICE_KEY = stat.NOTICE_KEY,
										  NOTICE_SERIAL_KEY = stat.NOTICE_SERIAL_KEY,
										  NOTICE_TITLE = stat.NOTICE_TITLE,

										  CONTENT_TITLE = stat.CONTENT_TITLE,
										  NOTICE_CONTENT = stat.NOTICE_CONTENT,
										  REGARDS = stat.REGARDS,
										  UNIT = stat.UNIT,
										  TRX_DATE = stat.TRX_DATE.ToString(),
										  NOTICE_GROUP = stat.NOTICE_GROUP,
										  FILE_NAME = stat.FILE_NAME,
										  ACTIVE = stat.ACTIVE,
										  TRX_USER_KEY = stat.TRX_USER_KEY,
										  TRX_USER_SERIAL_KEY = stat.TRX_USER_SERIAL_KEY,

									  }).OrderByDescending(x => x.TRX_DATE).AsNoTracking().ToListAsync();


			//return View(vNotice_List);
			return View(sysNoticeList);
			//return View(BrowseView);
		}

        //取得公告內容
        [HttpGet]
        [Route("Home/Notice_Content")]
        [ValidateInput(false)]
        public async Task<ActionResult> Notice_Content(string sNotice_Key)
        {
            //檢查公告編號
            if (sNotice_Key == null)
            {
                //HTTP 400.0 Bad Request
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            }

			//取得公告編號內容
			//var vNotice_Content = await db.NOTICE
			//							.Where(p => p.NOTICE_KEY == sNotice_Key)
			//							.OrderByDescending(p => p.TRX_DATE)
			//							.SingleAsync();


			SysNoticeService sysNotice = new SysNoticeService();
		
			IEnumerable<SysNoticeViewModel> sysNoticeList = sysNotice.GetAll()
				.Where(x => x.NOTICE_KEY == sNotice_Key).AsQueryable();


			//var vNotice_Content = await (from stat in HeipDb.SYS_OPENINFO_NOTICE_BOARD
			//							 .Where(p => p.NOTICE_KEY == sNotice_Key)
			//							 select new SYS_NOTICE_BOARD
			//							 {
			//								 NOTICE_KEY = stat.NOTICE_KEY,
			//								 NOTICE_SERIAL_KEY = stat.NOTICE_SERIAL_KEY,
			//								 NOTICE_TITLE = stat.NOTICE_TITLE,

			//								 CONTENT_TITLE = stat.CONTENT_TITLE,
			//								 NOTICE_CONTENT = stat.NOTICE_CONTENT,
			//								 REGARDS = stat.REGARDS,
			//								 UNIT = stat.UNIT,
			//								 TRX_DATE = stat.TRX_DATE.ToString(),
			//								 NOTICE_GROUP = stat.NOTICE_GROUP,
			//								 FILE_NAME = stat.FILE_NAME,
			//								 ACTIVE = stat.ACTIVE,
			//								 TRX_USER_KEY = stat.TRX_USER_KEY,
			//								 TRX_USER_SERIAL_KEY = stat.TRX_USER_SERIAL_KEY,

			//							 })
			//							 .OrderByDescending(p => p.TRX_DATE).SingleAsync();





			//內容如果是空的,則回傳找不到網頁
			//if (vNotice_Content == null)
			//         {
			//             //HTTP 404.0 HttpNotFound
			//             return HttpNotFound();
			//         }

			//return View(vNotice_Content);
			return View(sysNoticeList);
        }

        //學校異動說明
        public ActionResult Explain_University()
        {
            ViewBag.Message = "學校異動說明";

            return View();
        }

        //計畫緣起
        [OutputCache(Duration = 3600)]
        public ActionResult AboutProject()
        {
            ViewBag.Message = "計畫緣起";

            return View();
        }

        //相關連結
        [OutputCache(Duration = 3600)]
        public ActionResult RelationLink()
        {
            ViewBag.Message = "相關連結";

            return View();
        }

        //資料下載

        public ActionResult DataDownload(string RptType,string year)
        {
            ViewBag.Message = "資料下載";

            //給View使用
            ViewData["RptType"] = RptType;

            //給JS使用
            ViewData["HideRptType"] = RptType;
			
			if (year == "106")
			{				
				return PartialView("~/Views/Historical/_PartialDataDownload_From_106.cshtml");
			}

            return View();
        }


		//網站導覽
		[OutputCache(Duration = 3600)]
        public ActionResult Sitemap()
        {
            ViewBag.Message = "網站導覽";

            return View();
        }


        //連絡我們
        [OutputCache(Duration = 3600)]
        public ActionResult Contact()
        {
            return View();
        }

        //最後一個sFileCode不可以含有點(.),因為點會誤判成另一個路徑,而不進入此function
        [Route("Home/FileDownload/{sFileCode?}")]
		[LogActionFilterAttribute(UserID ="GuestHistorical")]
        public ActionResult FileDownload(string sFileCode)
        {
            string sFull_Path = "", sFileName = "";
            string sMainName = "", sFileNo = "", sTempFileNo = "", sExtName = "";
            string[] aryCode;
            string str_FileType = "",str_Table = "",sFileName_n="",sRpt_name="";

            //設定[根目錄]
            sFull_Path = "04_Data_Download";

            //sFileCode含NCE_表示是公告的附檔
            if (sFileCode.IndexOf("NCE_") != -1)
            {

                sFull_Path += "\\04_Notice";

                //去掉NCE_
                sFileCode = sFileCode.Substring(4, sFileCode.Length - 4);

                //取得主檔名
                sMainName = sFileCode.Substring(0, sFileCode.Length - 4);

                //取得副檔名
                sExtName = sFileCode.Substring(sFileCode.Length - 3, 3);

                sFileName = sMainName + "." + sExtName;

            }
            else
            {
                //檔案編碼
                aryCode = sFileCode.Split('_');                
                sMainName = aryCode[0];
                sFileNo = aryCode[1];
                sExtName = aryCode[2];
                //================================================
                //sMainName 決定[第1層目錄]及[主檔名]
                if (sMainName == "STU")
                {
                    sFull_Path += "\\01_Student";
                    sFileName = "Student_RPT_";
                    //sFileName = "Student_";
                    sFileName_n = "Student_";
                }
                else if (sMainName == "SCL")
                {
                    sFull_Path += "\\02_School";
                    sFileName = "School_RPT_";
                }
                else if (sMainName == "FIN")
                {
                    sFull_Path += "\\03_Finance";
                    sFileName = "Finance_RPT_";
                }               
                else if (sMainName == "LAW")
                {
                    sFull_Path += "\\05_About";
                    sFileName = "Law_";
                }

                //================================================
                //[sFileNo編案編號]去掉N
                sTempFileNo = sFileNo.Substring(1, sFileNo.Length - 1);

                for (int i = 0; i < 3; i++)
                {
                    //編案編號共6碼,每次取2碼
                    sFileNo = sTempFileNo.Substring(i * 2, 2);

                    if (i == 0)
                    {
                        //第一組,前面0不去掉
                        sFileName += sFileNo;
                        sFileName_n += sFileNo;
                        //宇傑20170907 table名稱 預計加入直接下載使用
                        str_Table = "Tbl_" + sFileName_n;
                        sRpt_name = sFileName_n;
                    }
                    else
                    {
                        //其他組,前面0去掉
                        sFileNo = Convert.ToInt16(sFileNo).ToString();

                        //如果檔案編碼是0, 則離開迴圈
                        if (sFileNo == "0")
                        {
                            break;
                        }                        
                        sFileName += "_" + sFileNo;
                    }
                }
				


				//================================================
				//預計加入查詢產出匯檔,更改之前固定檔輸出檔案方式
				//if (sFileName == "Student_RPT_01" && sMainName == "STU")
				//{
				//    FileExport clsExport = new FileExport();
				//    //sFile_Type 類型
				//    clsExport.fun_Excel_for_GemBox(cls_Select_Model
				//                                     , sSample_File_Path + sMain_Name + ".xlsx"
				//                                     , sComplete_File_Path
				//                                     , sMain_Name + ".xlsx"
				//                                     , sSheet_Name
				//                                     , sRpt_Name);)
				//}



				//================================================
				//sExtName 決定[第2層目錄]及[副檔名]            
				if (sExtName == "E01")
                {                    
                    str_FileType = ".xlsx";
                    sFull_Path += "\\01_XLSX_CSV_ODS";
                    sFileName += ".xlsx";
                    sFileName_n += ".xlsx";
                }
                else if (sExtName == "E02")
                {
                    sFull_Path += "\\01_XLSX_CSV_ODS";
                    sFileName += ".csv";
                }
                else if (sExtName == "E03")
                {
                    sFull_Path += "\\01_XLSX_CSV_ODS";
                    sFileName += ".ods";
                }
                else if (sExtName == "E04")
                {
                    sFull_Path += "\\01_XLSX_CSV_ODS";
                    sFileName += ".pdf";
                }
            }

			//================================================
			//傳表冊名給logactionfilterattribute
			ViewData["fileName"] = sFileName;


			FileExport clsExport = new FileExport();

            //取得Excel = 應用程式路徑 + \03_Excel_Template_File
            string sExcel_Path = Server.MapPath("~") + @"03_Excel_Template_File";
            
            //string sExcel_Path =@"03_Excel_Template_File";
            //[範本檔]路徑                
            string sSample_File_Path = sExcel_Path + @"\01_Teamplate_File\";
            
            //[完成檔]路徑
            string sComplete_File_Path = sExcel_Path + @"\02_Complete_File\";

            //sSheet_Name = cls_Select_Model.Form.TableChgName;
            string sSheet_name = "學生數"; //再想辦法取值
            //string sRpt_name = "Student_01"; //再想辦法取值

            sSample_File_Path += sFileName_n ;

            //clsExport.fun_Excel_for_GemBox(sSample_File_Path, sComplete_File_Path, str_FileType, sFileName_n, sSheet_name, sRpt_name, str_Table);
            ////宇傑 20170908 完成下載部分,待全數表做完啟用
            //sFull_Path = @"03_Excel_Template_File"+ @"\02_Complete_File\"+ sFileName_n;
            
            sFull_Path = sFull_Path + "\\" + sFileName;

            //資料下載(下載整份Excel or CSV)  
            return new ExcelResult { Path = sFull_Path, FileName = sFileName };            
        }

		[Route("Home/HistoricalDownload/{sFileName?}")]
		[LogActionFilterAttribute(UserID = "GuestHistorical")]
		public ActionResult HistoricalDownload(string sFileName, string sFileType)
		{
			string sFull_Path = "";

			//設定[根目錄]
			sFull_Path = "04_Data_Dowjnload";								

			//================================================
			//傳表冊名給logactionfilterattribute
			ViewData["fileName"] = sFileName;
			
			sFileName += "." + sFileType;

			sFull_Path = sFull_Path + "\\07_Year\\106\\" + sFileName;

			//資料下載(下載整份Excel or CSV)  
			return new ExcelResult { Path = sFull_Path, FileName = sFileName };
		}

		public class ExcelResult : ActionResult
        {
            public string FileName { get; set; }
            public string Path { get; set; }

            public override void ExecuteResult(ControllerContext context)
            {
                context.HttpContext.Response.Buffer = true;
                context.HttpContext.Response.Clear();
                context.HttpContext.Response.AddHeader("content-disposition", "attachment; filename=" + FileName);
                context.HttpContext.Response.ContentType = "application/vnd.ms-word";

                //自動系統目路 AppDomain.CurrentDomain.BaseDirectory
                context.HttpContext.Response.WriteFile(AppDomain.CurrentDomain.BaseDirectory + Path);
            }
        }

        //public ActionResult MyView() //測試 使用get方式取值
        //{
        //    SelectModel m = new SelectModel();
        //    m.Get_Area_test = "Female";
        //    return View(m);
        //}

    }
}