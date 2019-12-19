using GemBox.Spreadsheet;
using IP_Web.DataAccess.Heip;
using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.OleDb;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace ComparisonExcel
{
	public class Program
	{
		public void Run()
		{
			load();


		}
		private HEIPEntities HeipDb = new HEIPEntities();
		public void LoadSql()
		{

			var FilterData = (from a in HeipDb.OPENDATA_MOE_U_TUITIONS_FEES_WAVIER_STATISTICS_REPORT_VIEW
								  //select a
							  select new
							  {
								  //SERIALNO = a.SERIALNO,
								  YEAR = a.YEAR,
								  BUILD_TYPE_NAME = a.BUILD_TYPE_NAME,
								  UNIVERSITY_TYPE_NAME = a.UNIVERSITY_TYPE_NAME,
								  UNIVERSITY_ID = a.UNIVERSITY_ID,
								  UNIVERSITY_NAME = a.UNIVERSITY_NAME,

								  D_5_COUNT = a.D_5_COUNT,

							  }
					  )/*.Distinct().OrderBy(x => x.GROUP_SEQ).ThenBy(x => x.REPORT_SEQ)*/.ToList();

		}

		public DataTable LoadExcel()
		{
			string windowFilter = "Excel file |*.xlsx";
			string windowsTitle = "excel";

			string SheetName = "test";


            System.Windows.Forms.OpenFileDialog openFileDialogFunction = new System.Windows.Forms.OpenFileDialog();
			openFileDialogFunction.Filter = windowFilter;
			openFileDialogFunction.Title = windowsTitle;

			DataTable dataTable = new DataTable();

			//if(openFileDialogFunction.ShowDialog()=ok)
			string FilePath = openFileDialogFunction.FileName;
			string ProviderName = "Microsoft.ACE.OLEDB.12.0;";
			string ExtendedString = "'Excel 8.0;";
			string HDR = "NO;";
			string IMEX = "0';";

			string connectString =
				"Data Source=" + FilePath + ";" +
				"Provider=" + ProviderName +
				"Extended Properties=" + ExtendedString +
				"HDR=" + HDR +
				"IMEX=" + IMEX;

			using (OleDbConnection Connect = new OleDbConnection(connectString))
			{
				Connect.Open();
				string queryString = "Select * from [" + SheetName + "$]";
				try
				{
					using (OleDbDataAdapter dr = new OleDbDataAdapter(queryString, Connect))
					{
						dr.Fill(dataTable);
					}
				}
				catch (Exception ex)
				{
                    System.Windows.Forms.MessageBox.Show("error:" + ex.Message);
				}
			}
			return dataTable;
		}

		public void load()
		{
			GemBox.Spreadsheet.SpreadsheetInfo.SetLicense("EUZ7-XW8V-BDKD-ROCW");
            System.Windows.Forms.OpenFileDialog openFileDialogFunction = new System.Windows.Forms.OpenFileDialog();
			openFileDialogFunction.ShowDialog();

			ExcelFile ef = ExcelFile.Load(openFileDialogFunction.FileName);

			//ef.LoadXls(Server.MapPath("20130819095102.xls"));
			ExcelWorksheet templateSheet = ef.Worksheets[0];

			var FilterData = (from a in HeipDb.OPENDATA_MOE_U_TUITIONS_FEES_WAVIER_STATISTICS_REPORT_VIEW
						  select a).ToList();

			foreach (ExcelRow SourceRow in templateSheet.Rows)
			{
				foreach (ExcelCell cell in SourceRow.AllocatedCells)
				{
					if(cell.Name == "E3")
					{
						var g=FilterData.Where(x => x.UNIVERSITY_ID.Equals(cell.Value));
						var y = FilterData.Find(x => x.UNIVERSITY_ID.Equals(cell.Value));
						

					}
					

					var s = cell.Value;

					//if (cell.ValueType != CellValueType.Null && cell.Value.Equals("%%UNIVERSITY_NAME"))
					//{
					//	T Current = EntityData.FirstOrDefault();
					//	string newValue = Current.GetType().InvokeMember("UNIVERSITY_NAME", BindingFlags.GetProperty, null, Current, null).ToString();
					//	TargetSheet.Cells[SourceRow.Index, cell.Column.Index].ReplaceText("%%UNIVERSIRTY_NAME", newValue);
					//	break;
					//}
					//if (cell.ValueType != CellValueType.Null && cell.Value.Equals("%%DEADLINE"))
					//{
					//	break;
					//}
					//if (cell.ValueType != CellValueType.Null && cell.Value.Equals("R_BODY") && !rowFinish)
					//{
					//	CreateRow(EntityData, ref TargetSheet, SourceRow);
					//	rowFinish = true;
					//	break;
					//}
					//if (cell.ValueType != CellValueType.Null && cell.Value.Equals("%%REMIND"))
					//{
					//	break;
					//}
				}
			}

		}
	}
}
