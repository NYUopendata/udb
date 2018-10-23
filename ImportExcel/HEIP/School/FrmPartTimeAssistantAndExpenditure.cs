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
    public partial class FrmPartTimeAssistantAndExpenditure : BaseForm, ImportAction
    {
        public string strYear = string.Empty;
        public string strSemester = string.Empty;
        public string strStatus = string.Empty;
        public string UniName = string.Empty;
        public string TempUniName = string.Empty;
        public Dictionary<string, string> DynamicArgList;
        XSSFWorkbook workbook;
        ISheet ISheet;
        public FrmPartTimeAssistantAndExpenditure()
        {
            InitializeComponent();
        }


        public FrmPartTimeAssistantAndExpenditure(string strGet)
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
            List<PartTimeAssistantAndExpenditure> ForeignLanguageList = new List<PartTimeAssistantAndExpenditure>();

            while (rows.MoveNext())
            {
                //DataRow dr = dt.NewRow();
                IRow row = (IRow)rows.Current;
                if (row.RowNum.Equals(0))
                    continue;
                if (row.Cells.All(d => d.CellType == CellType.Blank)) break;
                #region Cell填值
                PartTimeAssistantAndExpenditure objForeignLanguage = new PartTimeAssistantAndExpenditure();
                foreach (ICell cell in row.Cells)
                {
                    if (cell.CellType.Equals(CellType.Blank) && cell.ColumnIndex > row.Cells.Count)
                        break;
                    string cellValue = dataFormatter.FormatCellValue(cell);
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim() == "學年度")
                        objForeignLanguage.YEAR = cellValue.ToString();
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim() == "學期")
                    {
                        switch (cellValue.ToString())
                        {
                            case "上":
                                objForeignLanguage.SEMESTER = "1";
                                break;
                            case "下":
                                objForeignLanguage.SEMESTER = "2";
                                break;
                            default:
                                objForeignLanguage.SEMESTER = cellValue.ToString();
                                break;
                        }
                    }
                    if ((iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim() == "學校代碼"))
                    {
                        objForeignLanguage.UNIVERSITY_ID = cellValue.PadLeft(4, '0');
                        objForeignLanguage.UNIVERSITY_KEY = Public.GetUniversityKey(objForeignLanguage.UNIVERSITY_ID);
                    }
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim() == "兼任助理類別")
                    {
                        switch (cellValue.ToString())
                        {
                            case "研究助理":
                                objForeignLanguage.POSITION  = "Research";
                                break;
                            case "工讀/附服務負擔":
                                objForeignLanguage.POSITION = "PartTime";
                                break;
                            case "教學助理":
                                objForeignLanguage.POSITION = "Teaching";
                                break;
                            default:
                                objForeignLanguage.POSITION = cellValue.ToString();
                                break;
                        }
                    }
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim() == "學習型兼任助理人數")
                    {
                        objForeignLanguage.LEARNING_PART_TIME_COUNT = int.Parse(cellValue.ToString());
                    }
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim() == "勞僱型兼任助理一般學生數")
                    {
                        objForeignLanguage.EMPLOYED_PART_TIME_COUNT = int.Parse(cellValue.ToString());
                    }
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim() == "勞僱型兼任助理具身心障礙身份學生數")
                    {
                        objForeignLanguage.EMPLOYED_SPECIAL_PART_TIME_COUNT = int.Parse(cellValue.ToString());
                    }
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim() == "勞保費")
                    {
                        objForeignLanguage.LABOR = int.Parse(cellValue.ToString());
                    }
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim() == "健保費")
                    {
                        objForeignLanguage.HEALTH = int.Parse(cellValue.ToString());
                    }
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim() == "勞退費")
                    {
                        objForeignLanguage.RETIRED = int.Parse(cellValue.ToString());
                    }
                }
                ForeignLanguageList.Add(objForeignLanguage);
                #endregion
            }
            SqlobjExecute(ForeignLanguageList);
            return true;
        }

        public void SqlobjExecute(List<PartTimeAssistantAndExpenditure> requirementList)
        {
            List<string> lstsql = new List<string>();
            string Mstkey = Public.GetRptMstKey(requirementList.FirstOrDefault().YEAR, requirementList.FirstOrDefault().SEMESTER);
            requirementList.ForEach(x => x.RPT_MST_KEY = Mstkey);
            SysSeq api = new SysSeq();
            string[] key = IPEntities.GetsysKey("SEQ_RPT", requirementList.Count()*6);
            int i = 0;
            foreach (PartTimeAssistantAndExpenditure obj in requirementList)
            {
                lstsql.Add(CreateMstSql(obj, key[i].Replace('[', ' ').Replace(']', ' ').Trim(), "Study", "Normal", obj.LEARNING_PART_TIME_COUNT));
                i++;
                lstsql.Add(CreateMstSql(obj, key[i].Replace('[', ' ').Replace(']', ' ').Trim(), "Employment", "Normal", obj.EMPLOYED_PART_TIME_COUNT));
                i++;
                lstsql.Add(CreateMstSql(obj, key[i].Replace('[', ' ').Replace(']', ' ').Trim(), "Employment", "Special", obj.EMPLOYED_SPECIAL_PART_TIME_COUNT));
                i++;
                lstsql.Add(CreateSubSql(obj, key[i].Replace('[', ' ').Replace(']', ' ').Trim(), "LABOR",  obj.LABOR));
                i++;
                lstsql.Add(CreateSubSql(obj, key[i].Replace('[', ' ').Replace(']', ' ').Trim(), "HEALTH",obj.HEALTH));
                i++;
                lstsql.Add(CreateSubSql(obj, key[i].Replace('[', ' ').Replace(']', ' ').Trim(), "RETIRED",  obj.RETIRED));
                i++;

            }
            string Error = string.Empty;
            Agent_Conn.ActiveucClient.SQLExec(lstsql.ToArray(), out Error);

        }

        public string CreateMstSql(PartTimeAssistantAndExpenditure obj, string key,string Contract, string identity, int Count)
        {
            string PART_TIME_ASSISTANT_AND_EXPENDITURESql = string.Format(@"INSERT INTO 
SBR_PART_TIME_ASSISTANT_AND_EXPENDITURE
(ASSISTANT_EXPENDITURE_KEY
,ASSISTANT_EXPENDITURE_SERIAL_KEY
,RPT_MST_KEY
,UNIVERSITY_KEY
,POSITION
,CONTRACT
,IDENTITY_STATUS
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
,obj.RPT_MST_KEY
, obj.UNIVERSITY_KEY
, obj.POSITION
, Contract
, identity
, Count
, "Y"
, 'N', DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss"), "Robot", 1);
            return PART_TIME_ASSISTANT_AND_EXPENDITURESql;
        }

        public string CreateSubSql(PartTimeAssistantAndExpenditure obj, string key, string insurance, int Count)
        {
            string SubYMaleQuerySql = string.Format(@"INSERT INTO 
SBR_PART_TIME_ASSISTANT_INSURANCE
(ASSISTANT_INSURANCE_KEY
,ASSISTANT_INSURANCE_SERIAL_KEY
,RPT_MST_KEY
,UNIVERSITY_KEY
,POSITION
,INSURANCE
,EXPENSE
,HAVE_DATA
,ACTIVE
,TRX_DATE
,TRX_USER_KEY
,TRX_USER_SERIAL_KEY)
VALUES
('{0}','{1}','{2}','{3}','{4}','{5}','{6}','{7}','{8}','{9}','{10}','{11}')",
key
, 1
, obj.RPT_MST_KEY
, obj.UNIVERSITY_KEY
, obj.POSITION
, insurance
, Count, "Y"
, 'N', DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss"), "Robot", 1);
            return SubYMaleQuerySql;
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
