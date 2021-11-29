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
    public partial class FrmSirdStudySituationStatistics : BaseForm, InputDataAction<SIRD_STUDY_SITUATION_STATISTICS>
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

        public FrmSirdStudySituationStatistics()
        {
            InitializeComponent();
        }

        public FrmSirdStudySituationStatistics(string strGet)
        {
            InitializeComponent();
            this.strAuto = strGet;
        }

        public bool Check()
        {
            throw new NotImplementedException();
        }

        public void Execute(IEnumerable<SIRD_STUDY_SITUATION_STATISTICS> dataList)
        {
            var periods = dataList.Select(x => new { Year = x.YEAR, Semester = x.SEMESTER }).Distinct().ToList();
            foreach (var period in periods)
            {
                string Mstkey = Public.GetRptMstKey(period.Year, period.Semester);
                dataList.Where(x => x.YEAR.Equals(period.Year) && x.SEMESTER.Equals(period.Semester)).ToList().ForEach(x => x.RPT_MST_KEY = Mstkey);
            }
            dataList.ToList().ForEach(x => x.DATA_SOURCE = DataSource);
            List<string> lstsql = new List<string>();
            //SysSeq api = new SysSeq();
            string[] key = IPEntities.GetsysKey("SEQ_RPT", dataList.Count() * 4);
            DataTable insertDataTable = Data();
            insertDataTable.TableName = "SIRD_STUDY_SITUATION_STATISTICS";
            int i = 0;
            foreach (var data in dataList)
            {
                DataRow interscholasticRow = insertDataTable.NewRow();
                insertDataTable.Rows.Add(CreateRow(interscholasticRow, data, key[i].Replace('[', ' ').Replace(']', ' ').Trim(), "INTERSCHOLASTIC", data.INTERSCHOLASTIC_COUNT));
                i++;
                DataRow minorRow = insertDataTable.NewRow();
                insertDataTable.Rows.Add(CreateRow(minorRow, data, key[i].Replace('[', ' ').Replace(']', ' ').Trim(), "MINOR", data.MINOR_COUNT));
                i++;
                DataRow doubleMajorRow = insertDataTable.NewRow();
                insertDataTable.Rows.Add(CreateRow(doubleMajorRow, data, key[i].Replace('[', ' ').Replace(']', ' ').Trim(), "DOUBLE_MAJOR", data.DOUBLE_MAJOR_COUNT));
                i++;
                DataRow couresRow = insertDataTable.NewRow();
                insertDataTable.Rows.Add(CreateRow(couresRow, data, key[i].Replace('[', ' ').Replace(']', ' ').Trim(), "COURES", data.COURES_COUNT));
                i++;
            }
            string Error = string.Empty;
            Agent_Conn.ActiveucClient.ExecuteSqlBulkInsert(insertDataTable);
            //Agent_Conn.ActiveucClient.SQLExec(lstsql.ToArray(), out Error);
        }

        public DataRow CreateRow(DataRow dr,SIRD_STUDY_SITUATION_STATISTICS data,string key,string studyKind,int count)
        {
            dr["STUDY_SITUATION_KEY"] = key;
            dr["STUDY_SITUATION_SERIAL_KEY"] = 1;
            dr["RPT_MST_KEY"] = data.RPT_MST_KEY;
            dr["DATA_SOURCE"] = data.DATA_SOURCE;
            dr["UNIVERSITY_KEY"] = data.UNIVERSITY_KEY;
            dr["ISCED_ID"] = data.ISCED_ID;
            dr["EXTERNAL_DEPARTMENT_ID"] = string.IsNullOrEmpty(data.EXTERNAL_DEPARTMENT_ID) ? "-" : data.EXTERNAL_DEPARTMENT_ID;
            dr["DEPARTMENT_ID"] = string.IsNullOrEmpty(data.DEPARTMENT_ID) ? "-" : data.DEPARTMENT_ID; ;
            dr["DEPARTMENT_NAME"] = string.IsNullOrEmpty(data.DEPARTMENT_NAME) ? "-" : data.DEPARTMENT_NAME;
            dr["SYSTEM_ID"] = string.IsNullOrEmpty(data.SYSTEM_ID) ? "-" : data.SYSTEM_ID;
            dr["STUDEY_KIND"] = studyKind;
            dr["GENDER"] = data.GENDER;
            dr["COUNT"] = count;
            dr["HAVE_DATA"] = Public.YN.Y.ToString();
            dr["ACTIVE"] = Public.YN.N.ToString();
            dr["TRX_DATE"] = IPEntities.GetSysDateTime();
            dr["TRX_USER_KEY"] = "Robot";
            dr["TRX_USER_SERIAL_KEY"] = 1;
            return dr;
        }

        public string CreateSql(SIRD_STUDY_SITUATION_STATISTICS obj, string key, string Type, int Count)
        {
            string ExecuteSql = string.Format(@"INSERT INTO SIRD_STUDY_SITUATION_STATISTICS
(
STUDY_SITUATION_KEY
,STUDY_SITUATION_SERIAL_KEY
,RPT_MST_KEY
,DATA_SOURCE
,UNIVERSITY_KEY
,ISCED_ID
,EXTERNAL_DEPARTMENT_ID
,DEPARTMENT_ID
,DEPARTMENT_NAME
,SYSTEM_ID
,STUDEY_KIND
,GENDER
,COUNT
,HAVE_DATA
,ACTIVE
,TRX_DATE
,TRX_USER_KEY
,TRX_USER_SERIAL_KEY)
VALUES
('{0}','{1}','{2}','{3}','{4}','{5}','{6}','{7}','{8}','{9}','{10}','{11}','{12}','{13}','{14}','{15}','{16}','{17}')",
key
, 1
, obj.RPT_MST_KEY
, obj.DATA_SOURCE
, obj.UNIVERSITY_KEY
, obj.ISCED_ID
, obj.EXTERNAL_DEPARTMENT_ID
, obj.DEPARTMENT_ID
, obj.DEPARTMENT_NAME
, obj.SYSTEM_ID
, Type
, obj.GENDER
, Count
, 'Y'
, Public.YN.N.ToString(), DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss"), "Robot", 1);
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
            List<SIRD_STUDY_SITUATION_STATISTICS> requirementList = new List<SIRD_STUDY_SITUATION_STATISTICS>();
            while (rows.MoveNext())
            {
                //DataRow dr = dt.NewRow();
                IRow row = (IRow)rows.Current;
                if (row.RowNum.Equals(0))
                    continue;
                if (row.Cells.All(d => d.CellType == CellType.Blank)) break;

                #region Cell填值

                SIRD_STUDY_SITUATION_STATISTICS objRequirement = new SIRD_STUDY_SITUATION_STATISTICS();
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
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("舊制統計處代碼"))
                        objRequirement.DEPARTMENT_ID = cellValue;
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("資料庫學系識別碼"))
                        objRequirement.EXTERNAL_DEPARTMENT_ID = cellValue;
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("新制統計處代碼"))
                        objRequirement.ISCED_ID = cellValue;
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("學系名稱"))
                        objRequirement.DEPARTMENT_NAME = cellValue;
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("學制代碼"))
                        objRequirement.SYSTEM_ID = Public.GetSchoolSystembyID(cellValue); ;
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("學制名稱"))
                        objRequirement.SYSTEM_ID = Public.GetSchoolSystembyName(cellValue);
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim() == "性別")
                    {
                        switch (cellValue.ToString())
                        {
                            case "男":
                                objRequirement.GENDER = "Male";
                                break;

                            case "女":
                                objRequirement.GENDER = "Female";
                                break;

                            default:
                                objRequirement.GENDER = cellValue.ToString();
                                break;
                        }
                    }
                    //校際選課人次 輔系人次    雙主修人次   學分學程人次
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("校際選課人次"))
                        objRequirement.INTERSCHOLASTIC_COUNT = int.Parse(cellValue);
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("輔系人次"))
                        objRequirement.MINOR_COUNT = int.Parse(cellValue);
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("雙主修人次"))
                        objRequirement.DOUBLE_MAJOR_COUNT = int.Parse(cellValue);
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("學分學程人次"))
                        objRequirement.COURES_COUNT = int.Parse(cellValue);
                }

                #endregion Cell填值

                requirementList.Add(objRequirement);
            }
            Execute(requirementList);
            return true;
        }

        public DataTable Data()
        {
            DataTable obj = new DataTable();
            DataColumn dc = obj.Columns.Add("RPT_SEQ", typeof(int));
            dc.AutoIncrement = true;
            obj.Columns.Add("STUDY_SITUATION_KEY");
            obj.Columns.Add("STUDY_SITUATION_SERIAL_KEY", typeof(int));
            obj.Columns.Add("RPT_MST_KEY");
            obj.Columns.Add("DATA_SOURCE");
            obj.Columns.Add("UNIVERSITY_KEY");
            obj.Columns.Add("ISCED_ID");
            obj.Columns.Add("EXTERNAL_DEPARTMENT_ID");
            obj.Columns.Add("DEPARTMENT_ID");
            obj.Columns.Add("DEPARTMENT_NAME");
            obj.Columns.Add("SYSTEM_ID");
            obj.Columns.Add("STUDEY_KIND");
            obj.Columns.Add("GENDER");
            obj.Columns.Add("COUNT", typeof(int));
            obj.Columns.Add("HAVE_DATA");
            obj.Columns.Add("ACTIVE");
            obj.Columns.Add("TRX_DATE");
            obj.Columns.Add("TRX_USER_KEY");
            obj.Columns.Add("TRX_USER_SERIAL_KEY", typeof(int));
            return obj;
        }
    }
}