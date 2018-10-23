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
    public partial class FrmRptStudent7 : BaseForm
    {
        public string strYear = string.Empty;
        public string strSemester = string.Empty;
        public string strStatus = string.Empty;
        public Dictionary<string, string> DynamicArgList;
        private XSSFWorkbook workbook;
        private ISheet ISheet;

        public FrmRptStudent7()
        {
            InitializeComponent();
        }

        public FrmRptStudent7(string strGet)
        {
            InitializeComponent();
            this.strAuto = strGet;
        }

        private void FrmRptStudent7_Load(object sender, EventArgs e)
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

        private DataTable STUDENT7()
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
            obj.Columns.Add("STUDEY_KIND");
            obj.Columns.Add("GENDER");
            obj.Columns.Add("COUNT", typeof(int));
            return obj;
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

                    DataTable table = STUDENT7();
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
                            dr["UNIVERSITY_ID"] = crow.GetCell(j).ToString().PadLeft(4, '0');
                            dr["UNIVERSITY_KEY"] = Public.GetUniversityKey(dr["UNIVERSITY_ID"].ToString());
                        }
                        if (headerRow.GetCell(j).ToString() == "學校名稱")
                        {
                            dr["UNIVERSITY_NAME"] = crow.GetCell(j).ToString();
                        }
                        if (headerRow.GetCell(j).ToString().Trim() == "新制學系代碼")
                            dr["ISCED_ID"] = crow.GetCell(j).ToString();
                        if (headerRow.GetCell(j).ToString().Trim() == "學系代碼")
                            dr["DEPARTMENT_ID"] = crow.GetCell(j).ToString();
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
                        if (headerRow.GetCell(j).ToString() == "性別")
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
                        if (headerRow.GetCell(j).ToString() == "修習類別")
                            dr["STUDEY_KIND"] = crow.GetCell(j).ToString().Trim();
                        if (headerRow.GetCell(j).ToString() == "校際選課人次")
                        {
                            dr["COUNT"] = int.Parse(crow.GetCell(j).ToString());
                            dr["STUDEY_KIND"] = "INTERSCHOLASTIC";
                            DataRow newdr = dt.NewRow();
                            newdr.ItemArray = dr.ItemArray;
                            if (!string.IsNullOrEmpty(dr["UNIVERSITY_ID"].ToString().Trim()))
                            {
                                DataRow[] drold = dt.Select(string.Format(@"
UNIVERSITY_ID='{0}'
AND DEPARTMENT_ID='{1}' 
AND DEP_DET_ID='{2}'  AND GENDER='{3}'  AND DEPARTMENT_NAME='{4}' AND STUDEY_KIND='{5}' "
                                              , dr["UNIVERSITY_ID"].ToString(), dr["DEPARTMENT_ID"].ToString(), dr["DEP_DET_ID"].ToString()
                                              , dr["GENDER"].ToString(), dr["DEPARTMENT_NAME"].ToString(), dr["STUDEY_KIND"].ToString()));
                                if (drold.Length > 0)
                                    drold[0]["COUNT"] = int.Parse(drold[0]["COUNT"].ToString()) + int.Parse(dr["COUNT"].ToString());
                                else
                                {
                                    dt.Rows.Add(newdr);
                                }
                            }
                        }
                        if (headerRow.GetCell(j).ToString() == "輔系人次")
                        {
                            dr["COUNT"] = int.Parse(crow.GetCell(j).ToString());
                            dr["STUDEY_KIND"] = "MINOR";
                            DataRow newdr = dt.NewRow();
                            newdr.ItemArray = dr.ItemArray;
                            if (!string.IsNullOrEmpty(dr["UNIVERSITY_ID"].ToString().Trim()))
                            {
                                DataRow[] drold = dt.Select(string.Format(@"
UNIVERSITY_ID='{0}'
AND DEPARTMENT_ID='{1}' 
AND DEP_DET_ID='{2}'  AND GENDER='{3}'  AND DEPARTMENT_NAME='{4}' AND STUDEY_KIND='{5}' "
                                              , dr["UNIVERSITY_ID"].ToString(), dr["DEPARTMENT_ID"].ToString(), dr["DEP_DET_ID"].ToString()
                                              , dr["GENDER"].ToString(), dr["DEPARTMENT_NAME"].ToString(), dr["STUDEY_KIND"].ToString()));
                                if (drold.Length > 0)
                                    drold[0]["COUNT"] = int.Parse(drold[0]["COUNT"].ToString()) + int.Parse(dr["COUNT"].ToString());
                                else
                                {
                                    dt.Rows.Add(newdr);
                                }
                            }
                        }
                        if (headerRow.GetCell(j).ToString() == "雙主修人次")
                        {
                            dr["COUNT"] = int.Parse(crow.GetCell(j).ToString());
                            dr["STUDEY_KIND"] = "DOUBLE_MAJOR";
                            DataRow newdr = dt.NewRow();
                            newdr.ItemArray = dr.ItemArray;
                            if (!string.IsNullOrEmpty(dr["UNIVERSITY_ID"].ToString().Trim()))
                            {
                                DataRow[] drold = dt.Select(string.Format(@"
UNIVERSITY_ID='{0}'
AND DEPARTMENT_ID='{1}' 
AND DEP_DET_ID='{2}'  AND GENDER='{3}'  AND DEPARTMENT_NAME='{4}' AND STUDEY_KIND='{5}' "
                                              , dr["UNIVERSITY_ID"].ToString(), dr["DEPARTMENT_ID"].ToString(), dr["DEP_DET_ID"].ToString()
                                              , dr["GENDER"].ToString(), dr["DEPARTMENT_NAME"].ToString(), dr["STUDEY_KIND"].ToString()));
                                if (drold.Length > 0)
                                    drold[0]["COUNT"] = int.Parse(drold[0]["COUNT"].ToString()) + int.Parse(dr["COUNT"].ToString());
                                else
                                {
                                    dt.Rows.Add(newdr);
                                }
                            }
                        }
                        if (headerRow.GetCell(j).ToString() == "學分學程人次")
                        {
                            dr["COUNT"] = int.Parse(crow.GetCell(j).ToString());
                            dr["STUDEY_KIND"] = "COURES";
                            DataRow newdr = dt.NewRow();
                            newdr.ItemArray = dr.ItemArray;
                            if (!string.IsNullOrEmpty(dr["UNIVERSITY_ID"].ToString().Trim()))
                            {
                                DataRow[] drold = dt.Select(string.Format(@"
UNIVERSITY_ID='{0}'
AND DEPARTMENT_ID='{1}' 
AND DEP_DET_ID='{2}'  AND GENDER='{3}'  AND DEPARTMENT_NAME='{4}' AND STUDEY_KIND='{5}' "
                                              , dr["UNIVERSITY_ID"].ToString(), dr["DEPARTMENT_ID"].ToString(), dr["DEP_DET_ID"].ToString()
                                              , dr["GENDER"].ToString(), dr["DEPARTMENT_NAME"].ToString(), dr["STUDEY_KIND"].ToString()));
                                if (drold.Length > 0)
                                    drold[0]["COUNT"] = int.Parse(drold[0]["COUNT"].ToString()) + int.Parse(dr["COUNT"].ToString());
                                else
                                {
                                    dt.Rows.Add(newdr);
                                }
                            }
                        }
                    }
                }


            }
            SqlExecute(dt);
            return true;
        }

        public void SqlExecute(DataTable data)
        {
            string Mstkey = Public.GetRptMstKey(data.Rows[0]["YEAR"].ToString(), data.Rows[0]["SEMESTER"].ToString());
            List<string> lstsql = new List<string>();
            SysSeq api = new SysSeq();
            string[] key = IPEntities.GetsysKey("SEQ_RPT", data.Rows.Count);
            int i = 0;
            foreach (DataRow dr in data.Rows)
            {
                //string key = Agent_Conn.ActiveucClient.GetHexKey(Agent_Conn.ActiveucClient.GetSysKey("SEQ_RPT"));

                string Sql = string.Format(@"
INSERT INTO SYS_RPT_STUDENT7_1
(RPT_KEY,RPT_SERIAL_KEY,RPT_MST_KEY,SEMESTER
,UNIVERSITY_KEY,DEPARTMENT_ID,DEPARTMENT_NAME,DEP_DET_ID
,GENDER
,STUDEY_KIND,COUNT

,ACTIVE,TRX_DATE,TRX_USER_KEY,TRX_USER_SERIAL_KEY,ISCED_ID)
VALUES
('{0}','{1}','{2}','{3}','{4}','{5}','{6}','{7}','{8}','{9}','{10}','{11}','{12}','{13}','{14}','{15}')"
                    , key[i].Replace('[', ' ').Replace(']', ' ').Trim(), 1, Mstkey, dr["SEMESTER"], dr["UNIVERSITY_KEY"], dr["DEPARTMENT_ID"], dr["DEPARTMENT_NAME"], dr["DEP_DET_ID"]
                    , dr["GENDER"].ToString(), dr["STUDEY_KIND"], dr["COUNT"]
                    , 'N', DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss"), "0000001", 1, dr["ISCED_ID"]);
                lstsql.Add(Sql);
                i++;
            }
            string Error = string.Empty;
            Agent_Conn.ActiveucClient.SQLExec(lstsql.ToArray(), out Error);
        }
    }
}