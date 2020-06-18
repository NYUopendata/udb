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
		private string ExportOutPath { get; set; }
		public void exportUniversityReport()
		{
			ExportReport.ExportUniversity();
		}
		public void exportALLReport()
		{			
			ExportReport.ExportAll();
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
            var Exportpath = @"\\140.125.235.233\OpenInfo\03_每年檢核用\test\2020";
            var Logpath = @"\\140.125.235.233\OpenInfo\03_每年檢核用\test\Log";
            //var Exportpath = @"H:\Export";
            //var Logpath = @"H:\Log";

            var FilterData = (from a in IpDb.QA_OPENDATA_STAT_FORM_AUDITA_AND_UNAUDITA_RESULT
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
                GenerateExcel.WriteLogFile(item.STAT_UNIVERSITY_ID + ":" + item.UNIVERSITY_CHT_NAME, Logpath);
                if (item.UNIVERSITY_TYPE != null)
                {
                    if (item.UNIVERSITY_TYPE.Equals("Reg") || item.UNIVERSITY_TYPE.Equals("Rel"))
                        path = Exportpath + @"\高教";
                    if (item.UNIVERSITY_TYPE.Equals("Tech"))
                        path = Exportpath + @"\技職";
                }
				folder = item.STAT_UNIVERSITY_ID + "-" + item.UNIVERSITY_CHT_NAME;
				tableName = item.STAT_UNIVERSITY_ID + "-" + item.UNIVERSITY_CHT_NAME;

				ExportFile = GenerateExcel.EntityToExcel(FilterData.Where(x => x.STAT_UNIVERSITY_ID == item.STAT_UNIVERSITY_ID), ReportHeader, ReportColumn,tableName, folder, path);

				//new ExportReportALL().export(folder);
				

				GenerateExcel.WriteLogFile(path+"："+item.UNIVERSITY_TYPE+""+item.UNIVERSITY_CHT_NAME, Logpath);
              
			}
			ExportFile = GenerateExcel.EntityToExcel(FilterData.OrderBy(x => x.STAT_UNIVERSITY_ID), ReportHeader, ReportColumn, "檢核總表", "00_總表", Exportpath);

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
	public static class GenerateExcel
	{
		
		/// <summary>
		/// IEnumeralbe Export 
		/// </summary>
		/// <typeparam name="T"></typeparam>
		/// <param name="enum_Object"></param>
		/// <param name="sheet_header"></param>
		/// <param name="columnList"></param>
		/// <param name="Table_Name">資料表titleName</param>
		/// <param name="ExportFolder">匯出資料夾</param>
		/// <param name="Exportpath">匯出路徑</param>
		/// <returns></returns>
		public static ExcelFile EntityToExcel<T>(this IEnumerable<T> enum_Object, string[] sheet_header, string[] columnList, string Table_Name, string ExportFolder, string Exportpath)
		{
			var path = @"H:\Log";
			var ExcelField = sheet_header;
			int iStats_Row = 0, iStart_Row = 0, iEnds_Row = 0;
			var strLength = 0;
			string message = "";

			GemBox.Spreadsheet.SpreadsheetInfo.SetLicense("EUZ7-XW8V-BDKD-ROCW");
			ExcelFile obj_Exel = new ExcelFile();
			ExcelWorksheet obj_Worksheet = obj_Exel.Worksheets.Add(Table_Name);
			List<int> propertyIndices = new List<int>();
			for (int i = 1; i < ExcelField.Length; i++)
			{
				obj_Worksheet.Cells[1, i - 1].Value = ExcelField[i];
				///標題列顏色
				obj_Worksheet.Cells[1, i - 1].Style.FillPattern.SetSolid(SpreadsheetColor.FromArgb(194, 230, 153));
				obj_Worksheet.Cells[1, i - 1].Style.Borders.SetBorders(MultipleBorders.Outside, Color.Black, GemBox.Spreadsheet.LineStyle.Thin);
				propertyIndices.Add(i - 1);
			}
			///表冊詳細名稱合併欄位
			CellRange trange = obj_Worksheet.Cells.GetSubrangeAbsolute(0, 0, 0, columnList.Length - 1);
			trange.Value = ExcelField[0];
			trange.Merged = true;
			trange.Style.Borders.SetBorders(MultipleBorders.Outside, Color.Black, GemBox.Spreadsheet.LineStyle.Thin);
			///凍結窗格
			obj_Worksheet.Panes = new WorksheetPanes(PanesState.Frozen, 0, 2, "A3", PanePosition.BottomLeft);
			///標題列顏色
			//obj_Worksheet.Rows[1].Style.FillPattern.SetSolid(SpreadsheetColor.FromArgb(194, 230, 153));
			int currentRow = 2;


			Stopwatch s = new Stopwatch();
			s.Start();
			#region 資料列


			foreach (T tRow in enum_Object)
			{
				//PropertyInfo[] properties = tRow.GetType().GetProperties();
				int currentColumn = 0;
				try
				{
					foreach (string column in columnList)
					{
						obj_Worksheet.Rows[currentRow].Cells[currentColumn].Value = tRow.GetType().InvokeMember(column, BindingFlags.GetProperty, null, tRow, null);
						//外框 xlRow從[1,0] 開始因有表冊名與表頭欄位
						obj_Worksheet.Cells[currentRow, currentColumn].Style.Borders.SetBorders(MultipleBorders.Outside, Color.Black, GemBox.Spreadsheet.LineStyle.Thin);


						Int64 cellValue;
						decimal dotcellValue;
						var cell = "";//20180427 加入改判斷cellvalue 值，因null異常

						if (obj_Worksheet.Cells[currentRow, currentColumn].Value is null)
						{
							cell = "";
						}
						else
						{

							cell = obj_Worksheet.Cells[currentRow, currentColumn].Value.ToString();
							//message = cell;
							//WriteLogFile(message,path);
							//若為燈號欄位將cell值轉換顏色
							if (column.IndexOf("LIGHT") > 0)
							{
								var color = cell; //ex:color = "blue";								
								obj_Worksheet.Cells[currentRow, currentColumn].Value = "●";
								obj_Worksheet.Cells[currentRow, currentColumn].Style.Font.Color = Color.FromName(color);
							}
						}

						////自動欄寬
						//strLength = cell.Length;
						//if (strLength > 80)
						//{
						//	obj_Worksheet.Columns[currentColumn].AutoFit(strLength, obj_Worksheet.Rows[currentRow], obj_Worksheet.Rows[obj_Worksheet.Rows.Count]);
						//}


						if (Int64.TryParse(cell, out cellValue))
							obj_Worksheet.Cells[currentRow, currentColumn].Style.NumberFormat = "#,##0";
						//處理千分位
						else
						{
							if (decimal.TryParse(cell, out dotcellValue))
							{
								if (sheet_header[currentColumn + 1].Contains("千元"))
								{
									obj_Worksheet.Cells[currentRow, currentColumn].Style.NumberFormat = "#,##0.000#####";
								}

								else if (sheet_header[0].Contains("國立學校財務相關比率") /*|| sheet_header[0].Contains("私立學校財務相關比率")*/)
								{
									if (sheet_header[currentColumn + 1].Contains("比率"))
									{
										obj_Worksheet.Cells[currentRow, currentColumn].Style.NumberFormat = "#,##0.#####";
										obj_Worksheet.Cells[currentRow, currentColumn].Value = obj_Worksheet.Cells[currentRow, currentColumn].Value + "%";
									}

								}

								else
								{
									if (dotcellValue.ToString().Contains(".00"))
									{
										obj_Worksheet.Rows[currentRow].Cells[currentColumn].Value = Convert.ToInt32(dotcellValue);
										obj_Worksheet.Cells[currentRow, currentColumn].Style.NumberFormat = "#,##0";
									}
									else
										obj_Worksheet.Cells[currentRow, currentColumn].Style.NumberFormat = "#,##0.#####";

									// var xxs =obj_Worksheet.Cells[currentRow, currentColumn].Value.ToString();
								}

							}
						}
						//偶數行換色與積數行換色
						if (currentRow % 2 == 0)
						{
							obj_Worksheet.Cells[currentRow, currentColumn].Style.FillPattern.SetSolid(SpreadsheetColor.FromArgb(255, 255, 255));
						}
						else
						{
							obj_Worksheet.Cells[currentRow, currentColumn].Style.FillPattern.SetSolid(SpreadsheetColor.FromArgb(255, 255, 255));
						}
						//固定欄寬
						int iColText = obj_Worksheet.Columns[currentColumn].Width;
						int iColSize = 35 * 256;
						int iColLSize = 110 * 256;

						if (iColText > iColLSize)
						{
							obj_Worksheet.Columns[currentColumn].Width = 110 * 256;
							obj_Worksheet.Columns[currentColumn].Style.WrapText = true;
						}
						else if (iColText > iColSize && iColText < iColLSize)
						{
							obj_Worksheet.Columns[currentColumn].Width = 35 * 256;
							obj_Worksheet.Columns[currentColumn].Style.WrapText = true;
						}

						currentColumn++;

					}
				}
				catch (Exception ex)
				{
					var result = ex.Message.ToString();

				}

				currentRow++;
			}

			#endregion

			//int columnCount = obj_Worksheet.CalculateMaxUsedColumns();
			//for (int i = 0; i < columnCount; i++)
			//    obj_Worksheet.Columns[i].AutoFit(1, obj_Worksheet.Rows[1], obj_Worksheet.Rows[obj_Worksheet.Rows.Count - 1]);
			s.Stop();
			var e = string.Format("Worksheet Create Row It takes {0}", s.Elapsed.ToString());
			Trace.WriteLine(e);
			s.Reset();
			iStats_Row = enum_Object.Count() + 2;
			iEnds_Row = enum_Object.Count() + 2;
			//#region 統計說明
			//string[] arStats_Items = Statistical;
			//for (int i = 0; i < arStats_Items.Length; i++)
			//{
			//	//列是變動值
			//	iStart_Row = iStats_Row + i;
			//	int iEnds_Colum = columnList.Length - 1;

			//	//合併儲存格                   
			//	CellRange range = obj_Worksheet.Cells.GetSubrangeAbsolute(iStart_Row, 0, iStart_Row, iEnds_Colum);
			//	range.Value = arStats_Items[i];
			//	range.Merged = true;

			//	//邊線
			//	range.Style.Borders.SetBorders(MultipleBorders.Outside, Color.Black, GemBox.Spreadsheet.LineStyle.Thin);
			//	range.Style.WrapText = true;

			//}
			//#endregion


			var save_path = Exportpath + @"\" + ExportFolder + @"\";

			System.IO.Directory.CreateDirectory(save_path);

			obj_Exel.Save(save_path + Table_Name + ".xlsx");



			return obj_Exel;


		}


		public static ExcelFile EntityToExcel<T>(this IEnumerable<T> enum_Object, string[] sheet_header, string[] columnList, string Table_Name, string[] Statistical, string ExportFolder)
		{
			var ExcelField = sheet_header;
			int iStats_Row = 0, iStart_Row = 0, iEnds_Row = 0;
			var strLength = 0;

			GemBox.Spreadsheet.SpreadsheetInfo.SetLicense("EUZ7-XW8V-BDKD-ROCW");
			ExcelFile obj_Exel = new ExcelFile();
			ExcelWorksheet obj_Worksheet = obj_Exel.Worksheets.Add(Table_Name);
			List<int> propertyIndices = new List<int>();
			for (int i = 1; i < ExcelField.Length; i++)
			{
				obj_Worksheet.Cells[1, i - 1].Value = ExcelField[i];
				///標題列顏色
				obj_Worksheet.Cells[1, i - 1].Style.FillPattern.SetSolid(SpreadsheetColor.FromArgb(194, 230, 153));
				obj_Worksheet.Cells[1, i - 1].Style.Borders.SetBorders(MultipleBorders.Outside, Color.Black, GemBox.Spreadsheet.LineStyle.Thin);
				propertyIndices.Add(i - 1);
			}
			///表冊詳細名稱合併欄位
			CellRange trange = obj_Worksheet.Cells.GetSubrangeAbsolute(0, 0, 0, columnList.Length - 1);
			trange.Value = ExcelField[0];
			trange.Merged = true;
			trange.Style.Borders.SetBorders(MultipleBorders.Outside, Color.Black, GemBox.Spreadsheet.LineStyle.Thin);
			///凍結窗格
			obj_Worksheet.Panes = new WorksheetPanes(PanesState.Frozen, 0, 2, "A3", PanePosition.BottomLeft);
			///標題列顏色
			//obj_Worksheet.Rows[1].Style.FillPattern.SetSolid(SpreadsheetColor.FromArgb(194, 230, 153));
			int currentRow = 2;


			Stopwatch s = new Stopwatch();
			s.Start();
			#region 資料列


			foreach (T tRow in enum_Object)
			{
				//PropertyInfo[] properties = tRow.GetType().GetProperties();
				int currentColumn = 0;
				try
				{
					foreach (string column in columnList)
					{
						obj_Worksheet.Rows[currentRow].Cells[currentColumn].Value = tRow.GetType().InvokeMember(column, BindingFlags.GetProperty, null, tRow, null);
						//外框 xlRow從[1,0] 開始因有表冊名與表頭欄位
						obj_Worksheet.Cells[currentRow, currentColumn].Style.Borders.SetBorders(MultipleBorders.Outside, Color.Black, GemBox.Spreadsheet.LineStyle.Thin);


						Int64 cellValue;
						decimal dotcellValue;
						var cell = "";//20180427 加入改判斷cellvalue 值，因null異常

						if (obj_Worksheet.Cells[currentRow, currentColumn].Value is null)
						{
							cell = "";
						}
						else
						{
							cell = obj_Worksheet.Cells[currentRow, currentColumn].Value.ToString();

							//若為燈號欄位將cell值轉換顏色
							if (column.IndexOf("LIGHT") > 0)
							{
								var color = cell; //ex:color = "blue";								
								obj_Worksheet.Cells[currentRow, currentColumn].Value = "●";
								obj_Worksheet.Cells[currentRow, currentColumn].Style.Font.Color = Color.FromName(color);
							}
						}

						////自動欄寬
						//strLength = cell.Length;
						//if (strLength > 80)
						//{
						//	obj_Worksheet.Columns[currentColumn].AutoFit(strLength, obj_Worksheet.Rows[currentRow], obj_Worksheet.Rows[obj_Worksheet.Rows.Count]);
						//}


						if (Int64.TryParse(cell, out cellValue))
							obj_Worksheet.Cells[currentRow, currentColumn].Style.NumberFormat = "#,##0";
						//處理千分位
						else
						{
							if (decimal.TryParse(cell, out dotcellValue))
							{
								if (sheet_header[currentColumn + 1].Contains("千元"))
								{
									obj_Worksheet.Cells[currentRow, currentColumn].Style.NumberFormat = "#,##0.000#####";
								}

								else if (sheet_header[0].Contains("國立學校財務相關比率") /*|| sheet_header[0].Contains("私立學校財務相關比率")*/)
								{
									if (sheet_header[currentColumn + 1].Contains("比率"))
									{
										obj_Worksheet.Cells[currentRow, currentColumn].Style.NumberFormat = "#,##0.#####";
										obj_Worksheet.Cells[currentRow, currentColumn].Value = obj_Worksheet.Cells[currentRow, currentColumn].Value + "%";
									}

								}

								else
								{
									if (dotcellValue.ToString().Contains(".00"))
									{
										obj_Worksheet.Rows[currentRow].Cells[currentColumn].Value = Convert.ToInt32(dotcellValue);
										obj_Worksheet.Cells[currentRow, currentColumn].Style.NumberFormat = "#,##0";
									}
									else
										obj_Worksheet.Cells[currentRow, currentColumn].Style.NumberFormat = "#,##0.#####";

									// var xxs =obj_Worksheet.Cells[currentRow, currentColumn].Value.ToString();
								}

							}
						}
						//偶數行換色與積數行換色
						if (currentRow % 2 == 0)
						{
							obj_Worksheet.Cells[currentRow, currentColumn].Style.FillPattern.SetSolid(SpreadsheetColor.FromArgb(255, 255, 204));
						}
						else
						{
							obj_Worksheet.Cells[currentRow, currentColumn].Style.FillPattern.SetSolid(SpreadsheetColor.FromArgb(255, 255, 255));
						}
						//固定欄寬
						int iColText = obj_Worksheet.Columns[currentColumn].Width;
						int iColSize = 35 * 256;
						int iColLSize = 110 * 256;

						if (iColText > iColLSize)
						{
							obj_Worksheet.Columns[currentColumn].Width = 110 * 256;
							obj_Worksheet.Columns[currentColumn].Style.WrapText = true;
						}
						else if (iColText > iColSize && iColText < iColLSize)
						{
							obj_Worksheet.Columns[currentColumn].Width = 35 * 256;
							obj_Worksheet.Columns[currentColumn].Style.WrapText = true;
						}

						currentColumn++;

					}
				}
				catch (Exception ex)
				{
					var result = ex.Message.ToString();

				}

				currentRow++;
			}

			#endregion

			//int columnCount = obj_Worksheet.CalculateMaxUsedColumns();
			//for (int i = 0; i < columnCount; i++)
			//    obj_Worksheet.Columns[i].AutoFit(1, obj_Worksheet.Rows[1], obj_Worksheet.Rows[obj_Worksheet.Rows.Count - 1]);
			s.Stop();
			var e = string.Format("Worksheet Create Row It takes {0}", s.Elapsed.ToString());
			Trace.WriteLine(e);
			s.Reset();
			iStats_Row = enum_Object.Count() + 2;
			iEnds_Row = enum_Object.Count() + 2;
			#region 統計說明
			string[] arStats_Items = Statistical;
			for (int i = 0; i < arStats_Items.Length; i++)
			{
				//列是變動值
				iStart_Row = iStats_Row + i;
				int iEnds_Colum = columnList.Length - 1;

				//合併儲存格                   
				CellRange range = obj_Worksheet.Cells.GetSubrangeAbsolute(iStart_Row, 0, iStart_Row, iEnds_Colum);
				range.Value = arStats_Items[i];
				range.Merged = true;

				//邊線
				range.Style.Borders.SetBorders(MultipleBorders.Outside, Color.Black, GemBox.Spreadsheet.LineStyle.Thin);
				range.Style.WrapText = true;

			}

			//var path = @"H:\Export";
			
			var path= ConfigurationSettings.AppSettings["ExportPath"];

			var save_path = path + @"\" + ExportFolder + @"\";

			System.IO.Directory.CreateDirectory(save_path);

			obj_Exel.Save(save_path + Table_Name + ".xlsx");
			#endregion


			return obj_Exel;


		}

		public static ExcelFile EntityToExcel<T>(this IEnumerable<T> enum_Object, string[] sheet_header, string[] columnList, string University_Name)
		{
			var ExcelField = sheet_header;
			int iStats_Row = 0, iStart_Row = 0, iEnds_Row = 0;
			var strLength = 0;

			GemBox.Spreadsheet.SpreadsheetInfo.SetLicense("EUZ7-XW8V-BDKD-ROCW");
			ExcelFile obj_Exel = new ExcelFile();
			ExcelWorksheet obj_Worksheet = obj_Exel.Worksheets.Add("test");
			List<int> propertyIndices = new List<int>();
			for (int i = 1; i < ExcelField.Length; i++)
			{
				obj_Worksheet.Cells[1, i - 1].Value = ExcelField[i];
				///標題列顏色
				obj_Worksheet.Cells[1, i - 1].Style.FillPattern.SetSolid(SpreadsheetColor.FromArgb(194, 230, 153));
				obj_Worksheet.Cells[1, i - 1].Style.Borders.SetBorders(MultipleBorders.Outside, Color.Black, GemBox.Spreadsheet.LineStyle.Thin);
				propertyIndices.Add(i - 1);
			}
			///表冊詳細名稱合併欄位
			CellRange trange = obj_Worksheet.Cells.GetSubrangeAbsolute(0, 0, 0, columnList.Length - 1);
			trange.Value = ExcelField[0];
			trange.Merged = true;
			trange.Style.Borders.SetBorders(MultipleBorders.Outside, Color.Black, GemBox.Spreadsheet.LineStyle.Thin);
			///凍結窗格
			obj_Worksheet.Panes = new WorksheetPanes(PanesState.Frozen, 0, 2, "A3", PanePosition.BottomLeft);
			///標題列顏色
			//obj_Worksheet.Rows[1].Style.FillPattern.SetSolid(SpreadsheetColor.FromArgb(194, 230, 153));
			int currentRow = 2;


			Stopwatch s = new Stopwatch();
			s.Start();
			#region 資料列


			foreach (T tRow in enum_Object)
			{
				//PropertyInfo[] properties = tRow.GetType().GetProperties();
				int currentColumn = 0;
				try
				{
					foreach (string column in columnList)
					{
						obj_Worksheet.Rows[currentRow].Cells[currentColumn].Value = tRow.GetType().InvokeMember(column, BindingFlags.GetProperty, null, tRow, null);
						//外框 xlRow從[1,0] 開始因有表冊名與表頭欄位
						obj_Worksheet.Cells[currentRow, currentColumn].Style.Borders.SetBorders(MultipleBorders.Outside, Color.Black, GemBox.Spreadsheet.LineStyle.Thin);


						Int64 cellValue;
						decimal dotcellValue;
						var cell = "";//20180427 加入改判斷cellvalue 值，因null異常

						if (obj_Worksheet.Cells[currentRow, currentColumn].Value is null)
						{
							cell = "";
						}
						else
						{
							cell = obj_Worksheet.Cells[currentRow, currentColumn].Value.ToString();
						}


						//偶數行換色與積數行換色
						if (currentRow % 2 == 0)
						{
							obj_Worksheet.Cells[currentRow, currentColumn].Style.FillPattern.SetSolid(SpreadsheetColor.FromArgb(255, 255, 204));
						}
						else
						{
							obj_Worksheet.Cells[currentRow, currentColumn].Style.FillPattern.SetSolid(SpreadsheetColor.FromArgb(255, 255, 255));
						}
						//固定欄寬
						int iColText = obj_Worksheet.Columns[currentColumn].Width;
						int iColSize = 35 * 256;
						int iColLSize = 110 * 256;

						if (iColText > iColLSize)
						{
							obj_Worksheet.Columns[currentColumn].Width = 110 * 256;
							obj_Worksheet.Columns[currentColumn].Style.WrapText = true;
						}
						else if (iColText > iColSize && iColText < iColLSize)
						{
							obj_Worksheet.Columns[currentColumn].Width = 35 * 256;
							obj_Worksheet.Columns[currentColumn].Style.WrapText = true;
						}

						currentColumn++;

					}
				}
				catch (Exception ex)
				{
					var result = ex.Message.ToString();

				}

				currentRow++;
			}

			#endregion

			//int columnCount = obj_Worksheet.CalculateMaxUsedColumns();
			//for (int i = 0; i < columnCount; i++)
			//    obj_Worksheet.Columns[i].AutoFit(1, obj_Worksheet.Rows[1], obj_Worksheet.Rows[obj_Worksheet.Rows.Count - 1]);
			s.Stop();
			var e = string.Format("Worksheet Create Row It takes {0}", s.Elapsed.ToString());
			Trace.WriteLine(e);
			s.Reset();
			iStats_Row = enum_Object.Count() + 2;
			iEnds_Row = enum_Object.Count() + 2;


			var path = @"H:\Export";
			var save_path = path + @"\" + University_Name + @"\";

			System.IO.Directory.CreateDirectory(save_path);

			obj_Exel.Save(save_path + "Test" + ".xlsx");



			return obj_Exel; ;

		}

		/// <summary>
		///  WriteLog
		/// </summary>
		/// <param name="message">記錄訊息</param>
		/// <param name="path">路徑</param>
		public static void WriteLogFile(string message, string path)
		{
			//static object lockLog = new object();
			var lockLog = "";

			DateTime date = DateTime.Now;

			string todaytime = date.ToString("yyyy/MM/dd HH:mm:ss");
			string today = date.ToString("yyy-MM-dd");

			if (!Directory.Exists(path))
			{
				Directory.CreateDirectory(path);
			}


			//DownloadCout();

			lock (lockLog)
			{
				//File.AppendAllText(@"H:\Log\" + "1" + ".txt", "\r\n" + todaytime + ":" + " " + " 下載:" + downloadcount);
				File.AppendAllText(path + @"\" + today + ".txt", "\r\n" + todaytime + ":" + message);

			}
		}
	}
}
