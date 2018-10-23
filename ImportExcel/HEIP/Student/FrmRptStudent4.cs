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
    public partial class FrmRptStudent4 : BaseForm
    {
        public string strYear = string.Empty;
        public string strSemester = string.Empty;
        public string strStatus = string.Empty;
        public Dictionary<string, string> DynamicArgList;
        XSSFWorkbook workbook;
        ISheet ISheet;
        public FrmRptStudent4()
        {
            InitializeComponent();
        }

        public FrmRptStudent4(string strGet)
        {
            InitializeComponent();
            this.strAuto = strGet;
        }

        private void FrmRptStudent4_Load(object sender, EventArgs e)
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
        public DataTable Student2()
        {
            DataTable obj = new DataTable();
            obj.Columns.Add("YEAR");
            obj.Columns.Add("SEMESTER");
            obj.Columns.Add("UNIVERSITY_KEY");
            obj.Columns.Add("UNIVERSITY_ID");
            obj.Columns.Add("UNIVERSITY_NAME");
            obj.Columns.Add("DEPARTMENT_KEY");
            obj.Columns.Add("DEPARTMENT_ID");
            obj.Columns.Add("DEPARTMENT_NAME");
            obj.Columns.Add("LEVEL");
            obj.Columns.Add("DNS");
            obj.Columns.Add("CONTINENT");
            obj.Columns.Add("AREA");
            obj.Columns.Add("ABROAD_KIND");
            obj.Columns.Add("GRADE");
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

                    DataTable table = Student2();
                    if (ISheet == null)
                        continue;
                    StudentImport(ISheet, ref table);
                }


                workbook = null;
                ISheet = null;
            }
            return true;
        }
        public string UniName = string.Empty;
        public string TempUniName = string.Empty;
        public bool StudentImport(ISheet Sheet, ref DataTable dt)
        {
            int startRowCnt = 1;
            //if (!GetFirstRowData(ref ISheet))
            //{
            //    return false;
            //}
            string SheetName = ISheet.SheetName;
            string strYear = string.Empty;
            string GradeCol = string.Empty;
            string GradeValue = string.Empty;
            string GenderCol = string.Empty;
            string GenderValue = string.Empty;
            foreach (string a in DynamicArgList.Keys)
            {
                if (a.Contains("年級") || a.Contains("延修"))
                {
                    GradeCol = a;
                    GradeValue = DynamicArgList[a].ToString();
                }
                else
                {
                    GenderCol = a;
                    GenderValue = DynamicArgList[a].ToString();
                }
            }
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
                        if (headerRow.GetCell(j).ToString() == "學年度")
                        {
                            dr["YEAR"] = crow.GetCell(j).ToString();
                        }
                        if (headerRow.GetCell(j).ToString() == "學期")
                        {
                            dr["SEMESTER"] = crow.GetCell(j).ToString();
                        }
                        if (headerRow.GetCell(j).ToString().Trim() == "學校代碼")
                        {
                            dr["UNIVERSITY_ID"] = crow.GetCell(j).ToString().PadLeft(4, '0');
                            dr["UNIVERSITY_KEY"] = Public.GetUniversityKey(dr["UNIVERSITY_ID"].ToString());
                        }
                        if (headerRow.GetCell(j).ToString().Trim() == "學校名稱")
                        {
                            dr["UNIVERSITY_NAME"] = crow.GetCell(j).ToString();
                            UniName = crow.GetCell(j).ToString();
                        }
                        if (headerRow.GetCell(j).ToString().Trim() == "科系代碼")
                        {
                            dr["DEPARTMENT_ID"] = crow.GetCell(j).ToString();
                        }
                        if (headerRow.GetCell(j).ToString().Trim() == "科系名稱")
                        {
                            dr["DEPARTMENT_NAME"] = crow.GetCell(j).ToString();
                        }
                        if (headerRow.GetCell(j).ToString().Trim() == "日夜別")
                        {
                            dr["DNS"] = crow.GetCell(j).ToString();
                        }
                        if (headerRow.GetCell(j).ToString().Trim() == "等級別")
                        {
                            dr["LEVEL"] = crow.GetCell(j).ToString();
                        }
                        if (headerRow.GetCell(j).ToString().Trim() == "國別代碼")
                            dr["AREA"] = crow.GetCell(j).ToString();
                        if (headerRow.GetCell(j).ToString().Trim() == "類別")
                            switch (crow.GetCell(j).ToString())
                            {
                                case "A":
                                    dr["ABROAD_KIND"] ="Foreign" ;
                                    break;
                                case "B":
                                    dr["ABROAD_KIND"] = "Domestic";
                                    break;
                                case "C":
                                    dr["ABROAD_KIND"] = "Aborad";
                                    break;
                            }
                            
                        if (headerRow.GetCell(j).ToString().Trim() == "性別")
                            dr["GENDER"] = Public.GetCombolist_DataID(crow.GetCell(j).ToString(), "GENDER");

                        if (headerRow.GetCell(j).ToString().Trim() == "一年級男")
                        {
                            int Count = 0;
                            int.TryParse(crow.GetCell(j).ToString().Trim(), out Count);
                            dr["COUNT"] = Count;
                            dr["GRADE"] = 1;
                            if (headerRow.GetCell(j).ToString().Trim().Contains("男"))
                                dr["GENDER"] = "Male";
                            else
                                dr["GENDER"] = "Female";
                            DataRow newdr = dt.NewRow();
                            newdr.ItemArray = dr.ItemArray;
                            dt.Rows.Add(newdr);
                        }
                        if (headerRow.GetCell(j).ToString().Trim() == "一年級女")
                        {
                            int Count = 0;
                            int.TryParse(crow.GetCell(j).ToString().Trim(), out Count);
                            dr["COUNT"] = Count;
                            dr["GRADE"] = 1;
                            if (headerRow.GetCell(j).ToString().Trim().Contains("男"))
                                dr["GENDER"] = "Male";
                            else
                                dr["GENDER"] = "Female";
                            DataRow newdr = dt.NewRow();
                            newdr.ItemArray = dr.ItemArray;
                            dt.Rows.Add(newdr);
                        }

                        if (headerRow.GetCell(j).ToString().Trim() == "二年級男")
                        {
                            int Count = 0;
                            int.TryParse(crow.GetCell(j).ToString().Trim(), out Count);
                            dr["COUNT"] = Count;
                            dr["GRADE"] = 2;
                            if (headerRow.GetCell(j).ToString().Trim().Contains("男"))
                                dr["GENDER"] = "Male";
                            else
                                dr["GENDER"] = "Female";
                            DataRow newdr = dt.NewRow();
                            newdr.ItemArray = dr.ItemArray;
                            dt.Rows.Add(newdr);
                        }
                        if (headerRow.GetCell(j).ToString().Trim() == "二年級女")
                        {
                            int Count = 0;
                            int.TryParse(crow.GetCell(j).ToString().Trim(), out Count);
                            dr["COUNT"] = Count;
                            dr["GRADE"] = 2;
                            if (headerRow.GetCell(j).ToString().Trim().Contains("男"))
                                dr["GENDER"] = "Male";
                            else
                                dr["GENDER"] = "Female";
                            DataRow newdr = dt.NewRow();
                            newdr.ItemArray = dr.ItemArray;
                            dt.Rows.Add(newdr);
                        }

                        if (headerRow.GetCell(j).ToString().Trim() == "三年級男")
                        {
                            int Count = 0;
                            int.TryParse(crow.GetCell(j).ToString().Trim(), out Count);
                            dr["COUNT"] = Count;
                            dr["GRADE"] = 3;
                            if (headerRow.GetCell(j).ToString().Trim().Contains("男"))
                                dr["GENDER"] = "Male";
                            else
                                dr["GENDER"] = "Female";
                            DataRow newdr = dt.NewRow();
                            newdr.ItemArray = dr.ItemArray;
                            dt.Rows.Add(newdr);
                        }
                        if (headerRow.GetCell(j).ToString().Trim() == "三年級女")
                        {
                            int Count = 0;
                            int.TryParse(crow.GetCell(j).ToString().Trim(), out Count);
                            dr["COUNT"] = Count;
                            dr["GRADE"] = 3;
                            if (headerRow.GetCell(j).ToString().Trim().Contains("男"))
                                dr["GENDER"] = "Male";
                            else
                                dr["GENDER"] = "Female";
                            DataRow newdr = dt.NewRow();
                            newdr.ItemArray = dr.ItemArray;
                            dt.Rows.Add(newdr);
                        }

                        if (headerRow.GetCell(j).ToString().Trim() == "四年級男")
                        {
                            int Count = 0;
                            int.TryParse(crow.GetCell(j).ToString().Trim(), out Count);
                            dr["COUNT"] = Count;
                            dr["GRADE"] = 4;
                            if (headerRow.GetCell(j).ToString().Trim().Contains("男"))
                                dr["GENDER"] = "Male";
                            else
                                dr["GENDER"] = "Female";
                            DataRow newdr = dt.NewRow();
                            newdr.ItemArray = dr.ItemArray;
                            dt.Rows.Add(newdr);
                        }
                        if (headerRow.GetCell(j).ToString().Trim() == "四年級女")
                        {
                            int Count = 0;
                            int.TryParse(crow.GetCell(j).ToString().Trim(), out Count);
                            dr["COUNT"] = Count;
                            dr["GRADE"] = 4;
                            if (headerRow.GetCell(j).ToString().Trim().Contains("男"))
                                dr["GENDER"] = "Male";
                            else
                                dr["GENDER"] = "Female";
                            DataRow newdr = dt.NewRow();
                            newdr.ItemArray = dr.ItemArray;
                            dt.Rows.Add(newdr);
                        }

                        if (headerRow.GetCell(j).ToString().Trim() == "五年級男")
                        {
                            int Count = 0;
                            int.TryParse(crow.GetCell(j).ToString().Trim(), out Count);
                            dr["COUNT"] = Count;
                            dr["GRADE"] = 5;
                            if (headerRow.GetCell(j).ToString().Trim().Contains("男"))
                                dr["GENDER"] = "Male";
                            else
                                dr["GENDER"] = "Female";
                            DataRow newdr = dt.NewRow();
                            newdr.ItemArray = dr.ItemArray;
                            dt.Rows.Add(newdr);
                        }
                        if (headerRow.GetCell(j).ToString().Trim() == "五年級女")
                        {
                            int Count = 0;
                            int.TryParse(crow.GetCell(j).ToString().Trim(), out Count);
                            dr["COUNT"] = Count;
                            dr["GRADE"] = 5;
                            if (headerRow.GetCell(j).ToString().Trim().Contains("男"))
                                dr["GENDER"] = "Male";
                            else
                                dr["GENDER"] = "Female";
                            DataRow newdr = dt.NewRow();
                            newdr.ItemArray = dr.ItemArray;
                            dt.Rows.Add(newdr);
                        }

                        if (headerRow.GetCell(j).ToString().Trim() == "六年級男")
                        {
                            int Count = 0;
                            int.TryParse(crow.GetCell(j).ToString().Trim(), out Count);
                            dr["COUNT"] = Count;
                            dr["GRADE"] = 6;
                            if (headerRow.GetCell(j).ToString().Trim().Contains("男"))
                                dr["GENDER"] = "Male";
                            else
                                dr["GENDER"] = "Female";
                            DataRow newdr = dt.NewRow();
                            newdr.ItemArray = dr.ItemArray;
                            dt.Rows.Add(newdr);
                        }
                        if (headerRow.GetCell(j).ToString().Trim() == "六年級女")
                        {
                            int Count = 0;
                            int.TryParse(crow.GetCell(j).ToString().Trim(), out Count);
                            dr["COUNT"] = Count;
                            dr["GRADE"] = 6;
                            if (headerRow.GetCell(j).ToString().Trim().Contains("男"))
                                dr["GENDER"] = "Male";
                            else
                                dr["GENDER"] = "Female";
                            DataRow newdr = dt.NewRow();
                            newdr.ItemArray = dr.ItemArray;
                            dt.Rows.Add(newdr);
                        }

                        if (headerRow.GetCell(j).ToString().Trim() == "七年級男")
                        {
                            int Count = 0;
                            int.TryParse(crow.GetCell(j).ToString().Trim(), out Count);
                            dr["COUNT"] = Count;
                            dr["GRADE"] = 7;
                            if (headerRow.GetCell(j).ToString().Trim().Contains("男"))
                                dr["GENDER"] = "Male";
                            else
                                dr["GENDER"] = "Female";
                            DataRow newdr = dt.NewRow();
                            newdr.ItemArray = dr.ItemArray;
                            dt.Rows.Add(newdr);
                        }
                        if (headerRow.GetCell(j).ToString().Trim() == "七年級女")
                        {
                            int Count = 0;
                            int.TryParse(crow.GetCell(j).ToString().Trim(), out Count);
                            dr["COUNT"] = Count;
                            dr["GRADE"] = 7;
                            if (headerRow.GetCell(j).ToString().Trim().Contains("男"))
                                dr["GENDER"] = "Male";
                            else
                                dr["GENDER"] = "Female";
                            DataRow newdr = dt.NewRow();
                            newdr.ItemArray = dr.ItemArray;
                            dt.Rows.Add(newdr);
                        }

                        if (headerRow.GetCell(j).ToString().Trim() == "延修生男")
                        {
                            int Count = 0;
                            int.TryParse(crow.GetCell(j).ToString().Trim(), out Count);
                            dr["COUNT"] = Count;
                            dr["GRADE"] = 0;
                            if (headerRow.GetCell(j).ToString().Trim().Contains("男"))
                                dr["GENDER"] = "Male";
                            else
                                dr["GENDER"] = "Female";
                            DataRow newdr = dt.NewRow();
                            newdr.ItemArray = dr.ItemArray;
                            dt.Rows.Add(newdr);
                        }
                        if (headerRow.GetCell(j).ToString().Trim() == "延修生女")
                        {
                            int Count = 0;
                            int.TryParse(crow.GetCell(j).ToString().Trim(), out Count);
                            dr["COUNT"] = Count;
                            dr["GRADE"] = 0;
                            if (headerRow.GetCell(j).ToString().Trim().Contains("男"))
                                dr["GENDER"] = "Male";
                            else
                                dr["GENDER"] = "Female";
                            DataRow newdr = dt.NewRow();
                            newdr.ItemArray = dr.ItemArray;
                            dt.Rows.Add(newdr);
                        }

                        //if (headerRow.GetCell(j).ToString().Trim() == "上學年度男畢業生")
                        //{
                        //    dr["YEAR"] = int.Parse(dr["YEAR"].ToString()) - 1;
                        //    int Count = 0;
                        //    int.TryParse(crow.GetCell(j).ToString().Trim(), out Count);
                        //    dr["COUNT"] = Count;
                        //    dr["GRADE"] = "G";
                        //    if (headerRow.GetCell(j).ToString().Trim().Contains("男"))
                        //        dr["GENDER"] = "Male";
                        //    else
                        //        dr["GENDER"] = "Female";
                        //    DataRow newdr = dt.NewRow();
                        //    newdr.ItemArray = dr.ItemArray;
                        //    dt.Rows.Add(newdr);
                        //}
                        //if (headerRow.GetCell(j).ToString().Trim() == "上學年度女畢業生")
                        //{
                        //    dr["YEAR"] = int.Parse(dr["YEAR"].ToString()) - 1;
                        //    int Count = 0;
                        //    int.TryParse(crow.GetCell(j).ToString().Trim(), out Count);
                        //    dr["COUNT"] = Count;
                        //    dr["GRADE"] = "G";
                        //    if (headerRow.GetCell(j).ToString().Trim().Contains("男"))
                        //        dr["GENDER"] = "Male";
                        //    else
                        //        dr["GENDER"] = "Female";
                        //    DataRow newdr = dt.NewRow();
                        //    newdr.ItemArray = dr.ItemArray;
                        //    dt.Rows.Add(newdr);
                        //}
                        //if (headerRow.GetCell(j).ToString().Trim() == "畢業生女")
                        //{
                        //    dr["GRADE"] ="G";
                        //    if (headerRow.GetCell(j).ToString().Trim().Contains("男"))
                        //        dr["GENDER"] = "Male";
                        //    else
                        //        dr["GENDER"] = "Female";
                        //    int Count;
                        //    int.TryParse(crow.GetCell(j).ToString().Trim(), out Count);
                        //    dr["COUNT"] = Count;
                        //}
                        //if (headerRow.GetCell(j).ToString().Trim() == "")
                        //    dr["TOTAL_COUNT"] = int.Parse(crow.GetCell(j).ToString().Trim());
                    }
                }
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
            string Mstkey = Public.GetRptMstKey(data.Rows[0]["YEAR"].ToString(), data.Rows[0]["SEMESTER"].ToString());
            List<string> lstsql = new List<string>();
            string[] key = IPEntities.GetsysKey("SEQ_RPT", data.Rows.Count);
            int i = 0;
            foreach (DataRow dr in data.Rows)
            {

                //string key = Agent_Conn.ActiveucClient.GetHexKey(Agent_Conn.ActiveucClient.GetSysKey("SEQ_RPT"));


                string Sql = string.Format(@"
INSERT INTO SYS_RPT_STUDENT4
(RPT_KEY,RPT_SERIAL_KEY,RPT_MST_KEY
,UNIVERSITY_KEY,DEPARTMENT_ID,DEPARTMENT_NAME
,LEVEL,DNS,CONTINENT,AREA,ABROAD_KIND,GRADE,GENDER,COUNT
,ACTIVE,TRX_DATE,TRX_USER_KEY,TRX_USER_SERIAL_KEY)
VALUES
('{0}','{1}','{2}','{3}','{4}','{5}','{6}','{7}','{8}','{9}','{10}','{11}','{12}','{13}','{14}','{15}','{16}','{17}')"
                    , key[i], 1, Mstkey, dr["UNIVERSITY_KEY"], dr["DEPARTMENT_ID"], dr["DEPARTMENT_NAME"], dr["LEVEL"]
                    , dr["DNS"], dr["CONTINENT"], dr["AREA"], dr["ABROAD_KIND"], dr["GRADE"], dr["GENDER"], dr["COUNT"]
                    , 'N', DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss"), "0000001", 1);
                lstsql.Add(Sql);
                i++;
            }
            string Error = string.Empty;
            Agent_Conn.ActiveucClient.SQLExec(lstsql.ToArray(), out Error);
        }
    }
}
