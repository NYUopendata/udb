using NPOI.XSSF.UserModel;
using NPOI.SS.UserModel;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using HEIP.Web.Api;
using IP_Web.DataAccess.IP;

namespace ImportExcel
{
    public partial class FrmRptStudent21Det : BaseForm, ImportAction
    {
        public string strYear = string.Empty;
        public string strSemester = string.Empty;
        public string strStatus = string.Empty;
        public string UniName = string.Empty;
        public string TempUniName = string.Empty;
        public Dictionary<string, string> DynamicArgList;
        private XSSFWorkbook workbook;
        private ISheet ISheet;

        public FrmRptStudent21Det()
        {
            InitializeComponent();
        }

        public FrmRptStudent21Det(string strGet)
        {
            InitializeComponent();
            this.strAuto = strGet;
        }

        private void FrmRptStudent21Det_Load(object sender, EventArgs e)
        {
            if (strAuto != "Y") return;
            try
            {
                ProcessSummary();
            }
            catch (Exception ex)
            {
            }
        }

        public bool ProcessSummary()
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.InitialDirectory = "c:\\";
            openFileDialog.Filter = "txt files (*.txt)|*.txt|All files (*.*)|*.*";
            openFileDialog.FilterIndex = 2;
            openFileDialog.RestoreDirectory = true;
            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                if (!File.Exists(openFileDialog.FileName))
                {
                    return false;
                }
                FileStream fs = File.OpenRead(openFileDialog.FileName);
                workbook = new XSSFWorkbook(fs);
                for (int i = 0; i < 1; i++)
                {
                    ISheet = workbook.GetSheetAt(i);

                    DataTable table = Data();
                    if (ISheet == null)
                        continue;
                    try
                    {
                        StudentImport(ISheet, ref table);
                    }
                    catch (Exception ex)
                    {
                    }
                }

                workbook = null;
                ISheet = null;
            }
            return true;
        }

        public string GetFactor(string obj)
        {
            //1.建立學生學習輔導系統。
            //學生學習輔導系統_網址
            //2.定期就學生選課（包含通識課程、系所學程課程等）機制加以檢討改進。
            //3.建立學生學分預警或畢業資格預審制度。
            //4.提供學生完整充分之修業規定及畢業條件資訊。
            //5.針對延修（畢）生另訂定其他項目之合理收費標準。
            //6.其他（請簡述具體措施，限30字）。

            string Result = string.Empty;

            return Result;
        }

        public void InsertDataRow(string Header, string Cell, string OtherValue, DataRow dr, ref DataTable dt)
        {
            //1.建立學生學習輔導系統。
            //學生學習輔導系統_網址
            //2.定期就學生選課（包含通識課程、系所學程課程等）機制加以檢討改進。
            //3.建立學生學分預警或畢業資格預審制度。
            //4.提供學生完整充分之修業規定及畢業條件資訊。
            //5.針對延修（畢）生另訂定其他項目之合理收費標準。
            //6.其他（請簡述具體措施，限30字）。
            //全校性、整體性具體措施說明
            switch (Header)
            {
                case "1.建立學生學習輔導系統。":
                    dr["CONTROL_ITEM"] = "1";
                    dr["IMPLEMENT"] = Cell == "V" ? "Y" : "N";
                    dr["WEB_ADDRESS"] = OtherValue;
                    break;

                case "學生學習輔導系統_網址":

                    break;

                case "2.定期就學生選課（包含通識課程、系所學程課程等）機制加以檢討改進。":
                    dr["CONTROL_ITEM"] = "2";
                    dr["IMPLEMENT"] = Cell == "V" ? "Y" : "N";
                    dr["WEB_ADDRESS"] = string.Empty;
                    break;

                case "3.建立學生學分預警或畢業資格預審制度。":
                    dr["CONTROL_ITEM"] = "3";
                    dr["IMPLEMENT"] = Cell == "V" ? "Y" : "N";
                    dr["WEB_ADDRESS"] = string.Empty;
                    break;

                case "4.提供學生完整充分之修業規定及畢業條件資訊。":
                    dr["CONTROL_ITEM"] = "4";
                    dr["IMPLEMENT"] = Cell == "V" ? "Y" : "N";
                    dr["WEB_ADDRESS"] = string.Empty;
                    break;

                case "5.針對延修（畢）生另訂定其他項目之合理收費標準。":
                    dr["CONTROL_ITEM"] = "5";
                    dr["IMPLEMENT"] = Cell == "V" ? "Y" : "N";
                    dr["WEB_ADDRESS"] = string.Empty;
                    break;

                case "6.其他（請簡述具體措施，限30字）。":
                    dr["CONTROL_ITEM"] = "6";
                    dr["CONTROL_DESC"] = Cell;
                    dr["WEB_ADDRESS"] = string.Empty;
                    break;

                case "全校性、整體性具體措施說明":
                    dr["CONTROL_ITEM"] = "7";
                    dr["COMMENT"] = Cell;
                    dr["WEB_ADDRESS"] = string.Empty;
                    break;
            }
            DataRow newdr = dt.NewRow();
            newdr.ItemArray = dr.ItemArray;
            dt.Rows.Add(newdr);
        }

        public void TechDataRow(string Item, string OtherValue, DataRow dr, ref DataTable dt)
        {
            //1.建立學校學生學習輔導系統:http:////tmss.npust.edu.tw/
            //2.定期就學生選課(包含通識課程、系所學程課程等)機制加以檢討改進
            //3.建立學生學分預警或畢業資格預審制度
            //4.提供學生完整充分之修業規定及畢業條件資訊
            //5.針對延修(畢)生另訂定其他項目之合理收費標準
            //6.其他:改進措施-落實學生學業成績預警及輔導補救制度實施辦法、教學意見評量及輔

            if (Item.Trim().Replace(";", "").Replace(" ", "").Contains("學生學習輔導系統"))
            {
                dr["CONTROL_ITEM"] = "1";
                dr["IMPLEMENT"] = "Y";
                dr["WEB_ADDRESS"] = OtherValue;
            }
            if (Item.Trim().Replace(";", "").Replace(" ", "").Contains("定期就學生選課"))
            {
                dr["CONTROL_ITEM"] = "2";
                dr["IMPLEMENT"] = "Y";
                dr["WEB_ADDRESS"] = string.Empty;
            }
            if (Item.Trim().Replace(";", "").Replace(" ", "").Contains("畢業資格預審制度"))
            {
                dr["CONTROL_ITEM"] = "3";
                dr["IMPLEMENT"] = "Y";
                dr["WEB_ADDRESS"] = string.Empty;
            }
            if (Item.Trim().Replace(";", "").Replace(" ", "").Contains("畢業條件資訊"))
            {
                dr["CONTROL_ITEM"] = "4";
                dr["IMPLEMENT"] = "Y";
                dr["WEB_ADDRESS"] = string.Empty;
            }
            if (Item.Trim().Replace(";", "").Replace(" ", "").Contains("合理收費標準"))
            {
                dr["CONTROL_ITEM"] = "5";
                dr["IMPLEMENT"] = "Y";
                dr["WEB_ADDRESS"] = string.Empty;
            }
            if (Item.Trim().Replace(";", "").Replace(" ", "").Contains("6.其他"))
            {
                dr["CONTROL_ITEM"] = "6";
                //dr["CONTROL_DESC"] = OtherValue;
                dr["WEB_ADDRESS"] = string.Empty;
            }
            if (Item.Trim().Replace(";", "").Replace(" ", "").Contains("全校性、整體性具體措施說明"))
            {
                dr["CONTROL_ITEM"] = "7";
                dr["COMMENT"] = OtherValue;
                dr["WEB_ADDRESS"] = string.Empty;
            }
            //switch (Item.Trim().Replace(";", "").Replace(" ", ""))
            //{
            //    case "1.建立學校學生學習輔導系統":
            //        dr["CONTROL_ITEM"] = "1";
            //        dr["IMPLEMENT"] = "Y";
            //        dr["WEB_ADDRESS"] = OtherValue;
            //        break;

            //    case "學生學習輔導系統_網址":

            //        break;

            //    case "2.定期就學生選課(包含通識課程、系所學程課程等)機制加以檢討改進":
            //        dr["CONTROL_ITEM"] = "2";
            //        dr["IMPLEMENT"] = "Y";
            //        dr["WEB_ADDRESS"] = string.Empty;
            //        break;

            //    case "3.建立學生學分預警或畢業資格預審制度":
            //        dr["CONTROL_ITEM"] = "3";
            //        dr["IMPLEMENT"] = "Y";
            //        dr["WEB_ADDRESS"] = string.Empty;
            //        break;

            //    case "4.提供學生完整充分之修業規定及畢業條件資訊":
            //        dr["CONTROL_ITEM"] = "4";
            //        dr["IMPLEMENT"] = "Y";
            //        dr["WEB_ADDRESS"] = string.Empty;
            //        break;

            //    case "5.針對延修(畢)生另訂定其他項目之合理收費標準":
            //        dr["CONTROL_ITEM"] = "5";
            //        dr["IMPLEMENT"] = "Y";
            //        dr["WEB_ADDRESS"] = string.Empty;
            //        break;

            //    case "6.其他":
            //        dr["CONTROL_ITEM"] = "6";
            //        dr["CONTROL_DESC"] = OtherValue;
            //        dr["WEB_ADDRESS"] = string.Empty;
            //        break;

            //    case "全校性、整體性具體措施說明":
            //        dr["CONTROL_ITEM"] = "7";
            //        dr["COMMENT"] = OtherValue;
            //        dr["WEB_ADDRESS"] = string.Empty;
            //        break;
            //}
            DataRow newdr = dt.NewRow();
            newdr.ItemArray = dr.ItemArray;
            dt.Rows.Add(newdr);
        }

        public void InserttTechDataRow(string Header, string Cell, string OtherValue, DataRow dr, ref DataTable dt)
        {
            //1.建立學生學習輔導系統。
            //學生學習輔導系統_網址
            //2.定期就學生選課（包含通識課程、系所學程課程等）機制加以檢討改進。
            //3.建立學生學分預警或畢業資格預審制度。
            //4.提供學生完整充分之修業規定及畢業條件資訊。
            //5.針對延修（畢）生另訂定其他項目之合理收費標準。
            //6.其他（請簡述具體措施，限30字）。
            //全校性、整體性具體措施說明
            switch (Header)
            {
                case "降低延修生比率具體措施項目":
                    string[] items = Cell.Split(',');
                    foreach (string item in items)
                    {
                        if (item.Contains(":"))
                        {
                            string[] subitem = item.Split(':');
                            OtherValue = item.Replace(subitem[0] + ":", "");
                            TechDataRow(subitem[0], OtherValue, dr, ref dt);
                        }
                        else
                        {
                            TechDataRow(item, Cell, dr, ref dt);
                        }
                    }
                    break;

                case "降低延修生比率具體措施說明":
                    TechDataRow("全校性、整體性具體措施說明", Cell, dr, ref dt);
                    break;
            }
        }

        public bool StudentImport(ISheet Sheet, ref DataTable dt)
        {
            int startRowCnt = 1;
            //if (!GetFirstRowData(ref ISheet))
            //{
            //    return false;
            //}
            string SheetName = ISheet.SheetName;
            for (int i = startRowCnt; i < ISheet.LastRowNum + 1; i++)
            {
                DataRow dr = dt.NewRow();
                IRow crow = ISheet.GetRow(i);
                IRow headerRow = ISheet.GetRow(0);
                if (crow == null)
                    continue;
                string GroupName = string.Empty;
                string GroupId = string.Empty;
                bool Insert = true;
                for (int j = crow.FirstCellNum; j < crow.LastCellNum; j++)
                {
                    if (crow != null && crow.GetCell(j) != null && crow.GetCell(j).ToString().Trim() != string.Empty)
                    {
                        if (headerRow.GetCell(j).ToString().Trim() == "學年度")
                            dr["YEAR"] = crow.GetCell(j).ToString();
                        if (headerRow.GetCell(j).ToString().Trim() == "學期")
                        {
                            switch (crow.GetCell(j).ToString())
                            {
                                case "上":
                                    dr["SEMESTER"] = 1;
                                    break;
                                case "下":
                                    dr["SEMESTER"] = 2;
                                    break;
                                default:
                                    dr["SEMESTER"] = crow.GetCell(j).ToString();
                                    break;
                            }
                        }
                        if (headerRow.GetCell(j).ToString().Trim() == "學校代碼")
                        {
                            dr["UNIVERSITY_ID"] = crow.GetCell(j).ToString();
                            dr["UNIVERSITY_KEY"] = Public.GetUniversityKey(dr["UNIVERSITY_ID"].ToString());
                        }
                        if (headerRow.GetCell(j).ToString().Trim() == "學校名稱")
                            dr["UNIVERSITY_NAME"] = crow.GetCell(j).ToString();
                        //1.建立學生學習輔導系統。
                        //學生學習輔導系統_網址
                        //2.定期就學生選課（包含通識課程、系所學程課程等）機制加以檢討改進。
                        //3.建立學生學分預警或畢業資格預審制度。
                        //4.提供學生完整充分之修業規定及畢業條件資訊。
                        //5.針對延修（畢）生另訂定其他項目之合理收費標準。
                        //6.其他（請簡述具體措施，限30字）。
                        //全校性、整體性具體措施說明
                        //2.定期就學生選課(包含通識課程、系所學程課程等)機制加以檢討改進; , 3.建立學生學分預警或畢業資格預審制度; , 4.提供學生完整統分之修業規定及畢業條件資訊; , 5.針對延修(畢)生另訂定其他項目之合理收費標準;
                        if (headerRow.GetCell(j).ToString().Trim() == "1.建立學生學習輔導系統。")
                            InsertDataRow(headerRow.GetCell(j).ToString().Trim(), crow.GetCell(j).ToString(), crow.GetCell(j + 1).ToString(), dr, ref dt);
                        //if (headerRow.GetCell(j).ToString().Trim() == "學生學習輔導系統_網址")
                        //    InsertDataRow(headerRow.GetCell(j).ToString().Trim(), crow.GetCell(j).ToString(), dr, ref dt);
                        //if (headerRow.GetCell(j).ToString().Trim() == "2.定期就學生選課（包含通識課程、系所學程課程等）機制加以檢討改進。")
                        //    InsertDataRow(headerRow.GetCell(j).ToString().Trim(), crow.GetCell(j).ToString(), string.Empty, dr, ref dt);
                        if (headerRow.GetCell(j).ToString().Trim().Contains("定期就學生選課"))
                            InsertDataRow(headerRow.GetCell(j).ToString().Trim(), crow.GetCell(j).ToString(), string.Empty, dr, ref dt);
                        //if (headerRow.GetCell(j).ToString().Trim() == "3.建立學生學分預警或畢業資格預審制度。")
                        //    InsertDataRow(headerRow.GetCell(j).ToString().Trim(), crow.GetCell(j).ToString(), string.Empty, dr, ref dt);
                        if (headerRow.GetCell(j).ToString().Trim().Contains("畢業資格預審制度"))
                            InsertDataRow(headerRow.GetCell(j).ToString().Trim(), crow.GetCell(j).ToString(), string.Empty, dr, ref dt);
                        //if (headerRow.GetCell(j).ToString().Trim() == "4.提供學生完整充分之修業規定及畢業條件資訊。")
                        //    InsertDataRow(headerRow.GetCell(j).ToString().Trim(), crow.GetCell(j).ToString(), string.Empty, dr, ref dt);
                        if (headerRow.GetCell(j).ToString().Trim().Contains("修業規定及畢業條件資訊"))
                            InsertDataRow(headerRow.GetCell(j).ToString().Trim(), crow.GetCell(j).ToString(), string.Empty, dr, ref dt);
                        //if (headerRow.GetCell(j).ToString().Trim() == "5.針對延修（畢）生另訂定其他項目之合理收費標準。")
                        //    InsertDataRow(headerRow.GetCell(j).ToString().Trim(), crow.GetCell(j).ToString(), string.Empty, dr, ref dt);
                        if (headerRow.GetCell(j).ToString().Trim().Contains("合理收費標準"))
                            InsertDataRow(headerRow.GetCell(j).ToString().Trim(), crow.GetCell(j).ToString(), string.Empty, dr, ref dt);
                        //if (headerRow.GetCell(j).ToString().Trim() == "6.其他（請簡述具體措施，限30字）。")
                        //    InsertDataRow(headerRow.GetCell(j).ToString().Trim(), crow.GetCell(j).ToString(), string.Empty, dr, ref dt);
                        if (headerRow.GetCell(j).ToString().Trim().Contains("6.其他"))
                            InsertDataRow(headerRow.GetCell(j).ToString().Trim(), crow.GetCell(j).ToString(), string.Empty, dr, ref dt);
                        if (headerRow.GetCell(j).ToString().Trim() == "全校性、整體性具體措施說明")
                            InsertDataRow(headerRow.GetCell(j).ToString().Trim(), crow.GetCell(j).ToString(), string.Empty, dr, ref dt);

                        if (headerRow.GetCell(j).ToString().Trim() == "降低延修生比率具體措施項目")
                            InserttTechDataRow(headerRow.GetCell(j).ToString().Trim(), crow.GetCell(j).ToString(), string.Empty, dr, ref dt);
                        if (headerRow.GetCell(j).ToString().Trim() == "降低延修生比率具體措施說明")
                            InserttTechDataRow(headerRow.GetCell(j).ToString().Trim(), crow.GetCell(j).ToString(), string.Empty, dr, ref dt);
                    }
                }
            }
            SqlExecute(dt);
            return true;
        }

        public void SqlExecute(DataTable data)
        {
            if (data.Rows.Count == 0)
                return;
            string Mstkey = Public.GetRptMstKey(data.Rows[0]["YEAR"].ToString(), data.Rows[0]["SEMESTER"].ToString());
            List<string> lstsql = new List<string>();
            SysSeq api = new SysSeq();
            string[] key = IPEntities.GetsysKey("SEQ_RPT", data.Rows.Count);
            int i = 0;
            foreach (DataRow dr in data.Rows)
            {
                //string key = Agent_Conn.ActiveucClient.GetHexKey(Agent_Conn.ActiveucClient.GetSysKey("SEQ_RPT"));
                //                RPT_KEY
                //RPT_SERIAL_KEY
                //RPT_MST_KEY
                //UNIVERSITY_KEY
                //CONTROL_ITEM
                //WEB_ADDRESS
                //CONTROL_DESC
                //IMPLEMENT
                //COMMENT
                //ACTIVE
                //TRX_DATE
                //TRX_USER_KEY
                //TRX_USER_SERIAL_KEY

                string Sql = string.Format(@"
INSERT INTO SYS_RPT_STUDENT21_DET
(RPT_KEY,RPT_SERIAL_KEY,RPT_MST_KEY
,UNIVERSITY_KEY,CONTROL_ITEM,WEB_ADDRESS,CONTROL_DESC,IMPLEMENT,COMMENT
,ACTIVE,TRX_DATE,TRX_USER_KEY,TRX_USER_SERIAL_KEY)
VALUES
('{0}','{1}','{2}','{3}','{4}','{5}','{6}','{7}','{8}','{9}','{10}','{11}','{12}')"
                    , key[i].Replace('[', ' ').Replace(']', ' ').Trim(), 1, Mstkey, dr["UNIVERSITY_KEY"], dr["CONTROL_ITEM"], dr["WEB_ADDRESS"]
                    , dr["CONTROL_DESC"], dr["IMPLEMENT"], dr["COMMENT"]
                    , 'N', DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss"), "0000001", 1);
                lstsql.Add(Sql);
                i++;
            }
            string Error = string.Empty;
            Agent_Conn.ActiveucClient.SQLExec(lstsql.ToArray(), out Error);
        }

        public DataTable Data()
        {
            DataTable obj = new DataTable();
            obj.Columns.Add("YEAR");
            obj.Columns.Add("SEMESTER");
            obj.Columns.Add("UNIVERSITY_ID");
            obj.Columns.Add("UNIVERSITY_KEY");
            obj.Columns.Add("UNIVERSITY_NAME");

            obj.Columns.Add("CONTROL_ITEM");
            obj.Columns.Add("WEB_ADDRESS");
            obj.Columns.Add("CONTROL_DESC");
            obj.Columns.Add("IMPLEMENT");
            obj.Columns.Add("COMMENT");
            return obj;
        }
    }
}