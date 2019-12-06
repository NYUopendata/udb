using ImportExcel.Interface;
using ImportExcel.OpenDataInputModel;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;
using System.IO;
using System.Collections;
using System.Globalization;
using IP_Web.DataAccess.IP;

namespace ImportExcel.OpenData
{
    public partial class FrmSirdAssistancesForStudent : BaseForm, InputDataAction<SIRD_ASSISTANCES_FOR_STUDENT>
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

        public FrmSirdAssistancesForStudent()
        {
            InitializeComponent();
        }

        public FrmSirdAssistancesForStudent(string strGet)
        {
            InitializeComponent();
            this.strAuto = strGet;
        }

        public bool Check()
        {
            throw new NotImplementedException();
        }

        public void Execute(IEnumerable<SIRD_ASSISTANCES_FOR_STUDENT> dataList)
        {
            string Mstkey = Public.GetRptMstKey(dataList.FirstOrDefault().YEAR, dataList.FirstOrDefault().SEMESTER);
            dataList.ToList().ForEach(x => x.RPT_MST_KEY = Mstkey);
            dataList.ToList().ForEach(x => x.DATA_SOURCE = DataSource);
            List<string> lstsql = new List<string>();
            //SysSeq api = new SysSeq();
            var MaleQuery = dataList.Select(x => new SIRD_ASSISTANCES_FOR_STUDENT
            {
                DATA_SOURCE = x.DATA_SOURCE,
                RPT_MST_KEY = x.RPT_MST_KEY,
                UNIVERSITY_KEY = x.UNIVERSITY_KEY,
                MEASURES_KIND = x.MEASURES_KIND,
                GENDER = Public.Gender.Male.ToString(),
                COUNT = x.MALE_COUNT,
                MOE_DOLLAR = x.MALE_MOE_DOLLAR,
                SCHOOL_DOLLAR = x.MALE_SCHOOL_DOLLAR
            });

            string[] key = IPEntities.GetsysKey("SEQ_RPT", MaleQuery.Count());
            int i = 0;
            foreach (var data in MaleQuery)
            {
                lstsql.Add(CreateSql(data, key[i].Replace('[', ' ').Replace(']', ' ').Trim()));
                i++;
            }

            var FemaleQuery = dataList.Select(x => new SIRD_ASSISTANCES_FOR_STUDENT
            {
                DATA_SOURCE = x.DATA_SOURCE,
                RPT_MST_KEY = x.RPT_MST_KEY,
                UNIVERSITY_KEY = x.UNIVERSITY_KEY,
                MEASURES_KIND = x.MEASURES_KIND,
                GENDER = Public.Gender.Female.ToString(),
                COUNT = x.FEMALE_COUNT,
                MOE_DOLLAR = x.FEMALE_MOE_DOLLAR,
                SCHOOL_DOLLAR = x.FEMALE_SCHOOL_DOLLAR
            });
            string[] FemaleQuerykey = IPEntities.GetsysKey("SEQ_RPT", FemaleQuery.Count());
            int Female = 0;
            foreach (var data in FemaleQuery)
            {
                lstsql.Add(CreateSql(data, FemaleQuerykey[Female].Replace('[', ' ').Replace(']', ' ').Trim()));
                Female++;
            }
            string Error = string.Empty;
            Agent_Conn.ActiveucClient.SQLExec(lstsql.ToArray(), out Error);
        }

        public string CreateSql(SIRD_ASSISTANCES_FOR_STUDENT obj, string key)
        {
            string ExecuteSql = string.Format(@"INSERT INTO SIRD_ASSISTANCES_FOR_STUDENT
(
ASSISTANCES_KEY
,ASSISTANCES_SERIAL_KEY
,RPT_MST_KEY
,DATA_SOURCE
,UNIVERSITY_KEY
,MEASURES_KIND
,GENDER
,COUNT
,MOE_DOLLAR
,SCHOOL_DOLLAR
,HAVE_DATA
,ACTIVE
,TRX_DATE
,TRX_USER_KEY
,TRX_USER_SERIAL_KEY)
VALUES
('{0}','{1}','{2}','{3}','{4}','{5}','{6}','{7}','{8}','{9}','{10}','{11}','{12}','{13}','{14}')",
key
, 1
, obj.RPT_MST_KEY
, obj.DATA_SOURCE
, obj.UNIVERSITY_KEY
, obj.MEASURES_KIND
, obj.GENDER
, obj.COUNT
, obj.MOE_DOLLAR
, obj.SCHOOL_DOLLAR
, 'Y'
, 'N', DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss"), "Robot", 1);
            return ExecuteSql;
        }

        public bool Initial()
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
                if (openFileDialog.FileName.Contains("教育部"))
                    DataSource = "MOE";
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

        public bool StudentImport(ISheet Sheet)
        {
            DataFormatter dataFormatter = new DataFormatter(CultureInfo.CurrentCulture);
            IRow iheaderRow = ISheet.GetRow(0);
            IEnumerator rows = ISheet.GetRowEnumerator();
            List<SIRD_ASSISTANCES_FOR_STUDENT> requirementList = new List<SIRD_ASSISTANCES_FOR_STUDENT>();
            while (rows.MoveNext())
            {
                //DataRow dr = dt.NewRow();
                IRow row = (IRow)rows.Current;
                if (row.RowNum.Equals(0))
                    continue;
                if (row.Cells.All(d => d.CellType == CellType.Blank)) break;

                #region Cell填值

                SIRD_ASSISTANCES_FOR_STUDENT objRequirement = new SIRD_ASSISTANCES_FOR_STUDENT();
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
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("助學措施類別"))
                    {
                        switch (cellValue.Trim())
                        {
                            case "大專校院弱勢學生助學金":
                                objRequirement.MEASURES_KIND = "A";
                                break;

                            case "工讀助學金":
                                objRequirement.MEASURES_KIND = "E";
                                break;

                            case "生活助學金":
                                objRequirement.MEASURES_KIND = "B";
                                break;

                            case "研究生獎助學金":
                                objRequirement.MEASURES_KIND = "F";
                                break;

                            case "緊急紓困助學金":
                                objRequirement.MEASURES_KIND = "C";
                                break;

                            case "住宿優惠":
                                objRequirement.MEASURES_KIND = "D";
                                break;

                            default:
                                objRequirement.MEASURES_KIND = cellValue.Trim();
                                break;
                        }
                    }
                    try
                    {
                        if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("補助人數(次)男"))
                            objRequirement.MALE_COUNT = int.Parse(cellValue);
                        if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("補助人數(次)女"))
                            objRequirement.FEMALE_COUNT = int.Parse(cellValue);
                        if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("教育部補助經費(A)男"))
                            objRequirement.MALE_MOE_DOLLAR = int.Parse(cellValue);
                        if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("教育部補助經費(A)女"))
                            objRequirement.FEMALE_MOE_DOLLAR = int.Parse(cellValue);
                        if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("學校自籌經費(B)男"))
                            objRequirement.MALE_SCHOOL_DOLLAR = int.Parse(cellValue);
                        if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("學校自籌經費(B)女"))
                            objRequirement.FEMALE_SCHOOL_DOLLAR = int.Parse(cellValue);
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
    }
}