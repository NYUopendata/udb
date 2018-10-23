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
    public partial class FrmRptStudent21 : BaseForm, ImportAction
    {
        public string strYear = string.Empty;
        public string strSemester = string.Empty;
        public string strStatus = string.Empty;
        public string UniName = string.Empty;
        public string TempUniName = string.Empty;
        public Dictionary<string, string> DynamicArgList;
        private XSSFWorkbook workbook;
        private ISheet ISheet;

        public FrmRptStudent21()
        {
            InitializeComponent();
        }

        public FrmRptStudent21(string strGet)
        {
            InitializeComponent();
            this.strAuto = strGet;
        }

        private void FrmRptStudent21_Load(object sender, EventArgs e)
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
            string Result = string.Empty;
            //            因畢業學分未修滿因素:1
            //因未通過畢業門檻(條件)因素:2
            //因修讀雙主修因素:3
            //因修讀輔系因素:4
            //因修讀跨校學位因素:5
            //因出國學習因素:6
            //其他因素:7
            switch (obj)
            {
                case "因畢業學分未修滿因素":
                    Result = "1";
                    break;

                case "因未通過畢業門檻(條件)因素":
                    Result = "2";
                    break;

                case "因修讀雙主修因素":
                    Result = "3";
                    break;

                case "因修讀輔系因素":
                    Result = "4";
                    break;

                case "因修讀跨校學位因素":
                    Result = "5";
                    break;

                case "因出國學習因素":
                    Result = "6";
                    break;

                case "其他因素":
                    Result = "7";
                    break;
                case "因修讀教育學程(學分學程)因素":
                    Result = "8";
                    break;
                case "因病因素":
                    Result = "9";
                    break;
                case "因個人因素":
                    Result = "10";
                    break;
            }
            return Result;
        }

        public void InsertDataRow(string Header, string Cell, DataRow dr, ref DataTable dt)
        {
            int Count;
            int.TryParse(Cell, out Count);
            dr["COUNT"] = Count;
            dr["FACTOR"] = GetFactor(Header);
            DataRow newdr = dt.NewRow();

            //obj.Columns.Add("COLLEGE_NAME");
            //obj.Columns.Add("ISCED_ID");
            //obj.Columns.Add("DEPARTMENT_ID");
            //obj.Columns.Add("DEPARTMENT_NAME");
            //obj.Columns.Add("DEP_DET_ID");
            //obj.Columns.Add("GENDER");
            //obj.Columns.Add("STATUS");
            //obj.Columns.Add("DELAY_TIME", typeof(int));
            //obj.Columns.Add("FACTOR");

            if (!string.IsNullOrEmpty(dr["UNIVERSITY_ID"].ToString().Trim()) && int.Parse(dr["COUNT"].ToString()) > 0)
            {
                DataRow[] drold = dt.Select(string.Format(@"UNIVERSITY_ID='{0}' AND COLLEGE_NAME='{1}' AND DEPARTMENT_ID='{2}' AND
DEP_DET_ID='{3}' AND STATUS='{4}' AND DELAY_TIME='{5}' AND GENDER='{6}' AND FACTOR='{7}'   AND DEPARTMENT_NAME='{8}'"
                   , dr["UNIVERSITY_ID"].ToString(), dr["COLLEGE_NAME"].ToString(), dr["DEPARTMENT_ID"].ToString(), dr["DEP_DET_ID"].ToString()
                   , dr["STATUS"].ToString(), dr["DELAY_TIME"].ToString(), dr["GENDER"].ToString(), dr["FACTOR"].ToString(), dr["DEPARTMENT_NAME"].ToString()));
                if (drold.Length > 0)
                    drold[0]["COUNT"] = int.Parse(drold[0]["COUNT"].ToString()) + int.Parse(dr["COUNT"].ToString());
                else
                {
                    newdr.ItemArray = dr.ItemArray;
                    dt.Rows.Add(newdr);
                }

            }
           
            //newdr.ItemArray = dr.ItemArray;
            //dt.Rows.Add(newdr);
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
                        if (headerRow.GetCell(j).ToString().Trim() == "學院名稱")
                            dr["COLLEGE_NAME"] = crow.GetCell(j).ToString();
                        if (headerRow.GetCell(j).ToString().Trim() == "新制學系代碼")
                            dr["ISCED_ID"] = crow.GetCell(j).ToString();
                        if (headerRow.GetCell(j).ToString().Trim() == "學系代碼")
                            dr["DEPARTMENT_ID"] = crow.GetCell(j).ToString();
                        if (headerRow.GetCell(j).ToString().Trim() == "學系名稱")
                            dr["DEPARTMENT_NAME"] = crow.GetCell(j).ToString();
                        if (headerRow.GetCell(j).ToString().Trim() == "學制代碼")
                            dr["DEP_DET_ID"] = Public.GetSchoolSystembyID(crow.GetCell(j).ToString());
                        if (headerRow.GetCell(j).ToString().Trim() == "學制名稱")
                            dr["DEP_DET_ID"] = Public.GetSchoolSystembyName(crow.GetCell(j).ToString());
                        if (headerRow.GetCell(j).ToString().Trim() == "性別")
                        {
                            switch (crow.GetCell(j).ToString().Trim())
                            {
                                case "男":
                                    dr["GENDER"] = "Male";
                                    break;
                                case "女":
                                    dr["GENDER"] = "Female";
                                    break;
                                default:
                                    dr["GENDER"] = crow.GetCell(j).ToString().Trim();
                                    break;
                            }
                        }
                        if (headerRow.GetCell(j).ToString().Trim() == "身份類別")
                        {
                            switch (crow.GetCell(j).ToString().Trim())
                            {
                                case "原住民族學生":
                                    dr["STATUS"] = "Y";
                                    break;
                                case "非原住民族學生":
                                    dr["STATUS"] = "N";
                                    break;
                                default:
                                    dr["STATUS"] = crow.GetCell(j).ToString().Trim();
                                    break;
                            }
                        }
                            //dr["STATUS"] = crow.GetCell(j).ToString();
                        if (headerRow.GetCell(j).ToString().Trim() == "延長修業學期數")
                            dr["DELAY_TIME"] = crow.GetCell(j).ToString();

                        if (headerRow.GetCell(j).ToString().Trim() == "因畢業學分未修滿因素")
                            InsertDataRow(headerRow.GetCell(j).ToString().Trim(), crow.GetCell(j).ToString(), dr, ref dt);
                        if (headerRow.GetCell(j).ToString().Trim() == "因未通過畢業門檻(條件)因素")
                            InsertDataRow(headerRow.GetCell(j).ToString().Trim(), crow.GetCell(j).ToString(), dr, ref dt);
                        if (headerRow.GetCell(j).ToString().Trim() == "因修讀雙主修因素")
                            InsertDataRow(headerRow.GetCell(j).ToString().Trim(), crow.GetCell(j).ToString(), dr, ref dt);
                        if (headerRow.GetCell(j).ToString().Trim() == "因修讀輔系因素")
                            InsertDataRow(headerRow.GetCell(j).ToString().Trim(), crow.GetCell(j).ToString(), dr, ref dt);
                        if (headerRow.GetCell(j).ToString().Trim() == "因修讀跨校學位因素")
                            InsertDataRow(headerRow.GetCell(j).ToString().Trim(), crow.GetCell(j).ToString(), dr, ref dt);
                        if (headerRow.GetCell(j).ToString().Trim() == "因出國學習因素")
                            InsertDataRow(headerRow.GetCell(j).ToString().Trim(), crow.GetCell(j).ToString(), dr, ref dt);
                        if (headerRow.GetCell(j).ToString().Trim() == "因修讀教育學程(學分學程)因素")
                            InsertDataRow(headerRow.GetCell(j).ToString().Trim(), crow.GetCell(j).ToString(), dr, ref dt);
                        if (headerRow.GetCell(j).ToString().Trim() == "因病因素")
                            InsertDataRow(headerRow.GetCell(j).ToString().Trim(), crow.GetCell(j).ToString(), dr, ref dt);
                        if (headerRow.GetCell(j).ToString().Trim() == "因個人因素")
                            InsertDataRow(headerRow.GetCell(j).ToString().Trim(), crow.GetCell(j).ToString(), dr, ref dt);
                        if (headerRow.GetCell(j).ToString().Trim() == "其他因素")
                            InsertDataRow(headerRow.GetCell(j).ToString().Trim(), crow.GetCell(j).ToString(), dr, ref dt);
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
                string Sql = string.Format(@"
INSERT INTO SYS_RPT_STUDENT21
(RPT_KEY,RPT_SERIAL_KEY,RPT_MST_KEY
,UNIVERSITY_KEY,COLLEGE_NAME,DEPARTMENT_ID,DEPARTMENT_NAME,DEP_DET_ID,GENDER,STATUS,DELAY_TIME,FACTOR,COUNT
,ACTIVE,TRX_DATE,TRX_USER_KEY,TRX_USER_SERIAL_KEY,ISCED_ID)
VALUES
('{0}','{1}','{2}','{3}','{4}','{5}','{6}','{7}','{8}','{9}','{10}','{11}','{12}','{13}','{14}','{15}','{16}','{17}')"
                    , key[i].Replace('[', ' ').Replace(']', ' ').Trim(), 1, Mstkey, dr["UNIVERSITY_KEY"], dr["COLLEGE_NAME"], dr["DEPARTMENT_ID"]
                    , dr["DEPARTMENT_NAME"], dr["DEP_DET_ID"], dr["GENDER"], dr["STATUS"], dr["DELAY_TIME"], dr["FACTOR"], dr["COUNT"]
                    , 'N', DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss"), "0000001", 1, dr["ISCED_ID"]);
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
            obj.Columns.Add("UNIVERSITY_KEY");
            obj.Columns.Add("UNIVERSITY_ID");
            obj.Columns.Add("UNIVERSITY_NAME");
            obj.Columns.Add("COLLEGE_NAME");
            obj.Columns.Add("ISCED_ID");
            obj.Columns.Add("DEPARTMENT_ID");
            obj.Columns.Add("DEPARTMENT_NAME");
            obj.Columns.Add("DEP_DET_ID");
            obj.Columns.Add("GENDER");
            obj.Columns.Add("STATUS");
            obj.Columns.Add("DELAY_TIME", typeof(int));
            obj.Columns.Add("FACTOR");
            obj.Columns.Add("COUNT", typeof(int));
            return obj;
        }
    }
}