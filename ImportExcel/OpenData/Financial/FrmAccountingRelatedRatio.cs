using ImportExcel.Interface;
using ImportExcel.OpenData.Financial;
using ImportExcel.OpenDataInputModel;
using ImportExcel.OpenDataInputModel.Shared;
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
    public partial class FrmAccountingRelatedRatio : BaseForm, InputDataAction<ACCOUNTING_RELATED_RATIO>
    {
        public string strYear = string.Empty;
        public string strSemester = string.Empty;
        public string strStatus = string.Empty;
        public string UniName = string.Empty;
        public string TempUniName = string.Empty;
        public string dataSource = string.Empty;
        public string StudentStatus = string.Empty;
        public string FileName = string.Empty;
        public string YearType = string.Empty;
        public Dictionary<string, string> DynamicArgList;
        XSSFWorkbook workbook;
        ISheet ISheet;

        public FrmAccountingRelatedRatio()
        {
            InitializeComponent();
        }

        public FrmAccountingRelatedRatio(string strGet)
        {
            InitializeComponent();
            this.strAuto = strGet;

        }

        public bool Initial()
        {
            dataSource = DataSource.FromString(FileName).Id;
            YearType = FinancialMethod.GetYearType(FileName);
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
            List<ACCOUNTING_RELATED_RATIO> requirementList = new List<ACCOUNTING_RELATED_RATIO>();
            while (rows.MoveNext())
            {
                //DataRow dr = dt.NewRow();
                IRow row = (IRow)rows.Current;
                if (row.RowNum.Equals(0))
                    continue;
                if (row.Cells.All(d => d.CellType == CellType.Blank)) break;

                #region Cell填值

                ACCOUNTING_RELATED_RATIO objRequirement = new ACCOUNTING_RELATED_RATIO();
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
                    //學雜費收入占總收入比率：TotalIncome
                    //負債占資產比率：Debts
                    //速動比率：Quick
                    //營運活動淨現金流量占流動負債比率：CashFlow

                    if (HeaderValue.Trim().Contains("學雜費收入占總收入比率100"))
                    {
                        objRequirement.RelatedRatioList.Add(new RelatedRatio { RATIO_TYPE = "TotalIncome", PERCENT =Math.Round( decimal.Parse(cellValue, NumberStyles.AllowParentheses | NumberStyles.AllowThousands | NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign)*100,2) });
                        continue;
                    }
                    if (HeaderValue.Trim().Contains("負債占資產比率100"))
                    {

                        objRequirement.RelatedRatioList.Add(new RelatedRatio { RATIO_TYPE = "Debts", PERCENT = Math.Round(decimal.Parse(cellValue, NumberStyles.AllowParentheses | NumberStyles.AllowThousands | NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign) * 100, 2) });
                    }
                    if (HeaderValue.Trim().Contains("速動比率100"))
                    {
                        objRequirement.RelatedRatioList.Add(new RelatedRatio { RATIO_TYPE = "Quick", PERCENT = Math.Round(decimal.Parse(cellValue, NumberStyles.AllowParentheses | NumberStyles.AllowThousands | NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign) * 100, 2) });
                    }
                    if (HeaderValue.Trim().Contains("營運活動淨現金流量占流動負債比率100"))
                    {
                        objRequirement.RelatedRatioList.Add(new RelatedRatio { RATIO_TYPE = "CashFlow", PERCENT = Math.Round(decimal.Parse(cellValue, NumberStyles.AllowParentheses | NumberStyles.AllowThousands | NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign) * 100, 2) });
                    }
                    if (HeaderValue.Trim().Contains("學雜費收入占總收入比率"))
                    {
                        objRequirement.RelatedRatioList.Add(new RelatedRatio { RATIO_TYPE = "TotalIncome", PERCENT = Math.Round(decimal.Parse(cellValue, NumberStyles.AllowParentheses | NumberStyles.AllowThousands | NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign), 2) });
                        continue;
                    }
                    if (HeaderValue.Trim().Contains("負債占資產比率"))
                    {

                        objRequirement.RelatedRatioList.Add(new RelatedRatio { RATIO_TYPE = "Debts", PERCENT = Math.Round(decimal.Parse(cellValue, NumberStyles.AllowParentheses | NumberStyles.AllowThousands | NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign), 2) });
                    }
                    if (HeaderValue.Trim().Contains("速動比率"))
                    {
                        objRequirement.RelatedRatioList.Add(new RelatedRatio { RATIO_TYPE = "Quick", PERCENT = Math.Round(decimal.Parse(cellValue, NumberStyles.AllowParentheses | NumberStyles.AllowThousands | NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign), 2) });
                    }
                    if (HeaderValue.Trim().Contains("營運活動淨現金流量占流動負債比率"))
                    {
                        objRequirement.RelatedRatioList.Add(new RelatedRatio { RATIO_TYPE = "CashFlow", PERCENT = Math.Round(decimal.Parse(cellValue, NumberStyles.AllowParentheses | NumberStyles.AllowThousands | NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign) , 2) });
                    }
                }
                #endregion Cell填值

                requirementList.Add(objRequirement);
            }
            Execute(requirementList);
            return true;
        }

        public void Execute(IEnumerable<ACCOUNTING_RELATED_RATIO> dataList)
        {
            dataList.ToList().ForEach(x => x.DATA_SOURCE = dataSource);
            dataList.ToList().ForEach(x => x.YEAR_TYPE = YearType);

            int dataRowCount = dataList.FirstOrDefault().RelatedRatioList.Count();
            List<string> lstsql = new List<string>();
            //SysSeq api = new SysSeq();
            string[] key = IPEntities.GetsysKey("SEQ_RPT", dataList.Count() * dataRowCount);
            int i = 0;

            DataTable insertDataTable = Data();
            insertDataTable.TableName = "ACCOUNTING_RELATED_RATIO";
            foreach (var data in dataList)
            {
                foreach (var item in data.RelatedRatioList)
                {
                    DataRow dr = insertDataTable.NewRow();
                    dr["RELATED_RATIO_KEY"] = key[i].Replace('[', ' ').Replace(']', ' ').Trim();
                    dr["RELATED_RATIO_SERIAL_KEY"] = 1;
                    dr["YEAR"] = data.YEAR;
                    dr["DATA_SOURCE"] = data.DATA_SOURCE;
                    dr["UNIVERSITY_KEY"] = data.UNIVERSITY_KEY;
                    dr["RATIO_TYPE"] = item.RATIO_TYPE;
                    dr["ACCOUNTING_PERCENT"] = item.PERCENT;
                    dr["HAVE_DATA"] = Public.YN.Y.ToString();
                    dr["ACTIVE"] = Public.YN.N.ToString();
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
            obj.Columns.Add("RELATED_RATIO_KEY");
            obj.Columns.Add("RELATED_RATIO_SERIAL_KEY", typeof(int));
            obj.Columns.Add("YEAR", typeof(int));
            obj.Columns.Add("DATA_SOURCE");
            obj.Columns.Add("UNIVERSITY_KEY");
            obj.Columns.Add("RATIO_TYPE");
            obj.Columns.Add("ACCOUNTING_PERCENT", typeof(decimal));
            obj.Columns.Add("HAVE_DATA");
            obj.Columns.Add("ACTIVE");
            obj.Columns.Add("TRX_DATE");
            obj.Columns.Add("TRX_USER_KEY");
            obj.Columns.Add("TRX_USER_SERIAL_KEY", typeof(int));
            return obj;
        }
    }
}
