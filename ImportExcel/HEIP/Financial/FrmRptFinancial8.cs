using NPOI.XSSF.UserModel;
using NPOI.SS.UserModel;
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using HEIP.Web.Api;

namespace ImportExcel
{
    public partial class FrmRptFinancial8 : BaseForm, ImportAction
    {
        public string strYear = string.Empty;
        public string strSemester = string.Empty;
        public string strStatus = string.Empty;
        public string UniName = string.Empty;
        public string TempUniName = string.Empty;
        public Dictionary<string, string> DynamicArgList;
        private XSSFWorkbook workbook;
        private ISheet Sheet;

        public FrmRptFinancial8()
        {
            InitializeComponent();
        }

        public FrmRptFinancial8(string strGet)
        {
            InitializeComponent();
            this.strAuto = strGet;
        }

        private void FrmRptFinancial8_Load(object sender, EventArgs e)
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
                    try
                    {
                        StudentImport(Sheet, ref table);
                    }
                    catch (Exception ex)
                    {
                    }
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

            if (Header.Contains("預算數"))
            {
                dr["BUDGET_TYPE"] = "A";
                dr["ITEM_NAME"] = Header.Replace("預算數", "").ToString().Trim();
            }
            if (Header.Contains("決算數"))
            {
                dr["BUDGET_TYPE"] = "B";
                dr["ITEM_NAME"] = Header.Replace("決算數", "").ToString().Trim();
            }
            dr["DOLLAR"] = Count;
            DataRow newdr = dt.NewRow();
            newdr.ItemArray = dr.ItemArray;
            dt.Rows.Add(newdr);
        }

        public bool StudentImport(ISheet ISheet, ref DataTable dt)
        {
            int startRowCnt = 1;
            //if (!GetFirstRowData(ref ISheet))
            //{
            //    return false;
            //}
            string SheetName = ISheet.SheetName;
            string ColType = string.Empty;
            string ColName = string.Empty;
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
                        if (headerRow.GetCell(j).ToString().Trim() == "年度")
                        {
                            dr["YEAR"] = crow.GetCell(j).ToString().Trim();
                        }
                        if (headerRow.GetCell(j).ToString().Trim() == "學校代碼")
                        {
                            dr["UNIVERSITY_ID"] = crow.GetCell(j).ToString().PadLeft(4, '0');
                            dr["UNIVERSITY_KEY"] = Public.GetUniversityKey(crow.GetCell(j).ToString().PadLeft(4, '0'));
                        }

                        //if (headerRow.GetCell(j).ToString().Trim() == "學校代碼_技專")
                        //{
                        //    dr["UNIVERSITY_ID"] = Public.GetTechUniversityID(crow.GetCell(j).ToString().PadLeft(4, '0'));
                        //    dr["UNIVERSITY_KEY"] = Public.GetUniversityKey(dr["UNIVERSITY_ID"].ToString());
                        //}
                        if (headerRow.GetCell(j).ToString().Trim() == "科目編號")
                        {
                            dr["ITEM_NAME"] = crow.GetCell(j).ToString();
                        }
                        if (headerRow.GetCell(j).ToString().Trim() == "項目名稱")
                        {
                            string Sql = string.Format(@"SELECT * FROM SSYS_COMBOBOX_LIST WHERE DATA_TYPE='FINANCIAL8'");
                            DataTable Combo = Agent_Conn.ActiveucClient.GetDataReader(Sql, "");
                            foreach (DataRow objdr in Combo.Rows)
                            {
                                if (crow.GetCell(j).ToString().Trim() == objdr["DATA_NAME"].ToString().Trim())
                                    dr["ITEM_NAME"] = objdr["DATA_ID"].ToString();
                            }
                        }
                        //if (headerRow.GetCell(j).ToString().Trim() == "預算數(千元)")
                        //{
                        //    dr["BUDGET_TYPE"] = "A";
                        //    double TECH_TRANSFER = 0;
                        //    double.TryParse(crow.GetCell(j).ToString().Replace(",", "").Replace("_", "").Trim(), out TECH_TRANSFER);
                        //    dr["DOLLAR"] = TECH_TRANSFER * 1000;
                        //}
                        //if (headerRow.GetCell(j).ToString().Trim() == "預算數")
                        //{
                        //    dr["BUDGET_TYPE"] = "A";
                        //    double TECH_TRANSFER = 0;
                        //    double.TryParse(crow.GetCell(j).ToString().Replace(",", "").Replace("_", "").Trim(), out TECH_TRANSFER);
                        //    dr["DOLLAR"] = TECH_TRANSFER;
                        //}
                        if (headerRow.GetCell(j).ToString().Trim() == "決算數")
                        {
                            dr["BUDGET_TYPE"] = "B";
                            double TECH_TRANSFER = 0;
                            double.TryParse(crow.GetCell(j).ToString().Replace(",", "").Replace("_", "").Trim(), out TECH_TRANSFER);
                            dr["DOLLAR"] = TECH_TRANSFER;
                        }
                        ///年度	學校代碼	學校名稱			A3決算數	A4決算數	A5決算數	A6決算數	A7決算數	A8決算數	A9決算數	A10決算數	A11決算數	A12決算數	A13決算數	A14決算數	A15決算數	A16決算數	A17決算數	A18決算數	A19決算數

                        //if (headerRow.GetCell(j).ToString().Trim() == "A1決算數")
                        //    InsertDataRow(headerRow.GetCell(j).ToString().Trim(), crow.GetCell(j).ToString(), dr, ref dt);
                        //if (headerRow.GetCell(j).ToString().Trim() == "A2決算數")
                        //    InsertDataRow(headerRow.GetCell(j).ToString().Trim(), crow.GetCell(j).ToString(), dr, ref dt);

                        //if (headerRow.GetCell(j).ToString().Trim() == "A3決算數")
                        //    InsertDataRow(headerRow.GetCell(j).ToString().Trim(), crow.GetCell(j).ToString(), dr, ref dt);

                        //if (headerRow.GetCell(j).ToString().Trim() == "A4決算數")
                        //    InsertDataRow(headerRow.GetCell(j).ToString().Trim(), crow.GetCell(j).ToString(), dr, ref dt);

                        //if (headerRow.GetCell(j).ToString().Trim() == "A5決算數")
                        //    InsertDataRow(headerRow.GetCell(j).ToString().Trim(), crow.GetCell(j).ToString(), dr, ref dt);

                        //if (headerRow.GetCell(j).ToString().Trim() == "A6決算數")
                        //    InsertDataRow(headerRow.GetCell(j).ToString().Trim(), crow.GetCell(j).ToString(), dr, ref dt);

                        //if (headerRow.GetCell(j).ToString().Trim() == "A7決算數")
                        //    InsertDataRow(headerRow.GetCell(j).ToString().Trim(), crow.GetCell(j).ToString(), dr, ref dt);

                        //if (headerRow.GetCell(j).ToString().Trim() == "A8決算數")
                        //    InsertDataRow(headerRow.GetCell(j).ToString().Trim(), crow.GetCell(j).ToString(), dr, ref dt);

                        //if (headerRow.GetCell(j).ToString().Trim() == "A9決算數")
                        //    InsertDataRow(headerRow.GetCell(j).ToString().Trim(), crow.GetCell(j).ToString(), dr, ref dt);

                        //if (headerRow.GetCell(j).ToString().Trim() == "A10決算數")
                        //    InsertDataRow(headerRow.GetCell(j).ToString().Trim(), crow.GetCell(j).ToString(), dr, ref dt);

                        //if (headerRow.GetCell(j).ToString().Trim() == "A11決算數")
                        //    InsertDataRow(headerRow.GetCell(j).ToString().Trim(), crow.GetCell(j).ToString(), dr, ref dt);

                        //if (headerRow.GetCell(j).ToString().Trim() == "A12決算數")
                        //    InsertDataRow(headerRow.GetCell(j).ToString().Trim(), crow.GetCell(j).ToString(), dr, ref dt);

                        //if (headerRow.GetCell(j).ToString().Trim() == "A13決算數")
                        //    InsertDataRow(headerRow.GetCell(j).ToString().Trim(), crow.GetCell(j).ToString(), dr, ref dt);

                        //if (headerRow.GetCell(j).ToString().Trim() == "A14決算數")
                        //    InsertDataRow(headerRow.GetCell(j).ToString().Trim(), crow.GetCell(j).ToString(), dr, ref dt);

                        //if (headerRow.GetCell(j).ToString().Trim() == "A15決算數")
                        //    InsertDataRow(headerRow.GetCell(j).ToString().Trim(), crow.GetCell(j).ToString(), dr, ref dt);
                        //if (headerRow.GetCell(j).ToString().Trim() == "A16決算數")
                        //    InsertDataRow(headerRow.GetCell(j).ToString().Trim(), crow.GetCell(j).ToString(), dr, ref dt);
                        //if (headerRow.GetCell(j).ToString().Trim() == "A17決算數")
                        //    InsertDataRow(headerRow.GetCell(j).ToString().Trim(), crow.GetCell(j).ToString(), dr, ref dt);
                        //if (headerRow.GetCell(j).ToString().Trim() == "A18決算數")
                        //    InsertDataRow(headerRow.GetCell(j).ToString().Trim(), crow.GetCell(j).ToString(), dr, ref dt);
                        //if (headerRow.GetCell(j).ToString().Trim() == "A19決算數")
                        //    InsertDataRow(headerRow.GetCell(j).ToString().Trim(), crow.GetCell(j).ToString(), dr, ref dt);
                    }
                }
                if (!string.IsNullOrEmpty(dr["UNIVERSITY_ID"].ToString().Trim()))
                {
                    dt.Rows.Add(dr);
                }
            }
            SqlExecute(dt);
            return true;
        }

        public void SqlExecute(DataTable data)
        {
            List<string> lstsql = new List<string>();
            string Mstkey = Public.GetRptMstKey(data.Rows[0]["YEAR"].ToString(), "0");
            SysSeq api = new SysSeq();
            string[] key = api.GetSysKey("SEQ_RPT", data.Rows.Count);
            int i = 0;
            foreach (DataRow dr in data.Rows)
            {
                
                //string key = Agent_Conn.ActiveucClient.GetHexKey(Agent_Conn.ActiveucClient.GetSysKey("SEQ_RPT"));
                
                string Sql = string.Format(@"
INSERT INTO SYS_RPT_FINANCIAL8
(RPT_KEY,RPT_SERIAL_KEY,RPT_MST_KEY
,UNIVERSITY_KEY,ITEM_NAME,BUDGET_TYPE,DOLLAR
,ACTIVE,TRX_DATE,TRX_USER_KEY,TRX_USER_SERIAL_KEY)
VALUES
('{0}','{1}','{2}','{3}','{4}','{5}','{6}','{7}','{8}','{9}','{10}')"
                    , key[i].Replace('[', ' ').Replace(']', ' ').Trim(), 1, Mstkey, dr["UNIVERSITY_KEY"]
                    , dr["ITEM_NAME"], dr["BUDGET_TYPE"], dr["DOLLAR"]
                    , 'N', DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss"), "0000001", 1);
                i++;
                lstsql.Add(Sql);
            }
            string Error = string.Empty;
            Agent_Conn.ActiveucClient.SQLExec(lstsql.ToArray(), out Error);
        }

        public DataTable Data()
        {
            DataTable obj = new DataTable();
            obj.Columns.Add("YEAR");
            obj.Columns.Add("UNIVERSITY_KEY");
            obj.Columns.Add("UNIVERSITY_ID");
            obj.Columns.Add("ITEM_NAME");
            obj.Columns.Add("BUDGET_TYPE");
            obj.Columns.Add("DOLLAR", typeof(double));
            return obj;
        }
    }
}