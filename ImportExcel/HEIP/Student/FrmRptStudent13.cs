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
    public partial class FrmRptStudent13 : BaseForm, ImportAction
    {
        public string strYear = string.Empty;
        public string strSemester = string.Empty;
        public string strStatus = string.Empty;
        public string UniName = string.Empty;
        public string TempUniName = string.Empty;
        public Dictionary<string, string> DynamicArgList;
        private XSSFWorkbook workbook;
        private ISheet ISheet;

        public FrmRptStudent13()
        {
            InitializeComponent();
        }

        public FrmRptStudent13(string strGet)
        {
            InitializeComponent();
            this.strAuto = strGet;
        }

        private void FrmRptStudent13_Load(object sender, EventArgs e)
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

        public bool StudentImport(NPOI.SS.UserModel.ISheet Sheet, ref DataTable dt)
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
                            dr["UNIVERSITY_ID"] = crow.GetCell(j).ToString().PadLeft(4, '0'); ;
                            dr["UNIVERSITY_KEY"] = Public.GetUniversityKey(dr["UNIVERSITY_ID"].ToString());
                        }
                        if (headerRow.GetCell(j).ToString().Trim() == "學校名稱")
                        {
                            dr["UNIVERSITY_NAME"] = crow.GetCell(j).ToString();
                            UniName = crow.GetCell(j).ToString();
                        }
                        if (headerRow.GetCell(j).ToString().Trim() == "資料庫學系代碼")
                            dr["DEPARTMENT_KEY"] = crow.GetCell(j).ToString();
                        if (headerRow.GetCell(j).ToString().Trim() == "新制學系代碼")
                        {
                            dr["ISCED_ID"] = crow.GetCell(j).ToString();
                            dr["DEPARTMENT_ID"] = crow.GetCell(j).ToString();
                        }

                        if (headerRow.GetCell(j).ToString().Trim() == "舊制學系代碼")
                            dr["DEPARTMENT_ID"] = crow.GetCell(j).ToString();
                        if (headerRow.GetCell(j).ToString().Trim() == "系所代碼")
                        {
                            dr["DEPARTMENT_KEY"] = crow.GetCell(j).ToString();
                        }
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
                        if (headerRow.GetCell(j).ToString().Trim() == "在學情況")
                        {
                            switch (crow.GetCell(j).ToString().Trim())
                            {
                                case "在學學生":
                                    dr["STUDY_SITUATION"] = "INSTUDY";
                                    break;

                                case "當學年度畢業生":
                                    dr["STUDY_SITUATION"] = "GRADUATE";
                                    break;

                                default:
                                    dr["STUDY_SITUATION"] = crow.GetCell(j).ToString().Trim();
                                    break;
                            }
                        }
                        if (headerRow.GetCell(j).ToString().Trim() == "證照類別")
                            dr["EXAM_TYPE"] = crow.GetCell(j).ToString().Trim();
                        if (headerRow.GetCell(j).ToString().Trim() == "檢測中文名稱")
                            dr["EXAM_NAME"] = crow.GetCell(j).ToString().Trim().Replace("'", "''");
                        if (headerRow.GetCell(j).ToString().Trim() == "是否為CEFB1等級")
                        {
                            switch (crow.GetCell(j).ToString().Trim())
                            {
                                case "是":
                                    dr["IS_CEFB1"] = "Y";
                                    break;

                                case "否":
                                    dr["IS_CEFB1"] = "N";
                                    break;

                                default:
                                    dr["IS_CEFB1"] = crow.GetCell(j).ToString().Trim();
                                    break;
                            }
                        }
                        if (headerRow.GetCell(j).ToString().Trim() == "等級")
                            dr["RANK"] = crow.GetCell(j).ToString().Trim();
                        if (headerRow.GetCell(j).ToString().Trim() == "通過公職考試人次")
                        {
                            dr["COUNT"] = int.Parse(crow.GetCell(j).ToString().Trim());
                            dr["EXAM_TYPE"] = "Public";
                            dr["IS_CEFB1"] = "N";
                            DataRow newdr = dt.NewRow();
                            newdr.ItemArray = dr.ItemArray;
                            dt.Rows.Add(newdr);
                        }
                        if (headerRow.GetCell(j).ToString().Trim() == "通過臺灣地區證照之人次")
                        {
                            dr["COUNT"] = int.Parse(crow.GetCell(j).ToString().Trim());
                            dr["EXAM_TYPE"] = "Taiwan";
                            dr["IS_CEFB1"] = "N";
                            DataRow newdr = dt.NewRow();
                            newdr.ItemArray = dr.ItemArray;
                            dt.Rows.Add(newdr);
                        }
                        if (headerRow.GetCell(j).ToString().Trim() == "通過大陸地區(含香港、澳門)證照之人次")
                        {
                            dr["COUNT"] = int.Parse(crow.GetCell(j).ToString().Trim());
                            dr["EXAM_TYPE"] = "China";
                            dr["IS_CEFB1"] = "N";
                            DataRow newdr = dt.NewRow();
                            newdr.ItemArray = dr.ItemArray;
                            dt.Rows.Add(newdr);
                        }
                        if (headerRow.GetCell(j).ToString().Trim() == "通過其他地區證照之人次")
                        {
                            dr["COUNT"] = int.Parse(crow.GetCell(j).ToString().Trim());
                            dr["EXAM_TYPE"] = "Other";
                            dr["IS_CEFB1"] = "N";
                            DataRow newdr = dt.NewRow();
                            newdr.ItemArray = dr.ItemArray;
                            dt.Rows.Add(newdr);
                        }
                        if (headerRow.GetCell(j).ToString().Trim() == "通過人次")
                        {
                            dr["COUNT"] = int.Parse(crow.GetCell(j).ToString().Trim());
                            dr["EXAM_TYPE"] = "English";
                            DataRow newdr = dt.NewRow();
                            newdr.ItemArray = dr.ItemArray;
                            dt.Rows.Add(newdr);
                        }
                        if (headerRow.GetCell(j).ToString().Trim() == "非英語類通過人次")
                        {
                            dr["COUNT"] = int.Parse(crow.GetCell(j).ToString().Trim());
                            dr["EXAM_TYPE"] = "NonEnglish";
                            DataRow newdr = dt.NewRow();
                            newdr.ItemArray = dr.ItemArray;
                            dt.Rows.Add(newdr);
                        }

                        //dr["IS_CEFB1"] = "N";
                        //if (headerRow.GetCell(j).ToString().Trim() == "")
                        //    dr["TOTAL_COUNT"] = int.Parse(crow.GetCell(j).ToString().Trim());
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
            string[] key = IPEntities.GetsysKey("SEQ_RPT", data.Rows.Count);
            int i = 0;
            foreach (DataRow dr in data.Rows)
            {
                //string key = objConn.GetHexKey(objConn.GetSysKey("SEQ_RPT"));

                string Sql = string.Format(@"
INSERT INTO SYS_RPT_STUDENT13
(RPT_KEY,RPT_SERIAL_KEY,RPT_MST_KEY
,UNIVERSITY_KEY,CUSTOM_DEP_KEY,DEPARTMENT_ID,DEPARTMENT_NAME,DEP_DET_ID,

STUDY_SITUATION,EXAM_TYPE,EXAM_NAME,IS_CEFB1,RANK,COUNT

,ACTIVE,TRX_DATE,TRX_USER_KEY,TRX_USER_SERIAL_KEY,ISCED_ID)
VALUES
('{0}','{1}','{2}'
,'{3}','{4}','{5}','{6}','{7}'
,'{8}','{9}',N'{10}','{11}',N'{12}','{13}'
,'{14}','{15}','{16}','{17}','{18}')"
                    , key[i].Replace('[', ' ').Replace(']', ' ').Trim(), 1, Mstkey, dr["UNIVERSITY_KEY"], dr["DEPARTMENT_KEY"], dr["DEPARTMENT_ID"], dr["DEPARTMENT_NAME"], dr["DEP_DET_ID"]
                    , dr["STUDY_SITUATION"], dr["EXAM_TYPE"], dr["EXAM_NAME"], dr["IS_CEFB1"], dr["RANK"].ToString().Trim(), dr["COUNT"]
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
            obj.Columns.Add("STUDY_SITUATION");
            obj.Columns.Add("EXAM_TYPE");
            obj.Columns.Add("EXAM_NAME");
            obj.Columns.Add("IS_CEFB1");
            obj.Columns.Add("RANK");
            obj.Columns.Add("COUNT", typeof(int));
            obj.Columns.Add("TOTAL_COUNT", typeof(int));
            return obj;
        }
    }
}