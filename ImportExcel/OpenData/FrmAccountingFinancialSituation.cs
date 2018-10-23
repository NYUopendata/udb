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
    public partial class FrmAccountingFinancialSituation : BaseForm, InputDataAction<ACCOUNTING_FINANCIAL_SITUATION>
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

        public FrmAccountingFinancialSituation()
        {
            InitializeComponent();
        }

        public FrmAccountingFinancialSituation(string strGet)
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
            List<ACCOUNTING_FINANCIAL_SITUATION> requirementList = new List<ACCOUNTING_FINANCIAL_SITUATION>();
            while (rows.MoveNext())
            {
                //DataRow dr = dt.NewRow();
                IRow row = (IRow)rows.Current;
                if (row.RowNum.Equals(0))
                    continue;
                if (row.Cells.All(d => d.CellType == CellType.Blank)) break;

                #region Cell填值

                ACCOUNTING_FINANCIAL_SITUATION objRequirement = new ACCOUNTING_FINANCIAL_SITUATION();
                foreach (ICell cell in row.Cells)
                {
                    if (cell.CellType.Equals(CellType.Blank) && cell.ColumnIndex > row.Cells.Count)
                        break;
                    string cellValue = dataFormatter.FormatCellValue(cell).Trim();
                    string HeaderValue = iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim();
                    if (HeaderValue == "查核年度")
                    {
                        objRequirement.YEAR = int.Parse(cellValue.ToString());
                    }
                    if (HeaderValue.Trim() == "學校代碼")
                    {
                        objRequirement.UNIVERSITY_ID = cellValue.ToString().PadLeft(4, '0');
                        objRequirement.UNIVERSITY_KEY = Public.GetUniversityKey(objRequirement.UNIVERSITY_ID.ToString());
                    }
                    //未發現重大異常情形：NONE
                    //建議改進事項(件)：IMPROVE
                    //更正事項(件)：REVISE
                    //收回事項(件)：RECOVER
                    //查明事項(件)：INQUIRY
                    //其他事項(件)：OTHER
                    try
                    {


                        if (HeaderValue == "受查範圍(年度)")
                        {
                            objRequirement.AUDIT_RANGE = cellValue.ToString();
                        }
                        if (HeaderValue == "結果")
                        {
                            objRequirement.RESULT = cellValue.ToString();
                        }
                        if (HeaderValue == "備註")
                        {
                            objRequirement.COMMENT = cellValue.ToString();
                        }
                        if (HeaderValue.Trim().Contains("未發現重大異常情形"))
                        {
                            objRequirement.SituationList.Add(new Situation { SITUATION = "NONE", COUNT = int.Parse(cellValue) });
                            continue;
                        }
                        if (HeaderValue.Trim().Contains("本部持續追蹤改善結果說明"))
                        {
                            objRequirement.SituationList.Add(new Situation { SITUATION = "TRACE",FACTOR= cellValue, COUNT = 0 });
                        }

                        if (HeaderValue.Trim().Contains("建議改進事項(件)"))
                        {
                            objRequirement.SituationList.Add(new Situation { SITUATION = "IMPROVE", COUNT = int.Parse(cellValue) });
                        }
                        if (HeaderValue.Trim().Contains("更正事項(件)"))
                        {
                            objRequirement.SituationList.Add(new Situation { SITUATION = "REVISE", COUNT = int.Parse(cellValue) });
                        }
                        if (HeaderValue.Trim().Contains("收回事項(件)"))
                        {
                            objRequirement.SituationList.Add(new Situation { SITUATION = "RECOVER", COUNT = int.Parse(cellValue) });
                        }
                        if (HeaderValue.Trim().Contains("查明事項(件)"))
                        {
                            objRequirement.SituationList.Add(new Situation { SITUATION = "INQUIRY", COUNT = int.Parse(cellValue) });
                        }
                        if (HeaderValue.Trim().Contains("其他事項(件)"))
                        {
                            objRequirement.SituationList.Add(new Situation { SITUATION = "OTHER", COUNT = int.Parse(cellValue) });
                        }
                    }
                    catch (Exception ex)
                    {

                    }
                }
                #endregion Cell填值

                requirementList.Add(objRequirement);
            }
            Execute(requirementList);
            return true;
        }

        public void Execute(IEnumerable<ACCOUNTING_FINANCIAL_SITUATION> dataList)
        {
            dataList.ToList().ForEach(x => x.DATA_SOURCE = DataSource);
            dataList.ToList().ForEach(x => x.YEAR_TYPE = YearType);

            int dataRowCount = dataList.FirstOrDefault().SituationList.Count();
            List<string> lstsql = new List<string>();
            //SysSeq api = new SysSeq();
            string[] key = IPEntities.GetsysKey("SEQ_RPT", dataList.Count() * dataRowCount);
            int i = 0;

            DataTable insertDataTable = Data();
            insertDataTable.TableName = "ACCOUNTING_FINANCIAL_SITUATION";
            foreach (var data in dataList)
            {
                foreach (var item in data.SituationList)
                {
                    DataRow dr = insertDataTable.NewRow();
                    dr["FINANCIAL_SITUATION_KEY"] = key[i].Replace('[', ' ').Replace(']', ' ').Trim();
                    dr["FINANCIAL_SITUATION_SERIAL_KEY"] = 1;
                    dr["YEAR"] = data.YEAR;
                    dr["DATA_SOURCE"] = data.DATA_SOURCE;
                    dr["UNIVERSITY_KEY"] = data.UNIVERSITY_KEY;
                    dr["AUDIT_RANGE"] = data.AUDIT_RANGE;
                    dr["SITUATION"] = item.SITUATION;
                    dr["FACTOR"] = item.FACTOR;
                    dr["COUNT"] = item.COUNT;
                    dr["RESULT"] = data.RESULT;
                    dr["COMMENT"] = data.COMMENT;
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
            obj.Columns.Add("FINANCIAL_SITUATION_KEY");
            obj.Columns.Add("FINANCIAL_SITUATION_SERIAL_KEY", typeof(int));
            obj.Columns.Add("YEAR", typeof(int));
            obj.Columns.Add("DATA_SOURCE");
            obj.Columns.Add("UNIVERSITY_KEY");
            obj.Columns.Add("AUDIT_RANGE");
            obj.Columns.Add("SITUATION");
            obj.Columns.Add("FACTOR");
            obj.Columns.Add("COUNT", typeof(int));
            obj.Columns.Add("RESULT");
            obj.Columns.Add("COMMENT");
            obj.Columns.Add("HAVE_DATA");
            obj.Columns.Add("ACTIVE");
            obj.Columns.Add("TRX_DATE");
            obj.Columns.Add("TRX_USER_KEY");
            obj.Columns.Add("TRX_USER_SERIAL_KEY", typeof(int));
            return obj;
        }
    }
}
