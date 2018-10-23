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
    public partial class FrmRptSchool8 : BaseForm, ImportAction
    {
        public string strYear = string.Empty;
        public string strSemester = string.Empty;
        public string strStatus = string.Empty;
        public string UniName = string.Empty;
        public string TempUniName = string.Empty;
        public Dictionary<string, string> DynamicArgList;
        XSSFWorkbook workbook;
        ISheet ISheet;
        Dictionary<string, string> Kind = new Dictionary<string, string>();
        Dictionary<string, string> Type = new Dictionary<string, string>();
        public FrmRptSchool8()
        {
            InitializeComponent();
            Kind.Add("軍公教遺族", "A");
            Kind.Add("現役軍人子女", "B");
            Kind.Add("身心障礙學生", "C");
            Kind.Add("身心障礙人士子女", "D");
            Kind.Add("低收入戶子女", "E");
            Kind.Add("中低收入戶子女", "F");
            Kind.Add("原住民族籍學生", "G");
            Kind.Add("特殊境遇家庭之子女", "H");
            Kind.Add("65歲以上", "I");
            Kind.Add("身心障礙學生及身心障礙人士子女", "J");
            Type.Add("卹內", "IN");
            Type.Add("卹滿", "FULL");
            Type.Add("重度", "HEAVY");
            Type.Add("中度", "MIDDLE");
            Type.Add("輕度", "LIGHT");
        }
        public FrmRptSchool8(string strGet)
        {
            InitializeComponent();
            this.strAuto = strGet;
        }
        private void FrmRptSchool8_Load(object sender, EventArgs e)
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
                string[] TYPE = { "軍公教遺族子女卹內", "軍公教遺族子女卹滿", "現役軍人子女"
                                            , "身心障礙學生重度", "身心障礙學生中度", "身心障礙學生輕度"
                                            , "身心障礙人士子女重度", "身心障礙人士子女中度", "身心障礙人士子女輕度"
                                            , "低收入戶學生", "中低收入戶學生","原住民學生","特殊境遇家庭之子女","65歲以上" };
                
                    for (int j = crow.FirstCellNum; j < crow.LastCellNum; j++)
                    {
                        if (crow != null && crow.GetCell(j) != null && crow.GetCell(j).ToString().Trim() != string.Empty)
                        {
                            if (headerRow.GetCell(j).ToString() == "學年度")
                                dr["YEAR"] = crow.GetCell(j).ToString().Replace("_", "").Trim();
                            if (headerRow.GetCell(j).ToString() == "學期")
                                dr["SEMESTER"] = crow.GetCell(j).ToString().Replace("_", "").Trim();
                            if (headerRow.GetCell(j).ToString().Trim() == "學校代碼")
                            {
                                dr["UNIVERSITY_ID"] = crow.GetCell(j).ToString().PadLeft(4, '0');
                                dr["UNIVERSITY_KEY"] = Public.GetUniversityKey(dr["UNIVERSITY_ID"].ToString());
                            }
                            if (headerRow.GetCell(j).ToString().Trim() == "學校名稱")
                            {
                                //dr["UNIVERSITY_ID"] = Public.GetUniversityIDbyName(crow.GetCell(j).ToString().Trim());
                                //dr["UNIVERSITY_KEY"] = Public.GetUniversityKey(dr["UNIVERSITY_ID"].ToString());
                            }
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

                            foreach (string objtype in TYPE)
                            {
                                if (headerRow.GetCell(j).ToString().Trim().Contains(objtype))
                                {
                                    switch (objtype)
                                    {
                                        case "軍公教遺族子女卹內":
                                            dr["KIND"] = "A";
                                            dr["TYPE"] = "IN";
                                            break;
                                        case "軍公教遺族子女卹滿":
                                            dr["KIND"] = "A";
                                            dr["TYPE"] = "FULL";
                                            break;
                                        case "現役軍人子女":
                                            dr["KIND"] = "B";
                                            dr["TYPE"] = "";
                                            break;
                                        case "身心障礙學生重度":
                                            dr["KIND"] = "C";
                                            dr["TYPE"] = "HEAVY";
                                            break;
                                        case "身心障礙學生中度":
                                            dr["KIND"] = "C";
                                            dr["TYPE"] = "MIDDLE";
                                            break;
                                        case "身心障礙學生輕度":
                                            dr["KIND"] = "C";
                                            dr["TYPE"] = "LIGHT";
                                            break;
                                        case "身心障礙人士子女重度":
                                            dr["KIND"] = "D";
                                            dr["TYPE"] = "HEAVY";
                                            break;
                                        case "身心障礙人士子女中度":
                                            dr["KIND"] = "D";
                                            dr["TYPE"] = "MIDDLE";
                                            break;
                                        case "身心障礙人士子女輕度":
                                            dr["KIND"] = "D";
                                            dr["TYPE"] = "LIGHT";
                                            break;
                                        case "低收入戶學生":
                                            dr["KIND"] = "E";
                                            dr["TYPE"] = "";
                                            break;
                                        case "中低收入戶學生":
                                            dr["KIND"] = "F";
                                            dr["TYPE"] = "";
                                            break;
                                        case "原住民學生":
                                            dr["KIND"] = "G";
                                            dr["TYPE"] = "";
                                            break;
                                        case "特殊境遇家庭之子女":
                                            dr["KIND"] = "H";
                                            dr["TYPE"] = "";
                                            break;
                                        case "65歲以上":
                                            dr["KIND"] = "I";
                                            dr["TYPE"] = "";
                                            break;
                                    }
                                    if (headerRow.GetCell(j).ToString().Trim() == string.Format("{0}人次", objtype))
                                    {
                                        int Count, Count_o = 0;
                                        int.TryParse(crow.GetCell(j).ToString().Replace("_", "").Replace("-", "").Replace("*", "").Trim(), out Count);
                                        int.TryParse(dr["COUNT"].ToString(), out Count_o);
                                        dr["COUNT"] = Count;

                                    }
                                    if (headerRow.GetCell(j).ToString().Trim() == string.Format("{0}金額", objtype))
                                    {
                                        double DOLLAR, DOLLAR_o = 0;
                                        double.TryParse(crow.GetCell(j).ToString().Replace("_", "").Replace("-", "").Replace("*", "").Trim(), out DOLLAR);
                                        double.TryParse(dr["DOLLAR"].ToString(), out DOLLAR_o);
                                        dr["DOLLAR"] = DOLLAR;
                                        DataRow newdr = dt.NewRow();
                                        newdr.ItemArray = dr.ItemArray;
                                        dt.Rows.Add(newdr);
                                    }
                                    
                                }
                                
                            }
                        }
                    }
                    //try
                    //{
                    //    if (!string.IsNullOrEmpty(dr["UNIVERSITY_ID"].ToString().Trim()))
                    //    {
                    //        dt.Rows.Add(dr);
                    //    }
                    //    else
                    //    {

                    //    }
                    //}
                    //catch (Exception ex)
                    //{
                    //}
                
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

        public void SqlExecute(DataTable data)
        {
            if (data.Rows.Count == 0)
                return;
            SysSeq api = new SysSeq();
            string[] key = IPEntities.GetsysKey("SEQ_RPT", data.Rows.Count);
            int i = 0;
            List<string> lstsql = new List<string>();
            foreach (DataRow dr in data.Rows)
            {
                string Mstkey = Public.GetRptMstKey(dr["YEAR"].ToString(), dr["SEMESTER"].ToString());
                
                string Sql = string.Format(@"
INSERT INTO SYS_RPT_SCHOOL8
(RPT_KEY,RPT_SERIAL_KEY,RPT_MST_KEY
,UNIVERSITY_KEY,KIND,TYPE,GENDER
,COUNT,DOLLAR
,ACTIVE,TRX_DATE,TRX_USER_KEY,TRX_USER_SERIAL_KEY)
VALUES
('{0}','{1}','{2}','{3}','{4}','{5}','{6}','{7}','{8}','{9}','{10}','{11}','{12}')"
                    , key[i], 1, Mstkey, dr["UNIVERSITY_KEY"]
                    , dr["KIND"], dr["TYPE"], dr["GENDER"], dr["COUNT"], dr["DOLLAR"]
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
            obj.Columns.Add("KIND");
            obj.Columns.Add("TYPE");
            obj.Columns.Add("GENDER");
            obj.Columns.Add("COUNT");
            obj.Columns.Add("DOLLAR");
            return obj;
        }
    }
}
