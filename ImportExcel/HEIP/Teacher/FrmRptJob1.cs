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
    public partial class FrmRptJob1 : BaseForm, ImportAction
    {
        public string strYear = string.Empty;
        public string strSemester = string.Empty;
        public string strStatus = string.Empty;
        public string UniName = string.Empty;
        public string TempUniName = string.Empty;
        public Dictionary<string, string> DynamicArgList;
        XSSFWorkbook workbook;
        ISheet ISheet;

        public FrmRptJob1()
        {
            InitializeComponent();
        }
        public FrmRptJob1(string strGet)
        {
            InitializeComponent();
            this.strAuto = strGet;
        }

        private void FrmRptJob1_Load(object sender, EventArgs e)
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
                    StudentImport(ISheet, ref table);
                }


                workbook = null;
                ISheet = null;
            }
            return true;
        }

        public bool StudentImport(ISheet ISheet, ref DataTable dt)
        {
            int startRowCnt = 1;
            //if (!GetFirstRowData(ref ISheet))
            //{
            //    return false;
            //}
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
                        if (headerRow.GetCell(j).ToString() == "學年度")
                        {
                            dr["YEAR"] = "105";
                            dr["SEMESTER"] = "0";
                        }
                        dr["YEAR"] = "106";
                        dr["SEMESTER"] = "1";
                        if (headerRow.GetCell(j).ToString().Trim() == "學校代碼")
                        {
                            dr["UNIVERSITY_ID"] = crow.GetCell(j).ToString().PadLeft(4, '0');
                            dr["UNIVERSITY_KEY"] = Public.GetUniversityKey(dr["UNIVERSITY_ID"].ToString());
                        }
                        if (headerRow.GetCell(j).ToString().Trim() == "日夜別")
                        {
                            dr["DNS"] = crow.GetCell(j).ToString();
                        }
                        dr["HIRE_KIND"] = "Dispatch";

                        //if (headerRow.GetCell(j).ToString().Trim() == "類別")
                        //{
                        //    if (crow.GetCell(j).ToString().Trim().Contains("聘僱"))
                        //        dr["HIRE_KIND"] = "Hire";
                        //    else
                        //        dr["HIRE_KIND"] = "Dispatch";
                        //}
                        if (headerRow.GetCell(j).ToString() == "職員男")
                        {

                            dr["JOB_TYPE"] = "職員";
                            if (headerRow.GetCell(j).ToString().Trim().Contains("男"))
                                dr["GENDER"] = "Male";
                            else
                                dr["GENDER"] = "Female";
                            int COUNT;
                            int.TryParse(crow.GetCell(j).ToString().Trim(), out COUNT);
                            dr["COUNT"] = COUNT;
                            DataRow newdr = dt.NewRow();
                            newdr.ItemArray = dr.ItemArray;
                            dt.Rows.Add(newdr);
                        }
                        if (headerRow.GetCell(j).ToString() == "職員女")
                        {

                            dr["JOB_TYPE"] = "職員";
                            if (headerRow.GetCell(j).ToString().Trim().Contains("男"))
                                dr["GENDER"] = "Male";
                            else
                                dr["GENDER"] = "Female";
                            int COUNT;
                            int.TryParse(crow.GetCell(j).ToString().Trim(), out COUNT);
                            dr["COUNT"] = COUNT;
                            DataRow newdr = dt.NewRow();
                            newdr.ItemArray = dr.ItemArray;
                            dt.Rows.Add(newdr);
                        }

                        if (headerRow.GetCell(j).ToString() == "秘書男")
                        {

                            dr["JOB_TYPE"] = "秘書";
                            if (headerRow.GetCell(j).ToString().Trim().Contains("男"))
                                dr["GENDER"] = "Male";
                            else
                                dr["GENDER"] = "Female";
                            int COUNT;
                            int.TryParse(crow.GetCell(j).ToString().Trim(), out COUNT);
                            dr["COUNT"] = COUNT;
                            DataRow newdr = dt.NewRow();
                            newdr.ItemArray = dr.ItemArray;
                            dt.Rows.Add(newdr);
                        }
                        if (headerRow.GetCell(j).ToString() == "秘書女")
                        {

                            dr["JOB_TYPE"] = "秘書";
                            if (headerRow.GetCell(j).ToString().Trim().Contains("男"))
                                dr["GENDER"] = "Male";
                            else
                                dr["GENDER"] = "Female";
                            int COUNT;
                            int.TryParse(crow.GetCell(j).ToString().Trim(), out COUNT);
                            dr["COUNT"] = COUNT;
                            DataRow newdr = dt.NewRow();
                            newdr.ItemArray = dr.ItemArray;
                            dt.Rows.Add(newdr);
                        }

                        if (headerRow.GetCell(j).ToString() == "教務男")
                        {

                            dr["JOB_TYPE"] = "教務";
                            if (headerRow.GetCell(j).ToString().Trim().Contains("男"))
                                dr["GENDER"] = "Male";
                            else
                                dr["GENDER"] = "Female";
                            int COUNT;
                            int.TryParse(crow.GetCell(j).ToString().Trim(), out COUNT);
                            dr["COUNT"] = COUNT;
                            DataRow newdr = dt.NewRow();
                            newdr.ItemArray = dr.ItemArray;
                            dt.Rows.Add(newdr);
                        }
                        if (headerRow.GetCell(j).ToString() == "教務女")
                        {

                            dr["JOB_TYPE"] = "教務";
                            if (headerRow.GetCell(j).ToString().Trim().Contains("男"))
                                dr["GENDER"] = "Male";
                            else
                                dr["GENDER"] = "Female";
                            int COUNT;
                            int.TryParse(crow.GetCell(j).ToString().Trim(), out COUNT);
                            dr["COUNT"] = COUNT;
                            DataRow newdr = dt.NewRow();
                            newdr.ItemArray = dr.ItemArray;
                            dt.Rows.Add(newdr);
                        }

                        if (headerRow.GetCell(j).ToString() == "學務男")
                        {

                            dr["JOB_TYPE"] = "學務";
                            if (headerRow.GetCell(j).ToString().Trim().Contains("男"))
                                dr["GENDER"] = "Male";
                            else
                                dr["GENDER"] = "Female";
                            int COUNT;
                            int.TryParse(crow.GetCell(j).ToString().Trim(), out COUNT);
                            dr["COUNT"] = COUNT;
                            DataRow newdr = dt.NewRow();
                            newdr.ItemArray = dr.ItemArray;
                            dt.Rows.Add(newdr);
                        }
                        if (headerRow.GetCell(j).ToString() == "學務女")
                        {

                            dr["JOB_TYPE"] = "學務";
                            if (headerRow.GetCell(j).ToString().Trim().Contains("男"))
                                dr["GENDER"] = "Male";
                            else
                                dr["GENDER"] = "Female";
                            int COUNT;
                            int.TryParse(crow.GetCell(j).ToString().Trim(), out COUNT);
                            dr["COUNT"] = COUNT;
                            DataRow newdr = dt.NewRow();
                            newdr.ItemArray = dr.ItemArray;
                            dt.Rows.Add(newdr);
                        }

                        if (headerRow.GetCell(j).ToString() == "總務男")
                        {

                            dr["JOB_TYPE"] = "總務";
                            if (headerRow.GetCell(j).ToString().Trim().Contains("男"))
                                dr["GENDER"] = "Male";
                            else
                                dr["GENDER"] = "Female";
                            int COUNT;
                            int.TryParse(crow.GetCell(j).ToString().Trim(), out COUNT);
                            dr["COUNT"] = COUNT;
                            DataRow newdr = dt.NewRow();
                            newdr.ItemArray = dr.ItemArray;
                            dt.Rows.Add(newdr);
                        }
                        if (headerRow.GetCell(j).ToString() == "總務女")
                        {

                            dr["JOB_TYPE"] = "總務";
                            if (headerRow.GetCell(j).ToString().Trim().Contains("男"))
                                dr["GENDER"] = "Male";
                            else
                                dr["GENDER"] = "Female";
                            int COUNT;
                            int.TryParse(crow.GetCell(j).ToString().Trim(), out COUNT);
                            dr["COUNT"] = COUNT;
                            DataRow newdr = dt.NewRow();
                            newdr.ItemArray = dr.ItemArray;
                            dt.Rows.Add(newdr);
                        }

                        if (headerRow.GetCell(j).ToString() == "會計男")
                        {

                            dr["JOB_TYPE"] = "會計";
                            if (headerRow.GetCell(j).ToString().Trim().Contains("男"))
                                dr["GENDER"] = "Male";
                            else
                                dr["GENDER"] = "Female";
                            int COUNT;
                            int.TryParse(crow.GetCell(j).ToString().Trim(), out COUNT);
                            dr["COUNT"] = COUNT;
                            DataRow newdr = dt.NewRow();
                            newdr.ItemArray = dr.ItemArray;
                            dt.Rows.Add(newdr);
                        }
                        if (headerRow.GetCell(j).ToString() == "會計女")
                        {

                            dr["JOB_TYPE"] = "會計";
                            if (headerRow.GetCell(j).ToString().Trim().Contains("男"))
                                dr["GENDER"] = "Male";
                            else
                                dr["GENDER"] = "Female";
                            int COUNT;
                            int.TryParse(crow.GetCell(j).ToString().Trim(), out COUNT);
                            dr["COUNT"] = COUNT;
                            DataRow newdr = dt.NewRow();
                            newdr.ItemArray = dr.ItemArray;
                            dt.Rows.Add(newdr);
                        }

                        if (headerRow.GetCell(j).ToString() == "人事男")
                        {

                            dr["JOB_TYPE"] = "人事";
                            if (headerRow.GetCell(j).ToString().Trim().Contains("男"))
                                dr["GENDER"] = "Male";
                            else
                                dr["GENDER"] = "Female";
                            int COUNT;
                            int.TryParse(crow.GetCell(j).ToString().Trim(), out COUNT);
                            dr["COUNT"] = COUNT;
                            DataRow newdr = dt.NewRow();
                            newdr.ItemArray = dr.ItemArray;
                            dt.Rows.Add(newdr);
                        }
                        if (headerRow.GetCell(j).ToString() == "人事女")
                        {

                            dr["JOB_TYPE"] = "人事";
                            if (headerRow.GetCell(j).ToString().Trim().Contains("男"))
                                dr["GENDER"] = "Male";
                            else
                                dr["GENDER"] = "Female";
                            int COUNT;
                            int.TryParse(crow.GetCell(j).ToString().Trim(), out COUNT);
                            dr["COUNT"] = COUNT;
                            DataRow newdr = dt.NewRow();
                            newdr.ItemArray = dr.ItemArray;
                            dt.Rows.Add(newdr);
                        }

                        if (headerRow.GetCell(j).ToString() == "圖書管理男")
                        {

                            dr["JOB_TYPE"] = "圖書管理";
                            if (headerRow.GetCell(j).ToString().Trim().Contains("男"))
                                dr["GENDER"] = "Male";
                            else
                                dr["GENDER"] = "Female";
                            int COUNT;
                            int.TryParse(crow.GetCell(j).ToString().Trim(), out COUNT);
                            dr["COUNT"] = COUNT;
                            DataRow newdr = dt.NewRow();
                            newdr.ItemArray = dr.ItemArray;
                            dt.Rows.Add(newdr);
                        }
                        if (headerRow.GetCell(j).ToString() == "圖書管理女")
                        {

                            dr["JOB_TYPE"] = "圖書管理";
                            if (headerRow.GetCell(j).ToString().Trim().Contains("男"))
                                dr["GENDER"] = "Male";
                            else
                                dr["GENDER"] = "Female";
                            int COUNT;
                            int.TryParse(crow.GetCell(j).ToString().Trim(), out COUNT);
                            dr["COUNT"] = COUNT;
                            DataRow newdr = dt.NewRow();
                            newdr.ItemArray = dr.ItemArray;
                            dt.Rows.Add(newdr);
                        }

                        if (headerRow.GetCell(j).ToString() == "體育衛生男")
                        {

                            dr["JOB_TYPE"] = "體育衛生";
                            if (headerRow.GetCell(j).ToString().Trim().Contains("男"))
                                dr["GENDER"] = "Male";
                            else
                                dr["GENDER"] = "Female";
                            int COUNT;
                            int.TryParse(crow.GetCell(j).ToString().Trim(), out COUNT);
                            dr["COUNT"] = COUNT;
                            DataRow newdr = dt.NewRow();
                            newdr.ItemArray = dr.ItemArray;
                            dt.Rows.Add(newdr);
                        }
                        if (headerRow.GetCell(j).ToString() == "體育衛生女")
                        {

                            dr["JOB_TYPE"] = "體育衛生";
                            if (headerRow.GetCell(j).ToString().Trim().Contains("男"))
                                dr["GENDER"] = "Male";
                            else
                                dr["GENDER"] = "Female";
                            int COUNT;
                            int.TryParse(crow.GetCell(j).ToString().Trim(), out COUNT);
                            dr["COUNT"] = COUNT;
                            DataRow newdr = dt.NewRow();
                            newdr.ItemArray = dr.ItemArray;
                            dt.Rows.Add(newdr);
                        }

                        if (headerRow.GetCell(j).ToString() == "產學合作(含育成)男")
                        {

                            dr["JOB_TYPE"] = "產學合作(含育成)";
                            if (headerRow.GetCell(j).ToString().Trim().Contains("男"))
                                dr["GENDER"] = "Male";
                            else
                                dr["GENDER"] = "Female";
                            int COUNT;
                            int.TryParse(crow.GetCell(j).ToString().Trim(), out COUNT);
                            dr["COUNT"] = COUNT;
                            DataRow newdr = dt.NewRow();
                            newdr.ItemArray = dr.ItemArray;
                            dt.Rows.Add(newdr);
                        }
                        if (headerRow.GetCell(j).ToString() == "產學合作(含育成)女")
                        {

                            dr["JOB_TYPE"] = "產學合作(含育成)";
                            if (headerRow.GetCell(j).ToString().Trim().Contains("男"))
                                dr["GENDER"] = "Male";
                            else
                                dr["GENDER"] = "Female";
                            int COUNT;
                            int.TryParse(crow.GetCell(j).ToString().Trim(), out COUNT);
                            dr["COUNT"] = COUNT;
                            DataRow newdr = dt.NewRow();
                            newdr.ItemArray = dr.ItemArray;
                            dt.Rows.Add(newdr);
                        }

                        if (headerRow.GetCell(j).ToString() == "國際交流男")
                        {

                            dr["JOB_TYPE"] = "國際交流";
                            if (headerRow.GetCell(j).ToString().Trim().Contains("男"))
                                dr["GENDER"] = "Male";
                            else
                                dr["GENDER"] = "Female";
                            int COUNT;
                            int.TryParse(crow.GetCell(j).ToString().Trim(), out COUNT);
                            dr["COUNT"] = COUNT;
                            DataRow newdr = dt.NewRow();
                            newdr.ItemArray = dr.ItemArray;
                            dt.Rows.Add(newdr);
                        }
                        if (headerRow.GetCell(j).ToString() == "國際交流女")
                        {

                            dr["JOB_TYPE"] = "國際交流";
                            if (headerRow.GetCell(j).ToString().Trim().Contains("男"))
                                dr["GENDER"] = "Male";
                            else
                                dr["GENDER"] = "Female";
                            int COUNT;
                            int.TryParse(crow.GetCell(j).ToString().Trim(), out COUNT);
                            dr["COUNT"] = COUNT;
                            DataRow newdr = dt.NewRow();
                            newdr.ItemArray = dr.ItemArray;
                            dt.Rows.Add(newdr);
                        }

                        if (headerRow.GetCell(j).ToString() == "資訊男")
                        {

                            dr["JOB_TYPE"] = "資訊";
                            if (headerRow.GetCell(j).ToString().Trim().Contains("男"))
                                dr["GENDER"] = "Male";
                            else
                                dr["GENDER"] = "Female";
                            int COUNT;
                            int.TryParse(crow.GetCell(j).ToString().Trim(), out COUNT);
                            dr["COUNT"] = COUNT;
                            DataRow newdr = dt.NewRow();
                            newdr.ItemArray = dr.ItemArray;
                            dt.Rows.Add(newdr);
                        }
                        if (headerRow.GetCell(j).ToString() == "資訊女")
                        {

                            dr["JOB_TYPE"] = "資訊";
                            if (headerRow.GetCell(j).ToString().Trim().Contains("男"))
                                dr["GENDER"] = "Male";
                            else
                                dr["GENDER"] = "Female";
                            int COUNT;
                            int.TryParse(crow.GetCell(j).ToString().Trim(), out COUNT);
                            dr["COUNT"] = COUNT;
                            DataRow newdr = dt.NewRow();
                            newdr.ItemArray = dr.ItemArray;
                            dt.Rows.Add(newdr);
                        }

                        if (headerRow.GetCell(j).ToString() == "環境安全男")
                        {

                            dr["JOB_TYPE"] = "環境安全";
                            if (headerRow.GetCell(j).ToString().Trim().Contains("男"))
                                dr["GENDER"] = "Male";
                            else
                                dr["GENDER"] = "Female";
                            int COUNT;
                            int.TryParse(crow.GetCell(j).ToString().Trim(), out COUNT);
                            dr["COUNT"] = COUNT;
                            DataRow newdr = dt.NewRow();
                            newdr.ItemArray = dr.ItemArray;
                            dt.Rows.Add(newdr);
                        }
                        if (headerRow.GetCell(j).ToString() == "環境安全女")
                        {

                            dr["JOB_TYPE"] = "環境安全";
                            if (headerRow.GetCell(j).ToString().Trim().Contains("男"))
                                dr["GENDER"] = "Male";
                            else
                                dr["GENDER"] = "Female";
                            int COUNT;
                            int.TryParse(crow.GetCell(j).ToString().Trim(), out COUNT);
                            dr["COUNT"] = COUNT;
                            DataRow newdr = dt.NewRow();
                            newdr.ItemArray = dr.ItemArray;
                            dt.Rows.Add(newdr);
                        }

                        if (headerRow.GetCell(j).ToString() == "助教男")
                        {

                            dr["JOB_TYPE"] = "助教";
                            if (headerRow.GetCell(j).ToString().Trim().Contains("男"))
                                dr["GENDER"] = "Male";
                            else
                                dr["GENDER"] = "Female";
                            int COUNT;
                            int.TryParse(crow.GetCell(j).ToString().Trim(), out COUNT);
                            dr["COUNT"] = COUNT;
                            DataRow newdr = dt.NewRow();
                            newdr.ItemArray = dr.ItemArray;
                            dt.Rows.Add(newdr);
                        }
                        if (headerRow.GetCell(j).ToString() == "助教女")
                        {

                            dr["JOB_TYPE"] = "助教";
                            if (headerRow.GetCell(j).ToString().Trim().Contains("男"))
                                dr["GENDER"] = "Male";
                            else
                                dr["GENDER"] = "Female";
                            int COUNT;
                            int.TryParse(crow.GetCell(j).ToString().Trim(), out COUNT);
                            dr["COUNT"] = COUNT;
                            DataRow newdr = dt.NewRow();
                            newdr.ItemArray = dr.ItemArray;
                            dt.Rows.Add(newdr);
                        }

                        if (headerRow.GetCell(j).ToString() == "其他男")
                        {

                            dr["JOB_TYPE"] = "其他";
                            if (headerRow.GetCell(j).ToString().Trim().Contains("男"))
                                dr["GENDER"] = "Male";
                            else
                                dr["GENDER"] = "Female";
                            int COUNT;
                            int.TryParse(crow.GetCell(j).ToString().Trim(), out COUNT);
                            dr["COUNT"] = COUNT;
                            DataRow newdr = dt.NewRow();
                            newdr.ItemArray = dr.ItemArray;
                            dt.Rows.Add(newdr);
                        }
                        if (headerRow.GetCell(j).ToString() == "其他女")
                        {

                            dr["JOB_TYPE"] = "其他";
                            if (headerRow.GetCell(j).ToString().Trim().Contains("男"))
                                dr["GENDER"] = "Male";
                            else
                                dr["GENDER"] = "Female";
                            int COUNT;
                            int.TryParse(crow.GetCell(j).ToString().Trim(), out COUNT);
                            dr["COUNT"] = COUNT;
                            DataRow newdr = dt.NewRow();
                            newdr.ItemArray = dr.ItemArray;
                            dt.Rows.Add(newdr);
                        }

                        if (headerRow.GetCell(j).ToString() == "警衛男")
                        {

                            dr["JOB_TYPE"] = "警衛";
                            if (headerRow.GetCell(j).ToString().Trim().Contains("男"))
                                dr["GENDER"] = "Male";
                            else
                                dr["GENDER"] = "Female";
                            int COUNT;
                            int.TryParse(crow.GetCell(j).ToString().Trim(), out COUNT);
                            dr["COUNT"] = COUNT;
                            DataRow newdr = dt.NewRow();
                            newdr.ItemArray = dr.ItemArray;
                            dt.Rows.Add(newdr);
                        }
                        if (headerRow.GetCell(j).ToString() == "警衛女")
                        {

                            dr["JOB_TYPE"] = "警衛";
                            if (headerRow.GetCell(j).ToString().Trim().Contains("男"))
                                dr["GENDER"] = "Male";
                            else
                                dr["GENDER"] = "Female";
                            int COUNT;
                            int.TryParse(crow.GetCell(j).ToString().Trim(), out COUNT);
                            dr["COUNT"] = COUNT;
                            DataRow newdr = dt.NewRow();
                            newdr.ItemArray = dr.ItemArray;
                            dt.Rows.Add(newdr);
                        }

                        if (headerRow.GetCell(j).ToString() == "工友男")
                        {

                            dr["JOB_TYPE"] = "工友";
                            if (headerRow.GetCell(j).ToString().Trim().Contains("男"))
                                dr["GENDER"] = "Male";
                            else
                                dr["GENDER"] = "Female";
                            int COUNT;
                            int.TryParse(crow.GetCell(j).ToString().Trim(), out COUNT);
                            dr["COUNT"] = COUNT;
                            DataRow newdr = dt.NewRow();
                            newdr.ItemArray = dr.ItemArray;
                            dt.Rows.Add(newdr);
                        }
                        if (headerRow.GetCell(j).ToString() == "工友女")
                        {

                            dr["JOB_TYPE"] = "工友";
                            if (headerRow.GetCell(j).ToString().Trim().Contains("男"))
                                dr["GENDER"] = "Male";
                            else
                                dr["GENDER"] = "Female";
                            int COUNT;
                            int.TryParse(crow.GetCell(j).ToString().Trim(), out COUNT);
                            dr["COUNT"] = COUNT;
                            DataRow newdr = dt.NewRow();
                            newdr.ItemArray = dr.ItemArray;
                            dt.Rows.Add(newdr);
                        }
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
            if (data.Rows.Count == 0)
                return;
            string Mstkey = Public.GetRptMstKey(data.Rows[0]["YEAR"].ToString(), data.Rows[0]["SEMESTER"].ToString());
            List<string> lstsql = new List<string>();
            string[] key = IPEntities.GetsysKey("SEQ_RPT", data.Rows.Count);
            int i = 0;
            foreach (DataRow dr in data.Rows)
            {

                
                string Sql = string.Format(@"
INSERT INTO SYS_RPT_JOB1
(RPT_KEY,RPT_SERIAL_KEY,RPT_MST_KEY
,UNIVERSITY_KEY,DNS,HIRE_KIND,JOB_TYPE
,GENDER,COUNT
,ACTIVE,TRX_DATE,TRX_USER_KEY,TRX_USER_SERIAL_KEY)
VALUES
('{0}','{1}','{2}','{3}','{4}','{5}','{6}','{7}','{8}','{9}','{10}','{11}','{12}')"
                    , key[i], 1, Mstkey, dr["UNIVERSITY_KEY"]
                    , dr["DNS"], dr["HIRE_KIND"], dr["JOB_TYPE"], dr["GENDER"], dr["COUNT"]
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
            obj.Columns.Add("UNIVERSITY_KEY");
            obj.Columns.Add("UNIVERSITY_ID");
            obj.Columns.Add("DNS");
            obj.Columns.Add("HIRE_KIND");
            obj.Columns.Add("JOB_TYPE");
            obj.Columns.Add("GENDER");
            obj.Columns.Add("COUNT");
            return obj;
        }
    }
}
