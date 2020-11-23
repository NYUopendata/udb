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
    public partial class FrmSirdEmployMentCounselor : BaseForm, InputDataAction<SIRD_EMPLOYMENT_COUNSELOR>
    {
        public string strYear = string.Empty;
        public string strSemester = string.Empty;
        public string strStatus = string.Empty;
        public string UniName = string.Empty;
        public string TempUniName = string.Empty;
        public string DataSource = string.Empty;
        public Dictionary<string, string> DynamicArgList;
        private XSSFWorkbook workbook;
        private ISheet ISheet;

        public FrmSirdEmployMentCounselor()
        {
            InitializeComponent();
        }

        public FrmSirdEmployMentCounselor(string strGet)
        {
            InitializeComponent();
            this.strAuto = strGet;
        }

        public bool Initial()
        {
            throw new NotImplementedException();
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
                if (openFileDialog.FileName.Contains("高教"))
                    DataSource = "HEDB";
                if (openFileDialog.FileName.Contains("技專"))
                    DataSource = "TVEDB";
                workbook = new XSSFWorkbook(fs);
                for (int i = 0; i < 1; i++)
                {
                    ISheet = workbook.GetSheetAt(i);
                    if (ISheet == null)
                        continue;
                    try
                    {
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

        public string CreateSql(SIRD_EMPLOYMENT_COUNSELOR obj, string key)
        {
            string ExecuteSql = string.Format(@"INSERT INTO SIRD_EMPLOYMENT_COUNSELOR
(
EMPLOYMENT_COUNSELOR_KEY
,EMPLOYMENT_COUNSELOR_SERIAL_KEY
,RPT_MST_KEY
,DATA_SOURCE
,UNIVERSITY_KEY
,SERVICE_KIND
,HAVE_LICENSE
,COUNSELOR
,EMPLOYMENT_COUNSELOR
,HAVE_DATA
,ACTIVE
,TRX_DATE
,TRX_USER_KEY
,TRX_USER_SERIAL_KEY)
VALUES
('{0}','{1}','{2}','{3}','{4}','{5}','{6}','{7}','{8}','{9}','{10}','{11}','{12}','{13}')",
key
, 1
, obj.RPT_MST_KEY
, obj.DATA_SOURCE
, obj.UNIVERSITY_KEY
, obj.SERVICE_KIND
, obj.HAVE_LICENSE
, obj.COUNSELOR
, obj.EMPLOYMENT_COUNSELOR
, 'Y'
, 'N', DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss"), "Robot", 1);
            return ExecuteSql;
        }

        public void Execute(IEnumerable<SIRD_EMPLOYMENT_COUNSELOR> dataList)
        {
            var periods = dataList.Select(x => new { Year = x.YEAR, Semester = x.SEMESTER }).Distinct().ToList();
            foreach (var period in periods)
            {
                string Mstkey = Public.GetRptMstKey(period.Year, period.Semester);
                dataList.Where(x => x.YEAR.Equals(period.Year) && x.SEMESTER.Equals(period.Semester)).ToList().ForEach(x => x.RPT_MST_KEY = Mstkey);
            }
            dataList.ToList().ForEach(x => x.DATA_SOURCE = DataSource);
            List<string> lstsql = new List<string>();
            string[] key = IPEntities.GetsysKey("SEQ_RPT", dataList.Count());
            int i = 0;
            foreach (var data in dataList)
            {
                lstsql.Add(CreateSql(data, key[i].Replace('[', ' ').Replace(']', ' ').Trim()));
                i++;
            }
            string Error = string.Empty;
            Agent_Conn.ActiveucClient.SQLExec(lstsql.ToArray(), out Error);
        }

        public bool StudentImport(ISheet Sheet)
        {
            DataFormatter dataFormatter = new DataFormatter(CultureInfo.CurrentCulture);
            IRow iheaderRow = ISheet.GetRow(0);
            IEnumerator rows = ISheet.GetRowEnumerator();
            List<SIRD_EMPLOYMENT_COUNSELOR> requirementList = new List<SIRD_EMPLOYMENT_COUNSELOR>();
            while (rows.MoveNext())
            {
                //DataRow dr = dt.NewRow();
                IRow row = (IRow)rows.Current;
                if (row.RowNum.Equals(0))
                    continue;
                if (row.Cells.All(d => d.CellType == CellType.Blank)) break;

                #region Cell填值

                SIRD_EMPLOYMENT_COUNSELOR objRequirement = new SIRD_EMPLOYMENT_COUNSELOR();
                foreach (ICell cell in row.Cells)
                {
                    if (cell.CellType.Equals(CellType.Blank) && cell.ColumnIndex > row.Cells.Count)
                        break;
                    string cellValue = dataFormatter.FormatCellValue(cell).Trim();
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("學年度"))
                        objRequirement.YEAR = cellValue;
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("學期"))
                    {
                        switch (cellValue)
                        {
                            case "上":
                                objRequirement.SEMESTER = "1";
                                break;

                            case "下":
                                objRequirement.SEMESTER = "2";
                                break;

                            default:
                                objRequirement.SEMESTER = cellValue;
                                break;
                        }
                    }
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("學校代碼"))
                    {
                        objRequirement.UNIVERSITY_ID = cellValue;
                        objRequirement.UNIVERSITY_KEY = Public.GetUniversityKey(objRequirement.UNIVERSITY_ID);
                    }
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("學校名稱"))
                        objRequirement.UniversityName = cellValue;
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("專兼任"))
                    {
                        switch (cellValue.Trim())
                        {
                            case "專任":
                                objRequirement.SERVICE_KIND = Public.RegularTeacher.Full.ToString();
                                break;

                            case "兼任":
                                objRequirement.SERVICE_KIND = Public.RegularTeacher.Part.ToString();
                                break;

                            default:
                                objRequirement.SERVICE_KIND = cellValue.Trim();
                                break;
                        }
                    }
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("是否具有專業證照"))
                    {
                        switch (cellValue.Trim())
                        {
                            case "是":
                                objRequirement.HAVE_LICENSE = Public.YN.Y.ToString();
                                break;

                            case "否":
                                objRequirement.HAVE_LICENSE = Public.YN.N.ToString();
                                break;

                            default:
                                objRequirement.HAVE_LICENSE = cellValue.Trim();
                                break;
                        }
                    }

                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("輔導人員數"))
                    {
                        int.TryParse(cellValue.Trim(), out int count);
                        objRequirement.COUNSELOR = count;
                    }
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("就業輔導人員數"))
                    {
                        int.TryParse(cellValue.Trim(), out int count);
                        objRequirement.EMPLOYMENT_COUNSELOR = count;
                    }
                }

                #endregion Cell填值
                if(objRequirement.COUNSELOR<0 || objRequirement.EMPLOYMENT_COUNSELOR<0)
                {
                    Console.WriteLine($"學年度：{objRequirement.YEAR},學期：{objRequirement.SEMESTER},學校代碼：{objRequirement.UNIVERSITY_ID},學校名稱：{objRequirement.UniversityName},專兼任：{objRequirement.SERVICE_KIND},是否具有專業證照：{objRequirement.HAVE_LICENSE},輔導人員：{objRequirement.COUNSELOR},就業輔導人員數：{objRequirement.EMPLOYMENT_COUNSELOR},錯誤原因：人數<0");
                }
                if(requirementList.Any(x=>x.YEAR==objRequirement.YEAR 
                && x.SEMESTER==objRequirement.SEMESTER
                && x.UNIVERSITY_ID==objRequirement.UNIVERSITY_ID && x.SERVICE_KIND==objRequirement.SERVICE_KIND && x.HAVE_LICENSE==objRequirement.HAVE_LICENSE))
                {
                    Console.WriteLine($"學年度：{objRequirement.YEAR},學期：{objRequirement.SEMESTER},學校代碼：{objRequirement.UNIVERSITY_ID},學校名稱：{objRequirement.UniversityName},專兼任：{objRequirement.SERVICE_KIND},是否具有專業證照：{objRequirement.HAVE_LICENSE},輔導人員：{objRequirement.COUNSELOR},就業輔導人員數：{objRequirement.EMPLOYMENT_COUNSELOR},錯誤原因：資料列重覆");
                }
                requirementList.Add(objRequirement);
            }
            Execute(requirementList);
            return true;
        }
    }
}