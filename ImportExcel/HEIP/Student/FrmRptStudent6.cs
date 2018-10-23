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
    public partial class FrmRptStudent6 : BaseForm
    {
        public string strYear = string.Empty;
        public string strSemester = string.Empty;
        public string strStatus = string.Empty;
        public Dictionary<string, string> DynamicArgList;
        private XSSFWorkbook workbook;
        private ISheet ISheet;

        public FrmRptStudent6()
        {
            InitializeComponent();
        }

        public FrmRptStudent6(string strGet)
        {
            InitializeComponent();
            this.strAuto = strGet;
        }

        private void FrmRptStudent6_Load(object sender, EventArgs e)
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

        private DataTable STUDENT6()
        {
            DataTable obj = new DataTable();
            obj.Columns.Add("YEAR");
            obj.Columns.Add("SEMESTER");
            obj.Columns.Add("UNIVERSITY_KEY");
            obj.Columns.Add("UNIVERSITY_ID");
            obj.Columns.Add("UNIVERSITY_NAME");
            obj.Columns.Add("DEPARTMENT_KEY");
            obj.Columns.Add("COLLEGE_NAME");
            obj.Columns.Add("ISCED_ID");
            obj.Columns.Add("DEPARTMENT_ID");
            obj.Columns.Add("DEPARTMENT_NAME");
            obj.Columns.Add("GROUP_ID");
            obj.Columns.Add("GROUP_NAME");
            obj.Columns.Add("DEP_DET_ID");
            obj.Columns.Add("NATION");
            obj.Columns.Add("OPPOSITE_AREA");
            obj.Columns.Add("COOPERATION_NAME");
            obj.Columns.Add("COOPERATION_E_NAME");
            obj.Columns.Add("DATE_TYPE");
            obj.Columns.Add("LEARN_CHINESE");
            obj.Columns.Add("GRADE");
            obj.Columns.Add("GENDER");
            obj.Columns.Add("COUNT", typeof(int));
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

                    DataTable table = STUDENT6();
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
            string SheetName = Sheet.SheetName;
            for (int i = startRowCnt; i < Sheet.LastRowNum + 1; i++)
            {
                DataRow dr = dt.NewRow();
                IRow crow = Sheet.GetRow(i);
                IRow headerRow = Sheet.GetRow(0);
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
                            dr["UNIVERSITY_ID"] = crow.GetCell(j).ToString();
                            dr["UNIVERSITY_KEY"] = Public.GetUniversityKey(dr["UNIVERSITY_ID"].ToString());
                        }
                        if (headerRow.GetCell(j).ToString() == "學校名稱")
                        {
                            dr["UNIVERSITY_NAME"] = crow.GetCell(j).ToString();
                        }
                        if (headerRow.GetCell(j).ToString().Trim() == "新制學系代碼")
                            dr["ISCED_ID"] = crow.GetCell(j).ToString();
                        if (headerRow.GetCell(j).ToString().Trim() == "學系代碼")
                            dr["DEPARTMENT_ID"] = crow.GetCell(j).ToString();
                        if (headerRow.GetCell(j).ToString().Trim() == "學院名稱")
                        {
                            dr["COLLEGE_NAME"] = crow.GetCell(j).ToString();
                        }
                        if (headerRow.GetCell(j).ToString() == "學系名稱")
                        {
                            dr["DEPARTMENT_NAME"] = crow.GetCell(j).ToString();
                        }
                        if (headerRow.GetCell(j).ToString() == "群組代碼")
                            dr["GROUP_ID"] = crow.GetCell(j).ToString();
                        if (headerRow.GetCell(j).ToString() == "群組名稱")
                            dr["GROUP_NAME"] = crow.GetCell(j).ToString();
                        if (headerRow.GetCell(j).ToString() == "學制代碼")
                            dr["DEP_DET_ID"] = Public.GetSchoolSystembyID(crow.GetCell(j).ToString().Trim());
                        if (headerRow.GetCell(j).ToString() == "學制名稱")
                            dr["DEP_DET_ID"] = Public.GetSchoolSystembyName(crow.GetCell(j).ToString().Trim());
                        if (headerRow.GetCell(j).ToString() == "國別分類")
                            dr["NATION"] = crow.GetCell(j).ToString().Trim();
                        if (headerRow.GetCell(j).ToString() == "對方學校國別名稱")
                            dr["OPPOSITE_AREA"] = Public.GetNationid(crow.GetCell(j).ToString());
                        if (headerRow.GetCell(j).ToString() == "對方學校國別代碼")
                            dr["OPPOSITE_AREA"] = crow.GetCell(j).ToString();
                        if (headerRow.GetCell(j).ToString() == "對方學校中文名稱")
                            dr["COOPERATION_NAME"] = crow.GetCell(j).ToString().Trim().Replace("'", "''").Trim();
                        if (headerRow.GetCell(j).ToString() == "對方學校英文名稱")
                            dr["COOPERATION_E_NAME"] = crow.GetCell(j).ToString().Replace("'", "''").Trim();
                        if (headerRow.GetCell(j).ToString() == "出國進修、交流期間名稱")
                        {
                            switch (crow.GetCell(j).ToString().Trim())
                            {
                                case "就讀一學期(含)以上未滿一學年(修讀學分者)":
                                    dr["DATE_TYPE"] = "003";
                                    break;
                                case "就讀一學期(含)以上未滿一學年(未修讀學分者)":
                                    dr["DATE_TYPE"] = "004";
                                    break;
                                case "就讀一學年(含)以上(修讀學分者)":
                                    dr["DATE_TYPE"] = "001";
                                    break;
                                case "就讀一學年(含)以上(未修讀學分者)":
                                    dr["DATE_TYPE"] = "002";
                                    break;
                                case "校方正式簽訂協議之短期研習或遊學團(修讀學分者)(包括寒暑假)":
                                    dr["DATE_TYPE"] = "007";
                                    break;
                                case "校方正式簽訂協議之短期研習或遊學團(未修讀學分者)(包括寒暑假)":
                                    dr["DATE_TYPE"] = "008";
                                    break;
                                case "交流期間超過2個月(含)以上，但未滿一學期(修讀學分者)":
                                    dr["DATE_TYPE"] = "005";
                                    break;
                                case "交流期間超過2個月(含)以上，但未滿一學期(未修讀學分者)":
                                    dr["DATE_TYPE"] = "006";
                                    break;
                                case "其他":
                                    dr["DATE_TYPE"] = "010";
                                    break;
                                case "個人身份選讀生":
                                    dr["DATE_TYPE"] = "009";
                                    break;
                                default:
                                    dr["DATE_TYPE"] = crow.GetCell(j).ToString().Replace("'", "''").Trim();
                                    break;
                            }
                        }
                        if (headerRow.GetCell(j).ToString() == "出國進修、交流期間")
                            dr["DATE_TYPE"] = crow.GetCell(j).ToString().Replace("'", "''").Trim();
                        if (headerRow.GetCell(j).ToString() == "來臺進修、交流期間")
                            dr["DATE_TYPE"] = crow.GetCell(j).ToString().Replace("'", "''").Trim();
                        if (headerRow.GetCell(j).ToString() == "進修、交流期間")
                        {
                            string TypeID = string.Empty;
                            switch (crow.GetCell(j).ToString().Trim())
                            {
                                case "1":
                                    TypeID = "001";
                                    break;

                                case "2":
                                    TypeID = "002";
                                    break;

                                case "3":
                                    TypeID = "003";
                                    break;

                                case "4":
                                    TypeID = "004";
                                    break;

                                case "5":
                                    TypeID = "005";
                                    break;

                                case "6":
                                    TypeID = "006";
                                    break;

                                case "7":
                                    TypeID = "007";
                                    break;

                                case "8":
                                    TypeID = "008";
                                    break;

                                case "9":
                                    TypeID = "009";
                                    break;

                                case "10":
                                    TypeID = "010";
                                    break;

                                default:
                                    TypeID = "000";
                                    break;
                            }
                            dr["DATE_TYPE"] = TypeID;
                        }
                        if (headerRow.GetCell(j).ToString() == "附設華語文中心")
                            dr["LEARN_CHINESE"] = crow.GetCell(j).ToString().Trim();
                        if (headerRow.GetCell(j).ToString() == "年級")
                            dr["GRADE"] = crow.GetCell(j).ToString();
                        if (headerRow.GetCell(j).ToString() == "性別")
                            dr["GENDER"] = crow.GetCell(j).ToString();

                        dr["GRADE"] = 0;
                        //if (headerRow.GetCell(j).ToString() == "附設華語文中心就讀情形有男")
                        //{
                        //    InsertDataRow(headerRow.GetCell(j).ToString().Trim(), crow.GetCell(j).ToString(), dr, ref dt);
                        //    int Count = 0;
                        //    int.TryParse(crow.GetCell(j).ToString(), out Count);
                        //    dr["COUNT"] = Count;
                        //    if (headerRow.GetCell(j).ToString().Trim().Contains("男"))
                        //        dr["GENDER"] = "Male";
                        //    if (headerRow.GetCell(j).ToString().Trim().Contains("女"))
                        //        dr["GENDER"] = "Female";
                        //    if (headerRow.GetCell(j).ToString().Trim().Contains("有"))
                        //        dr["LEARN_CHINESE"] = "Y";
                        //    if (headerRow.GetCell(j).ToString().Trim().Contains("無"))
                        //        dr["LEARN_CHINESE"] = "N";
                        //    if (headerRow.GetCell(j).ToString().Trim().Contains("附設華語文中心就讀情形"))
                        //        dr["NATION"] = "Abroad";
                        //    else
                        //        dr["NATION"] = "Native";
                        //    //if (!headerRow.GetCell(j).ToString().Trim().Contains("附設華語文中心就讀情形"))
                        //    //
                        //}

                        if (headerRow.GetCell(j).ToString() == "附設華語文中心就讀情形有男")
                            InsertDataRow(headerRow.GetCell(j).ToString().Trim(), crow.GetCell(j).ToString(), dr, ref dt);
                        if (headerRow.GetCell(j).ToString() == "附設華語文中心就讀情形有女")
                            InsertDataRow(headerRow.GetCell(j).ToString().Trim(), crow.GetCell(j).ToString(), dr, ref dt);
                        if (headerRow.GetCell(j).ToString() == "附設華語文中心就讀情形無男")
                            InsertDataRow(headerRow.GetCell(j).ToString().Trim(), crow.GetCell(j).ToString(), dr, ref dt);
                        if (headerRow.GetCell(j).ToString() == "附設華語文中心就讀情形無女")
                            InsertDataRow(headerRow.GetCell(j).ToString().Trim(), crow.GetCell(j).ToString(), dr, ref dt);
                        if (headerRow.GetCell(j).ToString() == "男")
                            InsertDataRow(headerRow.GetCell(j).ToString().Trim(), crow.GetCell(j).ToString(), dr, ref dt);
                        if (headerRow.GetCell(j).ToString() == "女")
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
        public void InsertDataRow(string Header, string Cell, DataRow dr, ref DataTable dt)
        {
            double Count = 0;
            double.TryParse(Cell.Replace(",", "").Replace("_", "").Trim(), out Count);
            dr["COUNT"] = Count;
            if (Header.Contains("男"))
                dr["GENDER"] = "Male";
            if (Header.Contains("女"))
                dr["GENDER"] = "Female";
            if (Header.Contains("有"))
                dr["LEARN_CHINESE"] = "Y";
            if (Header.Contains("無"))
                dr["LEARN_CHINESE"] = "N";
            if (Header.Contains("附設華語文中心就讀情形"))
                dr["NATION"] = "Abroad";
            else
                dr["NATION"] = "Native";
            DataRow newdr = dt.NewRow();
            newdr.ItemArray = dr.ItemArray;
            dt.Rows.Add(newdr);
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
INSERT INTO SYS_RPT_STUDENT6
(RPT_KEY,RPT_SERIAL_KEY,RPT_MST_KEY,SEMESTER
,UNIVERSITY_KEY,COLLEGE_NAME,DEPARTMENT_ID,DEPARTMENT_NAME,DEP_DET_ID,

NATION,OPPOSITE_AREA,COOPERATION_NAME,COOPERATION_E_NAME
,DATE_TYPE,LEARN_CHINESE,GRADE,GENDER,COUNT

,ACTIVE,TRX_DATE,TRX_USER_KEY,TRX_USER_SERIAL_KEY,ISCED_ID)
VALUES
('{0}','{1}','{2}','{3}','{4}','{5}','{6}','{7}','{8}','{9}','{10}',N'{11}',N'{12}','{13}','{14}','{15}','{16}','{17}','{18}','{19}','{20}','{21}','{22}')"
                    , key[i].Replace('[', ' ').Replace(']', ' ').Trim(), 1, Mstkey, dr["SEMESTER"], dr["UNIVERSITY_KEY"], dr["COLLEGE_NAME"], dr["DEPARTMENT_ID"], dr["DEPARTMENT_NAME"], dr["DEP_DET_ID"]
                    , dr["NATION"]
                    , dr["OPPOSITE_AREA"], dr["COOPERATION_NAME"], dr["COOPERATION_E_NAME"], dr["DATE_TYPE"]
                    , dr["LEARN_CHINESE"], dr["GRADE"], dr["GENDER"], dr["COUNT"]
                    , 'N', DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss"), "0000001", 1, dr["ISCED_ID"]);
                lstsql.Add(Sql);
                i++;
            }
            string Error = string.Empty;
            Agent_Conn.ActiveucClient.SQLExec(lstsql.ToArray(), out Error);
        }
    }
}