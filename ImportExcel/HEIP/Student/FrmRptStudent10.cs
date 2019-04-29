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
using System.Collections;
using System.Globalization;
using IP_Web.DataAccess.IP;

namespace ImportExcel
{
    public partial class FrmRptStudent10 : BaseForm, ImportAction
    {
        public string strYear = string.Empty;
        public string strSemester = string.Empty;
        public string strStatus = string.Empty;
        public string UniName = string.Empty;
        public string TempUniName = string.Empty;
        public Dictionary<string, string> DynamicArgList;
        private XSSFWorkbook workbook;
        private ISheet ISheet;

        public FrmRptStudent10()
        {
            InitializeComponent();
        }

        public FrmRptStudent10(string strGet)
        {
            InitializeComponent();
            this.strAuto = strGet;
        }

        private void FrmRptStudent10_Load(object sender, EventArgs e)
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

        public bool StudentImport(ISheet ISheet, ref DataTable dt)
        {
            //if (!GetFirstRowData(ref ISheet))
            //{
            //    return false;
            //}
            DataFormatter dataFormatter = new DataFormatter(CultureInfo.CurrentCulture);
            //string SheetName = ISheet.SheetName;
            //IEnumerator rows = ISheet.GetRowEnumerator();
            //IRow iheaderRow = ISheet.GetRow(0);
            //while (rows.MoveNext())
            //{
            //    DataRow dr = dt.NewRow();
            //    IRow row = (IRow)rows.Current;
            //    if (row.Cells.All(d => d.CellType == CellType.Blank)) break;
            //    foreach(ICell cell in row.Cells)
            //    {
            //        if (cell.CellType.Equals(CellType.Blank))
            //            break;
            //        string value = dataFormatter.FormatCellValue(cell);
            //        dr[cell.ColumnIndex] = value;

            //    }

            //    for (int i = 0; i < row.LastCellNum; i++)
            //    {
            //    }
            //}
            IRow iheaderRow = ISheet.GetRow(0);
            IEnumerator rows = ISheet.GetRowEnumerator();
            while (rows.MoveNext())
            {
                DataRow dr = dt.NewRow();
                IRow row = (IRow)rows.Current;
                if (row.RowNum.Equals(0))
                    continue;
                if (row.Cells.All(d => d.CellType == CellType.Blank)) break;

                #region Cell填值

                foreach (ICell cell in row.Cells)
                {
                    if (cell.CellType.Equals(CellType.Blank))
                        break;
                    string value = dataFormatter.FormatCellValue(cell);
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim() == "學年度")
                        dr["YEAR"] = value.ToString();
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim() == "學期")
                    {
                        switch (value.ToString())
                        {
                            case "上":
                                dr["SEMESTER"] = 1;
                                break;

                            case "下":
                                dr["SEMESTER"] = 2;
                                break;

                            default:
                                dr["SEMESTER"] = value.ToString();
                                break;
                        }
                    }
                    if ((iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim() == "學校代碼"))
                    {
                        dr["UNIVERSITY_ID"] = value.PadLeft(4, '0');
                        dr["UNIVERSITY_KEY"] = Public.GetUniversityKey(dr["UNIVERSITY_ID"].ToString());
                    }
                    if ((iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim() == "學校名稱"))
                    {
                        dr["UNIVERSITY_NAME"] = value;
                        UniName = value;
                    }
                    if ((iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim() == "新制學系代碼"))
                    {
                        dr["ISCED_ID"] = value;
                        dr["DEPARTMENT_ID"] = value;
                    }

                    if ((iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim() == "學系代碼"))
                    {
                        dr["ISCED_ID"] = value;
                        dr["DEPARTMENT_ID"] = value;
                    }
                    if ((iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim() == "學系名稱"))
                    {
                        dr["DEPARTMENT_NAME"] = value.Trim();
                    }
                    if ((iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim() == "群組代碼"))
                        dr["GROUP_ID"] = value;
                    if ((iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim() == "群組名稱"))
                        dr["GROUP_NAME"] = value;
                    if ((iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim() == "學制代碼"))
                    {
                        dr["DEP_DET_ID"] = Public.GetSchoolSystembyID(value);
                    }
                    if ((iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim() == "學制名稱"))
                    {
                        dr["DEP_DET_ID"] = Public.GetSchoolSystembyName(value);
                    }
                    if ((iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim() == "身份類別"))
                    {
                        switch (value.Trim())
                        {
                            case "一般生":
                                dr["STATUS"] = "N";
                                break;

                            case "原住民":
                                dr["STATUS"] = "Y";
                                break;

                            default:
                                dr["STATUS"] = value.Trim();
                                break;
                        }
                    }
                    if ((iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim() == "性別"))
                    {
                        switch (value.Trim())
                        {
                            case "男":
                                dr["GENDER"] = "Male";
                                break;

                            case "女":
                                dr["GENDER"] = "Female";
                                break;

                            default:
                                dr["GENDER"] = value.Trim();
                                break;
                        }
                    }
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim() == "因學業成績因素")
                        InsertDataRow(iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim(), value, dr, ref dt);
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim() == "因操行成績因素")
                        InsertDataRow(iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim(), value, dr, ref dt);
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim() == "因志趣不合因素")
                        InsertDataRow(iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim(), value, dr, ref dt);
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim() == "因逾期未註冊因素")
                        InsertDataRow(iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim(), value, dr, ref dt);
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim() == "因休學逾期未復學因素")
                        InsertDataRow(iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim(), value, dr, ref dt);
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim() == "因懷孕因素")
                        InsertDataRow(iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim(), value, dr, ref dt);
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim() == "因育嬰因素")
                        InsertDataRow(iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim(), value, dr, ref dt);
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim() == "因病因素")
                        InsertDataRow(iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim(), value, dr, ref dt);
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim() == "因工作需求因素")
                        InsertDataRow(iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim(), value, dr, ref dt);
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim() == "其他因素(不含死亡)")
                        InsertDataRow(iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim(), value, dr, ref dt);
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim() == "因經濟困難因素")
                        InsertDataRow(iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim(), value, dr, ref dt);
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim() == "因生涯規劃因素")
                        InsertDataRow(iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim(), value, dr, ref dt);
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim() == "因開除學籍因素")
                        InsertDataRow(iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim(), value, dr, ref dt);
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim() == "因死亡因素")
                        InsertDataRow(iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim(), value, dr, ref dt);
                }

                #endregion Cell填值
            }
            SqlExecute(dt);
            return true;
        }

        public void InsertDataRow(string Header, string Cell, DataRow dr, ref DataTable dt)
        {
            double.TryParse(Cell.Replace(",", "").Replace("_", "").Trim(), out double Count);
            dr["COUNT"] = Count;
            switch (Header)
            {
                case "因學業成績因素":
                    dr["COUNT"] = Count;
                    dr["FACTOR"] = "001";
                    break;

                case "因操行成績因素":
                    dr["COUNT"] = Count;
                    dr["FACTOR"] = "002";
                    break;

                case "因志趣不合因素":
                    dr["COUNT"] = Count;
                    dr["FACTOR"] = "003";
                    break;

                case "因逾期未註冊因素":
                    dr["COUNT"] = Count;
                    dr["FACTOR"] = "004";
                    break;

                case "因休學逾期未復學因素":
                    dr["COUNT"] = Count;
                    dr["FACTOR"] = "005";
                    break;

                case "因懷孕因素":
                    dr["COUNT"] = Count;
                    dr["FACTOR"] = "006";
                    break;

                case "因育嬰因素":
                    dr["COUNT"] = Count;
                    dr["FACTOR"] = "007";
                    break;

                case "因病因素":
                    dr["COUNT"] = Count;
                    dr["FACTOR"] = "011";
                    break;

                case "因工作需求因素":
                    dr["COUNT"] = Count;
                    dr["FACTOR"] = "012";
                    break;

                case "因經濟困難因素":
                    dr["COUNT"] = Count;
                    dr["FACTOR"] = "013";
                    break;

                case "因生涯規劃因素":
                    dr["COUNT"] = Count;
                    dr["FACTOR"] = "014";
                    break;

                case "其他因素(不含死亡)":
                    dr["COUNT"] = Count;
                    dr["FACTOR"] = "008";
                    break;

                case "因開除學籍因素":
                    dr["COUNT"] = Count;
                    dr["FACTOR"] = "009";
                    break;

                case "因死亡因素":
                    dr["COUNT"] = Count;
                    dr["FACTOR"] = "010";
                    break;
            }
            DataRow newdr = dt.NewRow();
            if (!string.IsNullOrEmpty(dr["UNIVERSITY_ID"].ToString().Trim()) && int.Parse(dr["COUNT"].ToString()) > 0)
            {
                DataRow[] drold = dt.Select(string.Format(@"UNIVERSITY_ID='{0}' AND DEPARTMENT_ID='{1}' AND
DEP_DET_ID='{2}' AND STATUS='{3}'  AND GENDER='{4}'  AND DEPARTMENT_NAME='{5}' AND FACTOR='{6}'"
                   , dr["UNIVERSITY_ID"].ToString(), dr["DEPARTMENT_ID"].ToString(), dr["DEP_DET_ID"].ToString()
                   , dr["STATUS"].ToString(), dr["GENDER"].ToString(), dr["DEPARTMENT_NAME"].ToString()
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
                //string key = Agent_Conn.ActiveucClient.GetHexKey(Agent_Conn.ActiveucClient.GetSysKey("SEQ_RPT"));

                string Sql = string.Format(@"
INSERT INTO SYS_RPT_STUDENT10
(RPT_KEY,RPT_SERIAL_KEY,RPT_MST_KEY,SEMESTER
,UNIVERSITY_KEY,DEPARTMENT_ID,DEPARTMENT_NAME,DEP_DET_ID,

STATUS,GENDER,FACTOR,COUNT

,ACTIVE,TRX_DATE,TRX_USER_KEY,TRX_USER_SERIAL_KEY,ISCED_ID)
VALUES
('{0}','{1}','{2}','{3}','{4}','{5}','{6}','{7}','{8}','{9}','{10}','{11}','{12}','{13}','{14}','{15}','{16}')"
                    , key[i].Replace('[', ' ').Replace(']', ' ').Trim(), 1, Mstkey, dr["SEMESTER"], dr["UNIVERSITY_KEY"], dr["DEPARTMENT_ID"], dr["DEPARTMENT_NAME"], dr["DEP_DET_ID"]
                    , dr["STATUS"], dr["GENDER"], dr["FACTOR"], dr["COUNT"]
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
            obj.Columns.Add("FACTOR");
            obj.Columns.Add("COUNT", typeof(int));
            return obj;
        }
    }
}