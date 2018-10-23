using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;
using System.IO;
using HEIP.Web.Api;
using IP_Web.DataAccess.IP;

namespace ImportExcel
{
    public partial class FrmRptResearchAuthorization : BaseForm, ImportAction
    {
        public string strYear = string.Empty;
        public string strSemester = string.Empty;
        public string strStatus = string.Empty;
        public string UniName = string.Empty;
        public string TempUniName = string.Empty;
        public Dictionary<string, string> DynamicArgList;
        private XSSFWorkbook workbook;
        private ISheet ISheet;

        public FrmRptResearchAuthorization()
        {
            InitializeComponent();
        }

        public FrmRptResearchAuthorization(string strGet)
        {
            InitializeComponent();
            this.strAuto = strGet;
        }

        public DataTable Data()
        {
            DataTable obj = new DataTable();
            obj.Columns.Add("YEAR");
            obj.Columns.Add("SEMESTER");
            obj.Columns.Add("UNIVERSITY_KEY");
            obj.Columns.Add("UNIVERSITY_ID");
            obj.Columns.Add("INVESTIGATE");
            obj.Columns.Add("TYPE");
            obj.Columns.Add("COUNT");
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
INSERT INTO SYS_RPT_RESEARCH_AUTHORIZATION
(RPT_KEY,RPT_SERIAL_KEY,RPT_MST_KEY
,UNIVERSITY_KEY
,INVESTIGATE,TYPE,COUNT
,ACTIVE,TRX_DATE,TRX_USER_KEY,TRX_USER_SERIAL_KEY)
VALUES
('{0}','{1}','{2}','{3}','{4}','{5}','{6}','{7}','{8}','{9}','{10}')"
                    , key[i].Replace('[', ' ').Replace(']', ' ').Trim(), 1, Mstkey, dr["UNIVERSITY_KEY"]
                    , dr["INVESTIGATE"], dr["TYPE"], dr["COUNT"]
                    , 'N', DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss"), "0000001", 1);
                lstsql.Add(Sql);
                i++;
            }
            string Error = string.Empty;
            Agent_Conn.ActiveucClient.SQLExec(lstsql.ToArray(), out Error);
        }

        public void InsertDataRow(string Header, string Cell, DataRow dr, ref DataTable dt)
        {
            double Count = 0;
            double.TryParse(Cell.Replace(",", "").Replace("_", "").Trim(), out Count);
            dr["COUNT"] = Count;
            switch(Header)
            {
                case "中華民國有實體審查專利公告數與新品種數合計":
                    dr["INVESTIGATE"] = "ROC";
                    dr["TYPE"] = "TOTAL";
                    break;
                case "中華民國有實體審查專利公告數":
                    dr["INVESTIGATE"] = "ROC";
                    dr["TYPE"] = "PATENT";
                    break;
                case "中華民國有實體審查新品種數":
                    dr["INVESTIGATE"] = "ROC";
                    dr["TYPE"] = "NEW_ITEM";
                    break;
                case "美國專利公告數合計":
                    dr["INVESTIGATE"] = "US";
                    dr["TYPE"] = "TOTAL";
                    break;
                case "其他國家有實體審查專利公告數與新品種數合計":
                    dr["INVESTIGATE"] = "OTHER";
                    dr["TYPE"] = "TOTAL";
                    break;
                case "其他國家有實體審查專利公告數":
                    dr["INVESTIGATE"] = "OTHER";
                    dr["TYPE"] = "PATENT";
                    break;
                case "其他國家有實體審查新品種數":
                    dr["INVESTIGATE"] = "OTHER";
                    dr["TYPE"] = "NEW_ITEM";
                    break;
                case "已授權之專利與新品種數合計":
                    dr["INVESTIGATE"] = "AUTHORISED";
                    dr["TYPE"] = "TOTAL";
                    break;
                case "已授權專利數":
                    dr["INVESTIGATE"] = "AUTHORISED";
                    dr["TYPE"] = "PATENT";
                    break;
                case "已授權新品種數":
                    dr["INVESTIGATE"] = "AUTHORISED";
                    dr["TYPE"] = "NEW_ITEM";
                    break;
            }
            DataRow newdr = dt.NewRow();
            newdr.ItemArray = dr.ItemArray;
            dt.Rows.Add(newdr);
        }

        public bool StudentImport(ISheet Sheet, ref DataTable dt)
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
                        decimal AREA_TYPE_A = 0;
                        if (headerRow.GetCell(j).ToString().Trim() == "年度")
                        {
                            dr["YEAR"] = crow.GetCell(j).ToString().Trim();
                        }
                        if (headerRow.GetCell(j).ToString().Trim() == "學期")
                        {
                            dr["SEMESTER"] = crow.GetCell(j).ToString().Trim();
                        }
                        if (headerRow.GetCell(j).ToString().Trim() == "學校代碼")
                        {
                            dr["UNIVERSITY_ID"] = crow.GetCell(j).ToString().PadLeft(4, '0');
                            dr["UNIVERSITY_KEY"] = Public.GetUniversityKey(dr["UNIVERSITY_ID"].ToString());
                            UniName = dr["UNIVERSITY_KEY"].ToString();
                        }
                        ///中華民國有實體審查專利公告數	中華民國有實體審查新品種數	美國專利公告數合計	其他國家有實體審查專利公告數	其他國家有實體審查新品種數	已授權專利數	已授權新品種數
                        ///SERVICE_KIND HAVE_LICENSE        COUNSELOR   EMPLOYMENT_COUNSELOR

                        if (headerRow.GetCell(j).ToString().Trim() == "中華民國有實體審查專利公告數與新品種數合計")
                            InsertDataRow(headerRow.GetCell(j).ToString().Trim(), crow.GetCell(j).ToString(), dr, ref dt);
                        if (headerRow.GetCell(j).ToString().Trim() == "中華民國有實體審查專利公告數")
                            InsertDataRow(headerRow.GetCell(j).ToString().Trim(), crow.GetCell(j).ToString(), dr, ref dt);
                        if (headerRow.GetCell(j).ToString().Trim() == "中華民國有實體審查新品種數")
                            InsertDataRow(headerRow.GetCell(j).ToString().Trim(), crow.GetCell(j).ToString(), dr, ref dt);
                        if (headerRow.GetCell(j).ToString().Trim() == "美國專利公告數合計")
                            InsertDataRow(headerRow.GetCell(j).ToString().Trim(), crow.GetCell(j).ToString(), dr, ref dt);
                        if (headerRow.GetCell(j).ToString().Trim() == "其他國家有實體審查專利公告數與新品種數合計")
                            InsertDataRow(headerRow.GetCell(j).ToString().Trim(), crow.GetCell(j).ToString(), dr, ref dt);
                        if (headerRow.GetCell(j).ToString().Trim() == "其他國家有實體審查專利公告數")
                            InsertDataRow(headerRow.GetCell(j).ToString().Trim(), crow.GetCell(j).ToString(), dr, ref dt);
                        if (headerRow.GetCell(j).ToString().Trim() == "其他國家有實體審查新品種數")
                            InsertDataRow(headerRow.GetCell(j).ToString().Trim(), crow.GetCell(j).ToString(), dr, ref dt);
                        if (headerRow.GetCell(j).ToString().Trim() == "已授權之專利與新品種數合計")
                            InsertDataRow(headerRow.GetCell(j).ToString().Trim(), crow.GetCell(j).ToString(), dr, ref dt);
                        if (headerRow.GetCell(j).ToString().Trim() == "已授權專利數")
                            InsertDataRow(headerRow.GetCell(j).ToString().Trim(), crow.GetCell(j).ToString(), dr, ref dt);
                        if (headerRow.GetCell(j).ToString().Trim() == "已授權新品種數")
                            InsertDataRow(headerRow.GetCell(j).ToString().Trim(), crow.GetCell(j).ToString(), dr, ref dt);
                    }
                }
                //if (!string.IsNullOrEmpty(dr["UNIVERSITY_ID"].ToString().Trim()))
                //{
                //    dt.Rows.Add(dr);
                //}
            }
            SqlExecute(dt);
            return true;
        }

        private void FrmRptResearchAuthorization_Load(object sender, EventArgs e)
        {

        }
    }
}
