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
using HEIP.Web.Api;
using NPOI.SS.UserModel;
using IP_Web.DataAccess.IP;

namespace ImportExcel
{
    public partial class FrmRptStudent18 : BaseForm, ImportAction
    {
        public string strYear = string.Empty;
        public string strSemester = string.Empty;
        public string strStatus = string.Empty;
        public string UniName = string.Empty;
        public string TempUniName = string.Empty;
        public Dictionary<string, string> DynamicArgList;
        XSSFWorkbook workbook;
        ISheet sheet;
        string G_TYPE = string.Empty;
        public FrmRptStudent18()
        {
            InitializeComponent();
        }

        public FrmRptStudent18(string strGet)
        {
            InitializeComponent();
            this.strAuto = strGet;
        }

        private void FrmRptStudent18_Load(object sender, EventArgs e)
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
                if (openFileDialog.FileName.Contains("畢業滿一年"))
                    G_TYPE = "FullYear";
                if (openFileDialog.FileName.Contains("應屆"))
                    G_TYPE = "Fresh";
                workbook = new XSSFWorkbook(fs);
                for (int i = 0; i < 1; i++)
                {
                    sheet = workbook.GetSheetAt(i);

                    DataTable table = Data();
                    if (sheet == null)
                        continue;
                    try
                    {
                        StudentImport(sheet, ref table);
                    }
                    catch (Exception ex)
                    {
                    }
                }


                workbook = null;
                sheet = null;
            }
            return true;
        }

        public bool StudentImport(ISheet sheet, ref DataTable dt)
        {
            int startRowCnt = 1;
            string sheetName = sheet.SheetName;
            for (int i = startRowCnt; i < sheet.LastRowNum + 1; i++)
            {
                DataRow dr = dt.NewRow();
                IRow crow = sheet.GetRow(i);
                IRow headerRow = sheet.GetRow(0);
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
                        if (headerRow.GetCell(j).ToString() == "學院名稱")
                        {
                            dr["COLLEGE_NAME"] = crow.GetCell(j).ToString();
                        }
                        if (headerRow.GetCell(j).ToString().Trim() == "新制學系代碼")
                        {
                            dr["ISCED_ID"] = crow.GetCell(j).ToString();
                        }
                        if (headerRow.GetCell(j).ToString().Trim() == "舊制學系代碼")
                        {
                            dr["DEPARTMENT_ID"] = crow.GetCell(j).ToString();
                            dr["DISCIPLINE_NAME"] = Public.GetDisciplineName(crow.GetCell(j).ToString());
                        }
                        if (headerRow.GetCell(j).ToString() == "學系名稱")
                        {
                            dr["DEPARTMENT_NAME"] = crow.GetCell(j).ToString();
                        }
                        if (headerRow.GetCell(j).ToString() == "學門類別")
                            dr["DISCIPLINE_NAME"] = crow.GetCell(j).ToString();
                        if (headerRow.GetCell(j).ToString() == "學院")
                            dr["COLLEGE_NAME"] = crow.GetCell(j).ToString();
                        if (headerRow.GetCell(j).ToString() == "全/兼職")
                        {
                            switch (crow.GetCell(j).ToString().Trim())
                            {
                                case "全職":
                                    dr["JOB_TYPE"] = "Full";
                                    break;
                                case "兼職":
                                    dr["JOB_TYPE"] = "Part";
                                    break;
                                default:
                                    dr["JOB_TYPE"] = crow.GetCell(j).ToString().Trim();
                                    break;
                            }
                        }
                        //dr["JOB_TYPE"] = crow.GetCell(j).ToString();
                        //dr["G_TYPE"] = "FullYear";
                        if (headerRow.GetCell(j).ToString() == "畢業平均修業年數")
                        {
                            dr["AVG_G_YEAR"] = crow.GetCell(j).ToString();
                            dr["G_TYPE"] = G_TYPE;
                        }

                        //#region 滿一年
                        /////任職單位就業人數政府機關	任職單位就業人數公(國)營、民營或企業單位	
                        /////任職單位就業人數非營利法人團體	任職單位就業人數學術研究機構	任職單位就業人數學校	任職單位就業人數其它

                        //if (headerRow.GetCell(j).ToString().Contains("任職單位就業人數政府機關"))
                        //{
                        //    int Count;
                        //    int.TryParse(crow.GetCell(j).ToString().Trim(), out Count);
                        //    dr["COUNT"] = Count;
                        //    dr["GET_JOB"] = "Y";
                        //    dr["KIND"] = "B";
                        //    dr["AVG_G_YEAR"] = 0;
                        //    dr["G_TYPE"] = G_TYPE;
                        //    DataRow newdr = dt.NewRow();
                        //    newdr.ItemArray = dr.ItemArray;
                        //    dt.Rows.Add(newdr);
                        //}
                        //if (headerRow.GetCell(j).ToString().Contains("任職單位就業人數公(國)營、民營或企業單位"))
                        //{
                        //    int Count;
                        //    int.TryParse(crow.GetCell(j).ToString().Trim(), out Count);
                        //    dr["COUNT"] = Count;
                        //    dr["GET_JOB"] = "Y";
                        //    dr["KIND"] = "C";
                        //    dr["AVG_G_YEAR"] = 0;
                        //    dr["G_TYPE"] = G_TYPE;
                        //    DataRow newdr = dt.NewRow();
                        //    newdr.ItemArray = dr.ItemArray;
                        //    dt.Rows.Add(newdr);
                        //}
                        //if (headerRow.GetCell(j).ToString().Contains("任職單位就業人數非營利法人團體"))
                        //{
                        //    int Count;
                        //    int.TryParse(crow.GetCell(j).ToString().Trim(), out Count);
                        //    dr["COUNT"] = Count;
                        //    dr["GET_JOB"] = "Y";
                        //    dr["KIND"] = "D";
                        //    dr["AVG_G_YEAR"] = 0;
                        //    dr["G_TYPE"] = G_TYPE;
                        //    DataRow newdr = dt.NewRow();
                        //    newdr.ItemArray = dr.ItemArray;
                        //    dt.Rows.Add(newdr);
                        //}
                        //if (headerRow.GetCell(j).ToString().Contains("任職單位就業人數學術研究機構"))
                        //{
                        //    int Count;
                        //    int.TryParse(crow.GetCell(j).ToString().Trim(), out Count);
                        //    dr["COUNT"] = Count;
                        //    dr["GET_JOB"] = "Y";
                        //    dr["KIND"] = "E";
                        //    dr["AVG_G_YEAR"] = 0;
                        //    dr["G_TYPE"] = G_TYPE;
                        //    DataRow newdr = dt.NewRow();
                        //    newdr.ItemArray = dr.ItemArray;
                        //    dt.Rows.Add(newdr);
                        //}
                        //if (headerRow.GetCell(j).ToString() == "任職單位就業人數學校")
                        //{
                        //    int Count;
                        //    int.TryParse(crow.GetCell(j).ToString().Trim(), out Count);
                        //    dr["COUNT"] = Count;
                        //    dr["GET_JOB"] = "Y";
                        //    dr["KIND"] = "F";
                        //    dr["AVG_G_YEAR"] = 0;
                        //    dr["G_TYPE"] = G_TYPE;
                        //    DataRow newdr = dt.NewRow();
                        //    newdr.ItemArray = dr.ItemArray;
                        //    dt.Rows.Add(newdr);
                        //}

                        //if (headerRow.GetCell(j).ToString() == "任職單位就業人數其它")
                        //{
                        //    int Count;
                        //    int.TryParse(crow.GetCell(j).ToString().Trim(), out Count);
                        //    dr["COUNT"] = Count;
                        //    dr["GET_JOB"] = "Y";
                        //    dr["KIND"] = "G";
                        //    dr["AVG_G_YEAR"] = 0;
                        //    dr["G_TYPE"] = G_TYPE;
                        //    DataRow newdr = dt.NewRow();
                        //    newdr.ItemArray = dr.ItemArray;
                        //    dt.Rows.Add(newdr);
                        //}

                        //if (headerRow.GetCell(j).ToString() == ("自行創業"))
                        //{
                        //    int Count;
                        //    int.TryParse(crow.GetCell(j).ToString().Trim(), out Count);
                        //    dr["COUNT"] = Count;
                        //    dr["GET_JOB"] = "Y";
                        //    dr["KIND"] = "A";
                        //    dr["JOB_TYPE"] = "N";
                        //    dr["AVG_G_YEAR"] = 0;
                        //    dr["G_TYPE"] = G_TYPE;
                        //    DataRow newdr = dt.NewRow();
                        //    newdr.ItemArray = dr.ItemArray;
                        //    dt.Rows.Add(newdr);
                        //}
                        //if (headerRow.GetCell(j).ToString() == ("軍職義務役"))
                        //{
                        //    int Count;
                        //    int.TryParse(crow.GetCell(j).ToString().Trim(), out Count);
                        //    dr["COUNT"] = Count;
                        //    dr["GET_JOB"] = "N";
                        //    dr["KIND"] = "H";
                        //    dr["JOB_TYPE"] = "N";
                        //    dr["AVG_G_YEAR"] = 0;
                        //    dr["G_TYPE"] = G_TYPE;
                        //    DataRow newdr = dt.NewRow();
                        //    newdr.ItemArray = dr.ItemArray;
                        //    dt.Rows.Add(newdr);
                        //}
                        //if (headerRow.GetCell(j).ToString() == ("待業者或未曾就業者"))
                        //{
                        //    int Count;
                        //    int.TryParse(crow.GetCell(j).ToString().Trim(), out Count);
                        //    dr["COUNT"] = Count;
                        //    dr["GET_JOB"] = "N";
                        //    dr["KIND"] = "I";
                        //    dr["JOB_TYPE"] = "N";
                        //    dr["AVG_G_YEAR"] = 0;
                        //    dr["G_TYPE"] = G_TYPE;
                        //    DataRow newdr = dt.NewRow();
                        //    newdr.ItemArray = dr.ItemArray;
                        //    dt.Rows.Add(newdr);
                        //}
                        //if (headerRow.GetCell(j).ToString() == ("其它"))
                        //{
                        //    int Count;
                        //    int.TryParse(crow.GetCell(j).ToString().Trim(), out Count);
                        //    dr["COUNT"] = Count;
                        //    dr["GET_JOB"] = "N";
                        //    dr["KIND"] = "J";
                        //    dr["JOB_TYPE"] = "N";
                        //    dr["AVG_G_YEAR"] = 0;
                        //    dr["G_TYPE"] = G_TYPE;
                        //    DataRow newdr = dt.NewRow();
                        //    newdr.ItemArray = dr.ItemArray;
                        //    dt.Rows.Add(newdr);
                        //}
                        //#endregion
                        #region 應屆
                        ///應屆自行創業	
                        ///應屆政府機關全職	應屆政府機關兼職	
                        ///應屆公(國)營、民營或企業單位全職	應屆公(國)營、民營或企業單位兼職	
                        ///應屆非營利法人團體全職	應屆非營利法人團體兼職	
                        ///應屆學術研究機構全職	應屆學術研究機構兼職	
                        ///應屆學校全職	應屆學校兼職	
                        ///應屆其它全職	應屆其它兼職	
                        ///應屆軍職義務役	應屆待業者或未曾就業者	應屆其它	

                        if (headerRow.GetCell(j).ToString() == "應屆政府機關全職")
                        {
                            int Count;
                            int.TryParse(crow.GetCell(j).ToString().Trim(), out Count);
                            dr["COUNT"] = Count;
                            dr["GET_JOB"] = "Y";
                            dr["KIND"] = "B";
                            dr["JOB_TYPE"] = "Full";
                            DataRow newdr = dt.NewRow();
                            newdr.ItemArray = dr.ItemArray;
                            dt.Rows.Add(newdr);
                        }
                        if (headerRow.GetCell(j).ToString() == "應屆政府機關兼職")
                        {
                            int Count;
                            int.TryParse(crow.GetCell(j).ToString().Trim(), out Count);
                            dr["COUNT"] = Count;
                            dr["GET_JOB"] = "Y";
                            dr["KIND"] = "B";
                            dr["JOB_TYPE"] = "Part";
                            DataRow newdr = dt.NewRow();
                            newdr.ItemArray = dr.ItemArray;
                            dt.Rows.Add(newdr);
                        }
                        if (headerRow.GetCell(j).ToString() == "應屆公(國)營、民營或企業單位全職")
                        {
                            int Count;
                            int.TryParse(crow.GetCell(j).ToString().Trim(), out Count);
                            dr["COUNT"] = Count;
                            dr["GET_JOB"] = "Y";
                            dr["KIND"] = "C";
                            dr["JOB_TYPE"] = "Full";
                            DataRow newdr = dt.NewRow();
                            newdr.ItemArray = dr.ItemArray;
                            dt.Rows.Add(newdr);
                        }
                        if (headerRow.GetCell(j).ToString() == "應屆公(國)營、民營或企業單位兼職")
                        {
                            int Count;
                            int.TryParse(crow.GetCell(j).ToString().Trim(), out Count);
                            dr["COUNT"] = Count;
                            dr["GET_JOB"] = "Y";
                            dr["KIND"] = "C";
                            dr["JOB_TYPE"] = "Part";
                            DataRow newdr = dt.NewRow();
                            newdr.ItemArray = dr.ItemArray;
                            dt.Rows.Add(newdr);
                        }
                        if (headerRow.GetCell(j).ToString().Contains("應屆非營利法人團體全職"))
                        {
                            int Count;
                            int.TryParse(crow.GetCell(j).ToString().Trim(), out Count);
                            dr["COUNT"] = Count;
                            dr["GET_JOB"] = "Y";
                            dr["KIND"] = "D";
                            dr["JOB_TYPE"] = "Full";
                            DataRow newdr = dt.NewRow();
                            newdr.ItemArray = dr.ItemArray;
                            dt.Rows.Add(newdr);
                        }
                        if (headerRow.GetCell(j).ToString().Contains("應屆非營利法人團體兼職"))
                        {
                            int Count;
                            int.TryParse(crow.GetCell(j).ToString().Trim(), out Count);
                            dr["COUNT"] = Count;
                            dr["GET_JOB"] = "Y";
                            dr["KIND"] = "D";
                            dr["JOB_TYPE"] = "Part";
                            DataRow newdr = dt.NewRow();
                            newdr.ItemArray = dr.ItemArray;
                            dt.Rows.Add(newdr);
                        }
                        if (headerRow.GetCell(j).ToString().Contains("應屆學術研究機構全職"))
                        {
                            int Count;
                            int.TryParse(crow.GetCell(j).ToString().Trim(), out Count);
                            dr["COUNT"] = Count;
                            dr["GET_JOB"] = "Y";
                            dr["KIND"] = "E";
                            dr["JOB_TYPE"] = "Full";
                            DataRow newdr = dt.NewRow();
                            newdr.ItemArray = dr.ItemArray;
                            dt.Rows.Add(newdr);
                        }
                        if (headerRow.GetCell(j).ToString().Contains("應屆學術研究機構兼職"))
                        {
                            int Count;
                            int.TryParse(crow.GetCell(j).ToString().Trim(), out Count);
                            dr["COUNT"] = Count;
                            dr["GET_JOB"] = "Y";
                            dr["KIND"] = "E";
                            dr["JOB_TYPE"] = "Part";
                            DataRow newdr = dt.NewRow();
                            newdr.ItemArray = dr.ItemArray;
                            dt.Rows.Add(newdr);
                        }
                        if (headerRow.GetCell(j).ToString() == "應屆學校全職")
                        {
                            int Count;
                            int.TryParse(crow.GetCell(j).ToString().Trim(), out Count);
                            dr["COUNT"] = Count;
                            dr["GET_JOB"] = "Y";
                            dr["KIND"] = "F";
                            dr["JOB_TYPE"] = "Full";
                            DataRow newdr = dt.NewRow();
                            newdr.ItemArray = dr.ItemArray;
                            dt.Rows.Add(newdr);
                        }
                        if (headerRow.GetCell(j).ToString() == "應屆學校兼職")
                        {
                            int Count;
                            int.TryParse(crow.GetCell(j).ToString().Trim(), out Count);
                            dr["COUNT"] = Count;
                            dr["GET_JOB"] = "Y";
                            dr["KIND"] = "F";
                            dr["JOB_TYPE"] = "Part";
                            DataRow newdr = dt.NewRow();
                            newdr.ItemArray = dr.ItemArray;
                            dt.Rows.Add(newdr);
                        }
                        if (headerRow.GetCell(j).ToString() == "應屆其它全職")
                        {
                            int Count;
                            int.TryParse(crow.GetCell(j).ToString().Trim(), out Count);
                            dr["COUNT"] = Count;
                            dr["GET_JOB"] = "Y";
                            dr["KIND"] = "G";
                            dr["JOB_TYPE"] = "Full";
                            DataRow newdr = dt.NewRow();
                            newdr.ItemArray = dr.ItemArray;
                            dt.Rows.Add(newdr);
                        }
                        if (headerRow.GetCell(j).ToString() == "應屆其它兼職")
                        {
                            int Count;
                            int.TryParse(crow.GetCell(j).ToString().Trim(), out Count);
                            dr["COUNT"] = Count;
                            dr["GET_JOB"] = "Y";
                            dr["KIND"] = "G";
                            dr["JOB_TYPE"] = "Part";
                            DataRow newdr = dt.NewRow();
                            newdr.ItemArray = dr.ItemArray;
                            dt.Rows.Add(newdr);
                        }

                        if (headerRow.GetCell(j).ToString() == "應屆自行創業")
                        {
                            int Count;
                            int.TryParse(crow.GetCell(j).ToString().Trim(), out Count);
                            dr["COUNT"] = Count;
                            dr["GET_JOB"] = "Y";
                            dr["KIND"] = "A";
                            dr["JOB_TYPE"] = "N";
                            DataRow newdr = dt.NewRow();
                            newdr.ItemArray = dr.ItemArray;
                            dt.Rows.Add(newdr);
                        }
                        if (headerRow.GetCell(j).ToString() == "應屆軍職義務役")
                        {
                            int Count;
                            int.TryParse(crow.GetCell(j).ToString().Trim(), out Count);
                            dr["COUNT"] = Count;
                            dr["GET_JOB"] = "N";
                            dr["KIND"] = "H";
                            dr["JOB_TYPE"] = "N";
                            DataRow newdr = dt.NewRow();
                            newdr.ItemArray = dr.ItemArray;
                            dt.Rows.Add(newdr);
                        }
                        if (headerRow.GetCell(j).ToString() == "應屆待業者或未曾就業者")
                        {
                            int Count;
                            int.TryParse(crow.GetCell(j).ToString().Trim(), out Count);
                            dr["COUNT"] = Count;
                            dr["GET_JOB"] = "N";
                            dr["KIND"] = "I";
                            dr["JOB_TYPE"] = "N";
                            DataRow newdr = dt.NewRow();
                            newdr.ItemArray = dr.ItemArray;
                            dt.Rows.Add(newdr);
                        }
                        if (headerRow.GetCell(j).ToString() == "應屆其它")
                        {
                            int Count;
                            int.TryParse(crow.GetCell(j).ToString().Trim(), out Count);
                            dr["COUNT"] = Count;
                            dr["GET_JOB"] = "N";
                            dr["KIND"] = "J";
                            dr["JOB_TYPE"] = "N";
                            DataRow newdr = dt.NewRow();
                            newdr.ItemArray = dr.ItemArray;
                            dt.Rows.Add(newdr);
                        }
                        #endregion

                    }
                }
                    //if (!string.IsNullOrEmpty(dr["UNIVERSITY_ID"].ToString().Trim()) && int.Parse(dr["COUNT"].ToString()) > 0)
                    //{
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
            SysSeq api = new SysSeq();
            string[] key = IPEntities.GetsysKey("SEQ_RPT", data.Rows.Count);
            int i = 0;
            foreach (DataRow dr in data.Rows)
            {

                string Sql = string.Format(@"
INSERT INTO SYS_RPT_STUDENT18
(RPT_KEY,RPT_SERIAL_KEY,RPT_MST_KEY
,UNIVERSITY_KEY,DISCIPLINE_NAME,COLLEGE_NAME,DEPARTMENT_ID,DEPARTMENT_NAME,GET_JOB,KIND,JOB_TYPE,G_TYPE,AVG_G_YEAR,COUNT
,ACTIVE,TRX_DATE,TRX_USER_KEY,TRX_USER_SERIAL_KEY,ISCED_ID)
VALUES
('{0}','{1}','{2}','{3}','{4}','{5}',N'{6}','{7}','{8}','{9}','{10}','{11}','{12}','{13}','{14}','{15}','{16}','{17}','{18}')"
                    , key[i].Replace('[', ' ').Replace(']', ' ').Trim(), 1, Mstkey, dr["UNIVERSITY_KEY"]
                    , dr["DISCIPLINE_NAME"], dr["COLLEGE_NAME"], dr["DEPARTMENT_ID"], dr["DEPARTMENT_NAME"], dr["GET_JOB"], dr["KIND"], dr["JOB_TYPE"]
                    , dr["G_TYPE"], dr["AVG_G_YEAR"], dr["COUNT"]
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
            obj.Columns.Add("DISCIPLINE_NAME");
            obj.Columns.Add("COLLEGE_NAME");
            obj.Columns.Add("ISCED_ID");
            obj.Columns.Add("DEPARTMENT_ID");
            obj.Columns.Add("DEPARTMENT_NAME");
            obj.Columns.Add("GET_JOB");
            obj.Columns.Add("KIND");
            obj.Columns.Add("JOB_TYPE");
            obj.Columns.Add("G_TYPE");
            obj.Columns.Add("AVG_G_YEAR");
            obj.Columns.Add("COUNT", typeof(int));
            return obj;
        }
    }
}
