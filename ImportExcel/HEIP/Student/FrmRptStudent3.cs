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
    public partial class FrmRptStudent3 : BaseForm, ImportAction
    {
        public string strYear = string.Empty;
        public string strSemester = string.Empty;
        public string strStatus = string.Empty;
        public string UniName = string.Empty;
        public string TempUniName = string.Empty;
        public Dictionary<string, string> DynamicArgList;
        XSSFWorkbook workbook;
        ISheet ISheet;
        public FrmRptStudent3()
        {
            InitializeComponent();
        }
        public FrmRptStudent3(string strGet)
        {
            InitializeComponent();
            base.BaseData = Data();
            this.strAuto = strGet;
        }
        private void FrmRptStudent3_Load(object sender, EventArgs e)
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
            for (int i = startRowCnt; i < ISheet.LastRowNum + 1; i++)
            {
                DataRow dr = dt.NewRow();
                IRow crow = ISheet.GetRow(i);
                IRow headerRow = ISheet.GetRow(0);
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
                            dr["SEMESTER"] = crow.GetCell(j).ToString();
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
                        if (headerRow.GetCell(j).ToString().Trim() == "科系代碼")
                        {
                            dr["DEPARTMENT_ID"] = crow.GetCell(j).ToString();
                        }
                        if (headerRow.GetCell(j).ToString() == "科系名稱")
                            dr["DEPARTMENT_NAME"] = crow.GetCell(j).ToString();
                        if (headerRow.GetCell(j).ToString() == "群組代碼")
                            dr["GROUP_ID"] = crow.GetCell(j).ToString();
                        if (headerRow.GetCell(j).ToString() == "群組名稱")
                            dr["GROUP_NAME"] = crow.GetCell(j).ToString();
                        //if (headerRow.GetCell(j).ToString().Trim() == "學制代碼")
                        //    dr["DEP_DET_ID"] = Public.GetSchoolSystembyID(crow.GetCell(j).ToString().Trim());
                        if (headerRow.GetCell(j).ToString().Trim() == "等級別")
                        {
                            switch (crow.GetCell(j).ToString().Trim())
                            {
                                case "B":
                                    dr["DEP_DET_ID"] = "000169";
                                    break;
                                case "C":
                                    dr["DEP_DET_ID"] = "000185";
                                    break;
                                case "D":
                                    dr["DEP_DET_ID"] = "000181";
                                    break;
                                case "M":
                                    dr["DEP_DET_ID"] = "000178";
                                    break;
                                case "5":
                                    dr["DEP_DET_ID"] = "000183";
                                    break;
                            }
                            //dr["DEP_DET_ID"] = crow.GetCell(j).ToString().Trim();
                        }
                            
                        if (headerRow.GetCell(j).ToString().Trim() == "學制名稱")
                            dr["DEP_DET_ID"] = Public.GetSchoolSystembyName(crow.GetCell(j).ToString().Trim());
                        if (headerRow.GetCell(j).ToString() == "身份類別")
                            dr["STATUS"] = crow.GetCell(j).ToString();
                        if (headerRow.GetCell(j).ToString() == "入學方式")
                            dr["MATRICULATION"] = int.Parse(crow.GetCell(j).ToString());
                        if (headerRow.GetCell(j).ToString() == "國別代碼")
                            dr["COLONY"] = crow.GetCell(j).ToString().Trim();
                        //if (headerRow.GetCell(j).ToString() == "國別名稱")
                        //    dr["COLONY"] = Public.GetNationid(crow.GetCell(j).ToString().Trim());
                        if (headerRow.GetCell(j).ToString() == "年級")
                            dr["GRADE"] = int.Parse(crow.GetCell(j).ToString());
                        if (headerRow.GetCell(j).ToString() == "性別")
                            dr["GENDER"] = crow.GetCell(j).ToString();
                        if (headerRow.GetCell(j).ToString() == "類別")
                        {
                            switch(crow.GetCell(j).ToString().Trim())
                            {
                                case "A":
                                    dr["STATUS"] = "Overseas";
                                    break;
                                case "B":
                                    dr["STATUS"] = "HK";
                                    break;
                                case "C":
                                    dr["STATUS"] = "China";
                                    break;
                                case "大陸地區來臺學生":
                                    dr["STATUS"] = "China";
                                    break;
                            }
                        }
                        dr["MATRICULATION"] = 2;
                        if (headerRow.GetCell(j).ToString().Trim() == "男")
                        {
                            int Count = 0;
                            int.TryParse(crow.GetCell(j).ToString().Trim(), out Count);
                            dr["COUNT"] = Count;
                            if (headerRow.GetCell(j).ToString().Trim().Contains("男"))
                                dr["GENDER"] = "Male";
                            else
                                dr["GENDER"] = "Female";
                            DataRow newdr = dt.NewRow();
                            newdr.ItemArray = dr.ItemArray;
                            //dt.Rows.Add(newdr);

                            if (!string.IsNullOrEmpty(dr["UNIVERSITY_ID"].ToString().Trim()) && int.Parse(dr["COUNT"].ToString()) > 0)
                            {
                                DataRow[] drold = dt.Select(string.Format(@"UNIVERSITY_ID='{0}' AND DEPARTMENT_NAME='{1}' AND DEP_DET_ID='{2}' AND STATUS='{3}' AND GRADE='{4}' AND GENDER='{5}' AND MATRICULATION='{6}' AND COLONY='{7}'"
                                    , dr["UNIVERSITY_ID"].ToString(), dr["DEPARTMENT_NAME"].ToString(), dr["DEP_DET_ID"].ToString(), dr["STATUS"].ToString()
                                    , dr["GRADE"].ToString(), dr["GENDER"].ToString(), dr["MATRICULATION"].ToString(), dr["COLONY"].ToString()));
                                if (drold.Length > 0)
                                    drold[0]["COUNT"] = int.Parse(drold[0]["COUNT"].ToString()) + int.Parse(dr["COUNT"].ToString());
                                else
                                    dt.Rows.Add(newdr);
                            }
                        }
                        if (headerRow.GetCell(j).ToString().Trim() == "女")
                        {
                            int Count = 0;
                            int.TryParse(crow.GetCell(j).ToString().Trim(), out Count);
                            dr["COUNT"] = Count;
                            if (headerRow.GetCell(j).ToString().Trim().Contains("男"))
                                dr["GENDER"] = "Male";
                            else
                                dr["GENDER"] = "Female";
                            DataRow newdr = dt.NewRow();
                            newdr.ItemArray = dr.ItemArray;
                            //dt.Rows.Add(newdr);
                            if (!string.IsNullOrEmpty(dr["UNIVERSITY_ID"].ToString().Trim()) && int.Parse(dr["COUNT"].ToString()) > 0)
                            {
                                DataRow[] drold = dt.Select(string.Format(@"UNIVERSITY_ID='{0}' AND DEPARTMENT_NAME='{1}' AND DEP_DET_ID='{2}' AND STATUS='{3}' AND GRADE='{4}' AND GENDER='{5}' AND MATRICULATION='{6}' AND COLONY='{7}'"
                                    , dr["UNIVERSITY_ID"].ToString(), dr["DEPARTMENT_NAME"].ToString(), dr["DEP_DET_ID"].ToString(), dr["STATUS"].ToString()
                                    , dr["GRADE"].ToString(), dr["GENDER"].ToString(), dr["MATRICULATION"].ToString(), dr["COLONY"].ToString()));
                                if (drold.Length > 0)
                                    drold[0]["COUNT"] = int.Parse(drold[0]["COUNT"].ToString()) + int.Parse(dr["COUNT"].ToString());
                                else
                                    dt.Rows.Add(newdr);
                            }
                        }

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
                     
                    }
                }
                //if (!string.IsNullOrEmpty(dr["UNIVERSITY_ID"].ToString().Trim()) && int.Parse(dr["COUNT"].ToString()) > 0)
                //{
                //    DataRow[] drold = dt.Select(string.Format(@"UNIVERSITY_ID='{0}' AND DEPARTMENT_NAME='{1}' AND DEP_DET_ID='{2}' AND STATUS='{3}' AND GRADE='{4}' AND GENDER='{5}' AND MATRICULATION='{6}' AND COLONY='{7}'"
                //        , dr["UNIVERSITY_ID"].ToString(), dr["DEPARTMENT_NAME"].ToString(), dr["DEP_DET_ID"].ToString(), dr["STATUS"].ToString()
                //        , dr["GRADE"].ToString(), dr["GENDER"].ToString(), dr["MATRICULATION"].ToString(), dr["COLONY"].ToString()));
                //    if (drold.Length > 0)
                //        drold[0]["COUNT"] = int.Parse(drold[0]["COUNT"].ToString()) + int.Parse(dr["COUNT"].ToString());
                //    else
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
INSERT INTO SYS_RPT_STUDENT3
(RPT_KEY,RPT_SERIAL_KEY,RPT_MST_KEY,SEMESTER
,UNIVERSITY_KEY,DEPARTMENT_ID,DEPARTMENT_NAME,DEP_DET_ID,STATUS
,GRADE,COLONY,MATRICULATION,GENDER,COUNT,ACTIVE,TRX_DATE,TRX_USER_KEY,TRX_USER_SERIAL_KEY)
VALUES
('{0}','{1}','{2}','{3}','{4}','{5}','{6}','{7}','{8}','{9}','{10}','{11}','{12}','{13}','{14}','{15}','{16}','{17}')"
                    , key[i], 1, Mstkey, dr["SEMESTER"], dr["UNIVERSITY_KEY"], dr["DEPARTMENT_ID"], dr["DEPARTMENT_NAME"], dr["DEP_DET_ID"], dr["STATUS"]
                    , dr["GRADE"], dr["COLONY"], dr["MATRICULATION"], dr["GENDER"], dr["COUNT"], 'N', DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss"), "0000001", 1);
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
            obj.Columns.Add("DEPARTMENT_ID");
            obj.Columns.Add("DEPARTMENT_NAME");
            obj.Columns.Add("GROUP_ID");
            obj.Columns.Add("GROUP_NAME");
            obj.Columns.Add("DEP_DET_ID");
            obj.Columns.Add("STATUS");
            obj.Columns.Add("COLONY");
            obj.Columns.Add("MATRICULATION");
            obj.Columns.Add("GRADE");
            obj.Columns.Add("GENDER");
            obj.Columns.Add("COUNT", typeof(int));
            return obj;
        }
    }
}
