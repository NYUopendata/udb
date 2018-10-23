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
    public partial class FrmAccountingPrivateCapitalExpenditure : BaseForm, InputDataAction<ACCOUNTING_PRIVATE_CAPITAL_EXPENDITURE>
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

        public FrmAccountingPrivateCapitalExpenditure()
        {
            InitializeComponent();
        }

        public FrmAccountingPrivateCapitalExpenditure(string strGet)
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
            List<ACCOUNTING_PRIVATE_CAPITAL_EXPENDITURE> requirementList = new List<ACCOUNTING_PRIVATE_CAPITAL_EXPENDITURE>();
            while (rows.MoveNext())
            {
                //DataRow dr = dt.NewRow();
                IRow row = (IRow)rows.Current;
                if (row.RowNum.Equals(0))
                    continue;
                if (row.Cells.All(d => d.CellType == CellType.Blank)) break;

                #region Cell填值

                ACCOUNTING_PRIVATE_CAPITAL_EXPENDITURE objRequirement = new ACCOUNTING_PRIVATE_CAPITAL_EXPENDITURE();
                foreach (ICell cell in row.Cells)
                {
                    if (cell.CellType.Equals(CellType.Blank) && cell.ColumnIndex > row.Cells.Count)
                        break;
                    string cellValue = dataFormatter.FormatCellValue(cell).Trim();
                    string HeaderValue = iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim();
                    if (HeaderValue == "學年度")
                    {
                        objRequirement.YEAR = int.Parse(cellValue.ToString());
                    }
                    if (HeaderValue.Trim() == "學校代碼")
                    {
                        objRequirement.UNIVERSITY_ID = cellValue.ToString().PadLeft(4, '0');
                        objRequirement.UNIVERSITY_KEY = Public.GetUniversityKey(objRequirement.UNIVERSITY_ID.ToString());
                    }
                    //機械儀器及設備：EQUIPMENT
                    //圖書及博物：LIBEARY
                    //無形資產土地及土地改良物：LAND
                    //房屋及建築：BUILDING
                    //其他動產及不動產：OTHER
                    //合計：TOTAL

                    if (HeaderValue.Trim().Contains("機械儀器及設備"))
                    {
                                objRequirement.CapitalExpenditureList.Add(new CapitalExpenditure { CAPITAL_EXPENDITURE_TYPE = "EQUIPMENT", NT = decimal.Parse(cellValue, NumberStyles.AllowParentheses | NumberStyles.AllowThousands | NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign) });
                        continue;
                    }
                    if (HeaderValue.Trim().Contains("圖書及博物"))
                    {

                                objRequirement.CapitalExpenditureList.Add(new CapitalExpenditure { CAPITAL_EXPENDITURE_TYPE = "LIBEARY", NT = decimal.Parse(cellValue, NumberStyles.AllowParentheses | NumberStyles.AllowThousands | NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign) });
                    }
                    if (HeaderValue.Trim().Contains("無形資產"))
                    {
                        objRequirement.CapitalExpenditureList.Add(new CapitalExpenditure { CAPITAL_EXPENDITURE_TYPE = "INTANGIBLE", NT = decimal.Parse(cellValue, NumberStyles.AllowParentheses | NumberStyles.AllowThousands | NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign) });
                    }
                    if (HeaderValue.Trim().Contains("土地及土地改良物"))
                    {
                                objRequirement.CapitalExpenditureList.Add(new CapitalExpenditure { CAPITAL_EXPENDITURE_TYPE = "LAND", NT = decimal.Parse(cellValue, NumberStyles.AllowParentheses | NumberStyles.AllowThousands | NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign) });
                    }
                    if (HeaderValue.Trim().Contains("房屋及建築"))
                    {
                                objRequirement.CapitalExpenditureList.Add(new CapitalExpenditure { CAPITAL_EXPENDITURE_TYPE = "BUILDING", NT = decimal.Parse(cellValue, NumberStyles.AllowParentheses | NumberStyles.AllowThousands | NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign) });
                    }
                    if (HeaderValue.Trim().Contains("其他動產及不動產"))
                    {
                                objRequirement.CapitalExpenditureList.Add(new CapitalExpenditure { CAPITAL_EXPENDITURE_TYPE = "OTHER", NT = decimal.Parse(cellValue, NumberStyles.AllowParentheses | NumberStyles.AllowThousands | NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign) });
                    }
                    if (HeaderValue.Trim().Contains("合計"))
                    {
                                objRequirement.CapitalExpenditureList.Add(new CapitalExpenditure { CAPITAL_EXPENDITURE_TYPE = "TOTAL", NT = decimal.Parse(cellValue, NumberStyles.AllowParentheses | NumberStyles.AllowThousands | NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign) });
                    }
                }
                #endregion Cell填值

                requirementList.Add(objRequirement);
            }
            Execute(requirementList);
            return true;
        }

        public void Execute(IEnumerable<ACCOUNTING_PRIVATE_CAPITAL_EXPENDITURE> dataList)
        {
            dataList.ToList().ForEach(x => x.DATA_SOURCE = DataSource);
            dataList.ToList().ForEach(x => x.YEAR_TYPE = YearType);

            int dataRowCount = dataList.FirstOrDefault().CapitalExpenditureList.Count();
            List<string> lstsql = new List<string>();
            //SysSeq api = new SysSeq();
            string[] key = IPEntities.GetsysKey("SEQ_RPT", dataList.Count() * dataRowCount);
            int i = 0;

            DataTable insertDataTable = Data();
            insertDataTable.TableName = "ACCOUNTING_PRIVATE_CAPITAL_EXPENDITURE";
            foreach (var data in dataList)
            {
                foreach (var item in data.CapitalExpenditureList)
                {
                    DataRow dr = insertDataTable.NewRow();
                    dr["CAPITAL_EXPENDITURE_KEY"] = key[i].Replace('[', ' ').Replace(']', ' ').Trim();
                    dr["CAPITAL_EXPENDITURE_SERIAL_KEY"] = 1;
                    dr["YEAR"] = data.YEAR;
                    dr["YEAR_TYPE"] = data.YEAR_TYPE;
                    dr["DATA_SOURCE"] = data.DATA_SOURCE;
                    dr["UNIVERSITY_KEY"] = data.UNIVERSITY_KEY;
                    dr["CAPITAL_EXPENDITURE_TYPE"] = item.CAPITAL_EXPENDITURE_TYPE;
                    dr["NT"] = item.NT;
                    dr["HAVE_DATA"] = Public.YN.Y.ToString();
                    dr["ACTIVE"] = "-";
                    dr["TRX_DATE"] = IPEntities.GetSysDateTime();
                    dr["TRX_USER_KEY"] = "Robot";
                    dr["TRX_USER_SERIAL_KEY"] = 1;
                    insertDataTable.Rows.Add(dr);
                    //lstsql.Add(CreateSql(data, student, key[i].Replace('[', ' ').Replace(']', ' ').Trim()));
                    i++;
                }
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
            obj.Columns.Add("CAPITAL_EXPENDITURE_KEY");
            obj.Columns.Add("CAPITAL_EXPENDITURE_SERIAL_KEY", typeof(int));
            obj.Columns.Add("YEAR", typeof(int));
            obj.Columns.Add("YEAR_TYPE");
            obj.Columns.Add("DATA_SOURCE");
            obj.Columns.Add("UNIVERSITY_KEY");
            obj.Columns.Add("CAPITAL_EXPENDITURE_TYPE");
            obj.Columns.Add("NT", typeof(decimal));
            obj.Columns.Add("HAVE_DATA");
            obj.Columns.Add("ACTIVE");
            obj.Columns.Add("TRX_DATE");
            obj.Columns.Add("TRX_USER_KEY");
            obj.Columns.Add("TRX_USER_SERIAL_KEY", typeof(int));
            return obj;
        }
    }
}
