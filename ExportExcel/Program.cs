using ExportExcel.ExcelObject;
using ExportExcel.Stage;
using GemBox.Spreadsheet;
using Infrastructure.Helper.Log;
using IP_Web.DataAccess.Heip;
using IP_Web.DataAccess.IP;
using IP_Web.Domain.Student.ServiceLayer;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Web;
using System.Web.UI.WebControls;
using System.Windows;
using System.Windows.Forms;

namespace ExportExcel
{
	public class Program
	{
		private HEIPEntities HeipDb = new HEIPEntities();
		private IPEntities IpDb = new IPEntities();
		private ExportReport ExportReport = new ExportReport();
		private FirstStage firstStage = new FirstStage();
		private string ExportOutPath { get; set; }
		public void exportUniversityReport()
		{
			ExportReport.ExportToUniversity();
		}
		public void exportALLReport()
		{			
			ExportReport.ExportAll();
		}
		private static string path = ConfigurationSettings.AppSettings["ExportPath"];
		public void exportFirstStage()
        {
			Config.ProcessingThread(new Thread(() => firstStage.ExportAll()));
			Config.ProcessingThread(new Thread(() => firstStage.ExportUniversity()));
			//firstStage.ExportAll();
			//firstStage.ExportUniversity();
		}


		public void CreateList(string path)
		{
			WriteLog writelog = new WriteLog();
			writelog.isWrite = true;		
			var outpath = @"\\140.125.235.233\OpenInfo\08_外部資料提供\線上\Link";
			DirectoryInfo srcDirectory = new DirectoryInfo(path);



			foreach (FileInfo fi in srcDirectory.GetFiles())
			{
				var file = fi.Name;
				var rootname =path.Replace(@"\\140.125.235.233\OpenInfo\08_外部資料提供\線上\Link\","") ;
				writelog.Log(@"http://udb.moe.edu.tw/link/" + rootname + @"/"+ file, outpath);
			}

			
		}

		public void Export_Utf8()
		{
			var inpath = GetPath();


			DirectoryInfo srcDirectory = new DirectoryInfo(inpath);

		

			foreach (FileInfo fi in srcDirectory.GetFiles())
			{
				var importfile = fi.Name;
				
				ConvertUTF8(inpath,importfile);
			}	
		
		}

		public void ConvertUTF8(string inpath ,string importfile)
		{
			var outpath = inpath + @"\out";

			if (Directory.Exists(outpath) == false)
			{
				Directory.CreateDirectory(outpath);
			}
			using (TextReader input = new StreamReader(new FileStream(inpath+@"\"+importfile, FileMode.Open), Encoding.UTF8))
			{
						
				using (TextWriter output = new StreamWriter(new FileStream(outpath+@"\"+ importfile, FileMode.Create), new UTF8Encoding(false)))
				{

					int BufferSize = 8096;
					char[] buffer = new char[BufferSize];
					int len;

					while ((len = input.Read(buffer, 0, BufferSize)) > 0)
					{
						output.Write(buffer, 0, len);
					}

					input.Close();
				}
			}
		}

		public string GetPath()
		{
			FolderBrowserDialog path = new FolderBrowserDialog();
			path.ShowDialog();
			return path.SelectedPath;
		}


		public void Export_AuditList()
		{
		
			ExcelFile ExportFile;
			string[] ReportHeader = {" ","年度"
					,"設立別"
					,"學校別"
					,"統計處學校代碼"
					,"學校名稱"
					,"表冊類別"
					,"表冊名稱"
					,"檢核狀態"
					,"備註"
					,"檢核日期"
			};
			string[] ReportColumn = { "YEAR"
					,"BUILD_TYPE_NAME"
					,"UNIVERSITY_TYPE_NAME"
					,"STAT_UNIVERSITY_ID"
					,"UNIVERSITY_CHT_NAME"
					,"GROUP_NAME"
					,"REPORT_NAME"
					,"ERROR_ID"
					,"COMMENT"
					,"TRX_DATE"

			};

			//var Exportpath = @"\\140.125.235.232\OpenInfo\整合平台暨一覽表\★整合平台行政相關資料\資訊公開\107年度\107.10期核章總表(更新時間：20181219)\10702";
			var configPath = ConfigurationSettings.AppSettings["ExportPath"];
			var Exportpath = $@"{configPath}";
			var Logpath = Exportpath + @"\Log";
			//var Exportpath = @"\\140.125.235.233\OpenInfo\03_每年檢核用\test\2020";			
			//var Logpath = @"\\140.125.235.233\OpenInfo\03_每年檢核用\test\Log";
            //var Exportpath = @"H:\Export";
            //var Logpath = @"H:\Log";

            var FilterData = (from a in IpDb.QA_OPENDATA_STAT_FORM_AUDIT_RESULT
                                  //select a
                              select new
							  {
								  //SERIALNO = a.SERIALNO,
								  YEAR = a.YEAR,
								  BUILD_TYPE_NAME = a.BUILD_TYPE_NAME,
								  UNIVERSITY_TYPE_NAME = a.UNIVERSITY_TYPE_NAME,
								  STAT_UNIVERSITY_ID = a.STAT_UNIVERSITY_ID,
								  UNIVERSITY_CHT_NAME = a.UNIVERSITY_CHT_NAME,
								  GROUP_NAME = a.GROUP_NAME,
								  //REPORT_ID = a.REPORT_ID,
								  REPORT_NAME = a.REPORT_NAME,
								  ERROR_ID = a.ERROR_ID,
								  COMMENT = a.COMMENT,
								  TRX_DATE = a.TRX_DATE,
								  GROUP_SEQ = a.GROUP_SEQ,
								  REPORT_SEQ = a.REPORT_SEQ                                  
							  }
							  ).Distinct().OrderBy(x => x.GROUP_SEQ).ThenBy(x => x.REPORT_SEQ).ToList();



			//ExportFile = GenerateExcel.EntityToExcel(FilterData, ReportHeader, ReportColumn, "Test");

			var folder ="";
			var tableName = "";
            var QA_STATUS = IpDb.QA_OPENDATA_STAT_FORM_CURRENT_STATUS.ToList();
            foreach (var item in QA_STATUS)
			{
                var path = "";
                ExcelObject.GemboxeExportExcel.WriteLogFile(item.STAT_UNIVERSITY_ID + ":" + item.UNIVERSITY_CHT_NAME, Logpath);
                if (item.UNIVERSITY_TYPE != null)
                {
                    if (item.UNIVERSITY_TYPE.Equals("Reg") || item.UNIVERSITY_TYPE.Equals("Rel"))
                        path = Exportpath + @"\157間彙整總表\高教";
                    if (item.UNIVERSITY_TYPE.Equals("Tech"))
                        path = Exportpath + @"\157間彙整總表\技職";
                }
				folder = item.STAT_UNIVERSITY_ID + "-" + item.UNIVERSITY_CHT_NAME;
				tableName = item.STAT_UNIVERSITY_ID + "-" + item.UNIVERSITY_CHT_NAME;

				ExportFile = ExcelObject.GemboxeExportExcel.EntityToExcel(FilterData.Where(x => x.STAT_UNIVERSITY_ID == item.STAT_UNIVERSITY_ID), ReportHeader, ReportColumn, tableName, folder, path);

                //new ExportReportALL().export(folder);


                ExcelObject.GemboxeExportExcel.WriteLogFile(path + "：" + item.UNIVERSITY_TYPE+""+ item.UNIVERSITY_CHT_NAME, Logpath);
              
			}
			ExportFile = ExcelObject.GemboxeExportExcel.EntityToExcel(FilterData.OrderBy(x => x.STAT_UNIVERSITY_ID), ReportHeader, ReportColumn, "檢核總表", "總表", Exportpath);

			System.Windows.MessageBox.Show("匯出完成");
		}

		public void Export_Service_Report()
		{
			//製作假的HttpContext
			//HttpContext.Current = FakeHttpContextManager.CreateHttpContext().SetIdentity("someone");

			//StatStudentService service = new StatStudentService();

			//new StatUniversityStudentService();
			//var FilterData = new StatUniversityStudentService().FilterExecuting("").ToList();
			//ExcelFile ExportFile = GenerateExcel.EntityToExcel(FilterData, service.ExportSheetHeader(true), service.ExportSheetColumn(true), service.ExportSheetFormName(true), service.ExportStatisticalDefinition(true));



			ExcelFile ExportFile;
			foreach (var item in IpDb.QA_OPENDATA_STAT_FORM_CURRENT_STATUS)
			{
				//var sFilterData = new StatStudentService().FilterExecuting("").Where(x => x.UNIVERSITY_KEY == item.UNIVERSITY_KEY).ToList();
				//ExportFile = GenerateExcel.EntityToExcel(sFilterData, service.ExportSheetHeader(true), service.ExportSheetColumn(true), service.ExportSheetFormName(true), service.ExportStatisticalDefinition(true), item.UNIVERSITY_CHT_NAME);
				//var sFilterData2 = new StatUniversityStudentService().FilterExecuting("").Where(x => x.UNIVERSITY_KEY == item.UNIVERSITY_KEY).ToList();
				//ExportFile = GenerateExcel.EntityToExcel(sFilterData2, service.ExportSheetHeader(true), service.ExportSheetColumn(true), service.ExportSheetFormName(true), service.ExportStatisticalDefinition(true), item.UNIVERSITY_CHT_NAME);


				//var aFilterData4 = new AccountingBalanceSheetService().FilterExecuting("").Where(x => x.UNIVERSITY_KEY == item.UNIVERSITY_KEY).ToList();
				//ExportFile = GenerateExcel.EntityToExcel(aFilterData4, service.ExportSheetHeader(true), service.ExportSheetColumn(true), service.ExportSheetFormName(true), service.ExportStatisticalDefinition(true), item.UNIVERSITY_CHT_NAME);
				//var aFilterData2 = new AccountingCashFlowsStatementService().FilterExecuting("").Where(x => x.UNIVERSITY_KEY == item.UNIVERSITY_KEY).ToList();
				//ExportFile = GenerateExcel.EntityToExcel(aFilterData2, service.ExportSheetHeader(true), service.ExportSheetColumn(true), service.ExportSheetFormName(true), service.ExportStatisticalDefinition(true), item.UNIVERSITY_CHT_NAME);
				//var aFilterData3 = new AccountingPrivateBalanceSheetService().FilterExecuting("").Where(x => x.UNIVERSITY_KEY == item.UNIVERSITY_KEY).ToList();
				//ExportFile = GenerateExcel.EntityToExcel(aFilterData3, service.ExportSheetHeader(true), service.ExportSheetColumn(true), service.ExportSheetFormName(true), service.ExportStatisticalDefinition(true), item.UNIVERSITY_CHT_NAME);
			};
		}
	}
	
}
