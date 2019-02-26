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
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ImportExcel.OpenData
{
    public partial class FrmStatAccommodationStatus : BaseForm, InputDataAction<STAT_ACCOMMODATION_STATUS>
    {
        public string strYear = string.Empty;
        public string strSemester = string.Empty;
        public string strStatus = string.Empty;
        public string UniName = string.Empty;
        public string TempUniName = string.Empty;
        public string DataSource = string.Empty;
        public string StudentStatus = string.Empty;
        public string FileName = string.Empty;
        public string Grade = string.Empty;
        public Dictionary<string, string> DynamicArgList;
        private XSSFWorkbook workbook;
        private ISheet ISheet;

        public FrmStatAccommodationStatus()
        {
            InitializeComponent();
        }

        public FrmStatAccommodationStatus(string strGet)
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
            if (FileName.Contains("一年級"))
                Grade = "1";
            else
                Grade = "N";
            return true;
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
            List<STAT_ACCOMMODATION_STATUS> requirementList = new List<STAT_ACCOMMODATION_STATUS>();
            while (rows.MoveNext())
            {
                //DataRow dr = dt.NewRow();
                IRow row = (IRow)rows.Current;
                if (row.RowNum.Equals(0))
                    continue;
                if (row.Cells.All(d => d.CellType == CellType.Blank)) break;

                #region Cell填值

                STAT_ACCOMMODATION_STATUS objRequirement = new STAT_ACCOMMODATION_STATUS();
                foreach (ICell cell in row.Cells)
                {
                    if (cell.CellType.Equals(CellType.Blank) && cell.ColumnIndex > row.Cells.Count)
                        break;
                    string cellValue = dataFormatter.FormatCellValue(cell).Trim();
                    string HeaderValue = iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim();
                    if (HeaderValue == "學年度")
                    {
                        objRequirement.YEAR = cellValue.ToString();
                    }
                    if (HeaderValue == "學期")
                    {
                        objRequirement.SEMESTER = cellValue.ToString();
                    }
                    if (HeaderValue.Trim() == "學校代碼")
                    {
                        objRequirement.UNIVERSITY_ID = cellValue.ToString().PadLeft(4, '0');
                        objRequirement.UNIVERSITY_KEY = Public.GetUniversityKey(objRequirement.UNIVERSITY_ID.ToString());
                    }
                    if (HeaderValue.Trim() == "縣市名稱")
                    {
                        objRequirement.COUNTY_ID = Public.GetCountID(Regex.Replace(cellValue, @"[\d-]", string.Empty).ToString().Trim());
                    }
                    ///一年級學生申請學校宿舍人數	自有宿舍住宿人數男	自有宿舍住宿人數女	學校租賃宿舍住宿人數男	學校租賃宿舍住宿人數女	學校提供一年級學生住宿之比例

                    if (HeaderValue.Trim() == "一年級學生申請學校宿舍人數")
                    {
                        int.TryParse(cellValue.ToString(), NumberStyles.AllowParentheses | NumberStyles.AllowThousands | NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign, null, out int count);
                        objRequirement.NUMBER_OF_APPLICANTS = count;
                    }
                    if (HeaderValue.Trim() == "申請學校宿舍人數")
                    {
                        int.TryParse(cellValue.ToString(), NumberStyles.AllowParentheses | NumberStyles.AllowThousands | NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign, null, out int count);
                        objRequirement.NUMBER_OF_APPLICANTS = count;
                    }
                    if (HeaderValue.Trim() == "自有宿舍住宿人數男")
                    {
                        int.TryParse(cellValue.ToString(), NumberStyles.AllowParentheses | NumberStyles.AllowThousands | NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign, null, out int count);
                        objRequirement.OWNERS_RESIDENCE_MALE = count;
                    }
                    if (HeaderValue.Trim() == "自有宿舍住宿人數女")
                    {
                        int.TryParse(cellValue.ToString(), NumberStyles.AllowParentheses | NumberStyles.AllowThousands | NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign, null, out int count);
                        objRequirement.OWNERS_RESIDENCE_FEMALE = count;
                    }
                    if (HeaderValue.Trim() == "學校租賃宿舍住宿人數男")
                    {
                        int.TryParse(cellValue.ToString(), NumberStyles.AllowParentheses | NumberStyles.AllowThousands | NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign, null, out int count);
                        objRequirement.RENT_RESIDENCE_MALE = count;
                    }
                    if (HeaderValue.Trim() == "學校租賃宿舍住宿人數女")
                    {
                        int.TryParse(cellValue.ToString(), NumberStyles.AllowParentheses | NumberStyles.AllowThousands | NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign, null, out int count);
                        objRequirement.RENT_RESIDENCE_FEMALE = count;
                    }
                    if (HeaderValue.Trim() == "學生校外租屋人數男")
                    {
                        int.TryParse(cellValue.ToString(), NumberStyles.AllowParentheses | NumberStyles.AllowThousands | NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign, null, out int count);
                        objRequirement.OUTSIDE_RESIDENCE_MALE = count;
                    }
                    if (HeaderValue.Trim() == "學生校外租屋人數女")
                    {
                        int.TryParse(cellValue.ToString(), NumberStyles.AllowParentheses | NumberStyles.AllowThousands | NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign, null, out int count);
                        objRequirement.OUTSIDE_RESIDENCE_FEMALE = count;
                    }
                    if (HeaderValue.Trim() == "學校提供住宿之比例")
                    {
                        decimal.TryParse(cellValue.ToString(), NumberStyles.AllowParentheses | NumberStyles.AllowThousands | NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign, null, out decimal percent);
                        objRequirement.RESIDENCE_PERCENT = percent;
                    }
                    //學校提供一年級學生住宿之比率
                    if (HeaderValue.Trim() == "學校提供一年級學生住宿之比率")
                    {
                        decimal.TryParse(cellValue.ToString(), NumberStyles.AllowParentheses | NumberStyles.AllowThousands | NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign, null, out decimal percent);
                        objRequirement.RESIDENCE_PERCENT = percent;
                    }
                }

                #endregion Cell填值

                requirementList.Add(objRequirement);
            }
            Execute(requirementList);
            return true;
        }

        public string CreateSql(STAT_ACCOMMODATION_STATUS obj, string key)
        {
            string ExecuteSql = $@"INSERT INTO STAT_ACCOMMODATION_STATUS
            (
            ACCOMMODATION_KEY
            ,ACCOMMODATION_SERIAL_KEY
            ,RPT_MST_KEY
            ,DATA_SOURCE
            ,UNIVERSITY_KEY
            ,COUNTY_ID
,GRADE
 ,NUMBER_OF_APPLICANTS
 ,OWNERS_RESIDENCE_MALE
 ,OWNERS_RESIDENCE_FEMALE
,RENT_RESIDENCE_MALE
 ,RENT_RESIDENCE_FEMALE
,OUTSIDE_RESIDENCE_MALE
,OUTSIDE_RESIDENCE_FEMALE
 ,RESIDENCE_PERCENT
            ,HAVE_DATA
            ,ACTIVE
            ,TRX_DATE
            ,TRX_USER_KEY
            ,TRX_USER_SERIAL_KEY)
            VALUES(
'{key}','{1}','{obj.RPT_MST_KEY}','{obj.DATA_SOURCE}'
,'{obj.UNIVERSITY_KEY}'
,N'{obj.COUNTY_ID}'
,'{obj.GRADE}'
,'{ obj.NUMBER_OF_APPLICANTS}'
,'{obj.OWNERS_RESIDENCE_MALE}'
,'{obj.OWNERS_RESIDENCE_FEMALE}'
,'{obj.RENT_RESIDENCE_MALE}'
,'{obj.RENT_RESIDENCE_FEMALE}'
,'{obj.OUTSIDE_RESIDENCE_MALE}'
,'{obj.OUTSIDE_RESIDENCE_FEMALE}'
,'{obj.RESIDENCE_PERCENT}'
,'{ 'Y'}','{'N'}','{DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss")}','{"Robot"}','{1}')";
            return ExecuteSql;
        }

        public void Execute(IEnumerable<STAT_ACCOMMODATION_STATUS> dataList)
        {
            string Mstkey = Public.GetRptMstKey(dataList.FirstOrDefault().YEAR, dataList.FirstOrDefault().SEMESTER);
            dataList.ToList().ForEach(x => x.RPT_MST_KEY = Mstkey);
            dataList.ToList().ForEach(x => x.DATA_SOURCE = DataSource);
            dataList.ToList().ForEach(x => x.GRADE = Grade);
            List<string> lstsql = new List<string>();
            //SysSeq api = new SysSeq();
            //int.Parse(dataList.Select(x => new { Count = x.DetialStudentList.Count() }).SingleOrDefault().ToString());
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
    }
}