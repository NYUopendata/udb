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
    public partial class FrmAccountingCashFlowsStatement : BaseForm, InputDataAction<ACCOUNTING_CASH_FLOWS_STATEMENT>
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

        public FrmAccountingCashFlowsStatement()
        {
            InitializeComponent();
        }

        public FrmAccountingCashFlowsStatement(string strGet)
        {
            InitializeComponent();
            this.strAuto = strGet;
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

        public bool Check()
        {
            throw new NotImplementedException();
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
            List<ACCOUNTING_CASH_FLOWS_STATEMENT> requirementList = new List<ACCOUNTING_CASH_FLOWS_STATEMENT>();
            while (rows.MoveNext())
            {
                //DataRow dr = dt.NewRow();
                IRow row = (IRow)rows.Current;
                if (row.RowNum.Equals(0))
                    continue;
                if (row.Cells.All(d => d.CellType == CellType.Blank)) break;

                #region Cell填值

                ACCOUNTING_CASH_FLOWS_STATEMENT objRequirement = new ACCOUNTING_CASH_FLOWS_STATEMENT();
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
                    if (HeaderValue.Trim() == "學校代碼")
                    {
                        objRequirement.UNIVERSITY_ID = cellValue.ToString().PadLeft(4, '0');
                        objRequirement.UNIVERSITY_KEY = Public.GetUniversityKey(objRequirement.UNIVERSITY_ID.ToString());
                    }
                    ///學校可用資金	業務活動之淨現金流入(出)	投資活動之淨現金流入(出)	融資活動之淨現金流入(出)

                    //學校可用資金：AVAILABLE_FUNDS
                    //業務活動之淨現金流入：BUSINESS
                    //投資活動之淨現金流入：INVESTMENT
                    //融資活動之淨現金流入：FINANCING
                    //匯率變動影響數：REMITTANCE_SPREAD
                    //合計：TOTAL
                    if (HeaderValue.Trim() == "學校可用資金")
                    {
                        decimal count = 0;
                        count = decimal.Parse(cellValue.ToString(), NumberStyles.AllowParentheses | NumberStyles.AllowThousands | NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign);
                        objRequirement.AVAILABLE_FUNDS = count;
                    }
                    if (HeaderValue.Trim() == "業務活動之淨現金流入(出)")
                    {
                        decimal.TryParse(cellValue.ToString(), out decimal count);
                        count = decimal.Parse(cellValue.ToString(), NumberStyles.AllowParentheses | NumberStyles.AllowThousands | NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign);
                        objRequirement.BUSINESS = count;
                    }
                    if (HeaderValue.Trim() == "投資活動之淨現金流入(出)")
                    {
                        decimal count = 0;
                        count = decimal.Parse(cellValue.ToString(), NumberStyles.AllowParentheses | NumberStyles.AllowThousands | NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign);
                        objRequirement.INVESTMENT = count;
                    }
                    if (HeaderValue.Trim() == "融資活動之淨現金流入(出)")
                    {
                        decimal count = 0;
                        count = decimal.Parse(cellValue.ToString(), NumberStyles.AllowParentheses | NumberStyles.AllowThousands | NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign);
                        objRequirement.FINANCING = count;
                    }
                    if (HeaderValue.Trim() == "匯率變動影響數")
                    {
                        decimal count = 0;
                        count = decimal.Parse(cellValue.ToString(), NumberStyles.AllowParentheses | NumberStyles.AllowThousands | NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign);
                        objRequirement.REMITTANCE_SPREAD = count;
                    }
                    if (HeaderValue.Trim() == "合計")
                    {
                        decimal count = 0;
                        count = decimal.Parse(cellValue.ToString(), NumberStyles.AllowParentheses | NumberStyles.AllowThousands | NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign);
                        objRequirement.TOTAL = count;
                    }
                }

                #endregion Cell填值

                requirementList.Add(objRequirement);
            }
            Execute(requirementList);
            return true;
        }

        public string CreateSql(ACCOUNTING_CASH_FLOWS_STATEMENT obj, string key)
        {
            string ExecuteSql = $@"INSERT INTO ACCOUNTING_CASH_FLOWS_STATEMENT
            (
            CASH_FLOWS_KEY
            ,CASH_FLOWS_SERIAL_KEY
            ,YEAR
            ,YEAR_TYPE
            ,DATA_SOURCE
            ,UNIVERSITY_KEY
            ,AVAILABLE_FUNDS
             ,BUSINESS
,INVESTMENT
,FINANCING
,REMITTANCE_SPREAD
,TOTAL
            ,HAVE_DATA
            ,ACTIVE
            ,TRX_DATE
            ,TRX_USER_KEY
            ,TRX_USER_SERIAL_KEY)
            VALUES
            ('{key}','{1}','{obj.YEAR}','{obj.YEAR_TYPE}'
            ,'{obj.DATA_SOURCE}',N'{obj.UNIVERSITY_KEY}','{obj.AVAILABLE_FUNDS}','{ obj.BUSINESS}','{obj.INVESTMENT}'
            ,'{obj.FINANCING}','{obj.REMITTANCE_SPREAD}','{obj.TOTAL}','{ 'Y'}','{ 'N'}','{DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss")}','{"Robot"}','{1}')";
            return ExecuteSql;
        }

        public void Execute(IEnumerable<ACCOUNTING_CASH_FLOWS_STATEMENT> dataList)
        {
            //string Mstkey = Public.GetRptMstKey(dataList.FirstOrDefault().YEAR, dataList.FirstOrDefault().SEMESTER);
            dataList.ToList().ForEach(x => x.YEAR_TYPE = YearType);
            dataList.ToList().ForEach(x => x.DATA_SOURCE = DataSource);
            List<string> lstsql = new List<string>();
            //SysSeq api = new SysSeq();
            string[] key = IPEntities.GetsysKey("SEQ_RPT", dataList.Count());
            int i = 0;
            foreach (var data in dataList)
            {
                lstsql.Add(CreateSql(data, key[i].Replace('[', ' ').Replace(']', ' ').Trim()));
                i++;
            }
            string Error = string.Empty;
            Agent_Conn.ActiveucClient.SQLExec(lstsql.ToArray(), out Error);
        }
    }
}