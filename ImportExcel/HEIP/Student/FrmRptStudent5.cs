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
using IP_Web.DataAccess.IP;

namespace ImportExcel
{
    public partial class FrmRptStudent5 : BaseForm
    {
        public string strYear = string.Empty;
        public string strSemester = string.Empty;
        public string strStatus = string.Empty;
        public Dictionary<string, string> DynamicArgList;
        private XSSFWorkbook workbook;
        private ISheet ISheet;

        public FrmRptStudent5()
        {
            InitializeComponent();
        }

        public FrmRptStudent5(string strGet)
        {
            InitializeComponent();
            this.strAuto = strGet;
        }

        private void FrmRptStudent5_Load(object sender, EventArgs e)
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

        public DataTable Student5()
        {
            DataTable obj = new DataTable();
            obj.Columns.Add("YEAR");
            obj.Columns.Add("SEMESTER");
            obj.Columns.Add("UNIVERSITY_KEY");
            obj.Columns.Add("UNIVERSITY_ID");
            obj.Columns.Add("UNIVERSITY_NAME");
            obj.Columns.Add("DEPARTMENT_KEY");
            obj.Columns.Add("COLLEGE_NAME");
            obj.Columns.Add("ISCED_ID");
            obj.Columns.Add("DEPARTMENT_ID");
            obj.Columns.Add("DEPARTMENT_NAME");
            obj.Columns.Add("GROUP_ID");
            obj.Columns.Add("GROUP_NAME");
            obj.Columns.Add("DEP_DET_ID");
            obj.Columns.Add("AREA");
            obj.Columns.Add("COOPERATION_NAME");
            obj.Columns.Add("COOPERATION_E_NAME");
            obj.Columns.Add("DEGREE");
            obj.Columns.Add("GENDER");
            obj.Columns.Add("NATIVE_COUNT");
            obj.Columns.Add("OPPOSITE_COUNT");
            obj.Columns.Add("T_NATIVE_COUNT");
            obj.Columns.Add("T_OPPOSITE_COUNT");
            obj.Columns.Add("COUNT", typeof(int));
            return obj;
        }

        public bool ProcessSummary()
        {
            OpenFileDialog openFileDialog = new OpenFileDialog
            {
                InitialDirectory = "c:\\",
                Filter = "txt files (*.txt)|*.txt|All files (*.*)|*.*",
                FilterIndex = 2,
                RestoreDirectory = true
            };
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

                    DataTable table = Student5();
                    if (ISheet == null)
                        continue;
                    StudentImport(ISheet, ref table);
                }

                workbook = null;
                ISheet = null;
            }
            return true;
        }

        public bool StudentImport(ISheet Sheet, ref DataTable dt)
        {
            int startRowCnt = 1;
            //if (!GetFirstRowData(ref ISheet))
            //{
            //    return false;
            //}
            string SheetName = Sheet.SheetName;
            for (int i = startRowCnt; i < Sheet.LastRowNum + 1; i++)
            {
                DataRow dr = dt.NewRow();
                IRow crow = Sheet.GetRow(i);
                IRow headerRow = Sheet.GetRow(0);
                if (crow == null)
                    continue;
                Student1 S1 = new Student1();
                string GroupName = string.Empty;
                string GroupId = string.Empty;
                bool Insert = true;
                for (int j = crow.FirstCellNum; j < crow.LastCellNum; j++)
                {
                    if (crow != null && crow.GetCell(j) != null && crow.GetCell(j).ToString().Trim() != string.Empty)
                    {
                        if (headerRow.GetCell(j).ToString() == "學年度")
                            dr["YEAR"] = crow.GetCell(j).ToString();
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
                        if (headerRow.GetCell(j).ToString() == "學校代碼")
                        {
                            dr["UNIVERSITY_ID"] = crow.GetCell(j).ToString();
                            dr["UNIVERSITY_KEY"] = Public.GetUniversityKey(dr["UNIVERSITY_ID"].ToString());
                        }
                        if (headerRow.GetCell(j).ToString() == "學校名稱")
                        {
                            dr["UNIVERSITY_NAME"] = crow.GetCell(j).ToString();
                        }
                        if (headerRow.GetCell(j).ToString().Trim() == "學院名稱")
                        {
                            dr["COLLEGE_NAME"] = crow.GetCell(j).ToString();
                        }
                        if (headerRow.GetCell(j).ToString().Trim() == "新制學系代碼")
                        {
                            dr["ISCED_ID"] = crow.GetCell(j).ToString();
                            dr["DEPARTMENT_ID"] = crow.GetCell(j).ToString();
                        }

                        if (headerRow.GetCell(j).ToString().Trim() == "學系代碼")
                        {
                            dr["ISCED_ID"] = crow.GetCell(j).ToString();
                            dr["DEPARTMENT_ID"] = crow.GetCell(j).ToString();
                        }

                        if (headerRow.GetCell(j).ToString() == "學系名稱")
                        {
                            dr["DEPARTMENT_NAME"] = crow.GetCell(j).ToString();
                        }
                        if (headerRow.GetCell(j).ToString() == "群組代碼")
                            dr["GROUP_ID"] = crow.GetCell(j).ToString();
                        if (headerRow.GetCell(j).ToString() == "群組名稱")
                            dr["GROUP_NAME"] = crow.GetCell(j).ToString();
                        if (headerRow.GetCell(j).ToString() == "學制代碼")
                            dr["DEP_DET_ID"] = Public.GetSchoolSystembyID(crow.GetCell(j).ToString().Trim());
                        if (headerRow.GetCell(j).ToString() == "學制名稱")
                            dr["DEP_DET_ID"] = Public.GetSchoolSystembyName(crow.GetCell(j).ToString().Trim());
                        if (headerRow.GetCell(j).ToString() == "授予學位名稱")
                            dr["DEGREE"] = Public.GetGive_Gegree(crow.GetCell(j).ToString());
                        if (headerRow.GetCell(j).ToString() == "授予學位代碼")
                            dr["DEGREE"] = crow.GetCell(j).ToString().Trim();
                        if (headerRow.GetCell(j).ToString() == "合作學校中文名稱")
                            dr["COOPERATION_NAME"] = crow.GetCell(j).ToString().Trim();
                        if (headerRow.GetCell(j).ToString() == "合作學校英文名稱")
                            dr["COOPERATION_E_NAME"] = crow.GetCell(j).ToString().Replace("'", "''").Trim();
                        if (headerRow.GetCell(j).ToString() == "合作學校國別代碼")
                            dr["AREA"] = crow.GetCell(j).ToString().Trim();
                        if (headerRow.GetCell(j).ToString() == "性別")
                            dr["GENDER"] = crow.GetCell(j).ToString();

                        if (headerRow.GetCell(j).ToString() == "修讀學生數本國學生女")
                        {
                            if (headerRow.GetCell(j).ToString().Contains("男"))
                                dr["GENDER"] = "Male";
                            else
                                dr["GENDER"] = "Female";
                            int.TryParse(crow.GetCell(j).ToString(), out int NATIVE_COUNT);
                            dr["NATIVE_COUNT"] = NATIVE_COUNT;
                        }
                        if (headerRow.GetCell(j).ToString() == "修讀學生數對方學校學生女")
                        {
                            int.TryParse(crow.GetCell(j).ToString(), out int OPPOSITE_COUNT);
                            dr["OPPOSITE_COUNT"] = OPPOSITE_COUNT;
                        }
                        if (headerRow.GetCell(j).ToString() == "已取得學位之累計學生數本國學生女")
                        {
                            int.TryParse(crow.GetCell(j).ToString(), out int T_NATIVE_COUNT);
                            dr["T_NATIVE_COUNT"] = T_NATIVE_COUNT;
                        }
                        if (headerRow.GetCell(j).ToString() == "已取得學位之累計學生數對方學校學生女")
                        {
                            int.TryParse(crow.GetCell(j).ToString(), out int T_OPPOSITE_COUNT);
                            dr["T_OPPOSITE_COUNT"] = T_OPPOSITE_COUNT;
                        }
                    }
                }
                if (!string.IsNullOrEmpty(dr["UNIVERSITY_ID"].ToString().Trim()))
                {
                    DataRow[] drold = dt.Select(string.Format(@"UNIVERSITY_ID='{0}'
AND DEPARTMENT_ID='{1}'
AND COLLEGE_NAME='{2}'
AND DEP_DET_ID='{3}'  AND GENDER='{4}'  AND DEPARTMENT_NAME='{5}' AND AREA='{6}' AND DEGREE='{7}' AND COOPERATION_NAME='{8}' AND COOPERATION_E_NAME='{9}'"
                                  , dr["UNIVERSITY_ID"].ToString(), dr["DEPARTMENT_ID"].ToString(), dr["COLLEGE_NAME"].ToString(), dr["DEP_DET_ID"].ToString()
                                  , dr["GENDER"].ToString(), dr["DEPARTMENT_NAME"].ToString(), dr["AREA"].ToString(), dr["DEGREE"].ToString(), dr["COOPERATION_NAME"].ToString(), dr["COOPERATION_E_NAME"].ToString()));
                    if (drold.Length > 0)
                        drold[0]["COUNT"] = int.Parse(drold[0]["COUNT"].ToString()) + int.Parse(dr["COUNT"].ToString());
                    else
                    {
                        dt.Rows.Add(dr);
                    }
                }
            }
            SqlExecute(dt);
            return true;
        }

        public void SqlExecute(DataTable data)
        {
            List<string> lstsql = new List<string>();
            string[] key = IPEntities.GetsysKey("SEQ_RPT", data.Rows.Count);
            int i = 0;
            foreach (DataRow dr in data.Rows)
            {
                //string key = Agent_Conn.ActiveucClient.GetHexKey(Agent_Conn.ActiveucClient.GetSysKey("SEQ_RPT"));
                string Mstkey = Public.GetRptMstKey(dr["YEAR"].ToString(), dr["SEMESTER"].ToString());
                string Sql = string.Format(@"
INSERT INTO SYS_RPT_STUDENT5_1
(RPT_KEY,RPT_SERIAL_KEY,RPT_MST_KEY,SEMESTER
,UNIVERSITY_KEY,COLLEGE_NAME,DEPARTMENT_ID,DEPARTMENT_NAME,DEP_DET_ID,AREA
,COOPERATION_NAME,COOPERATION_E_NAME,DEGREE,GENDER,NATIVE_COUNT
,OPPOSITE_COUNT,T_NATIVE_COUNT,T_OPPOSITE_COUNT
,ACTIVE,TRX_DATE,TRX_USER_KEY,TRX_USER_SERIAL_KEY,ISCED_ID)
VALUES
('{0}','{1}','{2}','{3}','{4}','{5}','{6}','{7}','{8}','{9}','{10}','{11}','{12}','{13}','{14}','{15}','{16}','{17}','{18}','{19}','{20}','{21}','{22}')"
                    , key[i].Replace('[', ' ').Replace(']', ' ').Trim(), 1, Mstkey, dr["SEMESTER"], dr["UNIVERSITY_KEY"], dr["COLLEGE_NAME"], dr["DEPARTMENT_ID"], dr["DEPARTMENT_NAME"], dr["DEP_DET_ID"], dr["AREA"]
                    , dr["COOPERATION_NAME"], dr["COOPERATION_E_NAME"], dr["DEGREE"], dr["GENDER"]
                    , dr["NATIVE_COUNT"], dr["OPPOSITE_COUNT"], dr["T_NATIVE_COUNT"], dr["T_OPPOSITE_COUNT"]
                    , 'N', DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss"), "0000001", 1, dr["ISCED_ID"]);
                lstsql.Add(Sql);
                i++;
            }
            string Error = string.Empty;
            Agent_Conn.ActiveucClient.SQLExec(lstsql.ToArray(), out Error);
        }
    }
}