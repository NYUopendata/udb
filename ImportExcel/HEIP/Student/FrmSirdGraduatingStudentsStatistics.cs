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

namespace ImportExcel.HEIP.Student
{
    public partial class FrmSirdGraduatingStudentsStatistics : BaseForm, ImportAction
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
        public FrmSirdGraduatingStudentsStatistics()
        {
            InitializeComponent();
        }


        public FrmSirdGraduatingStudentsStatistics(string strGet)
        {
            InitializeComponent();
            this.strAuto = strGet;
        }

        public DataTable Data()
        {
            DataTable obj = new DataTable();
            obj.Columns.Add("YEAR");
            obj.Columns.Add("SEMESTER");
            obj.Columns.Add("UNIVERSITY_KEY");
            obj.Columns.Add("UNIVERSITY_ID");
            obj.Columns.Add("UNIVERSITY_NAME");
            obj.Columns.Add("DEPARTMENT_KEY");
            obj.Columns.Add("DEPARTMENT_ID");
            obj.Columns.Add("DEPARTMENT_NAME");
            obj.Columns.Add("GROUP_ID");
            obj.Columns.Add("GROUP_NAME");
            obj.Columns.Add("DEP_DET_ID");
            obj.Columns.Add("STATUS");
            obj.Columns.Add("GENDER");
            obj.Columns.Add("FACTOR");
            obj.Columns.Add("COUNT", typeof(int));
            return obj;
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

        public void SqlExecute(DataTable data)
        {
            throw new NotImplementedException();
        }

        public void SqlobjExecute(List<GraduatingStudentsStatistic> requirementList)
        {
            List<string> lstsql = new List<string>();
            string Mstkey = Public.GetRptMstKey(requirementList.FirstOrDefault().YEAR, requirementList.FirstOrDefault().SEMESTER);
            requirementList.ForEach(x => x.RPT_MST_KEY = Mstkey);
            string[] key = IPEntities.GetsysKey("SEQ_RPT", requirementList.Count() * requirementList.First().StudentList.Count);
            int i = 0;
            foreach(GraduatingStudentsStatistic obj in requirementList)
            {
                //List< StudentStatus> sum = (from x in obj.StudentList
                //          group x by new { x.STATUS, x.GENDER } into g
                //          select new StudentStatus {STATUS=g.Key.STATUS,GENDER=g.Key.GENDER,COUNT=g.Sum(x=>x.COUNT) }).ToList();
                foreach (StudentStatus detial in obj.StudentList)
                {
                    lstsql.Add(CreateSql(obj, key[i].Trim(),detial));
                }
            }
            string Error = string.Empty;
            Agent_Conn.ActiveucClient.SQLExec(lstsql.ToArray(), out Error);
        }
        public string CreateSql(GraduatingStudentsStatistic obj, string key, StudentStatus detials)
        {
            string Sql = string.Format(@"INSERT INTO SIRD_GRADUATING_STUDENTS_STATISTICS
(RPT_KEY
,RPT_SERIAL_KEY
,RPT_MST_KEY
,UNIVERSITY_KEY
,BASE_DEPARTMENT_ID
,DEPARTMENT_ID
,DEPARTMENT_NAME
,SYSTEM_ID
,STATUS
,GENDER
,COUNT
,HAVE_DATA
,ACTIVE
,TRX_DATE
,TRX_USER_KEY
,TRX_USER_SERIAL_KEY)
VALUES
('{0}','{1}','{2}','{3}','{4}','{5}','{6}','{7}','{8}','{9}','{10}','{11}','{12}','{13}','{14}','{15}')",
key
, 1
, obj.RPT_MST_KEY
, obj.UNIVERSITY_KEY
, obj.BASE_DEPARTMENT_ID == string.Empty ? "N" : obj.BASE_DEPARTMENT_ID
, obj.DEPARTMENT_ID == string.Empty ? "N" : obj.DEPARTMENT_ID
, obj.DEPARTMENT_NAME
, obj.SYSTEM_ID
, detials.STATUS
, detials.GENDER
, detials.COUNT
, "Y"
, 'N', DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss"), "Robot", 1);
            return Sql;
        }
        public bool StudentImport(ISheet Sheet, ref DataTable dt)
        {
            DataFormatter dataFormatter = new DataFormatter(CultureInfo.CurrentCulture);
            IRow iheaderRow = ISheet.GetRow(0);
            IEnumerator rows = ISheet.GetRowEnumerator();
            List<GraduatingStudentsStatistic> requirementList = new List<GraduatingStudentsStatistic>();

            while (rows.MoveNext())
            {
                DataRow dr = dt.NewRow();
                IRow row = (IRow)rows.Current;
                if (row.RowNum.Equals(0))
                    continue;
                if (row.Cells.All(d => d.CellType == CellType.Blank)) break;
                #region Cell填值
                GraduatingStudentsStatistic objRequirement = new GraduatingStudentsStatistic();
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
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim() == "資料庫學系識別碼")
                    {
                        objRequirement.BASE_DEPARTMENT_ID = cellValue.ToString();
                    }
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim() == "學系代碼")
                    {
                        objRequirement.DEPARTMENT_ID = cellValue.ToString();
                    }
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim() == "學系名稱")
                    {
                        objRequirement.DEPARTMENT_NAME = cellValue.ToString();
                    }
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim() == "學制代碼")
                        objRequirement.SYSTEM_ID = Public.GetSchoolSystembyID(cellValue.ToString().Trim());
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim() == "學制名稱")
                        objRequirement.SYSTEM_ID = Public.GetSchoolSystembyName(cellValue.ToString().Trim());

                    //畢業原住民學生男	畢業原住民學生女	畢業僑生(含港澳生)男	畢業僑生(含港澳生)女	畢業大陸地區學生男	畢業大陸地區學生女	畢業外國學生男	畢業外國學生女 畢業生總人數男 畢業生總人數女
                    //畢業生總數：Total
                    //原住民：Native
                    //僑生：Overseas
                    //外國：Foreign
                    //陸生：China
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim() == "畢業生總人數男")
                        objRequirement.StudentList.Add(new StudentStatus { STATUS = "Total", GENDER = "Male", COUNT = int.Parse(cellValue.ToString().Trim()) });
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim() == "畢業生總人數女")
                        objRequirement.StudentList.Add(new StudentStatus { STATUS = "Total", GENDER = "Fmale", COUNT = int.Parse(cellValue.ToString().Trim()) });
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim() == "畢業原住民學生男")
                        objRequirement.StudentList.Add(new StudentStatus { STATUS="Native", GENDER="Male", COUNT=int.Parse(cellValue.ToString().Trim())});
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim() == "畢業原住民學生女")
                        objRequirement.StudentList.Add(new StudentStatus { STATUS = "Native", GENDER = "Fmale", COUNT = int.Parse(cellValue.ToString().Trim()) });
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim() == "畢業僑生(含港澳生)男")
                        objRequirement.StudentList.Add(new StudentStatus { STATUS = "Overseas", GENDER = "Male", COUNT = int.Parse(cellValue.ToString().Trim()) });
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim() == "畢業僑生(含港澳生)女")
                        objRequirement.StudentList.Add(new StudentStatus { STATUS = "Overseas", GENDER = "Fmale", COUNT = int.Parse(cellValue.ToString().Trim()) });
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim() == "畢業大陸地區學生男")
                        objRequirement.StudentList.Add(new StudentStatus { STATUS = "China", GENDER = "Male", COUNT = int.Parse(cellValue.ToString().Trim()) });
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim() == "畢業大陸地區學生女")
                        objRequirement.StudentList.Add(new StudentStatus { STATUS = "China", GENDER = "Fmale", COUNT = int.Parse(cellValue.ToString().Trim()) });
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim() == "畢業外國學生男")
                        objRequirement.StudentList.Add(new StudentStatus { STATUS = "Foreign", GENDER = "Male", COUNT = int.Parse(cellValue.ToString().Trim()) });
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim() == "畢業外國學生女")
                        objRequirement.StudentList.Add(new StudentStatus { STATUS = "Foreign", GENDER = "Fmale", COUNT = int.Parse(cellValue.ToString().Trim()) });
                }
                requirementList.Add(objRequirement);
                #endregion
            }
            SqlobjExecute(requirementList);
            return true;
        }
    }
}
