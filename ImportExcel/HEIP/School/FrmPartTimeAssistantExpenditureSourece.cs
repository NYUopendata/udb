using HEIP.Web.Api;
using ImportExcel.ExternalInputModel;
using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using IP_Web.DataAccess.IP;

namespace ImportExcel
{
    public partial class FrmPartTimeAssistantExpenditureSourece : BaseForm, ImportAction
    {
        public string strYear = string.Empty;
        public string strSemester = string.Empty;
        public string strStatus = string.Empty;
        public string UniName = string.Empty;
        public string TempUniName = string.Empty;
        public string DataSource = string.Empty;
        public Dictionary<string, string> DynamicArgList;
        XSSFWorkbook workbook;
        ISheet ISheet;
        public FrmPartTimeAssistantExpenditureSourece()
        {
            InitializeComponent();
        }


        public FrmPartTimeAssistantExpenditureSourece(string strGet)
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
                if (openFileDialog.FileName.Contains("高教"))
                    DataSource = "HEDB";
                if (openFileDialog.FileName.Contains("技專"))
                    DataSource = "TVEDB";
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
            List<PartTimeAssistantExpenditureSourece> requirementList = new List<PartTimeAssistantExpenditureSourece>();

            while (rows.MoveNext())
            {
                //DataRow dr = dt.NewRow();
                IRow row = (IRow)rows.Current;
                if (row.RowNum.Equals(0))
                    continue;
                if (row.Cells.All(d => d.CellType == CellType.Blank)) break;
                #region Cell填值
                PartTimeAssistantExpenditureSourece objRequirement = new PartTimeAssistantExpenditureSourece();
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
                    //教育部補助經費(A)  科技部補助經費(B)  學校自籌經費©	其他政府機關補助經費總金額(D)
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim() == "教育部補助經費A")
                        objRequirement.MOE_FUND = int.Parse(cellValue.ToString());
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim() == "科技部補助經費B")
                        objRequirement.MOST_FUND = int.Parse(cellValue.ToString());
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim() == "學校自籌經費C")
                        objRequirement.SELF_FUND = int.Parse(cellValue.ToString());
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim() == "其他政府機關補助經費總金額D")
                        objRequirement.OTHER_GOV_FUND = int.Parse(cellValue.ToString());

                }
                #endregion
                requirementList.Add(objRequirement);
            }
            SqlobjExecute(requirementList);
            return true;
        }
        public void SqlobjExecute(List<PartTimeAssistantExpenditureSourece> requirementList)
        {
            List<string> lstsql = new List<string>();

            string Mstkey = Public.GetRptMstKey(requirementList.FirstOrDefault().YEAR, requirementList.FirstOrDefault().SEMESTER);
            requirementList.ForEach(x => x.RPT_MST_KEY = Mstkey);
            SysSeq api = new SysSeq();
            string[] key = IPEntities.GetsysKey("SEQ_RPT", requirementList.Count() * 4);
            int i = 0;
            foreach (PartTimeAssistantExpenditureSourece obj in requirementList)
            {
                lstsql.Add(CreateSql(obj, key[i].Replace('[', ' ').Replace(']', ' ').Trim(), "MOE", obj.MOE_FUND));
                i++;
                lstsql.Add(CreateSql(obj, key[i].Replace('[', ' ').Replace(']', ' ').Trim(), "MOST", obj.MOST_FUND));
                i++;
                lstsql.Add(CreateSql(obj, key[i].Replace('[', ' ').Replace(']', ' ').Trim(), "Self", obj.SELF_FUND));
                i++;
                lstsql.Add(CreateSql(obj, key[i].Replace('[', ' ').Replace(']', ' ').Trim(), "Other Gov", obj.OTHER_GOV_FUND));
                i++;
            }
            string Error = string.Empty;
            Agent_Conn.ActiveucClient.SQLExec(lstsql.ToArray(), out Error);
        }
        public string CreateSql(PartTimeAssistantExpenditureSourece obj, string key, string sourceOfFunding, int Count)
        {
            string Sql = string.Format(@"INSERT INTO SBR_PART_TIME_ASSISTANT_EXPENDITURE_SOURCE
(EXPENDITURE_SOURCE_KEY
,EXPENDITURE_SOURCE_SERIAL_KEY
,RPT_MST_KEY
,UNIVERSITY_KEY
,SOURCE_OF_FUNDING
,SUM
,HAVE_DATA
,ACTIVE
,TRX_DATE
,TRX_USER_KEY
,TRX_USER_SERIAL_KEY)
VALUES
('{0}','{1}','{2}','{3}','{4}','{5}','{6}','{7}','{8}','{9}','{10}')",
key
, 1
, obj.RPT_MST_KEY
, obj.UNIVERSITY_KEY
, sourceOfFunding
, Count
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
