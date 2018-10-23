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
    public partial class FrmMonthlyOfQuotasForSpecialPersonnel : BaseForm, ImportAction
    {
        public string strYear = string.Empty;
        public string strSemester = string.Empty;
        public string strStatus = string.Empty;
        public string UniName = string.Empty;
        public string TempUniName = string.Empty;
        public Dictionary<string, string> DynamicArgList;
        XSSFWorkbook workbook;
        ISheet ISheet;

        public FrmMonthlyOfQuotasForSpecialPersonnel()
        {
            InitializeComponent();
        }


        public FrmMonthlyOfQuotasForSpecialPersonnel(string strGet)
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
            List<MonthlyOfQuotasForSpecialPersonnel> requirementList = new List<MonthlyOfQuotasForSpecialPersonnel>();

            while (rows.MoveNext())
            {
                //DataRow dr = dt.NewRow();
                IRow row = (IRow)rows.Current;
                if (row.RowNum.Equals(0))
                    continue;
                if (row.Cells.All(d => d.CellType == CellType.Blank)) break;
                #region Cell填值
                MonthlyOfQuotasForSpecialPersonnel objRequirement = new MonthlyOfQuotasForSpecialPersonnel();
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
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim() == "資料年份")
                        objRequirement.DATA_YEAR = int.Parse(cellValue.ToString());
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim() == "資料月份")
                        objRequirement.DATA_MONTH = int.Parse(cellValue.ToString());
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim() == "教職員工總人數")
                        objRequirement.SUM_OF_EMPLOYEES = int.Parse(cellValue.ToString());
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim() == "勞僱型學生兼任助理人數")
                        objRequirement.SUM_OF_ASSISTANTS = int.Parse(cellValue.ToString());
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim() == "依法應進用身心障礙總人數")
                        objRequirement.SHOULD_BE_HIRED = int.Parse(cellValue.ToString());
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim() == "已進用身心障礙員額總人數")
                        objRequirement.HAS_BEEN_HIRED = int.Parse(cellValue.ToString());
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim() == "未聘用足額身心障礙者應繳交身障代金金額")
                        objRequirement.FEE_PAYABLE = int.Parse(cellValue.ToString());
                }
                #endregion
                if (objRequirement.DATA_YEAR > 0)
                    objRequirement.DATA_MONTH = (objRequirement.DATA_YEAR * 100) + objRequirement.DATA_MONTH;
                requirementList.Add(objRequirement);

            }
            SqlobjExecute(requirementList);
            return true;
        }
        public void SqlobjExecute(List<MonthlyOfQuotasForSpecialPersonnel> requirementList)
        {
            List<string> lstsql = new List<string>();
            string Mstkey = Public.GetRptMstKey(requirementList.FirstOrDefault().YEAR, requirementList.FirstOrDefault().SEMESTER);
            requirementList.ForEach(x => x.RPT_MST_KEY = Mstkey);
            SysSeq api = new SysSeq();
            string[] key = IPEntities.GetsysKey("SEQ_RPT", requirementList.Count() * 144);
            int i = 0;
            foreach (MonthlyOfQuotasForSpecialPersonnel obj in requirementList)
            {
                string Sql = string.Format(@"
INSERT INTO SBR_MONTHLY_OF_QUOTAS_FOR_SPECIAL_PERSONNEL
(SPECIAL_PERSONNEL_KEY
,SPECIAL_PERSONNEL_SERIAL_KEY
,RPT_MST_KEY
,UNIVERSITY_KEY
,MONTH
,SUM_OF_EMPLOYEES
,SUM_OF_ASSISTANTS
,SHOULD_BE_HIRED
,HAS_BEEN_HIRED
,FEE_PAYABLE
,HAVE_DATA
,ACTIVE
,TRX_DATE
,TRX_USER_KEY
,TRX_USER_SERIAL_KEY)
VALUES
('{0}','{1}','{2}','{3}','{4}','{5}','{6}','{7}','{8}','{9}','{10}','{11}','{12}','{13}','{14}')"
       , key[i].Replace('[', ' ').Replace(']', ' ').Trim(), 1
       , Mstkey, obj.UNIVERSITY_KEY, obj.DATA_MONTH, obj.SUM_OF_EMPLOYEES, obj.SUM_OF_ASSISTANTS, obj.SHOULD_BE_HIRED, obj.HAS_BEEN_HIRED, obj.FEE_PAYABLE, "Y"
       , 'N', DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss"), "Robot", 1);
                i++;
                lstsql.Add(Sql);
            }
            string Error = string.Empty;
            Agent_Conn.ActiveucClient.SQLExec(lstsql.ToArray(), out Error);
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
