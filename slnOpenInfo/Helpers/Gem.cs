using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using GemBox.Spreadsheet;
using NPOI.XSSF.UserModel;
using System.Drawing;

using OpenData.Helpers;

using NPOI.SS.Util;
using NPOI.SS.UserModel;   //NPOI 1.2.4 版後, 才新增的

namespace OpenData.Helpers
{
    public class Gem
    {
        //產生Excel for NPOI new 直匯檔
        public bool fun_Excel_for_GemBox(string sScr_Path, string sDest_Path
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
      

    }
}