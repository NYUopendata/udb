using GemBox.Spreadsheet;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Reflection;
using System.Web;
using System.Web.Mvc;

namespace OpenData.Controllers
{
    public class ExportController : Controller
    {
        // GET: Export
        public ActionResult Index()
        {
            IEnumerable<StatAccommodationStatusReportViewModel> FilterDate = MemoryCache.Cache.Get(this.FormName, () => Service.GetAll());

            var s = Export_Model.AsDataTable(FilterDate);

            string tb_path = @"\\140.125.235.232\OpenInfo\06_暫存文件\匯出各校25張公佈表冊";
            string sheet_name = "xxx";
            //表頭
            string[] sheet_header = { "學1-1", "學年度", "設立別", "學校類別", "學校名稱", "系所名稱", "學制班別", "在學學生數小計", "在學學生數男", "在學學生數女" };

            string sExport_Type_xlsx = ".xlsx";
            string sExport_Type_ods = ".ods";
            string sExport_Type_csv = ".csv";
            string sExport_Type_pdf = ".pdf";
            Fun_Model_to_Excel_GemBox(s, tb_path, sheet_name, sheet_header, sExport_Type_xlsx);
            Fun_Model_to_Excel_GemBox(s, tb_path, sheet_name, sheet_header, sExport_Type_ods);
            Fun_Model_to_Excel_GemBox(s, tb_path, sheet_name, sheet_header, sExport_Type_csv);
            Fun_Model_to_Excel_GemBox(s, tb_path, sheet_name, sheet_header, sExport_Type_pdf);

            //Fun_Model_to_Excel_GemBox(s,)           
            return View();
        }


        public void Fun_Model_to_Excel_GemBox(System.Data.DataTable dt, string path, string Table_Name, string[] sheet_header, string Export_Type)
        {

            //丟入表冊語法

            //dt = db.TableData(str_Sql_Set).Tables[0];

            //dt.Columns
            //MessageBox.Show("Total:" + dt.Rows.Count);
            //MessageBox.Show("Total:" + dt.Rows);

            GemBox.Spreadsheet.SpreadsheetInfo.SetLicense("E7OS-F3X9-PM5N-QB5W");
            ExcelFile obj_Exel = new ExcelFile();
            //int ii = 11;
            // var result = str_Sql.Substring(str_Sql.Length - ii, ii);

            //設定[工作表名稱]
            ExcelWorksheet obj_Worksheet = obj_Exel.Worksheets.Add(Table_Name);
            //obj_Worksheet = obj_Exel.Worksheets.Add("ChartSheet");

            //設定[工作表名稱]
            //obj_Worksheet.Name = University_Name; //sSheet_Name;
            // obj_Worksheet.Name = str_Table; //sSheet_Name 丟表名輸出



            var ExcelField = sheet_header;

            //設定[工作表名稱]
            //obj_Worksheet = obj_Exel.Worksheets.Add(ExcelField[0]);//陣列第一項為工作表名 ex.{ "學1-1.正式學籍在學學生數", "x", "x", "ss" };

            for (int i = 0; i < ExcelField.Length; i++)
            {
                //設定欄位名稱                   
                obj_Worksheet.Cells[0, i].Value = ExcelField[i];
            }


            // Insert DataTable into an Excel worksheet.
            obj_Worksheet.InsertDataTable(dt, new InsertDataTableOptions()
            {
                ColumnHeaders = false,
                StartRow = 1
            });

            //自動欄寬
            //for (int i = 0; i < obj_worksheet.columns.count; i++)
            //    obj_worksheet.columns[i].autofit();
            //for (int i = 0; i < obj_Worksheet.Columns.Count; i++)

            // obj_Worksheet.Columns[i].AutoFit(1, obj_Worksheet.Rows[1], obj_Worksheet.Rows[obj_Worksheet.Rows.Count - 1]);

            //obj_Worksheet.Columns[].AutoFit();


            int columnCount = obj_Worksheet.CalculateMaxUsedColumns();

            for (int columnIndex = 0; columnIndex < columnCount; ++columnIndex)

                obj_Worksheet.Columns[columnIndex].AutoFit();

            //string path = @"d:\work\for_sch\" + University_Name+@"\";
            string save_path = path + @"\" + "x" + @"\";

            System.IO.Directory.CreateDirectory(save_path);

            // obj_Exel.Save(save_path + obj_Worksheet.Name + ".xlsx");
            obj_Exel.Save(save_path + obj_Worksheet.Name + Export_Type);

            //obj_Exel.Save(@"F:\work\" + obj_Worksheet.Name + ".xlsx");


            // MessageBox.Show("成功匯出[" + University_Name + obj_Worksheet.Rows.Count.ToString() + "]行到Execl！");
        }

    }


    public static class Export_Model
    {
        public static DataTable AsDataTable<T>(this IEnumerable<T> enum_Object)
        {
            //建立一個DataTable, TableName = "Generated"
            DataTable dtTemp = new DataTable("Generated");

            try
            {
                //取得列舉資料
                T T_Data = enum_Object.FirstOrDefault();

                if (T_Data == null)
                {
                    //回傳空的DataTable
                    return dtTemp;
                }

                //取得T_Data欄位名稱和型態
                PropertyInfo[] properties = T_Data.GetType().GetProperties();

                //設定DataTable每一個欄位
                foreach (PropertyInfo piCol in properties)
                {
                    //將欄位名稱和型態加至dtTemp
                    dtTemp.Columns.Add(piCol.Name, piCol.PropertyType);
                }

                //設定DataTable每一列
                foreach (T tRow in enum_Object)
                {
                    //dtTemp新增一筆
                    DataRow row = dtTemp.NewRow();

                    foreach (PropertyInfo piCol in properties)
                    {
                        //每一筆欄位塞入值
                        row[piCol.Name] = tRow.GetType().InvokeMember(piCol.Name, BindingFlags.GetProperty, null, tRow, null);
                    }

                    dtTemp.Rows.Add(row);
                }

            }
            catch (Exception e)
            {
                throw new Exception(e.Message.ToString());
            }

            return dtTemp;
        }
    }

}