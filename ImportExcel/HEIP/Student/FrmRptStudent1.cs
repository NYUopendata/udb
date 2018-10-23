using NPOI.XSSF.UserModel;
using NPOI.SS.UserModel;

using NPOI.XSSF.UserModel;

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
    public partial class FrmRptStudent1 : BaseForm, ImportAction
    {
        public string strYear = string.Empty;
        public string strSemester = string.Empty;
        public string strStatus = string.Empty;
        public string UniName = string.Empty;
        public string TempUniName = string.Empty;
        public Dictionary<string, string> DynamicArgList;
        private XSSFWorkbook workbook;
        private ISheet Sheet;

        public FrmRptStudent1()
        {
            InitializeComponent();
        }

        public FrmRptStudent1(string strGet)
        {
            InitializeComponent();
            this.strAuto = strGet;
        }

        private void FrmRptStudent1_Load(object sender, EventArgs e)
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
                    Sheet = workbook.GetSheetAt(i);

                    DataTable table = Data();
                    if (Sheet == null)
                        continue;
                    StudentImport(Sheet, ref table);
                }

                workbook = null;
                Sheet = null;
            }
            return true;
        }

        public void InsertDataRow(string Header, string Cell, DataRow dr, ref DataTable dt)
        {
            double Count = 0;
            double.TryParse(Cell.Replace(",", "").Replace("_", "").Trim(), out Count);
            dr["COUNT"] = Count;
            if (Header.Contains('男'))
                dr["GENDER"] = "Male";
            if (Header.Contains('女'))
                dr["GENDER"] = "Female";
            if (Header.Contains("轉學"))
                dr["STATUS"] = "Transfer";
            else if (Header.Contains("延畢"))
                dr["STATUS"] = "Delay";
            else if (Header.Contains("國外"))
                dr["STATUS"] = "Abroad";
            else
                dr["STATUS"] = "Normal";
            DataRow newdr = dt.NewRow();
            if (string.IsNullOrEmpty(dr["GRADE"].ToString()))
                dr["GRADE"] = "0";
            if (!string.IsNullOrEmpty(dr["UNIVERSITY_ID"].ToString().Trim()) && int.Parse(dr["COUNT"].ToString()) > 0)
            {
                DataRow[] drold = dt.Select(string.Format(@"UNIVERSITY_ID='{0}' AND DEPARTMENT_ID='{1}' AND
DEP_DET_ID='{2}' AND STATUS='{3}' AND GRADE='{4}' AND GENDER='{5}'  AND DEPARTMENT_NAME='{6}'"
                   , dr["UNIVERSITY_ID"].ToString(), dr["DEPARTMENT_ID"].ToString(), dr["DEP_DET_ID"].ToString()
                   , dr["STATUS"].ToString(), dr["GRADE"].ToString(), dr["GENDER"].ToString(), dr["DEPARTMENT_NAME"].ToString()));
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
            string SheetName = Sheet.SheetName;
            List<string> inputErrorUniversityList = new List<string>();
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
                            UniName = crow.GetCell(j).ToString();
                        }
                        if (headerRow.GetCell(j).ToString().Trim() == "新制學系代碼")
                            dr["ISCED_ID"] = crow.GetCell(j).ToString();
                        if (headerRow.GetCell(j).ToString().Trim() == "學系代碼")
                        {
                            dr["DEPARTMENT_ID"] = crow.GetCell(j).ToString();
                        }
                        if (headerRow.GetCell(j).ToString() == "學系名稱")
                        {
                            dr["DEPARTMENT_NAME"] = crow.GetCell(j).ToString().Trim();
                        }
                        if (headerRow.GetCell(j).ToString() == "群組代碼")
                            dr["GROUP_ID"] = crow.GetCell(j).ToString();
                        if (headerRow.GetCell(j).ToString() == "群組名稱")
                            dr["GROUP_NAME"] = crow.GetCell(j).ToString();
                        if (headerRow.GetCell(j).ToString() == "學制代碼")
                            dr["DEP_DET_ID"] = Public.GetSchoolSystembyID(crow.GetCell(j).ToString().Trim());
                        if (headerRow.GetCell(j).ToString() == "學制名稱")
                            dr["DEP_DET_ID"] = Public.GetSchoolSystembyName(crow.GetCell(j).ToString().Trim());
                        if (headerRow.GetCell(j).ToString() == "身份類別")
                            dr["STATUS"] = crow.GetCell(j).ToString();
                        if (headerRow.GetCell(j).ToString() == "年級")
                        {
                            int GRADE;
                            int.TryParse(crow.GetCell(j).ToString(), out GRADE);
                            dr["GRADE"] = GRADE;
                        }
                        if (headerRow.GetCell(j).ToString() == "性別")
                            dr["GENDER"] = crow.GetCell(j).ToString();

                        //轉學生(男)	轉學生(女)	延畢生(男)	延畢生(女)	全學年均在國外(男)	全學年均在國外(女)

                        if (headerRow.GetCell(j).ToString().Trim() == "男")
                            InsertDataRow(headerRow.GetCell(j).ToString().Trim(), crow.GetCell(j).ToString(), dr, ref dt);
                        if (headerRow.GetCell(j).ToString().Trim() == "女")
                            InsertDataRow(headerRow.GetCell(j).ToString().Trim(), crow.GetCell(j).ToString(), dr, ref dt);
                        if (headerRow.GetCell(j).ToString().Trim() == "轉學生(男)")
                            InsertDataRow(headerRow.GetCell(j).ToString().Trim(), crow.GetCell(j).ToString(), dr, ref dt);
                        if (headerRow.GetCell(j).ToString().Trim() == "轉學生(女)")
                            InsertDataRow(headerRow.GetCell(j).ToString().Trim(), crow.GetCell(j).ToString(), dr, ref dt);
                        if (headerRow.GetCell(j).ToString().Trim() == "延畢生(男)")
                            InsertDataRow(headerRow.GetCell(j).ToString().Trim(), crow.GetCell(j).ToString(), dr, ref dt);
                        if (headerRow.GetCell(j).ToString().Trim() == "延畢生(女)")
                            InsertDataRow(headerRow.GetCell(j).ToString().Trim(), crow.GetCell(j).ToString(), dr, ref dt);
                        if (headerRow.GetCell(j).ToString().Trim() == "全學年均在國外(男)")
                            InsertDataRow(headerRow.GetCell(j).ToString().Trim(), crow.GetCell(j).ToString(), dr, ref dt);
                        if (headerRow.GetCell(j).ToString().Trim() == "全學年均在國外(女)")
                            InsertDataRow(headerRow.GetCell(j).ToString().Trim(), crow.GetCell(j).ToString(), dr, ref dt);
                        //if (headerRow.GetCell(j).ToString() == "男")
                        //{
                        //    int Count;
                        //    int.TryParse(crow.GetCell(j).ToString(), out Count);
                        //    dr["COUNT"] = Count;
                        //    if (headerRow.GetCell(j).ToString().Contains('男'))
                        //        dr["GENDER"] = "Male";
                        //    if (headerRow.GetCell(j).ToString().Contains('女'))
                        //        dr["GENDER"] = "Female";
                        //    if (headerRow.GetCell(j).ToString().Contains("轉學"))
                        //    {
                        //        dr["STATUS"] = "Transfer";
                        //    }
                        //    else if (headerRow.GetCell(j).ToString().Contains("延畢"))
                        //    {
                        //        dr["STATUS"] = "Delay";
                        //    }
                        //    else if (headerRow.GetCell(j).ToString().Contains("國外"))
                        //    {
                        //        dr["STATUS"] = "Abroad";
                        //    }
                        //    else
                        //    {
                        //        dr["STATUS"] = "Normal";
                        //    }
                        //}
                    }
                }

                if (string.IsNullOrEmpty(dr["UNIVERSITY_KEY"].ToString()))
                {
                    //                     if (!string.IsNullOrEmpty(dr["UNIVERSITY_ID"].ToString().Trim()) && int.Parse(dr["COUNT"].ToString()) > 0)
                    //                    {
                    //                        DataRow[] drold = dt.Select(string.Format(@"UNIVERSITY_ID='{0}' AND DEPARTMENT_ID='{1}' AND
                    //DEP_DET_ID='{2}' AND STATUS='{3}' AND GRADE='{4}' AND GENDER='{5}'  AND DEPARTMENT_NAME='{6}'"
                    //                           , dr["UNIVERSITY_ID"].ToString(), dr["DEPARTMENT_ID"].ToString(), dr["DEP_DET_ID"].ToString()
                    //                           , dr["STATUS"].ToString(), dr["GRADE"].ToString(), dr["GENDER"].ToString(), dr["DEPARTMENT_NAME"].ToString()));
                    //                        if (drold.Length > 0)
                    //                            drold[0]["COUNT"] = int.Parse(drold[0]["COUNT"].ToString()) + int.Parse(dr["COUNT"].ToString());
                    //                        else
                    //                            dt.Rows.Add(dr);
                    //                    }
                    if (!inputErrorUniversityList.Contains(dr["UNIVERSITY_ID"].ToString()))
                    {
                        inputErrorUniversityList.Add(dr["UNIVERSITY_ID"].ToString());
                        Console.WriteLine(string.Format(@"學校代碼：{0}；學校名稱：{1}", dr["UNIVERSITY_ID"].ToString(), dr["UNIVERSITY_NAME"].ToString()));
                    }
                }
                //if (TempUniName == string.Empty)
                //    TempUniName = UniName;
                //else if (TempUniName != string.Empty && TempUniName != UniName)
                //{
                //    if (dt.Rows.Count > 0)
                //        SqlExecute(dt);
                //    dt.Rows.Clear();
                //    TempUniName = UniName;
                //}
                //if (!string.IsNullOrEmpty(dr["UNIVERSITY_ID"].ToString().Trim()) && int.Parse(dr["COUNT"].ToString()) > 0)
                //{
                //    dt.Rows.Add(dr);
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
                string Sql = string.Format(@"
INSERT INTO SYS_RPT_STUDENT1
(RPT_KEY,RPT_SERIAL_KEY,RPT_MST_KEY,SEMESTER
,UNIVERSITY_KEY,DEPARTMENT_ID,DEPARTMENT_KEY,DEP_DET_KEY,STATUS
,GRADE,GENDER,COUNT,ACTIVE,TRX_DATE,TRX_USER_KEY,TRX_USER_SERIAL_KEY,ISCED_ID)
VALUES
('{0}','{1}','{2}','{3}','{4}','{5}','{6}','{7}','{8}','{9}','{10}','{11}','{12}','{13}','{14}','{15}','{16}')"
                    , key[i].Replace('[', ' ').Replace(']', ' ').Trim(), 1, Mstkey, dr["SEMESTER"], dr["UNIVERSITY_KEY"], dr["DEPARTMENT_ID"], dr["DEPARTMENT_NAME"], dr["DEP_DET_ID"], dr["STATUS"]
                    , dr["GRADE"], dr["GENDER"], dr["COUNT"], 'N', DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss"), "0000001", 1, dr["ISCED_ID"].ToString());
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
            obj.Columns.Add("DEPARTMENT_KEY");
            obj.Columns.Add("ISCED_ID");
            obj.Columns.Add("DEPARTMENT_ID");
            obj.Columns.Add("DEPARTMENT_NAME");
            obj.Columns.Add("GROUP_ID");
            obj.Columns.Add("GROUP_NAME");
            obj.Columns.Add("DEP_DET_ID");
            obj.Columns.Add("STATUS");
            obj.Columns.Add("GRADE");
            obj.Columns.Add("GENDER");
            obj.Columns.Add("COUNT", typeof(int));
            return obj;
        }
    }
}