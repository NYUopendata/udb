using HEIP.Web.Api;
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
    public partial class FrmAccountingTuitionsFeesIncome : BaseForm, InputDataAction<ACCOUNTING_TUITIONS_FEES_INCOME>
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
        XSSFWorkbook workbook;
        ISheet ISheet;

        public FrmAccountingTuitionsFeesIncome()
        {
            InitializeComponent();
        }
        public FrmAccountingTuitionsFeesIncome(string strGet)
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
            List<ACCOUNTING_TUITIONS_FEES_INCOME> requirementList = new List<ACCOUNTING_TUITIONS_FEES_INCOME>();
            while (rows.MoveNext())
            {
                //DataRow dr = dt.NewRow();
                IRow row = (IRow)rows.Current;
                if (row.RowNum.Equals(0))
                    continue;
                if (row.Cells.All(d => d.CellType == CellType.Blank)) break;

                #region Cell填值

                ACCOUNTING_TUITIONS_FEES_INCOME objRequirement = new ACCOUNTING_TUITIONS_FEES_INCOME();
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
                    //學雜費收入 總收入 學雜費收入占總收入比率

                    if (HeaderValue.Trim() == "學雜費收入")
                    {

                        try
                        {
                            decimal count = 0;
                            decimal.TryParse(cellValue.ToString(), out count);
                            count = decimal.Parse(cellValue.ToString(), NumberStyles.AllowParentheses | NumberStyles.AllowThousands | NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign);
                            objRequirement.TUITION_INCOME = count;
                        }
                        catch(Exception ex)
                        {

                        }

                    }
                    if (HeaderValue.Trim() == "總收入")
                    {
                        try
                        {
                            decimal count = 0;
                            decimal.TryParse(cellValue.ToString(), out count);
                            count = decimal.Parse(cellValue.ToString(), NumberStyles.AllowParentheses | NumberStyles.AllowThousands | NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign);
                            objRequirement.TOTAL_INCOME = count;
                        }
                        catch (Exception ex)
                        {

                        }

                    }
                    if (HeaderValue.Trim() == "學雜費收入占總收入比率")
                    {
                        decimal count = 0;
                        count = decimal.Parse(cellValue.ToString(), NumberStyles.AllowParentheses | NumberStyles.AllowThousands | NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign);
                        objRequirement.INCOME_PERCENT = Math.Round(count*100, 2, MidpointRounding.AwayFromZero);
                    }
                }
                #endregion Cell填值

                requirementList.Add(objRequirement);
            }
            Execute(requirementList);
            return true;
        }
        public string CreateSql(ACCOUNTING_TUITIONS_FEES_INCOME obj, string key)
        {
            string ExecuteSql = string.Format(@"INSERT INTO ACCOUNTING_TUITIONS_FEES_INCOME
            (
            INCOME_KEY
            ,INCOME_SERIAL_KEY
            ,YEAR
            ,YEAR_TYPE
            ,DATA_SOURCE
            ,UNIVERSITY_KEY
            ,TUITION_INCOME
             ,TOTAL_INCOME
 ,INCOME_PERCENT
            ,HAVE_DATA
            ,ACTIVE
            ,TRX_DATE
            ,TRX_USER_KEY
            ,TRX_USER_SERIAL_KEY)
            VALUES
            ('{0}','{1}','{2}','{3}'
            ,'{4}',N'{5}','{6}','{7}','{8}'
            ,'{9}','{10}','{11}','{12}','{13}')",
key
, 1
, obj.YEAR
, obj.YEAR_TYPE
, obj.DATA_SOURCE
, obj.UNIVERSITY_KEY
, obj.TUITION_INCOME
, obj.TOTAL_INCOME
, obj.INCOME_PERCENT
, 'Y'
, 'N', DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss"), "Robot", 1);
            return ExecuteSql;
        }
        public void Execute(IEnumerable<ACCOUNTING_TUITIONS_FEES_INCOME> dataList)
        {
            //string Mstkey = Public.GetRptMstKey(dataList.FirstOrDefault().YEAR, dataList.FirstOrDefault().SEMESTER);
            dataList.ToList().ForEach(x => x.YEAR_TYPE = YearType);
            dataList.ToList().ForEach(x => x.DATA_SOURCE = DataSource);
            List<string> lstsql = new List<string>();
            SysSeq api = new SysSeq();
            //int.Parse(dataList.Select(x => new { Count = x.DetialStudentList.Count() }).SingleOrDefault().ToString());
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
