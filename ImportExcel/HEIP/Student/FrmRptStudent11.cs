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
using HEIP.Web.Api;
using IP_Web.DataAccess.IP;

namespace ImportExcel
{
    public partial class FrmRptStudent11 : BaseForm, ImportAction
    {
        public string strYear = string.Empty;
        public string strSemester = string.Empty;
        public string strStatus = string.Empty;
        public string UniName = string.Empty;
        public string TempUniName = string.Empty;
        public Dictionary<string, string> DynamicArgList;
        XSSFWorkbook workbook;
        ISheet ISheet;

        public FrmRptStudent11()
        {
            InitializeComponent();
        }

        public FrmRptStudent11(string strGet)
        {
            InitializeComponent();
            this.strAuto = strGet;

        }
        private void FrmRptStudent11_Load(object sender, EventArgs e)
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

        public bool StudentImport(ISheet Sheet, ref DataTable dt)
        {
            int startRowCnt = 1;
            //if (!GetFirstRowData(ref sheet))
            //{
            //    return false;
            //}
            string sheetName = Sheet.SheetName;
            for (int i = startRowCnt; i < Sheet.LastRowNum + 1; i++)
            {
                DataRow dr = dt.NewRow();
                IRow crow = Sheet.GetRow(i);
                IRow headerRow = Sheet.GetRow(0);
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
                            dr["SEMESTER"] = crow.GetCell(j).ToString();
                        if (headerRow.GetCell(j).ToString().Trim() == "學校代碼")
                        {
                            dr["UNIVERSITY_ID"] = crow.GetCell(j).ToString();
                            dr["UNIVERSITY_KEY"] = Public.GetUniversityKey(dr["UNIVERSITY_ID"].ToString());
                        }
                        if (headerRow.GetCell(j).ToString().Trim() == "學校名稱")
                        {
                            dr["UNIVERSITY_NAME"] = crow.GetCell(j).ToString();
                            UniName = crow.GetCell(j).ToString();
                        }
                        if (headerRow.GetCell(j).ToString().Trim() == "新制學系代碼")
                            dr["ISCED_ID"] = crow.GetCell(j).ToString();
                        if (headerRow.GetCell(j).ToString().Trim() == "舊制學系代碼")
                            dr["DEPARTMENT_ID"] = crow.GetCell(j).ToString();
                        if (headerRow.GetCell(j).ToString().Trim() == "學系名稱")
                        {
                            dr["DEPARTMENT_NAME"] = crow.GetCell(j).ToString().Trim();
                        }
                        if (headerRow.GetCell(j).ToString().Trim() == "群組代碼")
                            dr["GROUP_ID"] = crow.GetCell(j).ToString();
                        if (headerRow.GetCell(j).ToString().Trim() == "群組名稱")
                            dr["GROUP_NAME"] = crow.GetCell(j).ToString();
                        if (headerRow.GetCell(j).ToString().Trim() == "學制代碼")
                        {
                            dr["DEP_DET_ID"] = Public.GetSchoolSystembyID(crow.GetCell(j).ToString());
                        }
                        if (headerRow.GetCell(j).ToString().Trim() == "學制名稱")
                        {
                            dr["DEP_DET_ID"] = Public.GetSchoolSystembyName(crow.GetCell(j).ToString());
                        }
                        if (headerRow.GetCell(j).ToString().Trim() == "年齡別")
                        {
                            dr["AGE"] = crow.GetCell(j).ToString().Trim();
                        }
                        if (headerRow.GetCell(j).ToString().Trim() == "年級")
                            dr["GRADE"] = crow.GetCell(j).ToString().Trim();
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
                        if (headerRow.GetCell(j).ToString() == "15歲及以下")
                        {
                            int Count;
                            int.TryParse(crow.GetCell(j).ToString(), out Count);
                            Student11AddRow(ref dt, dr, Count, "15");
                        }
                        if (headerRow.GetCell(j).ToString() == "16歲")
                        {
                            int Count;
                            int.TryParse(crow.GetCell(j).ToString(), out Count);
                            Student11AddRow(ref dt, dr, Count, "16");
                        }
                        if (headerRow.GetCell(j).ToString() == "17歲")
                        {
                            int Count;
                            int.TryParse(crow.GetCell(j).ToString(), out Count);
                            Student11AddRow(ref dt, dr, Count, "17");
                        }
                        if (headerRow.GetCell(j).ToString() == "18歲")
                        {
                            int Count;
                            int.TryParse(crow.GetCell(j).ToString(), out Count);
                            Student11AddRow(ref dt, dr, Count, "18");
                        }
                        if (headerRow.GetCell(j).ToString() == "19歲")
                        {
                            int Count;
                            int.TryParse(crow.GetCell(j).ToString(), out Count);
                            Student11AddRow(ref dt, dr, Count, "19");
                        }
                        if (headerRow.GetCell(j).ToString() == "20歲")
                        {
                            int Count;
                            int.TryParse(crow.GetCell(j).ToString(), out Count);
                            Student11AddRow(ref dt, dr, Count, "20");
                        }
                        if (headerRow.GetCell(j).ToString() == "21歲")
                        {
                            int Count;
                            int.TryParse(crow.GetCell(j).ToString(), out Count);
                            Student11AddRow(ref dt, dr, Count, "21");
                        }
                        if (headerRow.GetCell(j).ToString() == "22歲")
                        {
                            int Count;
                            int.TryParse(crow.GetCell(j).ToString(), out Count);
                            Student11AddRow(ref dt, dr, Count, "22");
                        }
                        if (headerRow.GetCell(j).ToString() == "23歲")
                        {
                            int Count;
                            int.TryParse(crow.GetCell(j).ToString(), out Count);
                            Student11AddRow(ref dt, dr, Count, "23");
                        }
                        if (headerRow.GetCell(j).ToString() == "24歲")
                        {
                            int Count;
                            int.TryParse(crow.GetCell(j).ToString(), out Count);
                            Student11AddRow(ref dt, dr, Count, "24");
                        }
                        if (headerRow.GetCell(j).ToString() == "25歲")
                        {
                            int Count;
                            int.TryParse(crow.GetCell(j).ToString(), out Count);
                            Student11AddRow(ref dt, dr, Count, "25");
                        }
                        if (headerRow.GetCell(j).ToString() == "26歲")
                        {
                            int Count;
                            int.TryParse(crow.GetCell(j).ToString(), out Count);
                            Student11AddRow(ref dt, dr, Count, "26");
                        }
                        if (headerRow.GetCell(j).ToString() == "27歲")
                        {
                            int Count;
                            int.TryParse(crow.GetCell(j).ToString(), out Count);
                            Student11AddRow(ref dt, dr, Count, "27");
                        }
                        if (headerRow.GetCell(j).ToString() == "28歲")
                        {
                            int Count;
                            int.TryParse(crow.GetCell(j).ToString(), out Count);
                            Student11AddRow(ref dt, dr, Count, "28");
                        }
                        if (headerRow.GetCell(j).ToString() == "29歲")
                        {
                            int Count;
                            int.TryParse(crow.GetCell(j).ToString(), out Count);
                            Student11AddRow(ref dt, dr, Count, "29");
                        }
                        if (headerRow.GetCell(j).ToString() == "30-34歲")
                        {
                            int Count;
                            int.TryParse(crow.GetCell(j).ToString(), out Count);
                            Student11AddRow(ref dt, dr, Count, "30-34");
                        }
                        if (headerRow.GetCell(j).ToString() == "35-39歲")
                        {
                            int Count;
                            int.TryParse(crow.GetCell(j).ToString(), out Count);
                            Student11AddRow(ref dt, dr, Count, "35-39");
                        }
                        if (headerRow.GetCell(j).ToString() == "40-44歲")
                        {
                            int Count;
                            int.TryParse(crow.GetCell(j).ToString(), out Count);
                            Student11AddRow(ref dt, dr, Count, "40-44");
                        }
                        ///
                        if (headerRow.GetCell(j).ToString() == "45-49歲")
                        {
                            int Count;
                            int.TryParse(crow.GetCell(j).ToString(), out Count);
                            Student11AddRow(ref dt, dr, Count, "45-49");
                        }
                        ///
                        if (headerRow.GetCell(j).ToString() == "50-59歲")
                        {
                            int Count;
                            int.TryParse(crow.GetCell(j).ToString(), out Count);
                            Student11AddRow(ref dt, dr, Count, "50-59");
                        }
                        if (headerRow.GetCell(j).ToString() == "60歲及以上")
                        {
                            int Count;
                            int.TryParse(crow.GetCell(j).ToString(), out Count);
                            Student11AddRow(ref dt, dr, Count, "60");
                        }
                    }
                }
            }
            SqlExecute(dt);
            return true;
        }

        private void Student11AddRow(ref DataTable dt, DataRow dr, int count, string age)
        {
            dr["COUNT"] = count;
            dr["AGE"] = age;
            DataRow newdr = dt.NewRow();
            newdr.ItemArray = dr.ItemArray;
            dt.Rows.Add(newdr);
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
                //string key = objConn.GetHexKey(objConn.GetSysKey("SEQ_RPT"));

                string Sql = string.Format(@"
INSERT INTO SYS_RPT_STUDENT11
(RPT_KEY,RPT_SERIAL_KEY,RPT_MST_KEY
,UNIVERSITY_KEY,DEP_DET_ID,

AGE,GENDER,GRADE,COUNT

,ACTIVE,TRX_DATE,TRX_USER_KEY,TRX_USER_SERIAL_KEY,ISCED_ID)
VALUES
('{0}','{1}','{2}','{3}','{4}','{5}','{6}','{7}','{8}','{9}','{10}','{11}','{12}','{13}')"
                    , key[i].Replace('[', ' ').Replace(']', ' ').Trim(), 1, Mstkey, dr["UNIVERSITY_KEY"], dr["DEP_DET_ID"]
                    , dr["AGE"], dr["GENDER"], dr["GRADE"], dr["COUNT"]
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
            obj.Columns.Add("DEPARTMENT_KEY");
            obj.Columns.Add("ISCED_ID");
            obj.Columns.Add("DEPARTMENT_ID");
            obj.Columns.Add("DEPARTMENT_NAME");
            obj.Columns.Add("GROUP_ID");
            obj.Columns.Add("GROUP_NAME");
            obj.Columns.Add("DEP_DET_ID");
            obj.Columns.Add("AGE");
            obj.Columns.Add("GENDER");
            obj.Columns.Add("GRADE");
            obj.Columns.Add("COUNT", typeof(int));
            return obj;
        }
    }
}
