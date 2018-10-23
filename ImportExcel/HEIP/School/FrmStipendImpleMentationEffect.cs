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
    public partial class FrmStipendImpleMentationEffect : BaseForm, ImportAction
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
        public FrmStipendImpleMentationEffect()
        {
            InitializeComponent();
        }


        public FrmStipendImpleMentationEffect(string strGet)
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
            List<StipendImpleMentationEffect> requirementList = new List<StipendImpleMentationEffect>();

            while (rows.MoveNext())
            {
                //DataRow dr = dt.NewRow();
                IRow row = (IRow)rows.Current;
                if (row.RowNum.Equals(0))
                    continue;
                if (row.Cells.All(d => d.CellType == CellType.Blank)) break;
                #region Cell填值
                StipendImpleMentationEffect objRequirement = new StipendImpleMentationEffect();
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
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim() == "助學金類別")
                    {
                        switch (cellValue.ToString())
                        {
                            case "工讀助學金":
                                objRequirement.SUPPORT = "PartTimeSupport";
                                break;
                            case "生活助學金":
                                objRequirement.SUPPORT = "ActivitySupport";
                                break;
                            default:
                                objRequirement.SUPPORT = cellValue.ToString();
                                break;
                        }
                    }
                        
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim() == "助學方式")
                    {
                        switch (cellValue.ToString())
                        {
                            case "純助學型":
                                objRequirement.CONTRACT = "Study";
                                break;
                            case "勞僱型":
                                objRequirement.CONTRACT = "Hire";
                                break;
                            case "附服務負擔型":
                                objRequirement.CONTRACT = "RequestService";
                                break;
                            default:
                                objRequirement.CONTRACT = cellValue.ToString();
                                break;
                        }
                    }
                        
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim() == "參與人數")
                        objRequirement.ATTENDANCES = int.Parse(cellValue.ToString());
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim() == "領取金額")
                        objRequirement.MONEY = int.Parse(cellValue.ToString());
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim() == "服務(工作)時數")
                        objRequirement.HOUR = decimal.Parse(cellValue.ToString());
                    
                }
                #endregion
                requirementList.Add(objRequirement);
            }
            SqlobjExecute(requirementList);
            return true;
        }
        public void SqlobjExecute(List<StipendImpleMentationEffect> requirementList)
        {
            List<string> lstsql = new List<string>();
            string Mstkey = Public.GetRptMstKey(requirementList.FirstOrDefault().YEAR, requirementList.FirstOrDefault().SEMESTER);
            requirementList.ForEach(x => x.RPT_MST_KEY = Mstkey);
            SysSeq api = new SysSeq();
            string[] key = IPEntities.GetsysKey("SEQ_RPT", requirementList.Count());
            int i = 0;
            foreach (StipendImpleMentationEffect obj in requirementList)
            {
                string Sql = string.Format(@"
INSERT INTO SBR_STIPEND_IMPLEMENTATION_EFFECT
(IMPLEMENTATION_EFFECT_KEY
,IMPLEMENTATION_EFFECT_SERIAL_KEY
,RPT_MST_KEY
,UNIVERSITY_KEY
,SUPPORT
,CONTRACT
,ATTENDANCES
,MONEY
,HOUR
,HAVE_DATA
,ACTIVE
,TRX_DATE
,TRX_USER_KEY
,TRX_USER_SERIAL_KEY)
VALUES
('{0}','{1}','{2}','{3}','{4}','{5}','{6}','{7}','{8}','{9}','{10}','{11}','{12}','{13}')"
        , key[i].Replace('[', ' ').Replace(']', ' ').Trim(), 1
        , obj.RPT_MST_KEY, obj.UNIVERSITY_KEY, obj.SUPPORT, obj.CONTRACT, obj.ATTENDANCES, obj.MONEY, obj.HOUR, "Y"
        , 'N', DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss"), "Robot", 1);
                lstsql.Add(Sql);
                i++;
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
