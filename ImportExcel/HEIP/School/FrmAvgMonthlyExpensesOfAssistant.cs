using HEIP.Web.Api;
using ImportExcel.ExternalInputModel;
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

namespace ImportExcel
{
    public partial class FrmAvgMonthlyExpensesOfAssistant : BaseForm, ImportAction
    {
        public string strYear = string.Empty;
        public string strSemester = string.Empty;
        public string strStatus = string.Empty;
        public string UniName = string.Empty;
        public string TempUniName = string.Empty;
        public Dictionary<string, string> DynamicArgList;
        XSSFWorkbook workbook;
        ISheet ISheet;
        public FrmAvgMonthlyExpensesOfAssistant()
        {
            InitializeComponent();
        }


        public FrmAvgMonthlyExpensesOfAssistant(string strGet)
        {
            InitializeComponent();
            this.strAuto = strGet;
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

        public bool StudentImport(ISheet Sheet, ref DataTable dt)
        {
            DataFormatter dataFormatter = new DataFormatter(CultureInfo.CurrentCulture);
            IRow iheaderRow = ISheet.GetRow(0);
            IEnumerator rows = ISheet.GetRowEnumerator();
            List<AvgMonthlyExpensesOfAssistant> requirementList = new List<AvgMonthlyExpensesOfAssistant>();

            while (rows.MoveNext())
            {
                //DataRow dr = dt.NewRow();
                IRow row = (IRow)rows.Current;
                if (row.RowNum.Equals(0))
                    continue;
                if (row.Cells.All(d => d.CellType == CellType.Blank)) break;
                #region Cell填值
                AvgMonthlyExpensesOfAssistant objRequirement = new AvgMonthlyExpensesOfAssistant();
                foreach (ICell cell in row.Cells)
                {
                    if (cell.CellType.Equals(CellType.Blank) && cell.ColumnIndex > row.Cells.Count)
                        break;
                    string cellValue = dataFormatter.FormatCellValue(cell);
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim() == "學年度")
                        objRequirement.YEAR = cellValue.ToString();
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim() == "學期")
                    {
                        switch (cellValue.ToString())
                        {
                            case "上":
                                objRequirement.SEMESTER = "1";
                                break;
                            case "下":
                                objRequirement.SEMESTER = "2";
                                break;
                            default:
                                objRequirement.SEMESTER = cellValue.ToString();
                                break;
                        }
                    }
                    if ((iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim() == "學校代碼"))
                    {
                        objRequirement.UNIVERSITY_ID = cellValue.PadLeft(4, '0');
                        objRequirement.UNIVERSITY_KEY = Public.GetUniversityKey(objRequirement.UNIVERSITY_ID);
                    }
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim() == "月數")
                        objRequirement.MONTH = int.Parse(cellValue.ToString());
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim() == "學習型兼任助理人數月領3,000元以下")
                        objRequirement.LEARNING_SALARY_LEVEL_3000 = int.Parse(cellValue.ToString());
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim() == "學習型兼任助理人數月領3,001~6,000元以下")
                        objRequirement.LEARNING_SALARY_LEVEL_3001_6000 = int.Parse(cellValue.ToString());
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim() == "學習型兼任助理人數月領6,001~9,000元以下")
                        objRequirement.LEARNING_SALARY_LEVEL_6001_9000 = int.Parse(cellValue.ToString());
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim() == "學習型兼任助理人數月領9,001~11,100元以下")
                        objRequirement.LEARNING_SALARY_LEVEL_9001_11100 = int.Parse(cellValue.ToString());
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim() == "學習型兼任助理人數月領11,101~21,009元以下")
                        objRequirement.LEARNING_SALARY_LEVEL_11101_21009 = int.Parse(cellValue.ToString());
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim() == "學習型兼任助理人數月領21,010元以上")
                        objRequirement.LEARNING_SALARY_LEVEL_21010 = int.Parse(cellValue.ToString());
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim() == "勞僱型兼任助理人數月領3,000元以下")
                        objRequirement.EMPLOYMENT_SALARY_LEVEL_3000 = int.Parse(cellValue.ToString());
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim() == "勞僱型兼任助理人數月領3,001~6,000元以下")
                        objRequirement.EMPLOYMENT_SALARY_LEVEL_3001_6000 = int.Parse(cellValue.ToString());
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim() == "勞僱型兼任助理人數月領6,001~9,000元以下")
                        objRequirement.EMPLOYMENT_SALARY_LEVEL_6001_9000 = int.Parse(cellValue.ToString());
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim() == "勞僱型兼任助理人數月領9,001~11,100元以下")
                        objRequirement.EMPLOYMENT_SALARY_LEVEL_9001_11100 = int.Parse(cellValue.ToString());
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim() == "勞僱型兼任助理人數月領11,101~21,009元以下")
                        objRequirement.EMPLOYMENT_SALARY_LEVEL_11101_21009 = int.Parse(cellValue.ToString());
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim() == "勞僱型兼任助理人數月領21,010元以上")
                        objRequirement.EMPLOYMENT_SALARY_LEVEL_21010 = int.Parse(cellValue.ToString());
                }
                #endregion
                requirementList.Add(objRequirement);

            }
            SqlobjExecute(requirementList);
            return true;
        }
        public void SqlobjExecute(List<AvgMonthlyExpensesOfAssistant> requirementList)
        {
            List<string> lstsql = new List<string>();
            string Mstkey = Public.GetRptMstKey(requirementList.FirstOrDefault().YEAR, requirementList.FirstOrDefault().SEMESTER);
            requirementList.ForEach(x => x.RPT_MST_KEY = Mstkey);
            SysSeq api = new SysSeq();
            string[] key = IPEntities.GetsysKey("SEQ_RPT", requirementList.Count()*144);
            int i = 0;
            foreach (AvgMonthlyExpensesOfAssistant obj in requirementList)
            {
                lstsql.Add(CreateSql(obj, key[i].Replace('[', ' ').Replace(']', ' ').Trim(), "Learning", "3000", obj.LEARNING_SALARY_LEVEL_3000));
                i++;
                lstsql.Add(CreateSql(obj, key[i].Replace('[', ' ').Replace(']', ' ').Trim(), "Learning", "3001_6000", obj.LEARNING_SALARY_LEVEL_3001_6000));
                i++;
                lstsql.Add(CreateSql(obj, key[i].Replace('[', ' ').Replace(']', ' ').Trim(), "Learning", "6001_9000", obj.LEARNING_SALARY_LEVEL_6001_9000));
                i++;
                lstsql.Add(CreateSql(obj, key[i].Replace('[', ' ').Replace(']', ' ').Trim(), "Learning", "9001_11100", obj.LEARNING_SALARY_LEVEL_9001_11100));
                i++;
                lstsql.Add(CreateSql(obj, key[i].Replace('[', ' ').Replace(']', ' ').Trim(), "Learning", "11101_21009", obj.LEARNING_SALARY_LEVEL_11101_21009));
                i++;
                lstsql.Add(CreateSql(obj, key[i].Replace('[', ' ').Replace(']', ' ').Trim(), "Learning", "21010", obj.LEARNING_SALARY_LEVEL_21010));
                i++;
                lstsql.Add(CreateSql(obj, key[i].Replace('[', ' ').Replace(']', ' ').Trim(), "Employment", "3000", obj.EMPLOYMENT_SALARY_LEVEL_3000));
                i++;
                lstsql.Add(CreateSql(obj, key[i].Replace('[', ' ').Replace(']', ' ').Trim(), "Employment", "3001_6000", obj.EMPLOYMENT_SALARY_LEVEL_3001_6000));
                i++;
                lstsql.Add(CreateSql(obj, key[i].Replace('[', ' ').Replace(']', ' ').Trim(), "Employment", "6001_9000", obj.EMPLOYMENT_SALARY_LEVEL_6001_9000));
                i++;
                lstsql.Add(CreateSql(obj, key[i].Replace('[', ' ').Replace(']', ' ').Trim(), "Employment", "9001_11100", obj.EMPLOYMENT_SALARY_LEVEL_9001_11100));
                i++;
                lstsql.Add(CreateSql(obj, key[i].Replace('[', ' ').Replace(']', ' ').Trim(), "Employment", "11101_21009", obj.EMPLOYMENT_SALARY_LEVEL_11101_21009));
                i++;
                lstsql.Add(CreateSql(obj, key[i].Replace('[', ' ').Replace(']', ' ').Trim(), "Employment", "21010", obj.EMPLOYMENT_SALARY_LEVEL_21010));
                i++;
            }
            string Error = string.Empty;
            Agent_Conn.ActiveucClient.SQLExec(lstsql.ToArray(), out Error);
        }
        public string CreateSql(AvgMonthlyExpensesOfAssistant obj, string key, string contract, string salaryLevel, int count)
        {
            string Sql = string.Format(@"INSERT INTO 
SBR_AVG_MONTHLY_EXPENSES_OF_ASSISTANT
(AVG_MONTHLY_KEY
,AVG_MONTHLY_SERIAL_KEY
,RPT_MST_KEY
,UNIVERSITY_KEY
,MONTH
,CONTRACT
,SALARY_LEVEL
,COUNT
,HAVE_DATA
,ACTIVE
,TRX_DATE
,TRX_USER_KEY
,TRX_USER_SERIAL_KEY)
VALUES
('{0}','{1}','{2}','{3}','{4}','{5}','{6}','{7}','{8}','{9}','{10}','{11}','{12}')",
key
, 1
, obj.RPT_MST_KEY
, obj.UNIVERSITY_KEY
, obj.MONTH
, contract
, salaryLevel
, count
, "Y"
, 'N', DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss"), "Robot", 1);
            return Sql;
        }
        public void SqlExecute(DataTable data)
        {
            throw new NotImplementedException();
        }

        public DataTable Data()
        {
            DataTable obj = new DataTable();
            return obj;
        }
    }
}
