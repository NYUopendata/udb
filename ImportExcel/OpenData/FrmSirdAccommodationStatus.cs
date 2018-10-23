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
    public partial class FrmSirdAccommodationStatus : BaseForm, InputDataAction<SIRD_ACCOMMODATION_STATUS>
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

        public FrmSirdAccommodationStatus()
        {
            InitializeComponent();
        }

        public FrmSirdAccommodationStatus(string strGet)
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
            List<SIRD_ACCOMMODATION_STATUS> requirementList = new List<SIRD_ACCOMMODATION_STATUS>();
            while (rows.MoveNext())
            {
                //DataRow dr = dt.NewRow();
                IRow row = (IRow)rows.Current;
                if (row.RowNum.Equals(0))
                    continue;
                if (row.Cells.All(d => d.CellType == CellType.Blank)) break;

                #region Cell填值

                SIRD_ACCOMMODATION_STATUS objRequirement = new SIRD_ACCOMMODATION_STATUS();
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
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("縣市別代碼"))
                    {
                        objRequirement.COUNTY_ID = cellValue.Trim();
                    }
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("縣市別"))
                    {
                        objRequirement.COUNTY_ID = Public.GetCountID(cellValue.Trim());
                    }
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("學生類別"))
                    {
                        switch (cellValue.Trim())
                        {
                            case "一年級學生":
                                objRequirement.RESIDENT_IDENTIFICATION = "Y";
                                break;

                            case "非一年級學生":
                                objRequirement.RESIDENT_IDENTIFICATION = "N";
                                break;

                            case "其他":
                                objRequirement.RESIDENT_IDENTIFICATION = "O";
                                break;

                            default:
                                objRequirement.RESIDENT_IDENTIFICATION = cellValue.Trim();
                                break;
                        }
                    }
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("申請學校宿舍人數(男)"))
                        objRequirement.A_MALE_COUNT = int.Parse(cellValue.Trim());
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("申請學校宿舍人數(女)"))
                        objRequirement.A_FEMALE_COUNT = int.Parse(cellValue.Trim());
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("學校自有宿舍住宿人數(男)"))
                        objRequirement.B_MALE_COUNT = int.Parse(cellValue.Trim());
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("學校自有宿舍住宿人數(女)"))
                        objRequirement.B_FEMALE_COUNT = int.Parse(cellValue.Trim());
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("學校租賃宿舍住宿人數(男)"))
                        objRequirement.C_MALE_COUNT = int.Parse(cellValue.Trim());
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("學校租賃宿舍住宿人數(女)  "))
                        objRequirement.C_FEMALE_COUNT = int.Parse(cellValue.Trim());
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("校外租屋學生數(男)"))
                        objRequirement.D_MALE_COUNT = int.Parse(cellValue.Trim());
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("校外租屋學生數(女) "))
                        objRequirement.D_FEMALE_COUNT = int.Parse(cellValue.Trim());
                }

                #endregion Cell填值

                requirementList.Add(objRequirement);
            }
            Execute(requirementList);
            return true;
        }

        public void Execute(IEnumerable<SIRD_ACCOMMODATION_STATUS> dataList)
        {
            string Mstkey = Public.GetRptMstKey(dataList.FirstOrDefault().YEAR, dataList.FirstOrDefault().SEMESTER);
            dataList.ToList().ForEach(x => x.RPT_MST_KEY = Mstkey);
            dataList.ToList().ForEach(x => x.DATA_SOURCE = DataSource);
            List<string> lstsql = new List<string>();
            //SysSeq api = new SysSeq();
            string[] key = IPEntities.GetsysKey("SEQ_RPT", dataList.Count() * 8);
            int i = 0;
            foreach (var data in dataList)
            {
                lstsql.Add(CreateSql(data, key[i].Replace('[', ' ').Replace(']', ' ').Trim(), "A", Public.Gender.Male.ToString(), data.A_MALE_COUNT));
                i++;
                lstsql.Add(CreateSql(data, key[i].Replace('[', ' ').Replace(']', ' ').Trim(), "A", Public.Gender.Female.ToString(), data.A_FEMALE_COUNT));
                i++;

                lstsql.Add(CreateSql(data, key[i].Replace('[', ' ').Replace(']', ' ').Trim(), "B", Public.Gender.Male.ToString(), data.B_MALE_COUNT));
                i++;
                lstsql.Add(CreateSql(data, key[i].Replace('[', ' ').Replace(']', ' ').Trim(), "B", Public.Gender.Female.ToString(), data.B_FEMALE_COUNT));
                i++;

                lstsql.Add(CreateSql(data, key[i].Replace('[', ' ').Replace(']', ' ').Trim(), "C", Public.Gender.Male.ToString(), data.C_MALE_COUNT));
                i++;
                lstsql.Add(CreateSql(data, key[i].Replace('[', ' ').Replace(']', ' ').Trim(), "C", Public.Gender.Female.ToString(), data.C_FEMALE_COUNT));
                i++;

                lstsql.Add(CreateSql(data, key[i].Replace('[', ' ').Replace(']', ' ').Trim(), "D", Public.Gender.Male.ToString(), data.D_MALE_COUNT));
                i++;
                lstsql.Add(CreateSql(data, key[i].Replace('[', ' ').Replace(']', ' ').Trim(), "D", Public.Gender.Female.ToString(), data.D_FEMALE_COUNT));
                i++;
            }
            string Error = string.Empty;
            Agent_Conn.ActiveucClient.SQLExec(lstsql.ToArray(), out Error);
        }

        public string CreateSql(SIRD_ACCOMMODATION_STATUS obj, string key, string Type, string Gender, int Count)
        {
            string ExecuteSql = string.Format(@"INSERT INTO SIRD_ACCOMMODATION_STATUS
(
ACCOMMODATION_KEY
,ACCOMMODATION_SERIAL_KEY
,RPT_MST_KEY
,DATA_SOURCE
,UNIVERSITY_KEY
,COUNTY_ID
,DORMITORY_TYPE
,RESIDENT_IDENTIFICATION
,GENDER
,COUNT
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
, obj.COUNTY_ID
, Type
, obj.RESIDENT_IDENTIFICATION
, Gender
, Count
, 'Y'
, 'N', DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss"), "Robot", 1);
            return ExecuteSql;
        }
    }
}