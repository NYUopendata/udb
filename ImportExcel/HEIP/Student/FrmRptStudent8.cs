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
    public partial class FrmRptStudent8 : BaseForm
    {
        public string strYear = string.Empty;
        public string strSemester = string.Empty;
        public string strStatus = string.Empty;
        public Dictionary<string, string> DynamicArgList;
        private XSSFWorkbook workbook;
        private ISheet ISheet;

        public FrmRptStudent8()
        {
            InitializeComponent();
        }

        public FrmRptStudent8(string strGet)
        {
            InitializeComponent();
            this.strAuto = strGet;
        }

        private void FrmRptStudent8_Load(object sender, EventArgs e)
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

        private DataTable STUDENT8()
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
            obj.Columns.Add("NATION");
            obj.Columns.Add("DEP_DET_ID");
            obj.Columns.Add("TRAINING_AREA");
            obj.Columns.Add("PROOF_DATA");
            obj.Columns.Add("TRAINING_TYPE");
            obj.Columns.Add("FULL_COUNT");
            obj.Columns.Add("PART_COUNT");
            obj.Columns.Add("HOURS");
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

                    DataTable table = STUDENT8();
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
                        }
                        if (headerRow.GetCell(j).ToString().Trim() == "新制學系代碼")
                        {
                            dr["ISCED_ID"] = crow.GetCell(j).ToString();
                        }
                        if (headerRow.GetCell(j).ToString().Trim() == "舊制學系代碼")
                        {
                            dr["DEPARTMENT_ID"] = crow.GetCell(j).ToString();
                        }
                        if (headerRow.GetCell(j).ToString() == "學系名稱")
                        {
                            dr["DEPARTMENT_NAME"] = crow.GetCell(j).ToString();
                        }
                        if (headerRow.GetCell(j).ToString() == "學制代碼")
                        {
                            dr["DEP_DET_ID"] = Public.GetSchoolSystembyID(crow.GetCell(j).ToString());
                        }
                        if (headerRow.GetCell(j).ToString() == "學制名稱")
                        {
                            dr["DEP_DET_ID"] = Public.GetSchoolSystembyName(crow.GetCell(j).ToString());
                        }
                        if (headerRow.GetCell(j).ToString() == "國別")
                            dr["NATION"] = Public.GetNationid(crow.GetCell(j).ToString());
                        if (headerRow.GetCell(j).ToString() == "國別代碼")
                            dr["NATION"] = crow.GetCell(j).ToString();
                        if (headerRow.GetCell(j).ToString() == "實習場所")
                        {
                            switch (crow.GetCell(j).ToString().Trim())
                            {
                                case "校外":
                                    dr["TRAINING_AREA"] = "OUTSIDE";
                                    break;
                                case "學校附屬機構":
                                    dr["TRAINING_AREA"] = "BELONG";
                                    break;
                                default:
                                    dr["TRAINING_AREA"] = crow.GetCell(j).ToString().Trim();
                                    break;
                            }
                        }
                        if (headerRow.GetCell(j).ToString() == "證明文件類型")
                        {
                            switch (crow.GetCell(j).ToString().Trim())
                            {
                                case "有合約":
                                    dr["PROOF_DATA"] = "Contract";
                                    break;
                                case "有公函":
                                    dr["PROOF_DATA"] = "Letter";
                                    break;
                                case "其他":
                                    dr["PROOF_DATA"] = "Other";
                                    break;
                                default:
                                    dr["PROOF_DATA"] = crow.GetCell(j).ToString().Trim();
                                    break;
                            }
                        }
                        if (headerRow.GetCell(j).ToString() == "全部學分人數")
                        {
                            int FULL_COUNT, FULL_COUNT1 = 0;
                            int.TryParse(crow.GetCell(j).ToString(), out FULL_COUNT);
                            int.TryParse(dr["FULL_COUNT"].ToString(), out FULL_COUNT1);
                            dr["FULL_COUNT"] = FULL_COUNT1 + FULL_COUNT;
                        }
                        if (headerRow.GetCell(j).ToString() == "部分學分人數")
                        {
                            int PART_COUNT, PART_COUNT1 = 0;
                            int.TryParse(crow.GetCell(j).ToString(), out PART_COUNT);
                            int.TryParse(dr["PART_COUNT"].ToString(), out PART_COUNT1);
                            dr["PART_COUNT"] = PART_COUNT1 + PART_COUNT;
                        }
                        if (headerRow.GetCell(j).ToString() == "實習總時數")
                        {
                            Decimal Hours, Hours1 = 0;
                            Decimal.TryParse(crow.GetCell(j).ToString(), out Hours);
                            Decimal.TryParse(dr["HOURS"].ToString(), out Hours1);
                            dr["HOURS"] = Hours + Hours1;
                        }
                    }
                }
                if (!string.IsNullOrEmpty(dr["UNIVERSITY_ID"].ToString().Trim()))
                {
                    DataRow[] drold = dt.Select(string.Format(@"UNIVERSITY_ID='{0}' AND DEPARTMENT_ID='{5}'  AND DEPARTMENT_NAME='{1}' AND
DEP_DET_ID='{2}' AND TRAINING_AREA='{3}' AND PROOF_DATA='{4}'"
                        , dr["UNIVERSITY_ID"].ToString(), dr["DEPARTMENT_NAME"].ToString(), dr["DEP_DET_ID"].ToString()
                        , dr["TRAINING_AREA"].ToString(), dr["PROOF_DATA"].ToString(), dr["DEPARTMENT_ID"].ToString()));
                    if (drold.Length > 0)
                    {
                        drold[0]["FULL_COUNT"] = int.Parse(drold[0]["FULL_COUNT"].ToString()) + int.Parse(dr["FULL_COUNT"].ToString());
                        drold[0]["PART_COUNT"] = int.Parse(drold[0]["PART_COUNT"].ToString()) + int.Parse(dr["PART_COUNT"].ToString());
                        drold[0]["HOURS"] = Decimal.Parse(drold[0]["HOURS"].ToString()) + Decimal.Parse(dr["HOURS"].ToString());
                    }
                    else
                        dt.Rows.Add(dr);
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
                //string key = objConn.GetHexKey(objConn.GetSysKey("SEQ_RPT"));

                string Sql = string.Format(@"
INSERT INTO SYS_RPT_STUDENT8
(RPT_KEY,RPT_SERIAL_KEY,RPT_MST_KEY
,UNIVERSITY_KEY,DEPARTMENT_ID,DEPARTMENT_NAME,DEP_DET_ID,

TRAINING_AREA,PROOF_DATA,FULL_COUNT,PART_COUNT,HOURS

,ACTIVE,TRX_DATE,TRX_USER_KEY,TRX_USER_SERIAL_KEY,NATION,ISCED_ID)
VALUES
('{0}','{1}','{2}','{3}','{4}','{5}','{6}','{7}','{8}','{9}','{10}','{11}','{12}','{13}','{14}','{15}','{16}','{17}')"
                    , key[i].Replace('[', ' ').Replace(']', ' ').Trim(), 1, Mstkey, dr["UNIVERSITY_KEY"], dr["DEPARTMENT_ID"], dr["DEPARTMENT_NAME"], dr["DEP_DET_ID"]
                    , dr["TRAINING_AREA"], dr["PROOF_DATA"], dr["FULL_COUNT"], dr["PART_COUNT"], dr["HOURS"]
                    , 'N', DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss"), "0000001", 1, dr["NATION"], dr["ISCED_ID"]);
                lstsql.Add(Sql);
                i++;
            }
            string Error = string.Empty;
            Agent_Conn.ActiveucClient.SQLExec(lstsql.ToArray(), out Error);
        }
    }
}
