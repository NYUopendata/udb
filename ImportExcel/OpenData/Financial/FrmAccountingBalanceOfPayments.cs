using ImportExcel.Interface;
using ImportExcel.OpenDataInputModel;
using IP_Web.DataAccess.IP;
using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ImportExcel.OpenData
{
    /// <summary>
    ///
    /// </summary>
    public partial class FrmAccountingBalanceOfPayments : BaseForm, InputDataAction<ACCOUNTING_BALANCE_OF_PAYMENTS>
    {
        public string strYear = string.Empty;
        public string strSemester = string.Empty;
        public string strStatus = string.Empty;
        public string UniName = string.Empty;
        public string TempUniName = string.Empty;
        public string DataSource = string.Empty;
        public string StudentStatus = string.Empty;
        public string FileName = string.Empty;
        public string YearType = string.Empty;
        public Dictionary<string, string> DynamicArgList;
        private XSSFWorkbook workbook;
        private ISheet ISheet;

        public FrmAccountingBalanceOfPayments()
        {
            InitializeComponent();
        }

        public FrmAccountingBalanceOfPayments(string strGet)
        {
            InitializeComponent();
            this.strAuto = strGet;
        }

        public bool Check()
        {
            throw new NotImplementedException();
        }

        public void Execute(IEnumerable<ACCOUNTING_BALANCE_OF_PAYMENTS> dataList)
        {
            dataList.ToList().ForEach(x => x.DATA_SOURCE = DataSource);
            dataList.ToList().ForEach(x => x.YEAR_TYPE = YearType);

            List<string> lstsql = new List<string>();
            //SysSeq api = new SysSeq();
            string[] key = IPEntities.GetsysKey("SEQ_RPT", dataList.Count());
            int i = 0;

            DataTable insertDataTable = Data();
            insertDataTable.TableName = "ACCOUNTING_BALANCE_OF_PAYMENTS";
            foreach (var data in dataList)
            {
                DataRow dr = insertDataTable.NewRow();
                dr["BALANCE_PAYMENTS_KEY"] = key[i].Replace('[', ' ').Replace(']', ' ').Trim();
                dr["BALANCE_PAYMENTS_SERIAL_KEY"] = 1;
                dr["YEAR"] = data.YEAR;
                dr["DATA_SOURCE"] = data.DATA_SOURCE;
                dr["UNIVERSITY_KEY"] = data.UNIVERSITY_KEY;
                dr["INCOME"] = data.INCOME;
                dr["EXPENDITURE"] = data.EXPENDITURE;
                dr["SURPLUS_OR_DEFICIT"] = data.SURPLUS_OR_DEFICIT;
                dr["ACCUMULATED_PROFIT_AND_LOSS"] = data.ACCUMULATED_PROFIT_AND_LOSS;
                dr["HAVE_DATA"] = Public.YN.Y.ToString();
                dr["ACTIVE"] = Public.YN.N.ToString();
                dr["TRX_DATE"] = IPEntities.GetSysDateTime();
                dr["TRX_USER_KEY"] = "Robot";
                dr["TRX_USER_SERIAL_KEY"] = 1;
                insertDataTable.Rows.Add(dr);
                //lstsql.Add(CreateSql(data, student, key[i].Replace('[', ' ').Replace(']', ' ').Trim()));
                i++;
            }
            string Error = string.Empty;
            //Agent_Conn.ActiveucClient.SQLExec(lstsql.ToArray(), out Error);
            Agent_Conn.ActiveucClient.ExecuteSqlBulkInsert(insertDataTable);
        }

        public DataTable Data()
        {
            DataTable obj = new DataTable();
            DataColumn dc = obj.Columns.Add("RPT_SEQ", typeof(int));
            dc.AutoIncrement = true;
            obj.Columns.Add("BALANCE_PAYMENTS_KEY");
            obj.Columns.Add("BALANCE_PAYMENTS_SERIAL_KEY", typeof(int));
            obj.Columns.Add("YEAR", typeof(int));
            obj.Columns.Add("DATA_SOURCE");
            obj.Columns.Add("UNIVERSITY_KEY");
            obj.Columns.Add("INCOME", typeof(decimal));
            obj.Columns.Add("EXPENDITURE", typeof(decimal));
            obj.Columns.Add("SURPLUS_OR_DEFICIT", typeof(decimal));
            obj.Columns.Add("HAVE_DATA");
            obj.Columns.Add("ACTIVE");
            obj.Columns.Add("TRX_DATE");
            obj.Columns.Add("TRX_USER_KEY");
            obj.Columns.Add("TRX_USER_SERIAL_KEY", typeof(int));
            obj.Columns.Add("ACCUMULATED_PROFIT_AND_LOSS", typeof(decimal));
            return obj;
        }

        public bool Initial()
        {
            if (FileName.Contains("高教"))
                DataSource = "HEDB";
            if (FileName.Contains("技專"))
                DataSource = "TVEDB";
            if (FileName.Contains("統計處"))
                DataSource = "STAT";
            if (FileName.Contains("會計處"))
                DataSource = "ACCOUNTING";
            if (FileName.Contains("公校"))
                YearType = "FY";
            if (FileName.Contains("私校"))
                YearType = "SY";
            return true;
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
                this.FileName = openFileDialog.FileName;

                workbook = new XSSFWorkbook(fs);
                for (int i = 0; i < 1; i++)
                {
                    ISheet = workbook.GetSheetAt(i);
                    if (ISheet == null)
                        continue;
                    try
                    {
                        Initial();
                        StudentImport(ISheet);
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

        public bool StudentImport(ISheet Sheet)
        {
            DataFormatter dataFormatter = new DataFormatter(CultureInfo.CurrentCulture);
            IRow iheaderRow = ISheet.GetRow(0);
            IEnumerator rows = ISheet.GetRowEnumerator();
            List<ACCOUNTING_BALANCE_OF_PAYMENTS> requirementList = new List<ACCOUNTING_BALANCE_OF_PAYMENTS>();
            while (rows.MoveNext())
            {
                //DataRow dr = dt.NewRow();
                IRow row = (IRow)rows.Current;
                if (row.RowNum.Equals(0))
                    continue;
                if (row.Cells.All(d => d.CellType == CellType.Blank)) break;

                #region Cell填值

                ACCOUNTING_BALANCE_OF_PAYMENTS objRequirement = new ACCOUNTING_BALANCE_OF_PAYMENTS();
                foreach (ICell cell in row.Cells)
                {
                    if (cell.CellType.Equals(CellType.Blank) && cell.ColumnIndex > row.Cells.Count)
                        break;
                    string cellValue = dataFormatter.FormatCellValue(cell).Trim();
                    string HeaderValue = iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim();
                    if (HeaderValue == "年度")
                    {
                        objRequirement.YEAR = int.Parse(cellValue.ToString());
                    }
                    if (HeaderValue == "學年度")
                    {
                        objRequirement.YEAR = int.Parse(cellValue.ToString());
                    }
                    if (HeaderValue.Trim() == "學校代碼")
                    {
                        objRequirement.UNIVERSITY_ID = cellValue.ToString().PadLeft(4, '0');
                        objRequirement.UNIVERSITY_KEY = Public.GetUniversityKey(objRequirement.UNIVERSITY_ID.ToString());
                    }
                    ///各項收入	各項支出 本期餘絀

                    if (HeaderValue.Trim() == "各項收入")
                    {
                        decimal count = 0;
                        count = decimal.Parse(cellValue.ToString(), NumberStyles.AllowParentheses | NumberStyles.AllowThousands | NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign);
                        objRequirement.INCOME = count;
                    }
                    if (HeaderValue.Trim() == "各項支出")
                    {
                        decimal count = 0;
                        count = decimal.Parse(cellValue.ToString(), NumberStyles.AllowParentheses | NumberStyles.AllowThousands | NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign);
                        objRequirement.EXPENDITURE = count;
                    }
                    if (HeaderValue.Trim() == "本期餘絀")
                    {
                        decimal count = 0;
                        count = decimal.Parse(cellValue.ToString(), NumberStyles.AllowParentheses | NumberStyles.AllowThousands | NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign);
                        objRequirement.SURPLUS_OR_DEFICIT = count;
                    }
                    if (HeaderValue.Trim() == "累積餘絀")
                    {
                        decimal count = 0;
                        count = decimal.Parse(cellValue.ToString(), NumberStyles.AllowParentheses | NumberStyles.AllowThousands | NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign);
                        objRequirement.ACCUMULATED_PROFIT_AND_LOSS = Math.Round(count,0);
                    }

                    #endregion Cell填值
                }
                requirementList.Add(objRequirement);
            }
            Execute(requirementList);
            return true;
        }
    }
}