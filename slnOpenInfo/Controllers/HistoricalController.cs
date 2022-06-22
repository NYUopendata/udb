using Infrastructure.Helper.Log;
using Microsoft.Office.Interop.Excel;
using OpenData.ActionFilter;
using OpenData.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace OpenData.Controllers
{
    [ActionTimeAttribute]
    public class HistoricalController : Controller
    {
		// GET: Historical
		[Route("udata/Historical")]
		public ActionResult Index()
        {
			// return View();
			//2018/11/14 開會過後，維持原樣是跨年度查詢，不增加106年度下載
			return View("DataDownload_From_105"); 
		}

		[Route("udata/DataDownload/{Year}")]
		public ActionResult DataDownload(/*string RptType,*/ string Year)
		{
			//ViewBag.Message = "資料下載";

			////給View使用
			//ViewData["RptType"] = RptType;

			////給JS使用
			//ViewData["HideRptType"] = RptType;

			if (Year == "106")
			{
				return View("DataDownload_From_106");
			}

			return View("DataDownload_From_105");
		}


		[Route("Historical/HistoricalDownload/{sFileName?}")]
		[LogActionFilterAttribute(UserID = "GuestHistorical")]
		public ActionResult HistoricalDownload(string sFileName, string sFileType)
		{
			string sFull_Path = "";

			//設定[根目錄]
			sFull_Path = "04_Data_Download";

			//================================================
			//傳表冊名給logactionfilterattribute
			ViewData["fileName"] = sFileName;

			sFileName += "." + sFileType;

			sFull_Path = sFull_Path + "\\07_Year\\106\\" + sFileName;

			//資料下載(下載整份Excel or CSV)  
			return new ExcelResult { Path = sFull_Path, FileName = sFileName };
		}

		//最後一個sFileCode不可以含有點(.),因為點會誤判成另一個路徑,而不進入此function
		//[Route("Home/FileDownload/{sFileCode?}")]
		//[Route("Historical/FileDownload/{sFileCode?}")]  20181109不使用因前端頁
		[LogActionFilterAttribute(UserID = "GuestHistorical")]
		public ActionResult FileDownload(string sFileCode)
		{
			string sFull_Path = "", sFileName = "";
			string sMainName = "", sFileNo = "", sTempFileNo = "", sExtName = "";
			string[] aryCode;
			string str_FileType = "", str_Table = "", sFileName_n = "", sRpt_name = "";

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
				else if (sExtName == "E05")
				{
					sFull_Path += "\\01_XLSX_CSV_ODS";
					sFileName += ".zip";
				}

			}

			//================================================
			//傳表冊名給logactionfilterattribute
			ViewData["fileName"] = sFileName;
					   			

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

			sSample_File_Path += sFileName_n;

			//clsExport.fun_Excel_for_GemBox(sSample_File_Path, sComplete_File_Path, str_FileType, sFileName_n, sSheet_name, sRpt_name, str_Table);
			////宇傑 20170908 完成下載部分,待全數表做完啟用
			//sFull_Path = @"03_Excel_Template_File"+ @"\02_Complete_File\"+ sFileName_n;

			sFull_Path = sFull_Path + "\\" + sFileName;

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
				WriteLog writeLog = new WriteLog();

				
				try
				{
					writeLog.Log("Response.WriteFile：" + AppDomain.CurrentDomain.BaseDirectory + Path);
					//自動系統目路 AppDomain.CurrentDomain.BaseDirectory
					context.HttpContext.Response.WriteFile(AppDomain.CurrentDomain.BaseDirectory + Path);
				}
				catch (Exception ex)
				{
					writeLog.Log("Error Message："+ex.Message);					
				}
				
			}
		}
	}
}