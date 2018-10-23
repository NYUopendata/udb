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
    public partial class FrmRptStudent9 : BaseForm, ImportAction
    {
        public string strYear = string.Empty;
        public string strSemester = string.Empty;
        public string strStatus = string.Empty;
        public string UniName = string.Empty;
        public string TempUniName = string.Empty;
        public Dictionary<string, string> DynamicArgList;
        private XSSFWorkbook workbook;
        private ISheet ISheet;

        public FrmRptStudent9()
        {
            InitializeComponent();
        }

        public FrmRptStudent9(string strGet)
        {
            InitializeComponent();
            this.strAuto = strGet;
        }

        private void FrmRptStudent9_Load(object sender, EventArgs e)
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

        public bool StudentImport(ISheet Sheet, ref DataTable dt)
        {
            int startRowCnt = 1;
            //if (!GetFirstRowData(ref ISheet))
            //{
            //    return false;
            //}
            string SheetName = ISheet.SheetName;
            for (int i = startRowCnt; i < ISheet.LastRowNum + 1; i++)
            {
                DataRow dr = dt.NewRow();
                IRow crow = ISheet.GetRow(i);
                IRow headerRow = ISheet.GetRow(0);
                if (crow == null)
                    continue;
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
                        if (headerRow.GetCell(j).ToString().Trim() == "新制學系代碼")
                            dr["ISCED_ID"] = crow.GetCell(j).ToString();
                        if (headerRow.GetCell(j).ToString().Trim() == "學系代碼")
                            dr["DEPARTMENT_ID"] = crow.GetCell(j).ToString();
                        if (headerRow.GetCell(j).ToString() == "學系名稱")
                        {
                            dr["DEPARTMENT_NAME"] = crow.GetCell(j).ToString();
                        }
                        if (headerRow.GetCell(j).ToString() == "群組代碼")
                            dr["GROUP_ID"] = crow.GetCell(j).ToString();
                        if (headerRow.GetCell(j).ToString() == "群組名稱")
                            dr["GROUP_NAME"] = crow.GetCell(j).ToString();
                        if (headerRow.GetCell(j).ToString() == "學制代碼")
                        {
                            dr["DEP_DET_ID"] = Public.GetSchoolSystembyID(crow.GetCell(j).ToString());
                        }
                        if (headerRow.GetCell(j).ToString().Trim() == "學制名稱")
                        {
                            dr["DEP_DET_ID"] = Public.GetSchoolSystembyName(crow.GetCell(j).ToString().Trim());
                        }
                        if (headerRow.GetCell(j).ToString() == "身份類別")
                        {
                            switch (crow.GetCell(j).ToString().Trim())
                            {
                                case "一般生":
                                    dr["STATUS"] = "N";
                                    break;

                                case "原住民":
                                    dr["STATUS"] = "Y";
                                    break;

                                default:
                                    dr["STATUS"] = crow.GetCell(j).ToString().Trim();
                                    break;
                            }
                        }
                        if (headerRow.GetCell(j).ToString() == "TERM")
                            dr["TERM"] = crow.GetCell(j).ToString().Trim();
                        if (headerRow.GetCell(j).ToString() == "因素")
                            dr["FACTOR"] = crow.GetCell(j).ToString().PadLeft(3, '0').Trim();
                        if (headerRow.GetCell(j).ToString() == "性別")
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
                        if (headerRow.GetCell(j).ToString() == "學期內新辦理休學人數因病因素")
                            InsertDataRow(headerRow.GetCell(j).ToString().Trim(), crow.GetCell(j).ToString(), dr, ref dt);
                        if (headerRow.GetCell(j).ToString() == "學期內新辦理休學人數因經濟困難因素")
                            InsertDataRow(headerRow.GetCell(j).ToString().Trim(), crow.GetCell(j).ToString(), dr, ref dt);
                        if (headerRow.GetCell(j).ToString() == "學期內新辦理休學人數因學業志趣因素")
                            InsertDataRow(headerRow.GetCell(j).ToString().Trim(), crow.GetCell(j).ToString(), dr, ref dt);
                        if (headerRow.GetCell(j).ToString() == "學期內新辦理休學人數因學業成績因素")
                            InsertDataRow(headerRow.GetCell(j).ToString().Trim(), crow.GetCell(j).ToString(), dr, ref dt);
                        if (headerRow.GetCell(j).ToString() == "學期內新辦理休學人數因志趣不合因素")
                            InsertDataRow(headerRow.GetCell(j).ToString().Trim(), crow.GetCell(j).ToString(), dr, ref dt);
                        if (headerRow.GetCell(j).ToString() == "學期內新辦理休學人數因工作需求因素")
                            InsertDataRow(headerRow.GetCell(j).ToString().Trim(), crow.GetCell(j).ToString(), dr, ref dt);
                        if (headerRow.GetCell(j).ToString() == "學期內新辦理休學人數因懷孕因素")
                            InsertDataRow(headerRow.GetCell(j).ToString().Trim(), crow.GetCell(j).ToString(), dr, ref dt);
                        if (headerRow.GetCell(j).ToString() == "學期內新辦理休學人數因育嬰因素")
                            InsertDataRow(headerRow.GetCell(j).ToString().Trim(), crow.GetCell(j).ToString(), dr, ref dt);

                        //因兵役因素 因出國因素   因論文因素 因適應不良因素 因家人傷病因素 因考試訓練因素
                        if (headerRow.GetCell(j).ToString() == "學期內新辦理休學人數因兵役因素")
                            InsertDataRow(headerRow.GetCell(j).ToString().Trim(), crow.GetCell(j).ToString(), dr, ref dt);
                        if (headerRow.GetCell(j).ToString() == "學期內新辦理休學人數因出國因素")
                            InsertDataRow(headerRow.GetCell(j).ToString().Trim(), crow.GetCell(j).ToString(), dr, ref dt);
                        if (headerRow.GetCell(j).ToString() == "學期內新辦理休學人數因論文因素")
                            InsertDataRow(headerRow.GetCell(j).ToString().Trim(), crow.GetCell(j).ToString(), dr, ref dt);
                        if (headerRow.GetCell(j).ToString() == "學期內新辦理休學人數因適應不良因素")
                            InsertDataRow(headerRow.GetCell(j).ToString().Trim(), crow.GetCell(j).ToString(), dr, ref dt);
                        if (headerRow.GetCell(j).ToString() == "學期內新辦理休學人數因家人傷病因素")
                            InsertDataRow(headerRow.GetCell(j).ToString().Trim(), crow.GetCell(j).ToString(), dr, ref dt);
                        if (headerRow.GetCell(j).ToString() == "學期內新辦理休學人數因考試訓練因素")
                            InsertDataRow(headerRow.GetCell(j).ToString().Trim(), crow.GetCell(j).ToString(), dr, ref dt);

                        if (headerRow.GetCell(j).ToString() == "學期內新辦理休學人數其他因素")
                            InsertDataRow(headerRow.GetCell(j).ToString().Trim(), crow.GetCell(j).ToString(), dr, ref dt);
                        if (headerRow.GetCell(j).ToString() == "學期內休學減少人數因辦理復學")
                            InsertDataRow(headerRow.GetCell(j).ToString().Trim(), crow.GetCell(j).ToString(), dr, ref dt);
                        if (headerRow.GetCell(j).ToString() == "學期內休學減少人數因懷孕因素消失復學")
                            InsertDataRow(headerRow.GetCell(j).ToString().Trim(), crow.GetCell(j).ToString(), dr, ref dt);
                        if (headerRow.GetCell(j).ToString() == "學期內休學減少人數因育嬰因素消失復學")
                            InsertDataRow(headerRow.GetCell(j).ToString().Trim(), crow.GetCell(j).ToString(), dr, ref dt);

                        //因退學因素
                        if (headerRow.GetCell(j).ToString() == "學期內休學減少人數因退學因素")
                            InsertDataRow(headerRow.GetCell(j).ToString().Trim(), crow.GetCell(j).ToString(), dr, ref dt);

                        if (headerRow.GetCell(j).ToString() == "學期內休學減少人數其他因素")
                            InsertDataRow(headerRow.GetCell(j).ToString().Trim(), crow.GetCell(j).ToString(), dr, ref dt);
                        if (headerRow.GetCell(j).ToString() == "至學期底總休學人數因病因素")
                            InsertDataRow(headerRow.GetCell(j).ToString().Trim(), crow.GetCell(j).ToString(), dr, ref dt);
                        if (headerRow.GetCell(j).ToString() == "至學期底總休學人數因經濟困難因素")
                            InsertDataRow(headerRow.GetCell(j).ToString().Trim(), crow.GetCell(j).ToString(), dr, ref dt);
                        if (headerRow.GetCell(j).ToString() == "至學期底總休學人數因學業志趣因素")
                            InsertDataRow(headerRow.GetCell(j).ToString().Trim(), crow.GetCell(j).ToString(), dr, ref dt);
                        if (headerRow.GetCell(j).ToString() == "至學期底總休學人數因學業成績因素")
                            InsertDataRow(headerRow.GetCell(j).ToString().Trim(), crow.GetCell(j).ToString(), dr, ref dt);
                        if (headerRow.GetCell(j).ToString() == "至學期底總休學人數因志趣不合因素")
                            InsertDataRow(headerRow.GetCell(j).ToString().Trim(), crow.GetCell(j).ToString(), dr, ref dt);
                        if (headerRow.GetCell(j).ToString() == "至學期底總休學人數因工作需求因素")
                            InsertDataRow(headerRow.GetCell(j).ToString().Trim(), crow.GetCell(j).ToString(), dr, ref dt);
                        if (headerRow.GetCell(j).ToString() == "至學期底總休學人數因懷孕因素")
                            InsertDataRow(headerRow.GetCell(j).ToString().Trim(), crow.GetCell(j).ToString(), dr, ref dt);
                        if (headerRow.GetCell(j).ToString() == "至學期底總休學人數因育嬰因素")
                            InsertDataRow(headerRow.GetCell(j).ToString().Trim(), crow.GetCell(j).ToString(), dr, ref dt);

                        //因兵役因素 因出國因素   因論文因素 因適應不良因素 因家人傷病因素 因考試訓練因素
                        if (headerRow.GetCell(j).ToString() == "至學期底總休學人數因兵役因素")
                            InsertDataRow(headerRow.GetCell(j).ToString().Trim(), crow.GetCell(j).ToString(), dr, ref dt);
                        if (headerRow.GetCell(j).ToString() == "至學期底總休學人數因出國因素")
                            InsertDataRow(headerRow.GetCell(j).ToString().Trim(), crow.GetCell(j).ToString(), dr, ref dt);
                        if (headerRow.GetCell(j).ToString() == "至學期底總休學人數因論文因素")
                            InsertDataRow(headerRow.GetCell(j).ToString().Trim(), crow.GetCell(j).ToString(), dr, ref dt);
                        if (headerRow.GetCell(j).ToString() == "至學期底總休學人數因適應不良因素")
                            InsertDataRow(headerRow.GetCell(j).ToString().Trim(), crow.GetCell(j).ToString(), dr, ref dt);
                        if (headerRow.GetCell(j).ToString() == "至學期底總休學人數因家人傷病因素")
                            InsertDataRow(headerRow.GetCell(j).ToString().Trim(), crow.GetCell(j).ToString(), dr, ref dt);
                        if (headerRow.GetCell(j).ToString() == "至學期底總休學人數因考試訓練因素")
                            InsertDataRow(headerRow.GetCell(j).ToString().Trim(), crow.GetCell(j).ToString(), dr, ref dt);

                        if (headerRow.GetCell(j).ToString() == "至學期底總休學人數其他因素")
                            InsertDataRow(headerRow.GetCell(j).ToString().Trim(), crow.GetCell(j).ToString(), dr, ref dt);
                    }
                }
                //                if (!string.IsNullOrEmpty(dr["UNIVERSITY_ID"].ToString().Trim()) && int.Parse(dr["COUNT"].ToString()) > 0)
                //                {
                //                    DataRow[] drold = dt.Select(string.Format(@"UNIVERSITY_ID='{0}' AND DEPARTMENT_ID='{1}' AND
                //DEP_DET_ID='{2}' AND STATUS='{3}' AND TERM='{4}' AND FACTOR='{5}' AND GENDER='{6}' AND DEPARTMENT_NAME='{6}'"
                //                       , dr["UNIVERSITY_ID"].ToString(), dr["DEPARTMENT_ID"].ToString(), dr["DEP_DET_ID"].ToString()
                //                       , dr["STATUS"].ToString(), dr["TERM"].ToString(), dr["FACTOR"].ToString(), dr["GENDER"].ToString(), dr["DEPARTMENT_NAME"].ToString()));
                //                    if (drold.Length > 0)
                //                        drold[0]["COUNT"] = int.Parse(drold[0]["COUNT"].ToString()) + int.Parse(dr["COUNT"].ToString());
                //                    else
                //                        dt.Rows.Add(dr);
                //                }
                //if (TempUniName == string.Empty)
                //    TempUniName = UniName;
                //else if (TempUniName != string.Empty && TempUniName != UniName)
                //{
                //    SqlExecute(dt);
                //    dt.Rows.Clear();
                //    TempUniName = UniName;
                //}
            }
            SqlExecute(dt);
            return true;
        }

        public void InsertDataRow(string Header, string Cell, DataRow dr, ref DataTable dt)
        {
            double Count = 0;
            double.TryParse(Cell.Replace(",", "").Replace("_", "").Trim(), out Count);
            dr["COUNT"] = Count;
            switch (Header)
            {
                case "學期內新辦理休學人數因病因素":
                    dr["COUNT"] = Count;
                    dr["FACTOR"] = "001";
                    dr["TERM"] = "NEW";
                    break;

                case "學期內新辦理休學人數因經濟困難因素":
                    dr["COUNT"] = Count;
                    dr["FACTOR"] = "002";
                    dr["TERM"] = "NEW";
                    break;

                case "學期內新辦理休學人數因學業成績因素":
                    dr["COUNT"] = Count;
                    dr["FACTOR"] = "010";
                    dr["TERM"] = "NEW";
                    break;

                case "學期內新辦理休學人數因志趣不合因素":
                    dr["COUNT"] = Count;
                    dr["FACTOR"] = "011";
                    dr["TERM"] = "NEW";
                    break;

                case "學期內新辦理休學人數因工作需求因素":
                    dr["COUNT"] = Count;
                    dr["FACTOR"] = "004";
                    dr["TERM"] = "NEW";
                    break;

                case "學期內新辦理休學人數因懷孕因素":
                    dr["COUNT"] = Count;
                    dr["FACTOR"] = "005";
                    dr["TERM"] = "NEW";
                    break;

                case "學期內新辦理休學人數因育嬰因素":
                    dr["COUNT"] = Count;
                    dr["FACTOR"] = "006";
                    dr["TERM"] = "NEW";
                    break;

                case "學期內新辦理休學人數因兵役因素":
                    dr["COUNT"] = Count;
                    dr["FACTOR"] = "012";
                    dr["TERM"] = "NEW";
                    break;

                case "學期內新辦理休學人數因出國因素":
                    dr["COUNT"] = Count;
                    dr["FACTOR"] = "013";
                    dr["TERM"] = "NEW";
                    break;

                case "學期內新辦理休學人數因論文因素":
                    dr["COUNT"] = Count;
                    dr["FACTOR"] = "014";
                    dr["TERM"] = "NEW";
                    break;

                case "學期內新辦理休學人數因適應不良因素":
                    dr["COUNT"] = Count;
                    dr["FACTOR"] = "015";
                    dr["TERM"] = "NEW";
                    break;

                case "學期內新辦理休學人數因家人傷病因素":
                    dr["COUNT"] = Count;
                    dr["FACTOR"] = "016";
                    dr["TERM"] = "NEW";
                    break;

                case "學期內新辦理休學人數因考試訓練因素":
                    dr["COUNT"] = Count;
                    dr["FACTOR"] = "017";
                    dr["TERM"] = "NEW";
                    break;

                case "學期內新辦理休學人數其他因素":
                    dr["COUNT"] = Count;
                    dr["FACTOR"] = "008";
                    dr["TERM"] = "NEW";
                    break;

                case "學期內休學減少人數因辦理復學":
                    dr["COUNT"] = Count;
                    dr["FACTOR"] = "009";
                    dr["TERM"] = "CHANGE";
                    break;

                case "學期內休學減少人數因懷孕因素消失復學":
                    dr["COUNT"] = Count;
                    dr["FACTOR"] = "005";
                    dr["TERM"] = "CHANGE";
                    break;

                case "學期內休學減少人數因育嬰因素消失復學":
                    dr["COUNT"] = Count;
                    dr["FACTOR"] = "006";
                    dr["TERM"] = "CHANGE";
                    break;

                case "學期內休學減少人數因退學因素":
                    dr["COUNT"] = Count;
                    dr["FACTOR"] = "018";
                    dr["TERM"] = "CHANGE";
                    break;

                case "學期內休學減少人數其他因素":
                    dr["COUNT"] = Count;
                    dr["FACTOR"] = "008";
                    dr["TERM"] = "CHANGE";
                    break;

                case "至學期底總休學人數因病因素":
                    dr["COUNT"] = Count;
                    dr["FACTOR"] = "001";
                    dr["TERM"] = "TOTAL";
                    break;

                case "至學期底總休學人數因經濟困難因素":
                    dr["COUNT"] = Count;
                    dr["FACTOR"] = "002";
                    dr["TERM"] = "TOTAL";
                    break;

                case "至學期底總休學人數因學業成績因素":
                    dr["COUNT"] = Count;
                    dr["FACTOR"] = "010";
                    dr["TERM"] = "TOTAL";
                    break;

                case "至學期底總休學人數因志趣不合因素":
                    dr["COUNT"] = Count;
                    dr["FACTOR"] = "011";
                    dr["TERM"] = "TOTAL";
                    break;

                case "至學期底總休學人數因工作需求因素":
                    dr["COUNT"] = Count;
                    dr["FACTOR"] = "004";
                    dr["TERM"] = "TOTAL";
                    break;

                case "至學期底總休學人數因懷孕因素":
                    dr["COUNT"] = Count;
                    dr["FACTOR"] = "005";
                    dr["TERM"] = "TOTAL";
                    break;

                case "至學期底總休學人數因育嬰因素":
                    dr["COUNT"] = Count;
                    dr["FACTOR"] = "006";
                    dr["TERM"] = "TOTAL";
                    break;

                case "至學期底總休學人數因兵役因素":
                    dr["COUNT"] = Count;
                    dr["FACTOR"] = "012";
                    dr["TERM"] = "TOTAL";
                    break;

                case "至學期底總休學人數因出國因素":
                    dr["COUNT"] = Count;
                    dr["FACTOR"] = "013";
                    dr["TERM"] = "TOTAL";
                    break;

                case "至學期底總休學人數因論文因素":
                    dr["COUNT"] = Count;
                    dr["FACTOR"] = "014";
                    dr["TERM"] = "TOTAL";
                    break;

                case "至學期底總休學人數因適應不良因素":
                    dr["COUNT"] = Count;
                    dr["FACTOR"] = "015";
                    dr["TERM"] = "TOTAL";
                    break;

                case "至學期底總休學人數因家人傷病因素":
                    dr["COUNT"] = Count;
                    dr["FACTOR"] = "016";
                    dr["TERM"] = "TOTAL";
                    break;

                case "至學期底總休學人數因考試訓練因素":
                    dr["COUNT"] = Count;
                    dr["FACTOR"] = "017";
                    dr["TERM"] = "TOTAL";
                    break;

                case "至學期底總休學人數其他因素":
                    dr["COUNT"] = Count;
                    dr["FACTOR"] = "008";
                    dr["TERM"] = "TOTAL";
                    break;
            }
            DataRow newdr = dt.NewRow();
            if (!string.IsNullOrEmpty(dr["UNIVERSITY_ID"].ToString().Trim()) && int.Parse(dr["COUNT"].ToString()) > 0)
            {
                DataRow[] drold = dt.Select(string.Format(@"UNIVERSITY_ID='{0}' AND DEPARTMENT_ID='{1}' AND
DEP_DET_ID='{2}' AND STATUS='{3}'  AND GENDER='{4}'  AND DEPARTMENT_NAME='{5}' AND TERM='{6}' AND FACTOR='{7}'"
                   , dr["UNIVERSITY_ID"].ToString(), dr["DEPARTMENT_ID"].ToString(), dr["DEP_DET_ID"].ToString()
                   , dr["STATUS"].ToString(), dr["GENDER"].ToString(), dr["DEPARTMENT_NAME"].ToString(), dr["TERM"].ToString()
                   , dr["FACTOR"].ToString()));
                if (drold.Length > 0)
                    drold[0]["COUNT"] = int.Parse(drold[0]["COUNT"].ToString()) + int.Parse(dr["COUNT"].ToString());
                else
                {
                    newdr.ItemArray = dr.ItemArray;
                    dt.Rows.Add(newdr);
                }
            }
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
INSERT INTO SYS_RPT_STUDENT9
(RPT_KEY,RPT_SERIAL_KEY,RPT_MST_KEY,SEMESTER
,UNIVERSITY_KEY,DEPARTMENT_ID,DEPARTMENT_NAME,DEP_DET_ID,

STATUS,GENDER,TERM,FACTOR,COUNT

,ACTIVE,TRX_DATE,TRX_USER_KEY,TRX_USER_SERIAL_KEY,ISCED_ID)
VALUES
('{0}','{1}','{2}','{3}','{4}','{5}','{6}','{7}','{8}','{9}','{10}','{11}','{12}','{13}','{14}','{15}','{16}','{17}')"
                    , key[i].Replace('[', ' ').Replace(']', ' ').Trim(), 1, Mstkey, dr["SEMESTER"], dr["UNIVERSITY_KEY"], dr["DEPARTMENT_ID"], dr["DEPARTMENT_NAME"], dr["DEP_DET_ID"]
                    , dr["STATUS"], dr["GENDER"], dr["TERM"], dr["FACTOR"], dr["COUNT"]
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
            obj.Columns.Add("STATUS");
            obj.Columns.Add("GENDER");
            obj.Columns.Add("TERM");
            obj.Columns.Add("FACTOR");
            obj.Columns.Add("COUNT", typeof(int));
            return obj;
        }
    }
}