
using NPOI.XSSF.UserModel; //XSSF只可產生Excel 2007
using NPOI.XSSF.Util;

//using NPOI.HSSF.Util;    //HSSF只可產生Excel 2003
using NPOI.SS.Util;
using NPOI.SS.UserModel;   //NPOI 1.2.4 版後, 才新增的
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Data;
using System.Text;
using OpenData.Helpers;

//GemBox元件
using GemBox.Spreadsheet;
using System.Drawing;       //顏色

//using GemBox = GemBox.Spreadsheet;

//加入參考-->組件-->架構-->搜尋 Microsoft.Office.Interop.Excel
//把參考指給一個變數,就不會和System.Data.DataTable相沖
using Excel = Microsoft.Office.Interop.Excel;

//Marshal
using System.Runtime.InteropServices;

namespace OpenData.Models
{   

    public class FileExport
    {
        //全域變數
        public static string strErrorMsg = "";

        //Excel 英文欄位
        string[] arEng_Col_Value = new string[] { "", "A", "B", "C", "D", "E", "F"
                                                    , "G", "H", "I", "J", "K", "L"
                                                    , "M", "N", "O", "P", "Q", "R", "S"
                                                    , "T", "U", "V", "W", "X", "Y", "Z"};       

        //產生Excel for NPOI 查詢
        public bool fun_Excel_for_GemBox(SelectModel model, string sScr_Path, string sDest_Path
                                        , string sFile_Name, string sSheet_Name, string sRpt_Name)
        {

            try
            {
                DataTable dtData = model.FilterDataTable;

                //報名名稱,ex:Student_01
                string sReport_Name = model.Form.TableEngName;  
                string sCell_Value = "", sCell_Key_Word = "";
                string sExcel_KeyWord = "R_START";
                int iTable_Rows = -1;
                int iExcel_Rows = 0;  //Finance_02_2_1, Excel每二列, 讀一次dtData資料
                int iNumber;    //判斷是否為數字                             

                //=====================================================================
                //dicParam用途:儲存Excel Template, 最上排, 含有%%變數值, 例如%%Rpt_Name, MaleTotal..etc.
                //宣告dicParam, 用來儲存SelectModel參數
                Dictionary<string, string> dicParam = new Dictionary<string, string>();

                //dicParam< key, Value>
                dicParam.Add("RPT_NAME".ToUpper(), sReport_Name);

                if (sReport_Name == "Student_01" || sReport_Name == "Student_02"
                 || sReport_Name == "Student_03" || sReport_Name == "Student_04")
                {
                    dicParam.Add("MaleTotal".ToUpper(), model.Form.TotalResult["Male"]);
                    dicParam.Add("FemaleTotal".ToUpper(), model.Form.TotalResult["Female"]);
                    dicParam.Add("Total".ToUpper(), model.Form.TotalResult["Total"]);
                }
                else if (sReport_Name == "Student_05")
                {
                    dicParam.Add("Overseas_Male_T".ToUpper(), model.Form.TotalResult["Overseas_Male"]);
                    dicParam.Add("Overseas_Female_T".ToUpper(), model.Form.TotalResult["Overseas_Female"]);
                    dicParam.Add("Overseas_Total_Count_T".ToUpper(), model.Form.TotalResult["Overseas_Total_Count"]);
                    dicParam.Add("HK_Male_T".ToUpper(), model.Form.TotalResult["HK_Male"]);
                    dicParam.Add("HK_Female_T".ToUpper(), model.Form.TotalResult["HK_Female"]);
                    dicParam.Add("HK_Total_Count_T".ToUpper(), model.Form.TotalResult["HK_Total_Count"]);
                }
                else if (sReport_Name == "Student_06")
                {
                    dicParam.Add("China_Male_T".ToUpper(), model.Form.TotalResult["China_Male"]);
                    dicParam.Add("China_Female_T".ToUpper(), model.Form.TotalResult["China_Female"]);
                    dicParam.Add("China_Total_Count_T".ToUpper(), model.Form.TotalResult["China_Total_Count"]);
                }
                else if (sReport_Name == "Student_08" || sReport_Name == "Student_09"
                      || sReport_Name == "Student_10" || sReport_Name == "Student_11")
                {
                    dicParam.Add("Total_Count".ToUpper(), model.Form.TotalResult["Total_Count"]);
                }

                //License for GemBox.SpreadSheet 3.9 Version
                //SpreadsheetInfo.SetLicense("FREE-LIMITED-KEY");
                SpreadsheetInfo.SetLicense("E7OS-F3X9-PM5N-QB5W");

                //讀取[Excel範本]
                ExcelFile obj_Excel = ExcelFile.Load(sScr_Path);

                //產生[工作表]
                ExcelWorksheet obj_WorkSheet = obj_Excel.Worksheets[0];

                CellRange obj_CellRange;                

                //設定工作表名稱
                obj_WorkSheet.Name = sSheet_Name;

                for (int i = 0; i < obj_WorkSheet.Rows.Count(); i++)
                {
                    if (obj_WorkSheet.Cells[i, 0].Value != null)
                    {
                        sCell_Value = obj_WorkSheet.Cells[i, 0].Value.ToString().ToUpper();

                        if (sCell_Value == "R_BODY")
                        {
                            if (sRpt_Name.ToUpper() == "Finance_02_2_1".ToUpper())
                            {
                                for (int j = 0; j < dtData.Rows.Count - 1; j++)
                                {
                                    if (j == 0)
                                    {
                                        //讓[範本R_BODY]往上移一列

                                        //增加R_BODY
                                        obj_WorkSheet.Cells[i - 1, 0].Value = "R_BODY";

                                        //去掉R_BODY
                                        obj_WorkSheet.Cells[i, 0].Value = "";
                                    }

                                    //複製Body筆數
                                    //obj_WorkSheet.Rows[i + 1].InsertCopy(1, obj_WorkSheet.Rows[i - 1]);
                                    obj_WorkSheet.Rows[i + 1].InsertCopy(1, obj_WorkSheet.Rows[i]);
                                    obj_WorkSheet.Rows[i + 1].InsertCopy(1, obj_WorkSheet.Rows[i - 1]);
                                                                       
                                    //年度合併
                                    obj_CellRange = obj_WorkSheet.Cells.GetSubrangeAbsolute((i + 1), 1, (i + 2), 1);
                                    obj_CellRange.Merged = true;

                                    //學校代碼合併
                                    obj_CellRange = obj_WorkSheet.Cells.GetSubrangeAbsolute((i + 1), 2, (i + 2), 2);
                                    obj_CellRange.Merged = true;

                                    //學校名稱合併
                                    obj_CellRange = obj_WorkSheet.Cells.GetSubrangeAbsolute((i + 1), 3, (i + 2), 3);
                                    obj_CellRange.Merged = true;

                                }

                                   
                                //obj_WorkSheet.Rows[i].InsertCopy(dtData.Rows.Count - 1, mergedRange);
                            }
                            else
                            {
                                //複製Body筆數
                                obj_WorkSheet.Rows[i].InsertCopy(dtData.Rows.Count - 1, obj_WorkSheet.Rows[i]);
                            }
                           
                            break;
                        }
                    }                    
                }              

                //R_START和R_BODY,將含有%%關鍵字,替換成對應的值
                foreach (ExcelRow row in obj_WorkSheet.Rows)
                {                   
                    foreach (ExcelCell cell in row.AllocatedCells)
                    {
                        if (cell.Value != null)
                        {
                            //取得儲存格值,並且轉大寫
                            sCell_Value = cell.Value.ToString().ToUpper();

                            if (sCell_Value == "R_BODY" && sExcel_KeyWord != "R_BODY")
                            {
                                sExcel_KeyWord = sCell_Value;

                                iTable_Rows = 0;                          
                            }

                            if (sExcel_KeyWord == "R_START")
                            {
                                if (sCell_Value == "%%Rpt_Name".ToUpper())
                                {
                                    cell.Value = sSheet_Name;
                                                                       
                                }
                                else if (sCell_Value.IndexOf("%%") != -1)
                                {
                                    //去掉百分比
                                    sCell_Key_Word = sCell_Value.Substring(2, sCell_Value.Length - 2).ToUpper();
                                 
                                    //在dicParam找strCellKey(Year)
                                    if (dicParam.ContainsKey(sCell_Key_Word) == true)
                                    {
                                        //取得值
                                        sCell_Value = dicParam[sCell_Key_Word];

                                        //[數字或文字轉換]
                                        if (int.TryParse(sCell_Value, out iNumber))
                                        {
                                            cell.Value = Convert.ToInt32(sCell_Value);
                                        }
                                        else
                                        {
                                            cell.Value = sCell_Value;
                                        }
                                    }

                                }
                            }
                            else if (sExcel_KeyWord == "R_BODY")
                            {
                               

                                if (sCell_Value.IndexOf("%%") != -1)
                                {
                                    //去掉百分比,得到[欄位名稱]
                                    sCell_Key_Word = sCell_Value.Substring(2, sCell_Value.Length - 2).ToUpper();

                                    try
                                    {
                                        //取得值
                                        sCell_Value = dtData.Rows[iTable_Rows][sCell_Key_Word].ToString();                                      
                                    }
                                    catch (Exception e)
                                    {
                                        throw new Exception("dtData找不到[" + sCell_Key_Word  + "]欄位名稱!");
                                    }

                                    //[數字或文字轉換]且[不是University_ID]
                                    if (int.TryParse(sCell_Value, out iNumber) && sCell_Key_Word != "UNIVERSITY_ID")
                                    {
                                        //數字
                                        cell.Value = Convert.ToInt32(sCell_Value);
                                    }
                                    else
                                    {
                                        //文字
                                        cell.Value = sCell_Value;
                                    }

                                    if (sRpt_Name.ToUpper() == "Finance_02_2_1".ToUpper())
                                    {

                                        if (sCell_Value.ToUpper() == "Green".ToUpper())
                                        {
                                            cell.Value = "●";
                                            cell.Style.Font.Color = Color.Green;
                                        }
                                        else if (sCell_Value.ToUpper() == "Blue".ToUpper())
                                        {
                                            cell.Value = "●";
                                            cell.Style.Font.Color = Color.Blue;                                          
                                        }
                                        else if (sCell_Value.ToUpper() == "Yellow".ToUpper())
                                        {
                                            cell.Value = "●";
                                            cell.Style.Font.Color = Color.Yellow;                                          
                                        }
                                        else if (sCell_Value.ToUpper() == "Orange".ToUpper())
                                        {
                                            cell.Value = "●";
                                            cell.Style.Font.Color = Color.Orange;                                           
                                        }
                                        else if (sCell_Value.ToUpper() == "Red".ToUpper())
                                        {
                                            cell.Value = "●";
                                            cell.Style.Font.Color = Color.Red;
                                        }

                                        cell.Style.Font.Name = "新細明體";
                                    }
                                }
                            }                            
                          
                        }


                    } //row.AllocatedCells

                   
                    if (sExcel_KeyWord == "R_BODY")
                    {
                        if (sRpt_Name.ToUpper() == "Finance_02_2_1".ToUpper())
                        {
                            iExcel_Rows += 1;

                            //Excel每二列, 讀一次dtExcel資料
                            if (iExcel_Rows == 2)
                            {
                                iTable_Rows += 1;

                                //歸0
                                iExcel_Rows = 0;
                            }                           
                        }
                        else
                        {
                            //一般狀況: 一列Excel, 對應一筆資料
                            iTable_Rows += 1;
                        }                       
                    }
                }

                //=============================================================               
                //刪除第0欄(把R_START, R_BODY, R_End關鍵字刪除)
                obj_WorkSheet.Columns[0].Delete();

                //在第0欄, 插入1欄
                obj_WorkSheet.Columns[0].InsertEmpty(1);

                //=============================================================
                //設定欄位寬度
                for (int i = 0; i < obj_WorkSheet.Columns.Count(); i++)
                {
                    if (i == 0)
                    {
                        obj_WorkSheet.Columns[i].Width = 1 * 256;
                    }
                    else
                    {
                        obj_WorkSheet.Columns[i].Width = 15 * 256;
                    }
                    
                }

                //=============================================================
                //另存新檔
                obj_Excel.Save(sDest_Path + sFile_Name);

                return true;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message.ToString());
            }            
            
        }

        //產生Excel for NPOI
        public bool fun_Excel_for_Student_15_2(SelectModel model, string sScr_Path, string sDest_Path
                                             , string sFile_Name, string sSheet_Name, string sRpt_Name)
        {

            try
            {
                DataTable dtData = model.FilterDataTable;

                //報名名稱,ex:Student_01
                string sReport_Name = model.Form.TableEngName;
                string sCell_Value = "", sCell_Key_Word = "";
                string sExcel_KeyWord = "R_START";
                int iTable_Rows = -1;
                int iExcel_Rows = 0;  //Finance_02_2_1, Excel每二列, 讀一次dtData資料
                int iNumber;    //判斷是否為數字                           
                
                //License for GemBox.SpreadSheet 3.9 Version
                SpreadsheetInfo.SetLicense("E7OS-F3X9-PM5N-QB5W");

                //讀取[Excel範本]
                ExcelFile obj_Excel = ExcelFile.Load(sScr_Path);

                //產生[工作表]
                ExcelWorksheet obj_WorkSheet = obj_Excel.Worksheets[0];

                //取得[儲存格]範圍
                CellRange obj_CellRange;

                //設定[工作表名稱]
                obj_WorkSheet.Name = sSheet_Name;

                string sFile_Path = "";
                int iStart_Col =0, iEnd_Col = 0, iStart_Row = 0, iEnd_Row = 0;
                int iStats_Row = 0;     //統計說明列位置            

                
                //第一列開始[填入欄位] 
                //插入一列空白列
                obj_WorkSheet.Rows[0].InsertEmpty(1);

                for (int xlCol = 0; xlCol < dtData.Columns.Count; xlCol++)
                {
                    //自動調整欄寬(不好用)
                    //ws.AutoSizeColumn(xlCol);

                    //英文欄位名稱,改為中文
                    if (dtData.Columns[xlCol].ColumnName.ToUpper() == "University_Name".ToUpper())
                    {
                        obj_WorkSheet.Cells[0, xlCol + 1].Value = "學校名稱";                                                        
                    }
                    else if (dtData.Columns[xlCol].ColumnName.ToUpper() == "University_ID".ToUpper())
                    {
                        obj_WorkSheet.Cells[0, xlCol + 1].Value = "學校代碼";
                    }
                    else
                    {
                        obj_WorkSheet.Cells[0, xlCol + 1].Value = dtData.Columns[xlCol].ColumnName;
                    }

                    //外框
                    obj_WorkSheet.Cells[0, xlCol + 1].Style.Borders.SetBorders(MultipleBorders.Outside, Color.Black, GemBox.Spreadsheet.LineStyle.Thin);
                   
                    //粗體
                    obj_WorkSheet.Cells[0, xlCol + 1].Style.Font.Weight = ExcelFont.BoldWeight;
                }     

                //第二列開始[填入資料]            
                for (int xlRow = 0; xlRow < dtData.Rows.Count; xlRow++)
                {
                    //插入一列空白列
                    obj_WorkSheet.Rows[xlRow + 1].InsertEmpty(1);                    

                    for (int xlCol = 0; xlCol < dtData.Columns.Count; xlCol++)
                    {
                        obj_WorkSheet.Cells[xlRow + 1, xlCol + 1].Style.Borders.SetBorders(MultipleBorders.Outside, Color.Black, GemBox.Spreadsheet.LineStyle.Thin);
                       
                        //字串
                        obj_WorkSheet.Cells[xlRow + 1, xlCol + 1].Value = dtData.Rows[xlRow][xlCol].ToString();
                    }
                }

                //=============================================================               
                //刪除第0欄(把R_START, R_BODY, R_End關鍵字刪除)
                obj_WorkSheet.Columns[0].Delete();

                //在第0欄, 插入1欄
                obj_WorkSheet.Columns[0].InsertEmpty(1);

                //=============================================================
                //設定欄位寬度
                for (int i = 0; i < obj_WorkSheet.Columns.Count(); i++)
                {
                    if (i == 0)
                    {
                        obj_WorkSheet.Columns[i].Width = 1 * 256;
                    }
                    else
                    {
                        obj_WorkSheet.Columns[i].Width = 42 * 256;
                    }
                }

                //2016/09/27 找不到選取Cell的功能

                //=============================================================
                //另存新檔
                obj_Excel.Save(sDest_Path + sFile_Name);

                return true;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message.ToString());
            }

        }


        //產生Excel for NPOI new 直匯檔下載頁
        public bool fun_Excel_for_GemBox(string sScr_Path, string sDest_Path,string str_FileType
                                        , string sFile_Name, string sSheet_Name, string sRpt_Name, string str_Table)
        {

            try
            {
                int int_FEMALE_Total = 0;
                int int_MALE_Total = 0;
                int int_TotalCount = 0;
                int int_OVERSEAS_MALE_Total = 0;
                int int_OVERSEAS_FEMALE_Total = 0;
                int int_OVERSEAS_TotalCount = 0;
                int int_HK_MALE_Total = 0;
                int int_HK_FEMALE_Total = 0;
                int int_HK_TotalCount = 0;
                string str_Sql = "";

                DB db = new DB();

                DataTable dtData = new DataTable();
                //sql傳入obj_sql 處理對應語句           
                Sql obj_Sql = new Sql();
                obj_Sql.openInfo(str_Table);
                //sql回傳table存入dtData
                dtData = db.TableData(str_Sql).Tables[0];


                //報名名稱,ex:Student_01
                //string sReport_Name = model.Form.TableEngName;
                string sCell_Value = "", sCell_Key_Word = "";
                string sExcel_KeyWord = "R_START";
                int iTable_Rows = -1;
                int iExcel_Rows = 0;  //Finance_02_2_1, Excel每二列, 讀一次dtData資料
                int iNumber;    //判斷是否為數字                             

                //=====================================================================
                //dicParam用途:儲存Excel Template, 最上排, 含有%%變數值, 例如%%Rpt_Name, MaleTotal..etc.
                //宣告dicParam, 用來儲存SelectModel參數
                Dictionary<string, string> dicParam = new Dictionary<string, string>();

                //License for GemBox.SpreadSheet 3.9 Version
                //SpreadsheetInfo.SetLicense("FREE-LIMITED-KEY");
                SpreadsheetInfo.SetLicense("E7OS-F3X9-PM5N-QB5W");

                //讀取[Excel範本]
                ExcelFile obj_Excel = ExcelFile.Load(sScr_Path);

                //產生[工作表]
                ExcelWorksheet obj_WorkSheet = obj_Excel.Worksheets[0];

                CellRange obj_CellRange;

                //設定工作表名稱
                obj_WorkSheet.Name = sSheet_Name;

                for (int i = 0; i < obj_WorkSheet.Rows.Count(); i++)
                {
                    if (obj_WorkSheet.Cells[i, 0].Value != null)
                    {
                        sCell_Value = obj_WorkSheet.Cells[i, 0].Value.ToString().ToUpper();

                        if (sCell_Value == "R_BODY")
                        {
                            if (sRpt_Name.ToUpper() == "Finance_02_2_1".ToUpper())
                            {
                                for (int j = 0; j < dtData.Rows.Count - 1; j++)
                                {
                                    if (j == 0)
                                    {
                                        //讓[範本R_BODY]往上移一列

                                        //增加R_BODY
                                        obj_WorkSheet.Cells[i - 1, 0].Value = "R_BODY";

                                        //去掉R_BODY
                                        obj_WorkSheet.Cells[i, 0].Value = "";
                                    }

                                    //複製Body筆數
                                    //obj_WorkSheet.Rows[i + 1].InsertCopy(1, obj_WorkSheet.Rows[i - 1]);
                                    obj_WorkSheet.Rows[i + 1].InsertCopy(1, obj_WorkSheet.Rows[i]);
                                    obj_WorkSheet.Rows[i + 1].InsertCopy(1, obj_WorkSheet.Rows[i - 1]);

                                    //年度合併
                                    obj_CellRange = obj_WorkSheet.Cells.GetSubrangeAbsolute((i + 1), 1, (i + 2), 1);
                                    obj_CellRange.Merged = true;

                                    //學校代碼合併
                                    obj_CellRange = obj_WorkSheet.Cells.GetSubrangeAbsolute((i + 1), 2, (i + 2), 2);
                                    obj_CellRange.Merged = true;

                                    //學校名稱合併
                                    obj_CellRange = obj_WorkSheet.Cells.GetSubrangeAbsolute((i + 1), 3, (i + 2), 3);
                                    obj_CellRange.Merged = true;

                                }


                                //obj_WorkSheet.Rows[i].InsertCopy(dtData.Rows.Count - 1, mergedRange);
                            }
                            else
                            {
                                //複製Body筆數
                                obj_WorkSheet.Rows[i].InsertCopy(dtData.Rows.Count - 1, obj_WorkSheet.Rows[i]);
                            }

                            break;
                        }
                    }
                }

                //R_START和R_BODY,將含有%%關鍵字,替換成對應的值
                foreach (ExcelRow row in obj_WorkSheet.Rows)
                {
                    foreach (ExcelCell cell in row.AllocatedCells)
                    {
                        if (cell.Value != null)
                        {
                            //取得儲存格值,並且轉大寫
                            sCell_Value = cell.Value.ToString().ToUpper();

                            if (sCell_Value == "R_BODY" && sExcel_KeyWord != "R_BODY")
                            {
                                sExcel_KeyWord = sCell_Value;

                                iTable_Rows = 0;
                            }

                            if (sExcel_KeyWord == "R_START")
                            {
                                if (sCell_Value == "%%Rpt_Name".ToUpper())
                                {
                                    cell.Value = sSheet_Name;

                                }
                                else if (sCell_Value.IndexOf("%%") != -1)
                                {
                                    //去掉百分比
                                    sCell_Key_Word = sCell_Value.Substring(2, sCell_Value.Length - 2).ToUpper();

                                    //在dicParam找strCellKey(Year)
                                    if (dicParam.ContainsKey(sCell_Key_Word) == true)
                                    {
                                        //取得值
                                        sCell_Value = dicParam[sCell_Key_Word];

                                        //[數字或文字轉換]
                                        if (int.TryParse(sCell_Value, out iNumber))
                                        {
                                            cell.Value = Convert.ToInt32(sCell_Value);
                                        }
                                        else
                                        {
                                            cell.Value = sCell_Value;
                                        }
                                    }

                                }
                            }
                            else if (sExcel_KeyWord == "R_BODY")
                            {


                                if (sCell_Value.IndexOf("%%") != -1)
                                {
                                    //去掉百分比,得到[欄位名稱]
                                    sCell_Key_Word = sCell_Value.Substring(2, sCell_Value.Length - 2).ToUpper();

                                    try
                                    {
                                        //取得值
                                        sCell_Value = dtData.Rows[iTable_Rows][sCell_Key_Word].ToString();
                                    }
                                    catch (Exception e)
                                    {
                                        throw new Exception("dtData找不到[" + sCell_Key_Word + "]欄位名稱!");
                                    }

                                    //[數字或文字轉換]且[不是University_ID]
                                    if (int.TryParse(sCell_Value, out iNumber) && sCell_Key_Word != "UNIVERSITY_ID")
                                    {
                                        //數字
                                        cell.Value = Convert.ToInt32(sCell_Value);
                                    }

                                    #region 判斷匯出計算total統計欄

                                    if (sCell_Key_Word == "FEMALE")
                                    {
                                        int int_FEMALE = Convert.ToInt32(sCell_Value);

                                        int_FEMALE_Total += int_FEMALE;
                                        obj_WorkSheet.Cells["L1"].Value = int_FEMALE_Total.ToString();
                                    }
                                    if (sCell_Key_Word == "MALE")
                                    {
                                        int int_MALE = Convert.ToInt32(sCell_Value);
                                        int_MALE_Total += int_MALE;
                                        obj_WorkSheet.Cells["J1"].Value = int_MALE_Total.ToString();
                                    }
                                    if (sCell_Key_Word == "TOTAL_COUNT")
                                    {
                                        int int_Total = Convert.ToInt32(sCell_Value);
                                        int_TotalCount += int_Total;
                                        obj_WorkSheet.Cells["H1"].Value = int_TotalCount.ToString();
                                    }

                                    if (sCell_Key_Word == "OVERSEAS_FEMALE")
                                    {
                                        int int_OVERSEAS_FEMALE = Convert.ToInt32(sCell_Value);
                                        int_OVERSEAS_FEMALE_Total += int_OVERSEAS_FEMALE;
                                        obj_WorkSheet.Cells["O1"].Value = int_OVERSEAS_FEMALE_Total.ToString();
                                    }
                                    if (sCell_Key_Word == "OVERSEAS_MALE")
                                    {
                                        int int_OVERSEAS_MALE = Convert.ToInt32(sCell_Value);
                                        int_OVERSEAS_MALE_Total += int_OVERSEAS_MALE;
                                        obj_WorkSheet.Cells["M1"].Value = int_OVERSEAS_MALE_Total.ToString();
                                    }

                                    if (sCell_Key_Word == "OVERSEAS_TOTAL_COUNT")
                                    {
                                        int int_OVERSEAS_Total = Convert.ToInt32(sCell_Value);
                                        int_OVERSEAS_TotalCount += int_OVERSEAS_Total;
                                        obj_WorkSheet.Cells["K1"].Value = int_OVERSEAS_TotalCount.ToString();
                                    }

                                    if (sCell_Key_Word == "HK_FEMALE")
                                    {
                                        int int_HK_FEMALE = Convert.ToInt32(sCell_Value);
                                        int_HK_FEMALE_Total += int_HK_FEMALE;
                                        obj_WorkSheet.Cells["O2"].Value = int_HK_FEMALE_Total.ToString();
                                    }
                                    if (sCell_Key_Word == "HK_MALE")
                                    {
                                        int int_HK_MALE = Convert.ToInt32(sCell_Value);
                                        int_HK_MALE_Total += int_HK_MALE;
                                        obj_WorkSheet.Cells["M2"].Value = int_HK_MALE_Total.ToString();
                                    }

                                    if (sCell_Key_Word == "HK_TOTAL_COUNT")
                                    {
                                        int int_HK_Total = Convert.ToInt32(sCell_Value);
                                        int_HK_TotalCount += int_HK_Total;
                                        obj_WorkSheet.Cells["K2"].Value = int_HK_TotalCount.ToString();
                                    }

                                    //Student_06  CHINA
                                    if (sCell_Key_Word == "CHINA_FEMALE")
                                    {
                                        int int_FEMALE = Convert.ToInt32(sCell_Value);

                                        int_FEMALE_Total += int_FEMALE;
                                        obj_WorkSheet.Cells["L1"].Value = int_FEMALE_Total.ToString();
                                    }
                                    if (sCell_Key_Word == "CHINA_MALE")
                                    {
                                        int int_MALE = Convert.ToInt32(sCell_Value);
                                        int_MALE_Total += int_MALE;
                                        obj_WorkSheet.Cells["J1"].Value = int_MALE_Total.ToString();
                                    }
                                    if (sCell_Key_Word == "CHINA_TOTAL_COUNT")
                                    {
                                        int int_Total = Convert.ToInt32(sCell_Value);
                                        int_TotalCount += int_Total;
                                        obj_WorkSheet.Cells["H1"].Value = int_TotalCount.ToString();
                                    }

                                    #endregion

                                    else
                                    {
                                        //文字
                                        cell.Value = sCell_Value;
                                    }

                                    if (sRpt_Name.ToUpper() == "Finance_02_2_1".ToUpper())
                                    {

                                        if (sCell_Value.ToUpper() == "Green".ToUpper())
                                        {
                                            cell.Value = "●";
                                            cell.Style.Font.Color = Color.Green;
                                        }
                                        else if (sCell_Value.ToUpper() == "Blue".ToUpper())
                                        {
                                            cell.Value = "●";
                                            cell.Style.Font.Color = Color.Blue;
                                        }
                                        else if (sCell_Value.ToUpper() == "Yellow".ToUpper())
                                        {
                                            cell.Value = "●";
                                            cell.Style.Font.Color = Color.Yellow;
                                        }
                                        else if (sCell_Value.ToUpper() == "Orange".ToUpper())
                                        {
                                            cell.Value = "●";
                                            cell.Style.Font.Color = Color.Orange;
                                        }
                                        else if (sCell_Value.ToUpper() == "Red".ToUpper())
                                        {
                                            cell.Value = "●";
                                            cell.Style.Font.Color = Color.Red;
                                        }

                                        cell.Style.Font.Name = "新細明體";
                                    }
                                }



                            }

                            //string x = dicParam["Female"];
                            //dicParam["Female"]= int_FEMALE_Total.ToString();

                        }



                    } //row.AllocatedCells


                    if (sExcel_KeyWord == "R_BODY")
                    {
                        if (sRpt_Name.ToUpper() == "Finance_02_2_1".ToUpper())
                        {
                            iExcel_Rows += 1;

                            //Excel每二列, 讀一次dtExcel資料
                            if (iExcel_Rows == 2)
                            {
                                iTable_Rows += 1;

                                //歸0
                                iExcel_Rows = 0;
                            }
                        }
                        else
                        {
                            //一般狀況: 一列Excel, 對應一筆資料
                            iTable_Rows += 1;
                        }
                    }
                }

                //=============================================================               
                //刪除第0欄(把R_START, R_BODY, R_End關鍵字刪除)
                obj_WorkSheet.Columns[0].Delete();

                //在第0欄, 插入1欄
                obj_WorkSheet.Columns[0].InsertEmpty(1);

                //=============================================================
                //設定欄位寬度
                for (int i = 0; i < obj_WorkSheet.Columns.Count(); i++)
                {
                    if (i == 0)
                    {
                        obj_WorkSheet.Columns[i].Width = 1 * 256;
                    }
                    else
                    {
                        obj_WorkSheet.Columns[i].Width = 15 * 256;
                    }

                }

                //=============================================================
                //另存新檔
                obj_Excel.Save(sDest_Path + sFile_Name);

                return true;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message.ToString());
            }

        }



        #region "=============== 產生Excel for Microsoft =============================="

        //Excel for Microsoft 
        //優點:xlsx可完全支援100萬筆資料
        //缺點:產生Excel速度慢

        //產生Excel for Microsoft
        public bool fun_Excel_for_MS(SelectModel model, string sScr_Path, string sDest_Path
                                       , string sFile_Name, string sSheet_Name, string sRpt_Name)
        {

           
            IWorkbook wb = new XSSFWorkbook();
            ISheet ws;

            //粗體+框線 Cell格式
            XSSFCellStyle hsBold_CellStyle = (XSSFCellStyle)wb.CreateCellStyle();
            hsBold_CellStyle.BorderTop = NPOI.SS.UserModel.BorderStyle.Thin;
            hsBold_CellStyle.BorderBottom = NPOI.SS.UserModel.BorderStyle.Thin;
            hsBold_CellStyle.BorderLeft = NPOI.SS.UserModel.BorderStyle.Thin;
            hsBold_CellStyle.BorderRight = NPOI.SS.UserModel.BorderStyle.Thin;

            XSSFFont font_Bold = (XSSFFont)wb.CreateFont();
            font_Bold.Boldweight = (short)NPOI.SS.UserModel.FontBoldWeight.Bold;
            hsBold_CellStyle.SetFont(font_Bold);

            //框線 Cell格式
            XSSFCellStyle hsBorder_CellStyle = (XSSFCellStyle)wb.CreateCellStyle();
            hsBorder_CellStyle.BorderTop = NPOI.SS.UserModel.BorderStyle.Thin;
            hsBorder_CellStyle.BorderBottom = NPOI.SS.UserModel.BorderStyle.Thin;
            hsBorder_CellStyle.BorderLeft = NPOI.SS.UserModel.BorderStyle.Thin;
            hsBorder_CellStyle.BorderRight = NPOI.SS.UserModel.BorderStyle.Thin;     

            try
            {
                string sFile_Path = "";
                int iStart_Col =0, iEnd_Col = 0, iStart_Row = 0, iEnd_Row = 0;
                int iStats_Row = 0;     //統計說明列位置              

                ws = wb.CreateSheet(sSheet_Name);

                DataTable dtTemp = model.FilterDataTable;


                //第一列開始[填入欄位] 
                ws.CreateRow(0);
                ws.SetColumnWidth(0, 256 * 1);

                for (int xlCol = 0; xlCol < dtTemp.Columns.Count; xlCol++)
                {
                    //自動調整欄寬(不好用)
                    //ws.AutoSizeColumn(xlCol);

                    if (xlCol == 0)
                    {
                        ws.GetRow(0).CreateCell(xlCol + 1).SetCellValue("學校名稱");                                              
                    }
                    else
                    {
                        ws.GetRow(0).CreateCell(xlCol + 1).SetCellValue(dtTemp.Columns[xlCol].ColumnName);                        
                        
                    }

                    ws.GetRow(0).GetCell(xlCol + 1).CellStyle = hsBold_CellStyle;
                    ws.SetColumnWidth(xlCol + 1, 256 * 33);
                }     

                //第二列開始[填入資料]            
                for (int xlRow = 0; xlRow < dtTemp.Rows.Count; xlRow++)
                {
                    ws.CreateRow(xlRow + 1);
                    for (int xlCol = 0; xlCol < dtTemp.Columns.Count; xlCol++)
                    {
                        ws.GetRow(xlRow + 1).CreateCell(xlCol + 1).SetCellValue(dtTemp.Rows[xlRow][xlCol].ToString());
                        ws.GetRow(xlRow + 1).GetCell(xlCol + 1).CellStyle = hsBorder_CellStyle;
                    }
                }


                //=========================================================================
                //增加統計說明
                //統計說明列 = 第一列欄位 + 全部資料列 + 空白列 
                iStats_Row = dtTemp.Rows.Count + 2;
                //ws.Cells[iStats_Row + 0, 2] = "統計說明：";
                //ws.Rows[iStats_Row].Font.Bold = true;         //粗體

                //欄位固定
                //sStart_Col = fun_Get_Eng_Col(2);                       //開始欄位                
                //sEnd_Col = fun_Get_Eng_Col(dtTemp.Columns.Count + 1);  //結束欄位  
                

                string[] arStats_Items = new string[] { "統計說明："
                                                      , "1.專任教師人數增減比率係指學校某ㄧ學年度專任教師人數與次ㄧ學年度專任教師人數之差數占某ㄧ學年度專任教師人數比率(例：學校103學年度專任教師數增減比率即為104學年度專任教師人數與103學年度專任教師人數之差數，占103學年度專任教師人數比率)。"
                                                      , "2.專任教師人數資料由【教育部統計處】提供，以每年10月15日為統計基準日。"
                                                      , "3.國立屏東大學於103年8月1日由原國立屏東教育大學及國立屏東商業技術學院合併成立，該校102學年度專任教師人數由原國立屏東教育大學及國立屏東商業技術學院等2校之相加數為計算基準。"
                                                      , "4.康寧大學於104年8月1日與康寧醫護管理暨專科學校合併，該校102學年度及103學年度專任教師人數為原康寧大學與康寧醫護管理暨專科學校等2校之相加數為計算基準。"
                                                      , "5.中信金融管理學院於104年6月16日由原興國管理學院改名成立，尚無102學年度及103學年度學校專任教師人數資料。"
                                                      , "6.法鼓文理學院於103年8月1日由原法鼓佛教學院與法鼓人文社會學院合併更名成立，尚無102學年度學校專任教師人數資料。"};


                for (int i = 0; i < arStats_Items.Length; i++)
                {
                    //列是變動值
                    iStart_Row = iStats_Row + i;        //開始列
                    //iEnd_Row = iStats_Row + i;          //結束列

                    ////設定欄位範圍
                    //sRange_Value = sStart_Col + sStart_Row + ":" + sEnd_Col + sEnd_Row;

                    ////取得範圍
                    //xlRange = xlWorkSheet.get_Range(sRange_Value);

                    ////合併欄位
                    //xlRange.Merge(true);

                    //xlRange.Borders.LineStyle = 1;
                    //xlRange.Borders.get_Item(Excel.XlBordersIndex.xlEdgeTop).LineStyle = Excel.XlLineStyle.xlContinuous;
                    //xlRange.Borders.get_Item(Excel.XlBordersIndex.xlEdgeBottom).LineStyle = Excel.XlLineStyle.xlContinuous;
                    //xlRange.Borders.get_Item(Excel.XlBordersIndex.xlEdgeLeft).LineStyle = Excel.XlLineStyle.xlContinuous;
                    //xlRange.Borders.get_Item(Excel.XlBordersIndex.xlEdgeRight).LineStyle = Excel.XlLineStyle.xlContinuous;

                    //統計說明項目
                    ws.CreateRow(iStart_Row).CreateCell(1).SetCellValue(arStats_Items[i]);
                   
                }

                sFile_Path = sDest_Path + sFile_Name;
                FileStream file = new FileStream(sFile_Path, FileMode.Create);//產生檔案
                wb.Write(file);
                file.Close();

            }
            catch (Exception e)
            {
                strErrorMsg = e.Message.ToString();

                throw new Exception(strErrorMsg);
            }            

            return true;
        }

        //MS Excel在Client執行沒問題. 但更新至Server就會出現COM錯誤
        //public bool fun_Excel_for_MS(SelectModel model, string sScr_Path, string sDest_Path
        //                               , string sFile_Name, string sSheet_Name, string sRpt_Name)
        //{

        //    //Excel元件
        //    Excel.Application xlApp = null;
        //    Excel.Workbook xlWorkBook = null;
        //    Excel.Worksheet xlWorkSheet = null;
        //    Excel.Range xlRange = null;

        //    string sFile_Path;
        //    string sStart_Col = "", sEnd_Col = "", sStart_Row = "", sEnd_Row = "", sRange_Value = "";
        //    int iStats_Row = 0;     //統計說明列位置

        //    try
        //    {
        //        //產生Excel應用程式
        //        xlApp = new Excel.Application();

        //        //產生一個工作簿
        //        xlWorkBook = xlApp.Workbooks.Add(Excel.XlWBATemplate.xlWBATWorksheet);

        //        //產生一個工作表
        //        xlWorkSheet = (Excel.Worksheet)xlWorkBook.Worksheets[1];

        //        //不顯示提示訊息
        //        xlApp.DisplayAlerts = false;

        //        //不顯示Excel
        //        xlApp.Visible = false;

        //        //設定SheetName
        //        xlWorkSheet.Name = sSheet_Name;

        //        xlWorkSheet.Cells.NumberFormat = "@";

        //        DataTable dtTemp = model.FilterDataTable;

        //        //第一列開始[填入欄位] 
        //        for (int xlCol = 0; xlCol < dtTemp.Columns.Count; xlCol++)
        //        {
        //            if (xlCol == 0)
        //            {
        //                xlWorkSheet.Cells[1, 2] = "學校名稱";
        //            }
        //            else
        //            {
        //                xlWorkSheet.Cells[1, xlCol + 2] = dtTemp.Columns[xlCol].ColumnName;
        //            }
        //        }

        //        //第二列開始[填入資料]            
        //        for (int xlRow = 0; xlRow < dtTemp.Rows.Count; xlRow++)
        //        {
        //            for (int xlCol = 0; xlCol < dtTemp.Columns.Count; xlCol++)
        //            {
        //                xlWorkSheet.Cells[xlRow + 2, xlCol + 2] = dtTemp.Rows[xlRow].ItemArray[xlCol].ToString();
        //            }
        //        }

        //        //取得有資料的儲存格範圍
        //        xlRange = xlWorkSheet.UsedRange;
        //        xlRange.Borders.LineStyle = 1;
        //        xlRange.Borders.get_Item(Excel.XlBordersIndex.xlEdgeTop).LineStyle = Excel.XlLineStyle.xlContinuous;
        //        xlRange.Borders.get_Item(Excel.XlBordersIndex.xlEdgeBottom).LineStyle = Excel.XlLineStyle.xlContinuous;
        //        xlRange.Borders.get_Item(Excel.XlBordersIndex.xlEdgeLeft).LineStyle = Excel.XlLineStyle.xlContinuous;
        //        xlRange.Borders.get_Item(Excel.XlBordersIndex.xlEdgeRight).LineStyle = Excel.XlLineStyle.xlContinuous;

        //        //自動欄寬設定
        //        xlRange.EntireColumn.AutoFit();

        //        //第一列粗體字
        //        //xlRange = xlWorkSheet.get_Range("A1:Z1");
        //        xlWorkSheet.Rows[1].Font.Bold = true;
        //        xlWorkSheet.Rows[1].HorizontalAlignment = Excel.XlVAlign.xlVAlignCenter;

        //        //設定B欄寬
        //        xlWorkSheet.Columns[2].ColumnWidth = 23.33;
        //        //xlRange = xlWorkSheet.get_Range("B1");
        //        //xlRange.ColumnWidth = 23.33;

        //        //=========================================================================
        //        //增加統計說明
        //        //統計說明列 = 全部資料列 + (第一列欄位 + 空白列 + 1 = 3)
        //        iStats_Row = dtTemp.Rows.Count + 3;
        //        xlWorkSheet.Cells[iStats_Row + 0, 2] = "統計說明：";
        //        xlWorkSheet.Rows[iStats_Row].Font.Bold = true;         //粗體

        //        //欄位固定
        //        sStart_Col = fun_Get_Eng_Col(2);                       //開始欄位                
        //        sEnd_Col = fun_Get_Eng_Col(dtTemp.Columns.Count + 1);  //結束欄位      

        //        string[] arStats_Items = new string[] { ""
        //                                              , "1.專任教師人數增減比率係指學校某ㄧ學年度專任教師人數與次ㄧ學年度專任教師人數之差數占某ㄧ學年度專任教師人數比率(例：學校103學年度專任教師數增減比率即為104學年度專任教師人數與103學年度專任教師人數之差數，占103學年度專任教師人數比率)。"
        //                                              , "2.專任教師人數資料由【教育部統計處】提供，以每年10月15日為統計基準日。"
        //                                              , "3.國立屏東大學於103年8月1日由原國立屏東教育大學及國立屏東商業技術學院合併成立，該校102學年度專任教師人數由原國立屏東教育大學及國立屏東商業技術學院等2校之相加數為計算基準。"
        //                                              , "4.康寧大學於104年8月1日與康寧醫護管理暨專科學校合併，該校102學年度及103學年度專任教師人數為原康寧大學與康寧醫護管理暨專科學校等2校之相加數為計算基準。"
        //                                              , "5.中信金融管理學院於104年6月16日由原興國管理學院改名成立，尚無102學年度及103學年度學校專任教師人數資料。"
        //                                              , "6.法鼓文理學院於103年8月1日由原法鼓佛教學院與法鼓人文社會學院合併更名成立，尚無102學年度學校專任教師人數資料。"};

        //        for (int i = 1; i <= 6; i++)
        //        {
        //            //列是變動值
        //            sStart_Row = (iStats_Row + i).ToString();        //開始列
        //            sEnd_Row = (iStats_Row + i).ToString();          //結束列

        //            //設定欄位範圍
        //            sRange_Value = sStart_Col + sStart_Row + ":" + sEnd_Col + sEnd_Row;

        //            //取得範圍
        //            xlRange = xlWorkSheet.get_Range(sRange_Value);

        //            //合併欄位
        //            xlRange.Merge(true);

        //            xlRange.Borders.LineStyle = 1;
        //            xlRange.Borders.get_Item(Excel.XlBordersIndex.xlEdgeTop).LineStyle = Excel.XlLineStyle.xlContinuous;
        //            xlRange.Borders.get_Item(Excel.XlBordersIndex.xlEdgeBottom).LineStyle = Excel.XlLineStyle.xlContinuous;
        //            xlRange.Borders.get_Item(Excel.XlBordersIndex.xlEdgeLeft).LineStyle = Excel.XlLineStyle.xlContinuous;
        //            xlRange.Borders.get_Item(Excel.XlBordersIndex.xlEdgeRight).LineStyle = Excel.XlLineStyle.xlContinuous;

        //            //統計說明項目
        //            xlWorkSheet.Cells[iStats_Row + i, 2] = arStats_Items[i];
        //        }

        //        //選取A1儲存格,定格在A1
        //        xlRange = xlWorkSheet.get_Range("A1");
        //        xlRange.Select();

        //        //儲存目錄加日期,避免同時匯出相同檔案
        //        //sFile_Path = sDest_Path + DateTime.Now.ToString("yyyyMMddHHmmss") + "\\" + sFile_Name;

        //        sFile_Path = sDest_Path + sFile_Name;
        //        xlWorkBook.SaveAs(sFile_Path);

        //    }
        //    catch (Exception e)
        //    {
        //        strErrorMsg = e.Message.ToString();

        //        throw new Exception(strErrorMsg);
        //    }
        //    finally
        //    {
        //        //關閉Excel
        //        fun_Excel_Close(ref xlWorkSheet, ref xlWorkBook, ref xlApp);

        //        //回收Excel資源
        //        GC.Collect();

        //    }

        //    return true;
        //}

        //將[數字]轉成[字母]

        private string fun_Get_Eng_Col(int Col_Number)
        {


            string sResult = "";

            try
            {
                sResult = arEng_Col_Value[Col_Number];
            }
            catch (Exception e)
            {
                strErrorMsg = e.Message.ToString();

                throw new Exception(strErrorMsg);
            }

            return sResult;
        }

        //關閉Excel
        private void fun_Excel_Close(ref Excel.Worksheet xlWorkSheet, ref Excel.Workbook xlWorkBook
                                          , ref Excel.Application xlApp)
        {

            //注意: Excel是Unmanaged程式，要妥善結束才能乾淨不留痕跡
            //否則，很容易留下一堆excel.exe在記憶體中
            //所有用過的COM+物件都要使用Marshal.FinalReleaseComObject清掉
            //COM+物件的Reference Counter，以利結束物件回收記憶體

            //以下寫法,即使執行Excel時,發生例外,也能正常關閉Excel
            if (xlWorkSheet != null)
            {
                Marshal.FinalReleaseComObject(xlWorkSheet);
            }

            if (xlWorkBook != null)
            {
                xlWorkBook.Close(false); //忽略尚未存檔內容，避免跳出提示卡住
                Marshal.FinalReleaseComObject(xlWorkBook);
            }

            if (xlApp != null)
            {
                xlApp.Workbooks.Close();
                xlApp.Quit();

                Marshal.FinalReleaseComObject(xlApp);
            }

        }

        #endregion

        #region "=============== 產生Excel for NPOI ==========================="

        //NPOI 
        //優點:產生Excel速度快
        //缺點:xlsx只支援30萬筆資料,超過會記憶體不足

        //產生Excel for NPOI
        public bool fun_Excel_for_NPOI(SelectModel model, string sScr_Path, string sDest_Path
                                       , string sFile_Name, string sSheet_Name, string sRpt_Name)
        {

            //NPOI 元件
            MemoryStream Ms = new MemoryStream();
            XSSFWorkbook Src_WorkBook;                  //WorkBook   

            //NPOI.XSSF.UserModel.XSSFSheet Src_Sheet;  //來源Sheet
            //NPOI.SS.UserModel.ISheet Tgt_Sheet;       //目標Sheet

            XSSFSheet Src_Sheet;     //來源Sheet
            XSSFSheet Tgt_Sheet;     //目標Sheet

            int iTRow = 0;                          //目標Excel的列
            int iStart_Row = 0, iEnd_Row = 0;
            //int iTCell = 0;                       //目標Excel的欄
            int iT_Cur_Row_Count = 0;               //目標Excel目前筆數    
            int MaxSheetRow = 65000;                //一個表單,最大65000筆
            string sReport_Name = "";
            //int SheetCount = 0;

            try
            {

                //開啓[來源Sample file]
                using (FileStream fs_Open_Excel = new FileStream(sScr_Path, FileMode.Open, FileAccess.ReadWrite))
                {
                    //建立WorkBook (HSSF 只支援Excel 2003, XSSF 有支援Excel 2007)
                    Src_WorkBook = new XSSFWorkbook(fs_Open_Excel);
                }

                //Source Sheet, 取得Sheet
                Src_Sheet = (XSSFSheet)Src_WorkBook.GetSheetAt(0);

                //Target Sheet, 建立新Sheet
                Tgt_Sheet = (XSSFSheet)Src_WorkBook.CreateSheet(sSheet_Name);

                //CreateCellStyle()和CreateFont(), 只能給一個顏色設定值, 多個設定值, 會以最後的格式為準
                XSSFCellStyle hsGreen_CellStyle = (XSSFCellStyle)Src_WorkBook.CreateCellStyle();
                XSSFCellStyle hsBlue_CellStyle = (XSSFCellStyle)Src_WorkBook.CreateCellStyle();
                XSSFCellStyle hsYellow_CellStyle = (XSSFCellStyle)Src_WorkBook.CreateCellStyle();
                XSSFCellStyle hsOrange_CellStyle = (XSSFCellStyle)Src_WorkBook.CreateCellStyle();
                XSSFCellStyle hsRed_CellStyle = (XSSFCellStyle)Src_WorkBook.CreateCellStyle();

                //一個字型, 只能設定一個顏色
                //(綠色)
                XSSFFont hsGreen_Font = (XSSFFont)Src_WorkBook.CreateFont();
                hsGreen_Font.FontHeightInPoints = 12;
                hsGreen_Font.FontName = "新細明體";
                hsGreen_Font.Color = NPOI.HSSF.Util.HSSFColor.Green.Index;  //綠色
                hsGreen_CellStyle.BorderTop = BorderStyle.Thin;
                hsGreen_CellStyle.BorderLeft = BorderStyle.Thin;
                hsGreen_CellStyle.BorderRight = BorderStyle.Thin;
                hsGreen_CellStyle.BorderBottom = BorderStyle.Thin;
                hsGreen_CellStyle.SetFont(hsGreen_Font);

                //(藍色)
                XSSFFont hsBlue_Font = (XSSFFont)Src_WorkBook.CreateFont();
                hsBlue_Font.FontHeightInPoints = 12;
                hsBlue_Font.FontName = "新細明體";
                hsBlue_Font.Color = NPOI.HSSF.Util.HSSFColor.Blue.Index;   //藍色
                hsBlue_CellStyle.BorderTop = BorderStyle.Thin;
                hsBlue_CellStyle.BorderLeft = BorderStyle.Thin;
                hsBlue_CellStyle.BorderRight = BorderStyle.Thin;
                hsBlue_CellStyle.BorderBottom = BorderStyle.Thin;
                hsBlue_CellStyle.SetFont(hsBlue_Font);

                //(黃色)
                XSSFFont hsYellow_Font = (XSSFFont)Src_WorkBook.CreateFont();
                hsYellow_Font.FontHeightInPoints = 12;
                hsYellow_Font.FontName = "新細明體";
                hsYellow_Font.Color = NPOI.HSSF.Util.HSSFColor.Yellow.Index; //黃色
                hsYellow_CellStyle.BorderTop = BorderStyle.Thin;
                hsYellow_CellStyle.BorderLeft = BorderStyle.Thin;
                hsYellow_CellStyle.BorderRight = BorderStyle.Thin;
                hsYellow_CellStyle.BorderBottom = BorderStyle.Thin;
                hsYellow_CellStyle.SetFont(hsYellow_Font);

                //(橙色)
                XSSFFont hsOrange_Font = (XSSFFont)Src_WorkBook.CreateFont();
                hsOrange_Font.FontHeightInPoints = 12;
                hsOrange_Font.FontName = "新細明體";
                hsOrange_Font.Color = NPOI.HSSF.Util.HSSFColor.Orange.Index;  //橙色
                hsOrange_CellStyle.BorderTop = BorderStyle.Thin;
                hsOrange_CellStyle.BorderLeft = BorderStyle.Thin;
                hsOrange_CellStyle.BorderRight = BorderStyle.Thin;
                hsOrange_CellStyle.BorderBottom = BorderStyle.Thin;
                hsOrange_CellStyle.SetFont(hsOrange_Font);

                //(紅色)
                XSSFFont hsRed_Font = (XSSFFont)Src_WorkBook.CreateFont();
                hsRed_Font.FontHeightInPoints = 12;
                hsRed_Font.FontName = "新細明體";
                hsRed_Font.Color = NPOI.HSSF.Util.HSSFColor.Red.Index;      //紅色
                hsRed_CellStyle.BorderTop = BorderStyle.Thin;
                hsRed_CellStyle.BorderLeft = BorderStyle.Thin;
                hsRed_CellStyle.BorderRight = BorderStyle.Thin;
                hsRed_CellStyle.BorderBottom = BorderStyle.Thin;
                hsRed_CellStyle.SetFont(hsRed_Font);

                //==============================================================================
                //dicParam用途:儲存Excel Template, 最上排, 含有%%變數值, 例如%%Rpt_Name, MaleTotal..etc.

                //宣告dicParam, 用來儲存SelectModel參數
                Dictionary<string, string> dicParam = new Dictionary<string, string>();

                //dicParam< key, Value>
                dicParam.Add("RPT_NAME".ToUpper(), model.Form.TableChgName);

                sReport_Name = model.Form.TableEngName;

                if (sReport_Name == "Student_01" || sReport_Name == "Student_02"
                 || sReport_Name == "Student_03" || sReport_Name == "Student_04")
                {
                    dicParam.Add("MaleTotal".ToUpper(), model.Form.TotalResult["Male"]);
                    dicParam.Add("FemaleTotal".ToUpper(), model.Form.TotalResult["Female"]);
                    dicParam.Add("Total".ToUpper(), model.Form.TotalResult["Total"]);
                }
                else if (sReport_Name == "Student_05")
                {
                    dicParam.Add("Overseas_Male_T".ToUpper(), model.Form.TotalResult["Overseas_Male"]);
                    dicParam.Add("Overseas_Female_T".ToUpper(), model.Form.TotalResult["Overseas_Female"]);
                    dicParam.Add("Overseas_Total_Count_T".ToUpper(), model.Form.TotalResult["Overseas_Total_Count"]);
                    dicParam.Add("HK_Male_T".ToUpper(), model.Form.TotalResult["HK_Male"]);
                    dicParam.Add("HK_Female_T".ToUpper(), model.Form.TotalResult["HK_Female"]);
                    dicParam.Add("HK_Total_Count_T".ToUpper(), model.Form.TotalResult["HK_Total_Count"]);

                }
                else if (sReport_Name == "Student_06")
                {
                    dicParam.Add("China_Male_T".ToUpper(), model.Form.TotalResult["China_Male"]);
                    dicParam.Add("China_Female_T".ToUpper(), model.Form.TotalResult["China_Female"]);
                    dicParam.Add("China_Total_Count_T".ToUpper(), model.Form.TotalResult["China_Total_Count"]);
                }
                else if (sReport_Name == "Student_08" || sReport_Name == "Student_09"
                      || sReport_Name == "Student_10" || sReport_Name == "Student_11")
                {
                    dicParam.Add("Total_Count".ToUpper(), model.Form.TotalResult["Total_Count"]);
                }


                //===========================================================================
                //R_START
                //找Sample File的R_START在第幾列
                if (fun_Find_Key_Word("R_START", ref Src_Sheet, ref iStart_Row, ref iEnd_Row) == false)
                {
                    throw new Exception("R_START 關鍵字未找到!!");
                }

                fun_Gen_Target_Excel(sRpt_Name, dicParam, iStart_Row, iEnd_Row
                                   , ref iTRow, ref Src_Sheet, ref Tgt_Sheet
                                   , ref hsGreen_CellStyle
                                   , ref hsBlue_CellStyle
                                   , ref hsYellow_CellStyle
                                   , ref hsOrange_CellStyle
                                   , ref hsRed_CellStyle
                                   );


                //===============================================================================
                //將[R_Start位置 + 1] 指給iStart_Row
                iStart_Row = iEnd_Row + 1;

                //找Sample File的 R_BODY 在第幾列 
                if (fun_Find_Key_Word("R_BODY", ref Src_Sheet, ref iStart_Row, ref iEnd_Row) == false)
                {
                    throw new Exception("R_BODY 關鍵字未找到!!");
                }


                //R_BODY
                foreach (DataRow Row in model.FilterDataTable.Rows)
                {
                    //清空dicParam
                    dicParam.Clear();

                    //筆數不可以超過65000筆
                    if (iT_Cur_Row_Count > MaxSheetRow - 1)
                    {
                        break;
                    }

                    //取得每一欄位名稱和值, 儲存至dicParam[Name,Value]
                    foreach (DataColumn Columns in model.FilterDataTable.Columns)
                    {
                        //Columns.Caption:%%欄位名稱
                        //dicParam[Name,Value]
                        dicParam.Add(Columns.Caption.ToUpper(), Row[Columns.Caption].ToString());
                    }


                    fun_Gen_Target_Excel(sRpt_Name, dicParam, iStart_Row, iEnd_Row
                                    , ref iTRow, ref Src_Sheet, ref Tgt_Sheet
                                    , ref hsGreen_CellStyle
                                    , ref hsBlue_CellStyle
                                    , ref hsYellow_CellStyle
                                    , ref hsOrange_CellStyle
                                    , ref hsRed_CellStyle
                                    );

                    iT_Cur_Row_Count++;
                }

                //===============================================================================
                //R_END
                if (fun_Find_Key_Word("R_END", ref Src_Sheet, ref iStart_Row, ref iEnd_Row) == false)
                {
                    throw new Exception("R_END 關鍵字未找到!!");
                }

                fun_Gen_Target_Excel(sRpt_Name, dicParam, iStart_Row, iEnd_Row
                                    , ref iTRow, ref Src_Sheet, ref Tgt_Sheet
                                    , ref hsGreen_CellStyle
                                    , ref hsBlue_CellStyle
                                    , ref hsYellow_CellStyle
                                    , ref hsOrange_CellStyle
                                    , ref hsRed_CellStyle
                                    );

                //Source Sheet(0)釋放
                Src_WorkBook.RemoveSheetAt(0);

                FileStream fsDest_File = new FileStream(sDest_Path + sFile_Name, FileMode.Create);
                Src_WorkBook.Write(Ms);
                Src_WorkBook.Write(fsDest_File);

                fsDest_File.Close();

                Src_WorkBook = null;
                fsDest_File = null;
            }
            catch (Exception e)
            {
                strErrorMsg = e.Message.ToString();

                throw new Exception(strErrorMsg);
            }

            return true;
        }


        //判斷R_START, R_BODY, R_END 起企列
        private bool fun_Find_Key_Word(string strKeyWord
                                           , ref XSSFSheet Src_Sheet
                                           , ref int iStart_Row, ref int iEnd_Row)
        {

            //int iStart_Row = 0, iEnd_Row = 0;
            bool blFound_Key_Word = false;

            try
            {
                strKeyWord = strKeyWord.ToUpper();

                //Src_Sheet.LastRowNum取得全部筆數
                for (int i = 0; i <= Src_Sheet.LastRowNum; i++)
                {
                    //讀取每一筆的第0欄, 尋找R_START, R_BODY, R_END
                    if (Src_Sheet.GetRow(i).GetCell(0) != null &&
                        Src_Sheet.GetRow(i).GetCell(0).ToString().ToUpper() == strKeyWord)
                    {
                        // 取得開始和結束row
                        if (strKeyWord == "R_START")
                        {
                            iStart_Row = 0;
                            iEnd_Row = i;     //取得R_START所在筆數

                            blFound_Key_Word = true;
                            break;
                        }
                        else if (strKeyWord == "R_BODY")
                        {
                            iStart_Row = iStart_Row;
                            iEnd_Row = i;

                            blFound_Key_Word = true;
                            break;
                        }
                        else if (strKeyWord == "R_END")
                        {
                            iStart_Row = i;
                            iEnd_Row = Src_Sheet.LastRowNum;

                            blFound_Key_Word = true;
                            break;
                        }

                        //return true;
                    }
                }

                //throw new Exception("Test");

                //找到關鍵字, 則開始複製格式和資料
                //if (blFound_Key_Word == true)
                //{
                //    fun_Gen_Target_Excel(dicParam, iStart_Row, iEnd_Row, ref Src_Sheet
                //                         , ref Tgt_Sheet, ref  iTRow);
                //}
            }
            catch (Exception e)
            {
                throw new Exception(e.Message.ToString());
            }

            //回傳結果
            return blFound_Key_Word;
        }

        //[Source Sheet]複製到[Target Sheet]
        private void fun_Gen_Target_Excel(string sRpt_Name
                                             , Dictionary<string, string> dicParam
                                             , int iStart_Row, int iEnd_Row, ref int iTRow
                                             , ref XSSFSheet Src_Sheet
                                             , ref XSSFSheet Tgt_Sheet
                                             , ref XSSFCellStyle hsGreen_CellStyle
                                             , ref XSSFCellStyle hsBlue_CellStyle
                                             , ref XSSFCellStyle hsYellow_CellStyle
                                             , ref XSSFCellStyle hsOrange_CellStyle
                                             , ref XSSFCellStyle hsRed_CellStyle
                                             )
        {
            try
            {
                //記錄合併欄位
                Dictionary<string, CellRangeAddress> dicSourceMerge = new Dictionary<string, CellRangeAddress>();

                XSSFCell hsSrcCell;


                string strCellValue = "", strCellKey = "", sColor = "";
                int iNumber = 0, iTCell = 0;

                //=========================================================
                //取得Source Sheet所有的合併欄位
                for (int i = 0; i < Src_Sheet.NumMergedRegions; i++)
                {
                    CellRangeAddress cra = Src_Sheet.GetMergedRegion(i);

                    // [ Key = (開始列, 開始欄), Value = (合併範圍)]
                    dicSourceMerge.Add(cra.FirstRow.ToString() + "," + cra.FirstColumn.ToString(), cra);
                }

                //=========================================================
                //iStart_Row:記錄R_START, R_BODY, R_END 開始位置
                //iEnd_Row  :記錄R_START, R_BODY, R_END 結束位置
                for (int iSrcRow = iStart_Row; iSrcRow <= iEnd_Row; iSrcRow++)
                {
                    //取得Source Sheet的每一列, 如果是null列,則建立新列
                    if (Src_Sheet.GetRow(iSrcRow) == null)
                    {
                        //Source Sheet,建立一列
                        Src_Sheet.CreateRow(iSrcRow);
                    }

                    //如果Target 
                    if (Tgt_Sheet.GetRow(iTRow) == null)
                    {
                        //Target Sheet,建立一列
                        Tgt_Sheet.CreateRow(iTRow);
                    }

                    //歸0
                    iTCell = 0;

                    //Cell = Column
                    //Src_Sheet.GetRow(iScrRow).LastCellNum 取得當列的所有欄位數
                    for (int iSrcCol = 0; iSrcCol < Src_Sheet.GetRow(iSrcRow).LastCellNum; iSrcCol++)
                    {
                        //取得[來源Excel儲存格的值]
                        hsSrcCell = Src_Sheet.GetRow(iSrcRow).GetCell(iSrcCol) as XSSFCell;

                        //==============================================
                        //把R_Start, R_Body, R_End和%%參數, 使用後清空
                        if (iSrcCol == 0)
                        {
                            //第0欄cell,一律清空
                            //因為主要儲存R_Start, R_Body, R_End
                            strCellValue = "";
                        }
                        else
                        {
                            if (hsSrcCell == null)
                            {
                                //如果cell是null,則 CreateCell(j)                           
                                strCellValue = "";
                            }
                            else
                            {
                                //如果cell有值,則取得值 GetCell(j)                   
                                strCellValue = hsSrcCell.ToString();

                                //判斷[來源Excel的儲存格]是否有[%%參數]
                                if (strCellValue.Length > 2 && strCellValue.IndexOf("%%") != -1)
                                {
                                    //取得[%%後面的名稱], eg:%%University_ID
                                    strCellKey = strCellValue.Substring(2, strCellValue.Length - 2).ToUpper();

                                    //在dicParam找strCellKey(Year)
                                    if (dicParam.ContainsKey(strCellKey) == true)
                                    {
                                        //取得dicParam的值
                                        strCellValue = dicParam[strCellKey];
                                    }
                                }
                            }

                        }

                        //================================================
                        // Source Sheet 合併欄位格式,複製到 Target Sheet
                        if (dicSourceMerge.ContainsKey(iSrcRow.ToString() + "," + iSrcCol.ToString()))
                        {
                            //取得合併的範圍
                            CellRangeAddress cra = dicSourceMerge[iSrcRow.ToString() + "," + iSrcCol.ToString()];

                            //(開始列, 結束列, 開始欄, 結束欄)
                            CellRangeAddress rgn = new CellRangeAddress(iTRow, iTRow + (cra.LastRow - cra.FirstRow)
                                                                       , cra.FirstColumn, cra.LastColumn);

                            //執行合併欄位
                            Tgt_Sheet.AddMergedRegion(rgn);
                        }

                        //====================================================

                        if (int.TryParse(strCellValue, out iNumber)
                              && strCellKey.ToUpper() != "University_ID".ToUpper()
                              && strCellKey.ToUpper() != "Edu_Type_ID".ToUpper())
                        {
                            //數字
                            //Tgt_Sheet 建立[新列,新欄],設定[新值]
                            Tgt_Sheet.GetRow(iTRow).CreateCell(iTCell).SetCellValue(iNumber);

                            //數字靠右 (程式後面有複製CellStyle, 所以此Cell效果會被蓋掉)
                            Tgt_Sheet.GetRow(iTRow).GetCell(iTCell).CellStyle.Alignment = HorizontalAlignment.Right;

                            ////數字靠右
                            //cell.CellStyle.Alignment = HorizontalAlignment.Right;
                        }
                        else
                        {
                            if (sRpt_Name.ToUpper() == "Finance_02_2_1".ToUpper() &&
                                  (strCellValue.ToUpper() == "Green".ToUpper()
                                || strCellValue.ToUpper() == "Blue".ToUpper()
                                || strCellValue.ToUpper() == "Yellow".ToUpper()
                                || strCellValue.ToUpper() == "Orange".ToUpper()
                                || strCellValue.ToUpper() == "Red".ToUpper()))
                            {

                                //取得英文顏色名稱
                                sColor = strCellValue;

                                //將儲存格預設值
                                strCellValue = "●";

                                //建立Cell,設定值
                                Tgt_Sheet.GetRow(iTRow).CreateCell(iTCell).SetCellValue(strCellValue);


                                //設定顏色
                                if (sColor.ToUpper() == "Green".ToUpper())
                                {
                                    //hsFont.Color = NPOI.XSSF.Util.XSSFColor.Green.Index;

                                    //hsCellStyle.SetFont(hsGreen_Font);

                                    Tgt_Sheet.GetRow(iTRow).GetCell(iTCell).CellStyle = hsGreen_CellStyle;
                                }
                                else if (sColor.ToUpper() == "Blue".ToUpper())
                                {
                                    //hsFont.Color = NPOI.XSSF.Util.XSSFColor.Blue.Index;

                                    //hsCellStyle.SetFont(hsBlue_Font);

                                    Tgt_Sheet.GetRow(iTRow).GetCell(iTCell).CellStyle = hsBlue_CellStyle;
                                }
                                else if (sColor.ToUpper() == "Yellow".ToUpper())
                                {
                                    //hsFont.Color = NPOI.XSSF.Util.XSSFColor.Yellow.Index;

                                    //hsCellStyle.SetFont(hsYellow_Font);

                                    Tgt_Sheet.GetRow(iTRow).GetCell(iTCell).CellStyle = hsYellow_CellStyle;
                                }
                                else if (sColor.ToUpper() == "Orange".ToUpper())
                                {
                                    //hsFont.Color = NPOI.XSSF.Util.XSSFColor.Orange.Index;

                                    //hsCellStyle.SetFont(hsOrange_Font);
                                    Tgt_Sheet.GetRow(iTRow).GetCell(iTCell).CellStyle = hsOrange_CellStyle;
                                }
                                else if (sColor.ToUpper() == "Red".ToUpper())
                                {
                                    //hsFont.Color = NPOI.XSSF.Util.XSSFColor.Red.Index;

                                    //hsCellStyle.SetFont(hsRed_Font);
                                    Tgt_Sheet.GetRow(iTRow).GetCell(iTCell).CellStyle = hsRed_CellStyle;
                                }



                                //複製Source Excel 儲存格格式
                                //Tgt_Sheet.GetRow(iTRow).GetCell(iTCell).CellStyle = hsSrcCell.CellStyle;

                                //不可使用SetFont, 會影響全部字型
                                //Tgt_Sheet.GetRow(iTRow).GetCell(iTCell).CellStyle = hsGreen_CellStyle;

                                Tgt_Sheet.GetRow(iTRow).GetCell(iTCell).CellStyle.Alignment = HorizontalAlignment.Center;
                            }
                            else
                            {
                                //字串
                                Tgt_Sheet.GetRow(iTRow).CreateCell(iTCell).SetCellValue(strCellValue);                       

                            }

                        }


                        //Tgt_Sheet.set
                        // 將source cell style給target cell
                        if (hsSrcCell != null && strCellValue != "●")
                        {
                            //CellStyle:包含框線、文字靠左或右、粗體、文字顏色
                            Tgt_Sheet.GetRow(iTRow).GetCell(iTCell).CellStyle = hsSrcCell.CellStyle;
                        }

                        //在第0列時,設定目標Sheet的每一個欄位欄度
                        if (iTRow == 0)
                        {
                            if (iTCell == 0)
                            {
                                //第0欄,寬度較窄
                                //欄寬長度寫死, 格式比較好看
                                Tgt_Sheet.SetColumnWidth(iTCell, 256 * 1);
                            }
                            else
                            {
                                //欄寬長度寫死, 格式比較好看
                                Tgt_Sheet.SetColumnWidth(iTCell, 256 * 15);
                            }

                            //Tgt_Sheet 欄寬 = Src_Sheet, SetColumnWidth[欄位, 欄寬]
                            //Tgt_Sheet.SetColumnWidth(iTCell, Src_Sheet.GetColumnWidth(iTCell)); 
                        }

                        iTCell++;
                    }

                    //Tgt_Sheet 行高 = Src_Sheet
                    Tgt_Sheet.GetRow(iTRow).Height = Src_Sheet.GetRow(iSrcRow).Height;

                    iTRow++;
                }
            }
            catch (Exception e)
            {
                throw new Exception(e.Message.ToString());
            }
        }

        #endregion             




    }
}