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

namespace ImportExcel.HEIP.Teacher
{
    public partial class FrmAdjuntTeacherHiringStatistics : BaseForm, ImportAction
    {
        public string strYear = string.Empty;
        public string strSemester = string.Empty;
        public string strStatus = string.Empty;
        public string UniName = string.Empty;
        public string TempUniName = string.Empty;
        public Dictionary<string, string> DynamicArgList;
        XSSFWorkbook workbook;
        ISheet ISheet;
        public FrmAdjuntTeacherHiringStatistics()
        {
            InitializeComponent();
        }

        public FrmAdjuntTeacherHiringStatistics(string strGet)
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


            //                  
            string[] headerList = {"上一學期兼任教師聘任情形", "再聘", "新聘","不予再聘"};
            int headerIndex = 5;
            List<AdjuntTeacherHiringStatistics> requirementList = new List<AdjuntTeacherHiringStatistics>();
            foreach (string header in headerList)
            {
                IEnumerator rows = ISheet.GetRowEnumerator();
                IRow iheaderRow = ISheet.GetRow(0);
                while (rows.MoveNext())
                {
                    //DataRow dr = dt.NewRow();
                    IRow row = (IRow)rows.Current;
                    if (row.RowNum.Equals(0))
                        continue;
                    if (row.Cells.All(d => d.CellType == CellType.Blank)) break;
                    #region Cell填值
                    AdjuntTeacherHiringStatistics objRequirement = new AdjuntTeacherHiringStatistics();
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
                        if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim() == "兼任教師類別")
                        {
                            switch (cellValue.ToString())
                            {
                                case "未具本職":
                                    objRequirement.QUALIFICATION = "N";
                                    break;
                                case "具本職":
                                    objRequirement.QUALIFICATION = "Y";
                                    break;
                                case "兼任教師總人數":
                                    objRequirement.QUALIFICATION = "TOTAL";
                                    break;
                                default:
                                    objRequirement.QUALIFICATION = cellValue.ToString();
                                    break;
                            }
                        }
                        if (cell.ColumnIndex == headerIndex && iheaderRow.GetCell(headerIndex).ToString().Trim() == header)
                        {
                            cellValue = dataFormatter.FormatCellValue(row.Cells[headerIndex]).ToString();
                            //上一學期兼任教師聘任情形 ：HISTORY
                            //再聘：RECRUIT
                            //新聘：NEW
                            //不予再聘：DISMISS
                            switch (header)
                            {
                                case "上一學期兼任教師聘任情形":
                                    objRequirement.HIRE_TYPE = "HISTORY";
                                    break;
                                case "再聘":
                                    objRequirement.HIRE_TYPE = "RECRUIT";
                                    break;
                                case "新聘":
                                    objRequirement.HIRE_TYPE = "NEW";
                                    break;
                                case "不予再聘":
                                    objRequirement.HIRE_TYPE = "DISMISS";
                                    break;
                                default:
                                    objRequirement.HIRE_TYPE = cellValue;
                                    break;
                            }

                            objRequirement.COUNT = int.Parse(cellValue.ToString());
                            break;
                        }
                    }
                    #endregion

                    requirementList.Add(objRequirement);
                    continue;
                }
                headerIndex++;
            }
            SqlobjExecute(requirementList);
            return true;
        }

        public void SqlobjExecute(List<AdjuntTeacherHiringStatistics> requirementList)
        {
            List<string> lstsql = new List<string>();
            string Mstkey = Public.GetRptMstKey(requirementList.FirstOrDefault().YEAR, requirementList.FirstOrDefault().SEMESTER);
            requirementList.ForEach(x => x.RPT_MST_KEY = Mstkey);
            SysSeq api = new SysSeq();
            string[] key = IPEntities.GetsysKey("SEQ_RPT", requirementList.Count());
            int i = 0;
            foreach (AdjuntTeacherHiringStatistics obj in requirementList)
            {
                string Sql = string.Format(@"
                    INSERT INTO SBR_ADJUNT_TEACHER_HIRING_STATISTICS
                    (ADJUNT_TEACHER_HIRING_KEY
                    ,ADJUNT_TEACHER_HIRING_SERIAL_KEY
                    ,RPT_MST_KEY
                    ,UNIVERSITY_KEY
                    ,QUALIFICATION
                    ,HIRE_TYPE
                    ,COUNT
                    ,HAVE_DATA
                    ,ACTIVE
                    ,TRX_DATE
                    ,TRX_USER_KEY
                    ,TRX_USER_SERIAL_KEY)
                    VALUES
                    ('{0}','{1}','{2}','{3}','{4}','{5}','{6}','{7}','{8}','{9}','{10}','{11}')"
            , key[i].Replace('[', ' ').Replace(']', ' ').Trim(), 1
            , obj.RPT_MST_KEY, obj.UNIVERSITY_KEY, obj.QUALIFICATION, obj.HIRE_TYPE, obj.COUNT, "Y"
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
