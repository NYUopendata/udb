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
    public partial class FrmAccountingPrivateCurrentExpenditure : BaseForm, InputDataAction<ACCOUNTING_PRIVATE_CURRENT_EXPENDITURE>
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

        public FrmAccountingPrivateCurrentExpenditure()
        {
            InitializeComponent();
        }

        public FrmAccountingPrivateCurrentExpenditure(string strGet)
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
            List<ACCOUNTING_PRIVATE_CURRENT_EXPENDITURE> requirementList = new List<ACCOUNTING_PRIVATE_CURRENT_EXPENDITURE>();
            while (rows.MoveNext())
            {
                //DataRow dr = dt.NewRow();
                IRow row = (IRow)rows.Current;
                if (row.RowNum.Equals(0))
                    continue;
                if (row.Cells.All(d => d.CellType == CellType.Blank)) break;

                #region Cell填值

                ACCOUNTING_PRIVATE_CURRENT_EXPENDITURE objRequirement = new ACCOUNTING_PRIVATE_CURRENT_EXPENDITURE();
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
                    //人事費支出(含退休撫卹 + 超額年金):PERSONNEL
                    //業務費(不含折舊及攤銷)：AGENCY
                    //折舊及攤銷: DEPRECIATION
                    //獎學金支出：SCHOLARSHIP
                    //補助弱勢清寒學生之助學性支出：SUBSIDIZE
                    //建築物及設備之維護費用：MAINTENANCE
                    //利息費用：INTEREST_EXPENSE
                    //各項投資、基金及附屬機構損失： INVESTMENT_LOSS
                    //其他校務支出合計：OTHER

                    if (HeaderValue.Trim().Contains("人事費支出(含退休撫卹+超額年金)"))
                    {
                        if (objRequirement.CurrentExpenditureList.Where(x => x.CURRENT_EXPENDITURE_TYPE.Equals("PERSONNEL")).Count() > 0)
                        {
                            if (HeaderValue.Trim().Contains("%"))
                            {
                                objRequirement.CurrentExpenditureList.Where(x => x.CURRENT_EXPENDITURE_TYPE.Equals("PERSONNEL")).SingleOrDefault().PERCENT = Math.Round(decimal.Parse(cellValue, NumberStyles.AllowParentheses | NumberStyles.AllowThousands | NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign), 2);
                            }
                        }
                        else
                        {
                            if (HeaderValue.Trim().Contains("金額"))
                            {
                                objRequirement.CurrentExpenditureList.Add(new CurrentExpenditure { CURRENT_EXPENDITURE_TYPE = "PERSONNEL", NT = decimal.Parse(cellValue, NumberStyles.AllowParentheses | NumberStyles.AllowThousands | NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign) });
                            }
                        }

                        continue;
                    }
                    if (HeaderValue.Trim().Contains("業務費"))
                    {
                        if (objRequirement.CurrentExpenditureList.Where(x => x.CURRENT_EXPENDITURE_TYPE.Equals("AGENCY")).Count() > 0)
                        {
                            if (HeaderValue.Trim().Contains("%"))
                            {
                                objRequirement.CurrentExpenditureList.Where(x => x.CURRENT_EXPENDITURE_TYPE.Equals("AGENCY")).SingleOrDefault().PERCENT = Math.Round(decimal.Parse(cellValue, NumberStyles.AllowParentheses | NumberStyles.AllowThousands | NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign), 2);
                            }
                        }
                        else
                        {
                            if (HeaderValue.Trim().Contains("金額"))
                            {
                                objRequirement.CurrentExpenditureList.Add(new CurrentExpenditure { CURRENT_EXPENDITURE_TYPE = "AGENCY", NT = decimal.Parse(cellValue, NumberStyles.AllowParentheses | NumberStyles.AllowThousands | NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign) });
                            }
                        }
                    }
                    if (HeaderValue.Trim().Contains("折舊及攤銷"))
                    {
                        if (objRequirement.CurrentExpenditureList.Where(x => x.CURRENT_EXPENDITURE_TYPE.Equals("DEPRECIATION")).Count() > 0)
                        {
                            if (HeaderValue.Trim().Contains("%"))
                            {
                                objRequirement.CurrentExpenditureList.Where(x => x.CURRENT_EXPENDITURE_TYPE.Equals("DEPRECIATION")).SingleOrDefault().PERCENT = Math.Round(decimal.Parse(cellValue, NumberStyles.AllowParentheses | NumberStyles.AllowThousands | NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign), 2);
                            }
                        }
                        else
                        {
                            if (HeaderValue.Trim().Contains("金額"))
                            {
                                objRequirement.CurrentExpenditureList.Add(new CurrentExpenditure { CURRENT_EXPENDITURE_TYPE = "DEPRECIATION", NT = decimal.Parse(cellValue, NumberStyles.AllowParentheses | NumberStyles.AllowThousands | NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign) });
                            }
                        }
                    }
                    if (HeaderValue.Trim().Contains("獎學金支出"))
                    {
                        if (objRequirement.CurrentExpenditureList.Where(x => x.CURRENT_EXPENDITURE_TYPE.Equals("SCHOLARSHIP")).Count() > 0)
                        {
                            if (HeaderValue.Trim().Contains("%"))
                            {
                                objRequirement.CurrentExpenditureList.Where(x => x.CURRENT_EXPENDITURE_TYPE.Equals("SCHOLARSHIP")).SingleOrDefault().PERCENT = Math.Round(decimal.Parse(cellValue, NumberStyles.AllowParentheses | NumberStyles.AllowThousands | NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign), 2);
                            }
                        }
                        else
                        {
                            if (HeaderValue.Trim().Contains("金額"))
                            {
                                objRequirement.CurrentExpenditureList.Add(new CurrentExpenditure { CURRENT_EXPENDITURE_TYPE = "SCHOLARSHIP", NT = decimal.Parse(cellValue, NumberStyles.AllowParentheses | NumberStyles.AllowThousands | NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign) });
                            }
                        }
                    }
                    if (HeaderValue.Trim().Contains("補助弱勢清寒學生之助學性支出"))
                    {
                        if (objRequirement.CurrentExpenditureList.Where(x => x.CURRENT_EXPENDITURE_TYPE.Equals("SUBSIDIZE")).Count() > 0)
                        {
                            if (HeaderValue.Trim().Contains("%"))
                            {
                                objRequirement.CurrentExpenditureList.Where(x => x.CURRENT_EXPENDITURE_TYPE.Equals("SUBSIDIZE")).SingleOrDefault().PERCENT = Math.Round(decimal.Parse(cellValue, NumberStyles.AllowParentheses | NumberStyles.AllowThousands | NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign), 2);
                            }
                        }
                        else
                        {
                            if (HeaderValue.Trim().Contains("金額"))
                            {
                                objRequirement.CurrentExpenditureList.Add(new CurrentExpenditure { CURRENT_EXPENDITURE_TYPE = "SUBSIDIZE", NT = decimal.Parse(cellValue, NumberStyles.AllowParentheses | NumberStyles.AllowThousands | NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign) });
                            }
                        }
                    }
                    if (HeaderValue.Trim().Contains("建築物及設備之維護費用"))
                    {
                        if (objRequirement.CurrentExpenditureList.Where(x => x.CURRENT_EXPENDITURE_TYPE.Equals("MAINTENANCE")).Count() > 0)
                        {
                            if (HeaderValue.Trim().Contains("%"))
                            {
                                objRequirement.CurrentExpenditureList.Where(x => x.CURRENT_EXPENDITURE_TYPE.Equals("MAINTENANCE")).SingleOrDefault().PERCENT = Math.Round(decimal.Parse(cellValue, NumberStyles.AllowParentheses | NumberStyles.AllowThousands | NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign), 2);
                            }
                        }
                        else
                        {
                            if (HeaderValue.Trim().Contains("金額"))
                            {
                                objRequirement.CurrentExpenditureList.Add(new CurrentExpenditure { CURRENT_EXPENDITURE_TYPE = "MAINTENANCE", NT = decimal.Parse(cellValue, NumberStyles.AllowParentheses | NumberStyles.AllowThousands | NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign) });
                            }
                        }
                    }
                    if (HeaderValue.Trim().Contains("利息費用"))
                    {
                        if (objRequirement.CurrentExpenditureList.Where(x => x.CURRENT_EXPENDITURE_TYPE.Equals("INTEREST_EXPENSE")).Count() > 0)
                        {
                            if (HeaderValue.Trim().Contains("%"))
                            {
                                objRequirement.CurrentExpenditureList.Where(x => x.CURRENT_EXPENDITURE_TYPE.Equals("INTEREST_EXPENSE")).SingleOrDefault().PERCENT = Math.Round(decimal.Parse(cellValue, NumberStyles.AllowParentheses | NumberStyles.AllowThousands | NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign), 2);
                            }
                        }
                        else
                        {
                            if (HeaderValue.Trim().Contains("金額"))
                            {
                                objRequirement.CurrentExpenditureList.Add(new CurrentExpenditure { CURRENT_EXPENDITURE_TYPE = "INTEREST_EXPENSE", NT = decimal.Parse(cellValue, NumberStyles.AllowParentheses | NumberStyles.AllowThousands | NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign) });
                            }
                        }
                    }
                    if (HeaderValue.Trim().Contains("各項投資、基金及附屬機構損失"))
                    {
                        if (objRequirement.CurrentExpenditureList.Where(x => x.CURRENT_EXPENDITURE_TYPE.Equals("INVESTMENT_LOSS")).Count() > 0)
                        {
                            if (HeaderValue.Trim().Contains("%"))
                            {
                                objRequirement.CurrentExpenditureList.Where(x => x.CURRENT_EXPENDITURE_TYPE.Equals("INVESTMENT_LOSS")).SingleOrDefault().PERCENT = Math.Round(decimal.Parse(cellValue, NumberStyles.AllowParentheses | NumberStyles.AllowThousands | NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign),2);
                            }
                        }
                        else
                        {
                            if (HeaderValue.Trim().Contains("金額"))
                            {
                                objRequirement.CurrentExpenditureList.Add(new CurrentExpenditure { CURRENT_EXPENDITURE_TYPE = "INVESTMENT_LOSS", NT = decimal.Parse(cellValue, NumberStyles.AllowParentheses | NumberStyles.AllowThousands | NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign) });
                            }
                        }
                    }
                    if (HeaderValue.Trim().Contains("其他校務支出"))
                    {
                        if (objRequirement.CurrentExpenditureList.Where(x => x.CURRENT_EXPENDITURE_TYPE.Equals("OTHER")).Count() > 0)
                        {
                            if (HeaderValue.Trim().Contains("%"))
                            {
                                objRequirement.CurrentExpenditureList.Where(x => x.CURRENT_EXPENDITURE_TYPE.Equals("OTHER")).SingleOrDefault().PERCENT = Math.Round(decimal.Parse(cellValue, NumberStyles.AllowParentheses | NumberStyles.AllowThousands | NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign), 2);
                            }
                        }
                        else
                        {
                            if (HeaderValue.Trim().Contains("金額"))
                            {
                                objRequirement.CurrentExpenditureList.Add(new CurrentExpenditure { CURRENT_EXPENDITURE_TYPE = "OTHER", NT = decimal.Parse(cellValue, NumberStyles.AllowParentheses | NumberStyles.AllowThousands | NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign) });
                            }
                        }
                    }
                    if (HeaderValue.Trim().Contains("合計"))
                    {
                        if (objRequirement.CurrentExpenditureList.Where(x => x.CURRENT_EXPENDITURE_TYPE.Equals("TOTAL")).Count() > 0)
                        {
                            if (HeaderValue.Trim().Contains("%"))
                            {
                                objRequirement.CurrentExpenditureList.Where(x => x.CURRENT_EXPENDITURE_TYPE.Equals("TOTAL")).SingleOrDefault().PERCENT = Math.Round(decimal.Parse(cellValue, NumberStyles.AllowParentheses | NumberStyles.AllowThousands | NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign), 2);
                            }
                        }
                        else
                        {
                            if (HeaderValue.Trim().Contains("金額"))
                            {
                                objRequirement.CurrentExpenditureList.Add(new CurrentExpenditure { CURRENT_EXPENDITURE_TYPE = "TOTAL", NT = decimal.Parse(cellValue, NumberStyles.AllowParentheses | NumberStyles.AllowThousands | NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign) });
                            }
                        }
                    }
                }
                #endregion Cell填值

                requirementList.Add(objRequirement);
            }
            Execute(requirementList);
            return true;
        }

        public void Execute(IEnumerable<ACCOUNTING_PRIVATE_CURRENT_EXPENDITURE> dataList)
        {
            dataList.ToList().ForEach(x => x.DATA_SOURCE = DataSource);
            dataList.ToList().ForEach(x => x.YEAR_TYPE = YearType);

            int dataRowCount = dataList.FirstOrDefault().CurrentExpenditureList.Count();
            List<string> lstsql = new List<string>();
            //SysSeq api = new SysSeq();
            string[] key = IPEntities.GetsysKey("SEQ_RPT", dataList.Count() * dataRowCount);
            int i = 0;

            DataTable insertDataTable = Data();
            insertDataTable.TableName = "ACCOUNTING_PRIVATE_CURRENT_EXPENDITURE";
            foreach (var data in dataList)
            {
                foreach (var item in data.CurrentExpenditureList)
                {
                    DataRow dr = insertDataTable.NewRow();
                    dr["CURRENT_EXPENDITURE_KEY"] = key[i].Replace('[', ' ').Replace(']', ' ').Trim();
                    dr["CURRENT_EXPENDITURE_SERIAL_KEY"] = 1;
                    dr["YEAR"] = data.YEAR;
                    dr["YEAR_TYPE"] = data.YEAR_TYPE;
                    dr["DATA_SOURCE"] = data.DATA_SOURCE;
                    dr["UNIVERSITY_KEY"] = data.UNIVERSITY_KEY;
                    dr["CURRENT_EXPENDITURE_TYPE"] = item.CURRENT_EXPENDITURE_TYPE;
                    dr["NT"] = item.NT;
                    dr["EXPENDITURE_PERCENT"] = item.PERCENT;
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
            obj.Columns.Add("CURRENT_EXPENDITURE_KEY");
            obj.Columns.Add("CURRENT_EXPENDITURE_SERIAL_KEY", typeof(int));
            obj.Columns.Add("YEAR", typeof(int));
            obj.Columns.Add("YEAR_TYPE");
            obj.Columns.Add("DATA_SOURCE");
            obj.Columns.Add("UNIVERSITY_KEY");
            obj.Columns.Add("CURRENT_EXPENDITURE_TYPE");
            obj.Columns.Add("NT", typeof(decimal));
            obj.Columns.Add("EXPENDITURE_PERCENT", typeof(decimal));
            obj.Columns.Add("HAVE_DATA");
            obj.Columns.Add("ACTIVE");
            obj.Columns.Add("TRX_DATE");
            obj.Columns.Add("TRX_USER_KEY");
            obj.Columns.Add("TRX_USER_SERIAL_KEY", typeof(int));
            return obj;
        }
    }
}
