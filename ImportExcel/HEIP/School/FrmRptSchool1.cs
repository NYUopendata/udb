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

namespace ImportExcel
{
    public partial class FrmRptSchool1 : BaseForm, ImportAction
    {
        public string strYear = string.Empty;
        public string strSemester = string.Empty;
        public string strStatus = string.Empty;
        public string UniName = string.Empty;
        public string TempUniName = string.Empty;
        public Dictionary<string, string> DynamicArgList;
        private XSSFWorkbook workbook;
        private ISheet ISheet;

        public FrmRptSchool1()
        {
            InitializeComponent();
        }

        public FrmRptSchool1(string strGet)
        {
            InitializeComponent();
            this.strAuto = strGet;
        }

        private void FrmRptSchool1_Load(object sender, EventArgs e)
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
                        decimal AREA_TYPE_A, AREA_TYPE_A1, AREA_TYPE_B, AREA_TYPE_B1, AREA_TYPE_C, AREA_TYPE_C1, AREA_TYPE_D, AREA_TYPE_E = 0;
                        if (headerRow.GetCell(j).ToString().Trim() == "學年度")
                        {
                            dr["YEAR"] = crow.GetCell(j).ToString();
                        }
                        if (headerRow.GetCell(j).ToString().Trim() == "學期")
                        {
                            dr["SEMESTER"] = crow.GetCell(j).ToString();
                        }
                        if (headerRow.GetCell(j).ToString().Trim() == "學校代碼")
                        {
                            dr["UNIVERSITY_ID"] = crow.GetCell(j).ToString().PadLeft(4, '0');
                            dr["UNIVERSITY_KEY"] = Public.GetUniversityKey(dr["UNIVERSITY_ID"].ToString());
                            UniName = dr["UNIVERSITY_KEY"].ToString();
                        }
                        if (headerRow.GetCell(j).ToString().Trim() == "建築地點代碼")
                        {
                            dr["ARCHITECTRUE_SITE"] = crow.GetCell(j).ToString().Trim();
                        }
                        //自行使用：Owner
                        //全部出租(借)給其他(校外)單位使用：RentFull
                        //部分面積出租(借)給其他(校外)單位使用】:RentPart

                        if (headerRow.GetCell(j).ToString().Trim() == "出租(借)情況")
                        {
                            switch (crow.GetCell(j).ToString().Trim())
                            {
                                case "自行使用":
                                    dr["RENT_STATUS"] = "Owner";
                                    break;
                                case "全部出租(借)給其他(校外)單位使用":
                                    dr["RENT_STATUS"] = "RentFull";
                                    break;
                                case "部份面積出租(借)給其他(校外)單位使用":
                                    dr["RENT_STATUS"] = "RentPart";
                                    break;
                                default:
                                    dr["RENT_STATUS"] = crow.GetCell(j).ToString().Trim();
                                    break;
                            }
                        }
                        //教學研究建築：Education
                        //學生宿舍：Lodging
                        //教職員宿舍：Teacher
                        //學校附屬機構：Ancillary
                        //其他建築：Other

                        if (headerRow.GetCell(j).ToString().Trim() == "建築類別")
                        {
                            switch (crow.GetCell(j).ToString().Trim())
                            {
                                case "教學研究建築":
                                    dr["ARCHITECTRUE_TYPE"] = "Education";
                                    break;
                                case "學生宿舍":
                                    dr["ARCHITECTRUE_TYPE"] = "Lodging";
                                    break;
                                case "教職員宿舍":
                                    dr["ARCHITECTRUE_TYPE"] = "Teacher";
                                    break;
                                case "學校附屬機構":
                                    dr["ARCHITECTRUE_TYPE"] = "Ancillary";
                                    break;
                                case "其他建築":
                                    dr["ARCHITECTRUE_TYPE"] = "Other";
                                    break;
                                default:
                                    dr["ARCHITECTRUE_TYPE"] = crow.GetCell(j).ToString().Trim();
                                    break;
                            }
                        }
                        if (headerRow.GetCell(j).ToString().Trim() == "建築地點")
                        {
                            dr["ARCHITECTRUE_SITE"] = Public.GetCountID(crow.GetCell(j).ToString());
                        }
                        if (headerRow.GetCell(j).ToString().Trim() == "校區")
                        {
                            dr["UNIVERSITY_AREA"] = crow.GetCell(j).ToString().Trim();
                        }
                        if (headerRow.GetCell(j).ToString().Trim() == "權屬別")
                        {
                            dr["ARCHITECTRUE_KIND"] = crow.GetCell(j).ToString().Trim();
                        }
                        if (headerRow.GetCell(j).ToString().Trim() == "建築名稱")
                        {
                            dr["ARCHITECTRUE_NAME"] = crow.GetCell(j).ToString().Trim().Replace("'", "''");
                        }
                        if (headerRow.GetCell(j).ToString().Trim() == "建築證明文件類別")
                        {
                            if (string.IsNullOrEmpty(dr["ARCHITECTRUE_CERT"].ToString()))
                                dr["ARCHITECTRUE_CERT"] = crow.GetCell(j).ToString().Trim();
                        }
                        if (headerRow.GetCell(j).ToString().Trim() == "使用執照字號")
                        {
                            dr["CERTIFICATE_NUMBER"] = crow.GetCell(j).ToString().Trim();
                        }
                        if (headerRow.GetCell(j).ToString().Trim() == "建築樓層數")
                        {
                            decimal.TryParse(crow.GetCell(j).ToString().Trim().Replace("'", "''").Replace(",", "").Replace("_", "").Trim(), out AREA_TYPE_A);
                            dr["AREA_TYPE_A"] = AREA_TYPE_A;
                        }
                        if (headerRow.GetCell(j).ToString().Trim() == "地下室建築樓層數")
                        {
                            decimal.TryParse(dr["AREA_TYPE_A"].ToString(), out AREA_TYPE_A);
                            decimal.TryParse(crow.GetCell(j).ToString().Trim().Replace("'", "''").Replace(",", "").Replace("_", "").Trim(), out AREA_TYPE_A1);
                            dr["AREA_TYPE_A"] = AREA_TYPE_A + AREA_TYPE_A1;
                        }
                        if (headerRow.GetCell(j).ToString().Trim() == "所有權狀面積(含地下室)")
                        {
                            decimal.TryParse(crow.GetCell(j).ToString().Trim().Replace("'", "''").Replace(",", "").Replace("_", "").Trim(), out AREA_TYPE_B);
                            dr["AREA_TYPE_B"] = AREA_TYPE_B;
                        }
                        if (headerRow.GetCell(j).ToString().Trim() == "所有權狀面積(平方公尺)_地下室樓地板面積")
                        {
                            decimal.TryParse(dr["AREA_TYPE_B"].ToString(), out AREA_TYPE_B);
                            decimal.TryParse(crow.GetCell(j).ToString().Trim().Replace("'", "''").Replace(",", "").Replace("_", "").Trim(), out AREA_TYPE_B1);
                            dr["AREA_TYPE_B"] = AREA_TYPE_B + AREA_TYPE_B1;
                        }
                        if (headerRow.GetCell(j).ToString().Trim() == "使用執照面積(含地下室)")
                        {
                            decimal.TryParse(crow.GetCell(j).ToString().Trim().Replace("'", "''").Replace(",", "").Replace("_", "").Trim(), out AREA_TYPE_C);
                            dr["AREA_TYPE_C"] = AREA_TYPE_C;
                        }
                        if (headerRow.GetCell(j).ToString().Trim() == "使用執照面積(平方公尺)_地下室樓地板面積")
                        {
                            decimal.TryParse(dr["AREA_TYPE_C"].ToString(), out AREA_TYPE_C);
                            decimal.TryParse(crow.GetCell(j).ToString().Trim().Replace("'", "''").Replace(",", "").Replace("_", "").Trim(), out AREA_TYPE_C1);
                            dr["AREA_TYPE_C"] = AREA_TYPE_C + AREA_TYPE_C1;
                        }
                        if (headerRow.GetCell(j).ToString().Trim() == "提供正式學籍學生活動、教學研究使用之總面積")
                        {
                            decimal.TryParse(crow.GetCell(j).ToString().Trim().Replace("'", "''").Replace(",", "").Replace("_", "").Trim(), out AREA_TYPE_D);
                            dr["AREA_TYPE_D"] = AREA_TYPE_D;
                        }
                        if (headerRow.GetCell(j).ToString().Trim() == "提供推廣教育或對外營業使用之樓地板面積")
                        {
                            decimal.TryParse(crow.GetCell(j).ToString().Trim().Replace("'", "''").Replace(",", "").Replace("_", "").Trim(), out AREA_TYPE_E);
                            if (string.IsNullOrEmpty(dr["AREA_TYPE_E"].ToString()))
                                dr["AREA_TYPE_E"] = AREA_TYPE_E;
                            else
                                dr["AREA_TYPE_E"] = AREA_TYPE_E + decimal.Parse(dr["AREA_TYPE_E"].ToString());
                        }
                        if (headerRow.GetCell(j).ToString().Trim() == "補充說明")
                        {
                            dr["COMMENT"] = crow.GetCell(j).ToString().Trim().Replace("'", "''").Replace(",", "").Replace("_", "").Trim(); ;
                        }
                    }
                }
                //if (TempUniName == string.Empty)
                //    TempUniName = UniName;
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
            string Mstkey = Public.GetRptMstKey(data.Rows[0]["YEAR"].ToString(), "0");
            List<string> lstsql = new List<string>();
            foreach (DataRow dr in data.Rows)
            {
                string key = Agent_Conn.ActiveucClient.GetHexKey(Agent_Conn.ActiveucClient.GetSysKey("SEQ_RPT"));
                string Sql = string.Format(@"
INSERT INTO SYS_RPT_SCHOOL1
(RPT_KEY,RPT_SERIAL_KEY,RPT_MST_KEY
,UNIVERSITY_KEY,ARCHITECTRUE_SITE,UNIVERSITY_AREA,ARCHITECTRUE_KIND
,ARCHITECTRUE_NAME,AREA_TYPE_A,AREA_TYPE_B,AREA_TYPE_C,AREA_TYPE_D,AREA_TYPE_E,COMMENT,RENT_STATUS,ARCHITECTRUE_TYPE
,ACTIVE,TRX_DATE,TRX_USER_KEY,TRX_USER_SERIAL_KEY)
VALUES
('{0}','{1}','{2}','{3}','{4}','{5}','{6}',N'{7}','{8}','{9}','{10}','{11}','{12}',N'{13}','{14}','{15}','{16}','{17}','{18}','{19}')"
                    , key, 1, Mstkey, dr["UNIVERSITY_KEY"]
                    , dr["ARCHITECTRUE_SITE"], dr["UNIVERSITY_AREA"], dr["ARCHITECTRUE_KIND"], dr["ARCHITECTRUE_NAME"]
                    , dr["AREA_TYPE_A"].ToString() == string.Empty ? "0" : dr["AREA_TYPE_A"], dr["AREA_TYPE_B"].ToString() == string.Empty ? "0" : dr["AREA_TYPE_B"]
                    , dr["AREA_TYPE_C"].ToString() == string.Empty ? "0" : dr["AREA_TYPE_C"], dr["AREA_TYPE_D"].ToString() == string.Empty ? "0" : dr["AREA_TYPE_D"]
                    , dr["AREA_TYPE_E"], dr["COMMENT"], dr["RENT_STATUS"], dr["ARCHITECTRUE_TYPE"]
                    , 'N', DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss"), "0000001", 1);
                lstsql.Add(Sql);
                List<string> Cert = new List<string>();
                if (string.IsNullOrEmpty(dr["ARCHITECTRUE_CERT"].ToString()))
                    lstsql.Add(DetSql(key, "E", string.Empty));
                else
                {
                    string[] Certs = dr["ARCHITECTRUE_CERT"].ToString().Trim().Split(',');
                    foreach (string obj in Certs)
                    {
                        switch (obj.Trim())
                        {
                            case "A":

                                lstsql.Add(DetSql(key, "A", dr["CERTIFICATE_NUMBER"].ToString()));
                                break;

                            case "B":
                                lstsql.Add(DetSql(key, "B", string.Empty));
                                break;

                            case "C":
                                lstsql.Add(DetSql(key, "C", string.Empty));
                                break;

                            case "D":
                                lstsql.Add(DetSql(key, "D", string.Empty));
                                break;

                            case "E":
                                lstsql.Add(DetSql(key, "E", string.Empty));
                                break;

                            case "F":
                                lstsql.Add(DetSql(key, "F", string.Empty));
                                break;
                        }
                    }
                }
            }
            string Error = string.Empty;
            Agent_Conn.ActiveucClient.SQLExec(lstsql.ToArray(), out Error);
        }

        public string DetSql(string RptKey, string Cert, string Number)
        {
            string Sql = string.Empty;
            string Detkey = Agent_Conn.ActiveucClient.GetHexKey(Agent_Conn.ActiveucClient.GetSysKey("SEQ_RPT"));
            Sql = string.Format(@"
INSERT INTO SYS_RPT_SCHOOL1_DET
(RPT_DET_KEY,RPT_DET_SERIAL_KEY,RPT_KEY
,ARCHITECTRUE_CERT,CERTIFICATE_NUMBER
,ACTIVE,TRX_DATE,TRX_USER_KEY,TRX_USER_SERIAL_KEY)
VALUES
('{0}','{1}','{2}','{3}','{4}','{5}','{6}','{7}','{8}')"
                   , Detkey, 1, RptKey, Cert
                   , Number
                   , 'N', DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss"), "0000001", 1);
            return Sql;
        }

        public DataTable Data()
        {
            DataTable obj = new DataTable();
            obj.Columns.Add("YEAR");
            obj.Columns.Add("SEMESTER");
            obj.Columns.Add("UNIVERSITY_KEY");
            obj.Columns.Add("UNIVERSITY_ID");
            obj.Columns.Add("ARCHITECTRUE_SITE");
            obj.Columns.Add("ARCHITECTRUE_CERT");
            obj.Columns.Add("CERTIFICATE_NUMBER");
            obj.Columns.Add("RENT_STATUS");
            obj.Columns.Add("ARCHITECTRUE_TYPE");
            obj.Columns.Add("UNIVERSITY_AREA");
            obj.Columns.Add("ARCHITECTRUE_KIND");
            obj.Columns.Add("ARCHITECTRUE_NAME");
            obj.Columns.Add("AREA_TYPE_A");
            obj.Columns.Add("AREA_TYPE_B");
            obj.Columns.Add("AREA_TYPE_C");
            obj.Columns.Add("AREA_TYPE_D");
            obj.Columns.Add("AREA_TYPE_E");
            obj.Columns.Add("COMMENT");
            return obj;
        }

        public DataTable Det_Data()
        {
            DataTable obj = new DataTable();
            obj.Columns.Add("UNIVERSITY_KEY");
            obj.Columns.Add("ARCHITECTRUE_CERT");
            return obj;
        }
    }
}