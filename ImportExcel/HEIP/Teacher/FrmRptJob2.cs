using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using NPOI.XSSF.UserModel;
using System.IO;
using NPOI.SS.UserModel;
using IP_Web.DataAccess.IP;

namespace ImportExcel
{
    public partial class FrmRptJob2 : BaseForm, ImportAction
    {
        public string strYear = string.Empty;
        public string strSemester = string.Empty;
        public string strStatus = string.Empty;
        public string UniName = string.Empty;
        public string TempUniName = string.Empty;
        public Dictionary<string, string> DynamicArgList;
        private XSSFWorkbook workbook;
        private ISheet ISheet;

        public FrmRptJob2()
        {
            InitializeComponent();
        }

        public FrmRptJob2(string strGet)
        {
            InitializeComponent();
            this.strAuto = strGet;
        }

        private void FrmRptJob2_Load(object sender, EventArgs e)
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

        public bool StudentImport(ISheet ISheet, ref DataTable dt)
        {
            int startRowCnt = 1;
            string SheetName = ISheet.SheetName;
            string GradeCol = string.Empty;
            string GradeValue = string.Empty;
            string GenderCol = string.Empty;
            string GenderValue = string.Empty;
            string strYear = string.Empty;
            for (int i = startRowCnt; i < ISheet.LastRowNum + 1; i++)
            {
                DataRow dr = dt.NewRow();
                IRow crow = ISheet.GetRow(i);
                IRow headerRow = ISheet.GetRow(0);
                if (crow == null)
                    continue;
                bool Insert = true;
                for (int j = crow.FirstCellNum; j < crow.LastCellNum; j++)
                {
                    if (crow != null && crow.GetCell(j) != null && crow.GetCell(j).ToString().Trim() != string.Empty)
                    {
                        if (headerRow.GetCell(j).ToString().Trim() == "學年度")
                        {
                            dr["YEAR"] = crow.GetCell(j).ToString();
                        }
                        if (headerRow.GetCell(j).ToString() == "學期")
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
                            dr["UNIVERSITY_ID"] = crow.GetCell(j).ToString().PadLeft(4, '0');
                            dr["UNIVERSITY_KEY"] = Public.GetUniversityKey(dr["UNIVERSITY_ID"].ToString());
                        }
                        if (headerRow.GetCell(j).ToString().Trim() == "新制學系代碼")
                        {
                            dr["ISCED_ID"] = crow.GetCell(j).ToString().Trim();
                        }
                        if (headerRow.GetCell(j).ToString().Trim() == "學系代碼")
                        {
                            dr["DEPARTMENT_ID"] = crow.GetCell(j).ToString().Trim();
                        }
                        if (headerRow.GetCell(j).ToString().Trim() == "學系名稱")
                        {
                            dr["DEPARTMENT_NAME"] = crow.GetCell(j).ToString().Trim();
                        }
                        if (headerRow.GetCell(j).ToString() == "國別")
                            dr["NATION"] = Public.GetNationid(crow.GetCell(j).ToString());
                        if (headerRow.GetCell(j).ToString() == "國別代碼")
                            dr["NATION"] = crow.GetCell(j).ToString();
                        if (headerRow.GetCell(j).ToString().Trim() == "是否支領彈性薪資")
                        {
                            switch (crow.GetCell(j).ToString().Trim())
                            {
                                case "是":
                                    dr["IS_PAY"] = "Y";
                                    break;

                                case "否":
                                    dr["IS_PAY"] = "N";
                                    break;

                                default:
                                    dr["IS_PAY"] = crow.GetCell(j).ToString().Trim();
                                    break;
                            }
                            //dr["IS_PAY"] = crow.GetCell(j).ToString().Trim();
                        }
                        if (headerRow.GetCell(j).ToString().Trim() == "等級")
                        {
                            dr["RESEARCH_LEVEL"] = Public.GetCombolist_DataID(crow.GetCell(j).ToString().Trim().Replace("'", "''"), "RESEARCH");
                        }
                        if (headerRow.GetCell(j).ToString().Trim() == "等級代碼")
                        {
                            dr["RESEARCH_LEVEL"] = crow.GetCell(j).ToString().Trim();
                        }

                        if (headerRow.GetCell(j).ToString().Trim() == "男")
                        {
                            int Count = 0;
                            int.TryParse(crow.GetCell(j).ToString().Replace(",", "").Replace("_", "").Trim(), out Count);
                            dr["COUNT"] = Count;
                            if (headerRow.GetCell(j).ToString().Trim().Contains("男"))
                                dr["GENDER"] = "Male";
                            else
                                dr["GENDER"] = "Female";
                            DataRow newdr = dt.NewRow();
                            newdr.ItemArray = dr.ItemArray;
                            dt.Rows.Add(newdr);
                        }
                        if (headerRow.GetCell(j).ToString().Trim() == "女")
                        {
                            int Count = 0;
                            int.TryParse(crow.GetCell(j).ToString().Replace(",", "").Replace("_", "").Trim(), out Count);
                            dr["COUNT"] = Count;
                            if (headerRow.GetCell(j).ToString().Trim().Contains("男"))
                                dr["GENDER"] = "Male";
                            else
                                dr["GENDER"] = "Female";
                            DataRow newdr = dt.NewRow();
                            newdr.ItemArray = dr.ItemArray;
                            dt.Rows.Add(newdr);
                        }

                        if (headerRow.GetCell(j).ToString().Trim() == "有支領彈性薪資-男")
                        {
                            int Count = 0;
                            int.TryParse(crow.GetCell(j).ToString().Replace(",", "").Replace("_", "").Trim(), out Count);
                            dr["COUNT"] = Count;
                            if (headerRow.GetCell(j).ToString().Trim().Contains("男"))
                                dr["GENDER"] = "Male";
                            else
                                dr["GENDER"] = "Female";
                            if (headerRow.GetCell(j).ToString().Trim().Contains("有支領彈性薪資"))
                                dr["IS_PAY"] = "Y";
                            else
                                dr["IS_PAY"] = "N";
                            DataRow newdr = dt.NewRow();
                            newdr.ItemArray = dr.ItemArray;
                            dt.Rows.Add(newdr);
                        }
                        if (headerRow.GetCell(j).ToString().Trim() == "有支領彈性薪資-女")
                        {
                            int Count = 0;
                            int.TryParse(crow.GetCell(j).ToString().Replace(",", "").Replace("_", "").Trim(), out Count);
                            dr["COUNT"] = Count;
                            if (headerRow.GetCell(j).ToString().Trim().Contains("男"))
                                dr["GENDER"] = "Male";
                            else
                                dr["GENDER"] = "Female";
                            if (headerRow.GetCell(j).ToString().Trim().Contains("有支領彈性薪資"))
                                dr["IS_PAY"] = "Y";
                            else
                                dr["IS_PAY"] = "N";
                            DataRow newdr = dt.NewRow();
                            newdr.ItemArray = dr.ItemArray;
                            dt.Rows.Add(newdr);
                        }
                        if (headerRow.GetCell(j).ToString().Trim() == "無支領彈性薪資-男")
                        {
                            int Count = 0;
                            int.TryParse(crow.GetCell(j).ToString().Replace(",", "").Replace("_", "").Trim(), out Count);
                            dr["COUNT"] = Count;
                            if (headerRow.GetCell(j).ToString().Trim().Contains("男"))
                                dr["GENDER"] = "Male";
                            else
                                dr["GENDER"] = "Female";
                            if (headerRow.GetCell(j).ToString().Trim().Contains("有支領彈性薪資"))
                                dr["IS_PAY"] = "Y";
                            else
                                dr["IS_PAY"] = "N";
                            DataRow newdr = dt.NewRow();
                            newdr.ItemArray = dr.ItemArray;
                            dt.Rows.Add(newdr);
                        }
                        if (headerRow.GetCell(j).ToString().Trim() == "無支領彈性薪資-女")
                        {
                            int Count = 0;
                            int.TryParse(crow.GetCell(j).ToString().Replace(",", "").Replace("_", "").Trim(), out Count);
                            dr["COUNT"] = Count;
                            if (headerRow.GetCell(j).ToString().Trim().Contains("男"))
                                dr["GENDER"] = "Male";
                            else
                                dr["GENDER"] = "Female";
                            if (headerRow.GetCell(j).ToString().Trim().Contains("有支領彈性薪資"))
                                dr["IS_PAY"] = "Y";
                            else
                                dr["IS_PAY"] = "N";
                            DataRow newdr = dt.NewRow();
                            newdr.ItemArray = dr.ItemArray;
                            dt.Rows.Add(newdr);
                        }
                    }
                }
                //if (!string.IsNullOrEmpty(dr["UNIVERSITY_ID"].ToString().Trim()) && int.Parse(dr["COUNT"].ToString())>0)
                //{
                //                    DataRow[] drold = dt.Select(string.Format(@"UNIVERSITY_ID='{0}' AND DEPARTMENT_ID='{1}'
                //AND DEPARTMENT_NAME='{2}' AND RESEARCH_LEVEL='{3}' AND GENDER='{4}'"
                //                        , dr["UNIVERSITY_ID"].ToString(), dr["DEPARTMENT_ID"].ToString()
                //                        , dr["DEPARTMENT_NAME"].ToString(), dr["RESEARCH_LEVEL"].ToString()
                //                        , dr["GENDER"].ToString()));
                //                    if (drold.Length > 0)
                //                        drold[0]["COUNT"] = int.Parse(drold[0]["COUNT"].ToString()) + int.Parse(dr["COUNT"].ToString());
                //                    else
                //        dt.Rows.Add(dr);
                //}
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
            string[] key = IPEntities.GetsysKey("SEQ_RPT", data.Rows.Count);
            int i = 0;
            foreach (DataRow dr in data.Rows)
            {
                //string key = Agent_Conn.ActiveucClient.GetHexKey(Agent_Conn.ActiveucClient.GetSysKey("SEQ_RPT"));
                string Sql = string.Format(@"
INSERT INTO SYS_RPT_JOB2
(RPT_KEY,RPT_SERIAL_KEY,RPT_MST_KEY
,UNIVERSITY_KEY,DEPARTMENT_ID,DEPARTMENT_NAME,RESEARCH_LEVEL
,GENDER,COUNT,IS_PAY
,ACTIVE,TRX_DATE,TRX_USER_KEY,TRX_USER_SERIAL_KEY,NATION,ISCED_ID)
VALUES
('{0}','{1}','{2}','{3}','{4}','{5}','{6}','{7}','{8}','{9}','{10}','{11}','{12}','{13}','{14}','{15}')"
                    , key[i].Replace('[', ' ').Replace(']', ' ').Trim(), 1, Mstkey, dr["UNIVERSITY_KEY"]
                    , dr["DEPARTMENT_ID"], dr["DEPARTMENT_NAME"], dr["RESEARCH_LEVEL"], dr["GENDER"], dr["COUNT"], dr["IS_PAY"]
                    , 'N', DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss"), "0000001", 1, dr["NATION"], dr["ISCED_ID"]);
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
            obj.Columns.Add("ISCED_ID");
            obj.Columns.Add("DEPARTMENT_ID");
            obj.Columns.Add("DEPARTMENT_NAME");
            obj.Columns.Add("NATION");

            obj.Columns.Add("RESEARCH_LEVEL");
            obj.Columns.Add("IS_PAY");
            obj.Columns.Add("GENDER");
            obj.Columns.Add("COUNT", typeof(int)); ;
            return obj;
        }
    }
}