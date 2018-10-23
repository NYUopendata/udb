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
    public partial class FrmAccountingPrivateAllIncomes : BaseForm, InputDataAction<ACCOUNTING_PRIVATE_ALL_INCOMES>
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

        public FrmAccountingPrivateAllIncomes()
        {
            InitializeComponent();
        }

        public FrmAccountingPrivateAllIncomes(string strGet)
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
            List<ACCOUNTING_PRIVATE_ALL_INCOMES> requirementList = new List<ACCOUNTING_PRIVATE_ALL_INCOMES>();
            while (rows.MoveNext())
            {
                //DataRow dr = dt.NewRow();
                IRow row = (IRow)rows.Current;
                if (row.RowNum.Equals(0))
                    continue;
                if (row.Cells.All(d => d.CellType == CellType.Blank)) break;

                #region Cell填值

                ACCOUNTING_PRIVATE_ALL_INCOMES objRequirement = new ACCOUNTING_PRIVATE_ALL_INCOMES();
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
                    //學雜費收入：TUITION
                    //推廣及產學收入：INDUSTRY
                    //補助收入：GRANTS
                    //受贈收入：RECEIVED
                    //利息收入：INTEREST
                    //投資、基金及附屬機構收益：INVEST
                    //其他收入：OTHER
                    //合計：TOTAL

                    if (HeaderValue.Trim().Contains("學雜費收入"))
                    {
                        if(objRequirement.IncomesList.Where(x=>x.INCOMES_TYPE.Equals("TUITION")).Count()>0)
                        {
                            if(HeaderValue.Trim().Contains("%"))
                            {
                                objRequirement.IncomesList.Where(x => x.INCOMES_TYPE.Equals("TUITION")).SingleOrDefault().PERCENT = Math.Round(decimal.Parse(cellValue, NumberStyles.AllowParentheses | NumberStyles.AllowThousands | NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign),2);
                            }
                        }
                        else
                        {
                            if (HeaderValue.Trim().Contains("金額"))
                            {
                                objRequirement.IncomesList.Add(new Incomes { INCOMES_TYPE = "TUITION", NT = decimal.Parse(cellValue, NumberStyles.AllowParentheses | NumberStyles.AllowThousands | NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign)});
                            }
                        }

                        continue;
                    }
                    if (HeaderValue.Trim().Contains("推廣及產學收入"))
                    {
                        if (objRequirement.IncomesList.Where(x => x.INCOMES_TYPE.Equals("INDUSTRY")).Count() > 0)
                        {
                            if (HeaderValue.Trim().Contains("%"))
                            {
                                objRequirement.IncomesList.Where(x => x.INCOMES_TYPE.Equals("INDUSTRY")).SingleOrDefault().PERCENT = Math.Round(decimal.Parse(cellValue, NumberStyles.AllowParentheses | NumberStyles.AllowThousands | NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign), 2);
                            }
                        }
                        else
                        {
                            if (HeaderValue.Trim().Contains("金額"))
                            {
                                objRequirement.IncomesList.Add(new Incomes { INCOMES_TYPE = "INDUSTRY", NT = decimal.Parse(cellValue, NumberStyles.AllowParentheses | NumberStyles.AllowThousands | NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign) });
                            }
                        }
                    }
                    if (HeaderValue.Trim().Contains("補助收入"))
                    {
                        if (objRequirement.IncomesList.Where(x => x.INCOMES_TYPE.Equals("GRANTS")).Count() > 0)
                        {
                            if (HeaderValue.Trim().Contains("%"))
                            {
                                objRequirement.IncomesList.Where(x => x.INCOMES_TYPE.Equals("GRANTS")).SingleOrDefault().PERCENT = Math.Round(decimal.Parse(cellValue, NumberStyles.AllowParentheses | NumberStyles.AllowThousands | NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign), 2);
                            }
                        }
                        else
                        {
                            if (HeaderValue.Trim().Contains("金額"))
                            {
                                objRequirement.IncomesList.Add(new Incomes { INCOMES_TYPE = "GRANTS", NT = decimal.Parse(cellValue, NumberStyles.AllowParentheses | NumberStyles.AllowThousands | NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign) });
                            }
                        }
                    }
                    if (HeaderValue.Trim().Contains("受贈收入"))
                    {
                        if (objRequirement.IncomesList.Where(x => x.INCOMES_TYPE.Equals("RECEIVED")).Count() > 0)
                        {
                            if (HeaderValue.Trim().Contains("%"))
                            {
                                objRequirement.IncomesList.Where(x => x.INCOMES_TYPE.Equals("RECEIVED")).SingleOrDefault().PERCENT = Math.Round(decimal.Parse(cellValue, NumberStyles.AllowParentheses | NumberStyles.AllowThousands | NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign), 2);
                            }
                        }
                        else
                        {
                            if (HeaderValue.Trim().Contains("金額"))
                            {
                                objRequirement.IncomesList.Add(new Incomes { INCOMES_TYPE = "RECEIVED", NT = decimal.Parse(cellValue, NumberStyles.AllowParentheses | NumberStyles.AllowThousands | NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign) });
                            }
                        }
                    }
                    if (HeaderValue.Trim().Contains("利息收入"))
                    {
                        if (objRequirement.IncomesList.Where(x => x.INCOMES_TYPE.Equals("INTEREST")).Count() > 0)
                        {
                            if (HeaderValue.Trim().Contains("%"))
                            {
                                objRequirement.IncomesList.Where(x => x.INCOMES_TYPE.Equals("INTEREST")).SingleOrDefault().PERCENT = Math.Round(decimal.Parse(cellValue, NumberStyles.AllowParentheses | NumberStyles.AllowThousands | NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign), 2);
                            }
                        }
                        else
                        {
                            if (HeaderValue.Trim().Contains("金額"))
                            {
                                objRequirement.IncomesList.Add(new Incomes { INCOMES_TYPE = "INTEREST", NT = decimal.Parse(cellValue, NumberStyles.AllowParentheses | NumberStyles.AllowThousands | NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign) });
                            }
                        }
                    }
                    if (HeaderValue.Trim().Contains("投資、基金及附屬機構收益"))
                    {
                        if (objRequirement.IncomesList.Where(x => x.INCOMES_TYPE.Equals("INVEST")).Count() > 0)
                        {
                            if (HeaderValue.Trim().Contains("%"))
                            {
                                objRequirement.IncomesList.Where(x => x.INCOMES_TYPE.Equals("INVEST")).SingleOrDefault().PERCENT = Math.Round(decimal.Parse(cellValue, NumberStyles.AllowParentheses | NumberStyles.AllowThousands | NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign),2);
                            }
                        }
                        else
                        {
                            if (HeaderValue.Trim().Contains("金額"))
                            {
                                objRequirement.IncomesList.Add(new Incomes { INCOMES_TYPE = "INVEST", NT = decimal.Parse(cellValue, NumberStyles.AllowParentheses | NumberStyles.AllowThousands | NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign) });
                            }
                        }
                    }
                    if (HeaderValue.Trim().Contains("其他收入"))
                    {
                        if (objRequirement.IncomesList.Where(x => x.INCOMES_TYPE.Equals("OTHER")).Count() > 0)
                        {
                            if (HeaderValue.Trim().Contains("%"))
                            {
                                objRequirement.IncomesList.Where(x => x.INCOMES_TYPE.Equals("OTHER")).SingleOrDefault().PERCENT = Math.Round(decimal.Parse(cellValue, NumberStyles.AllowParentheses | NumberStyles.AllowThousands | NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign), 2);
                            }
                        }
                        else
                        {
                            if (HeaderValue.Trim().Contains("金額"))
                            {
                                objRequirement.IncomesList.Add(new Incomes { INCOMES_TYPE = "OTHER", NT = decimal.Parse(cellValue, NumberStyles.AllowParentheses | NumberStyles.AllowThousands | NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign) });
                            }
                        }
                    }
                    if (HeaderValue.Trim().Contains("合計"))
                    {
                        if (objRequirement.IncomesList.Where(x => x.INCOMES_TYPE.Equals("TOTAL")).Count() > 0)
                        {
                            if (HeaderValue.Trim().Contains("%"))
                            {
                                objRequirement.IncomesList.Where(x => x.INCOMES_TYPE.Equals("TOTAL")).SingleOrDefault().PERCENT = Math.Round(decimal.Parse(cellValue, NumberStyles.AllowParentheses | NumberStyles.AllowThousands | NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign), 2);
                            }
                        }
                        else
                        {
                            if (HeaderValue.Trim().Contains("金額"))
                            {
                                objRequirement.IncomesList.Add(new Incomes { INCOMES_TYPE = "TOTAL", NT = decimal.Parse(cellValue, NumberStyles.AllowParentheses | NumberStyles.AllowThousands | NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign) });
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

        public void Execute(IEnumerable<ACCOUNTING_PRIVATE_ALL_INCOMES> dataList)
        {
            dataList.ToList().ForEach(x => x.DATA_SOURCE = DataSource);
            dataList.ToList().ForEach(x => x.YEAR_TYPE = YearType);
            
            int dataRowCount = dataList.FirstOrDefault().IncomesList.Count();
            List<string> lstsql = new List<string>();
            //SysSeq api = new SysSeq();
            string[] key = IPEntities.GetsysKey("SEQ_RPT", dataList.Count() * dataRowCount);
            int i = 0;

            DataTable insertDataTable = Data();
            insertDataTable.TableName = "ACCOUNTING_PRIVATE_ALL_INCOMES";
            foreach (var data in dataList)
            {
                foreach (var item in data.IncomesList)
                {
                    DataRow dr = insertDataTable.NewRow();
                    dr["PRIVATE_ALL_INCOMES_KEY"] = key[i].Replace('[', ' ').Replace(']', ' ').Trim();
                    dr["PRIVATE_ALL_INCOMES_SERIAL_KEY"] = 1;
                    dr["YEAR"] = data.YEAR;
                    dr["YEAR_TYPE"] = data.YEAR_TYPE;
                    dr["DATA_SOURCE"] = data.DATA_SOURCE;
                    dr["UNIVERSITY_KEY"] = data.UNIVERSITY_KEY;
                    dr["INCOMES_TYPE"] = item.INCOMES_TYPE;
                    dr["NT"] = item.NT;
                    dr["INCOMES_PERCENT"] = item.PERCENT;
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
            obj.Columns.Add("PRIVATE_ALL_INCOMES_KEY");
            obj.Columns.Add("PRIVATE_ALL_INCOMES_SERIAL_KEY", typeof(int));
            obj.Columns.Add("YEAR", typeof(int));
            obj.Columns.Add("YEAR_TYPE");
            obj.Columns.Add("DATA_SOURCE");
            obj.Columns.Add("UNIVERSITY_KEY");
            obj.Columns.Add("INCOMES_TYPE");
            obj.Columns.Add("NT", typeof(decimal));
            obj.Columns.Add("INCOMES_PERCENT", typeof(decimal));
            obj.Columns.Add("HAVE_DATA");
            obj.Columns.Add("ACTIVE");
            obj.Columns.Add("TRX_DATE");
            obj.Columns.Add("TRX_USER_KEY");
            obj.Columns.Add("TRX_USER_SERIAL_KEY", typeof(int));
            return obj;
        }
    }
}
