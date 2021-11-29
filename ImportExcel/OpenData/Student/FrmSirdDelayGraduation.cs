using ImportExcel.Interface;
using ImportExcel.OpenDataInputModel;
using ImportExcel.OpenDataInputModel.Student.DelayGraduation.AggregateModel;
using ImportExcel.OpenDataInputModel.Student.DelayGraduation.Command;
using ImportExcel.OpenDataInputModel.Student.DelayGraduation.Entity;
using ImportExcel.Queries;
using IP_Web.DataAccess.IP;
using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace ImportExcel.OpenData
{
    public partial class FrmSirdDelayGraduation : BaseForm, InputDataAction<SIRD_DELAY_GRADUATION_STATISTICS>
    {
        public string strYear = string.Empty;
        public string strSemester = string.Empty;
        public string strStatus = string.Empty;
        public string UniName = string.Empty;
        public string TempUniName = string.Empty;
        private string FileName = string.Empty;
        public string DataSource = string.Empty;
        public string Regular = string.Empty;
        public Dictionary<string, string> DynamicArgList;
        private XSSFWorkbook workbook;
        private ISheet ISheet;

        public FrmSirdDelayGraduation()
        {
            InitializeComponent();
        }

        public FrmSirdDelayGraduation(string strGet)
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
                FileName = openFileDialog.FileName;
                Initial();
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
            var report = DelayGraduationReport.CreateNew(
                new UniversityQuerySerivce()
                , new EduSystemQuerySerivce()
                , new PeriodQuerySerivce()
                ,Agent_Conn.ActiveucClient
                , DataSource
                , ""
                , IPEntities.GetSysDateTime());

            while (rows.MoveNext())
            {
                //DataRow dr = dt.NewRow();
                IRow row = (IRow)rows.Current;
                if (row.RowNum.Equals(0))
                    continue;
                if (row.Cells.All(d => d.CellType == CellType.Blank)) break;

                #region Cell填值
                CreateDelayGraduationCommand create = new CreateDelayGraduationCommand();
                foreach (ICell cell in row.Cells)
                {
                    if (cell.CellType.Equals(CellType.Blank) && cell.ColumnIndex > row.Cells.Count)
                        break;
                    string cellValue = dataFormatter.FormatCellValue(cell).Trim();
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("學年度"))
                        create.Year = cellValue;
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("學期"))
                        create.Semester = cellValue;
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("學校代碼"))
                        create.UniversityId = cellValue;
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("學院名稱"))
                        create.College = cellValue;
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("新制統計處代碼"))
                        create.DepartmentId = cellValue;
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("學系名稱"))
                        create.DepartmentName = cellValue;
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("學制代碼"))
                        create.EduSystemId = cellValue;
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("學制名稱"))
                        create.EduSystemName = cellValue;
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("性別"))
                        create.Gender = cellValue.ToString().Trim();
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("身份類別"))
                        create.Identity = cellValue;
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("延長修業學期數"))
                        create.DelayPeriod = cellValue;
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("因畢業學分未修滿因素"))
                        create.NotEnough = cellValue;
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("因未通過畢業門檻(條件)因素"))
                        create.DoNotPass = cellValue;
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("因修讀雙主修因素"))
                        create.DoubleMajor = cellValue;
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("因修讀輔系因素"))
                        create.Minor = cellValue;
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("因修讀跨校學位因素"))
                        create.CrossSchool = cellValue;
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("因出國學習因素"))
                        create.StudyAbroad = cellValue;
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("其他因素"))
                        create.Other = cellValue;
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("因修讀教育學程(學分學程)因素"))
                        create.TeacherEducationProgram = cellValue;
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("因病因素"))
                        create.Sick = cellValue;
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("因個人因素"))
                        create.Personal = cellValue;
                }
                #endregion Cell填值

                report.AddDataRow(create);
            }
            var keys = IPEntities.GetsysKey("SEQ_RPT", report.Rows.Count() * DelayFactor.Capacity);
            report.BatchInsert(keys);
            return true;
        }

        public void Execute(IEnumerable<SIRD_DELAY_GRADUATION_STATISTICS> dataList)
        {
            //string Mstkey = Public.GetRptMstKey(dataList.FirstOrDefault().YEAR, dataList.FirstOrDefault().SEMESTER);
            //dataList.ToList().ForEach(x => x.RPT_MST_KEY = Mstkey);
            //dataList.ToList().ForEach(x => x.DATA_SOURCE = DataSource);
            //int dataRowCount = dataList.FirstOrDefault().FactorList.Count();
            //List<string> lstsql = new List<string>();
            //string[] key = IPEntities.GetsysKey("SEQ_RPT", dataList.Count() * dataRowCount);
            //int i = 0;
            //DataTable insertDataTable = Data();
            //insertDataTable.TableName = "SIRD_DELAY_GRADUATION_STATISTICS";
            //foreach (var data in dataList)
            //{
            //    foreach (var item in data.FactorList)
            //    {
            //        DataRow dr = insertDataTable.NewRow();
            //        dr["DELAY_GRADUATION_KEY"] = key[i].Replace('[', ' ').Replace(']', ' ').Trim();
            //        dr["DELAY_GRADUATION_SERIAL_KEY"] = 1;
            //        dr["RPT_MST_KEY"] = data.RPT_MST_KEY;
            //        dr["DATA_SOURCE"] = data.DATA_SOURCE;
            //        dr["UNIVERSITY_KEY"] = data.UNIVERSITY_KEY;
            //        dr["COLLAGE_NAME"] = data.COLLAGE_NAME;
            //        dr["DEPARTMENT_ID"] = data.DEPARTMENT_ID;
            //        dr["ISCED_ID"] = data.ISCED_ID;
            //        dr["DEPARTMENT_NAME"] = data.DEPARTMENT_NAME;
            //        dr["SYSTEM_ID"] = data.SYSTEM_ID;
            //        dr["GENDER"] = data.GENDER;
            //        dr["STATUS"] = data.STATUS;
            //        dr["DELAY_TIME"] = data.DELAY_TIME;
            //        dr["FACTOR"] = item.FACTOR;
            //        dr["COUNT"] = item.COUNT;
            //        dr["HAVE_DATA"] = Public.YN.Y.ToString();
            //        dr["ACTIVE"] = Public.YN.N.ToString();
            //        dr["TRX_DATE"] = IPEntities.GetSysDateTime();
            //        dr["TRX_USER_KEY"] = "Robot";
            //        dr["TRX_USER_SERIAL_KEY"] = 1;
            //        insertDataTable.Rows.Add(dr);
            //        i++;
            //    }
            //}
            //string Error = string.Empty;
            //Agent_Conn.ActiveucClient.ExecuteSqlBulkInsert(insertDataTable);
        }

        
    }
}