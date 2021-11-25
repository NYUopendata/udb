using ImportExcel.Interface;
using ImportExcel.OpenDataInputModel.Teacher.SirdFullTimeTeacherArrears;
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

namespace ImportExcel.OpenData.Teacher
{
    public partial class FrmFullTimeTeacherArrears :  BaseForm, InputDataAction<FullTimeTeacherArrears>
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
        public FrmFullTimeTeacherArrears()
        {
            InitializeComponent();
        }

        public FrmFullTimeTeacherArrears(string strGet)
        {
            InitializeComponent();
            this.strAuto = strGet;
        }

        public bool Check()
        {
            throw new NotImplementedException();
        }

        public DataTable Data()
        {
            DataTable obj = new DataTable();
            DataColumn dc = obj.Columns.Add("RptSeq", typeof(int));
            dc.AutoIncrement = true;
            obj.Columns.Add("FullTeacherArrearsKey");
            obj.Columns.Add("FullTeacherArrearsSerialKey", typeof(int));
            obj.Columns.Add("PeriodKey");
            obj.Columns.Add("DataSource");
            obj.Columns.Add("UniversityKey");
            obj.Columns.Add("DepartmentId");
            obj.Columns.Add("DepartmentName");
            obj.Columns.Add("Name");
            obj.Columns.Add("HasBackPay");
            obj.Columns.Add("Date");
            obj.Columns.Add("Reason");
            obj.Columns.Add("HAVE_DATA");
            obj.Columns.Add("ACTIVE");
            obj.Columns.Add("TRX_DATE");
            obj.Columns.Add("TRX_USER_KEY");
            obj.Columns.Add("TRX_USER_SERIAL_KEY", typeof(int));
            return obj;
        }

        public void Execute(IEnumerable<FullTimeTeacherArrears> dataList)
        {
            var periods = dataList.Select(x => new { Year = x.Year, Semester = x.Semester }).Distinct().ToList();
            foreach (var period in periods)
            {
                string Mstkey = Public.GetRptMstKey(period.Year.ToString(), period.Semester);
                dataList.Where(x => x.Year.Equals(period.Year) && x.Semester.Equals(period.Semester)).ToList().ForEach(x => x.PeriodKey = Mstkey);
            }
            dataList.ToList().ForEach(x => x.DataSource = DataSource);
            string[] key = IPEntities.GetsysKey("SEQ_RPT", dataList.Count());
            DataTable insertDataTable = Data();
            insertDataTable.TableName = "SIRD_FULL_TEACHER_ARREARS";
            int i = 0;
            foreach (var data in dataList)
            {
                DataRow dr = insertDataTable.NewRow();
                dr["FullTeacherArrearsKey"] = key[i].Replace('[', ' ').Replace(']', ' ').Trim();
                dr["FullTeacherArrearsSerialKey"] = 1;
                dr["PeriodKey"] = data.PeriodKey;
                dr["DataSource"] = data.DataSource;
                dr["UniversityKey"] = data.UniversityKey;
                dr["DepartmentId"] = data.DepartmentId;
                dr["DepartmentName"] = data.DepartmentName;
                dr["Name"] = data.Name;
                dr["HasBackPay"] = data.HasBackPay;
                dr["Date"] =string.IsNullOrEmpty( data.Date)==true?"-": data.Date;
                dr["Reason"] = string.IsNullOrEmpty(data.Reason) == true ? "-" : data.Reason ;
                dr["HAVE_DATA"] = Public.YN.Y.ToString();
                dr["ACTIVE"] = Public.YN.N.ToString();
                dr["TRX_DATE"] = IPEntities.GetSysDateTime();
                dr["TRX_USER_KEY"] = "Robot";
                dr["TRX_USER_SERIAL_KEY"] = 1;
                insertDataTable.Rows.Add(dr);
                i++;
            }
            string Error = string.Empty;
            Agent_Conn.ActiveucClient.ExecuteSqlBulkInsert(insertDataTable);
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
            List<FullTimeTeacherArrears> requirementList = new List<FullTimeTeacherArrears>();
            while (rows.MoveNext())
            {
                IRow row = (IRow)rows.Current;
                if (row.RowNum.Equals(0))
                    continue;
                if (row.Cells.All(d => d.CellType == CellType.Blank)) break;

                #region Cell填值

                FullTimeTeacherArrears objRequirement = new FullTimeTeacherArrears();
                foreach (ICell cell in row.Cells)
                {
                    if (cell.CellType.Equals(CellType.Blank) && cell.ColumnIndex > row.Cells.Count)
                        break;
                    string cellValue = dataFormatter.FormatCellValue(cell).Trim();
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("學年度"))
                        objRequirement.Year = cellValue;
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("學期"))
                    {
                        switch (cellValue)
                        {
                            case "上":
                                objRequirement.Semester = "1";
                                break;

                            case "下":
                                objRequirement.Semester = "2";
                                break;

                            default:
                                objRequirement.Semester = cellValue;
                                break;
                        }
                    }
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("學校代碼"))
                    {
                        objRequirement.UniversityId = cellValue;
                        objRequirement.UniversityKey = Public.GetUniversityKey(objRequirement.UniversityId);
                    }
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("學校名稱"))
                        objRequirement.UniversityName = cellValue;
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("單位代碼"))
                    {
                        objRequirement.DepartmentId = cellValue.Trim();
                    }
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("單位名稱"))
                    {
                        objRequirement.DepartmentName = cellValue.Trim();
                    }

                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("教師姓名"))
                    {
                        objRequirement.Name = cellValue.Trim();
                    }
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("是否有積欠專任教師薪資情形"))
                    {
                        switch (cellValue.Trim())
                        {
                            case "是":
                                objRequirement.HasBackPay = Public.YN.Y.ToString();
                                break;

                            case "否":
                                objRequirement.HasBackPay = Public.YN.N.ToString();
                                break;

                            default:
                                objRequirement.HasBackPay = cellValue.Trim();
                                break;
                        }
                    }
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("積欠年度月份"))
                    {
                        objRequirement.Date = cellValue.ToString();
                    }
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("積欠原因"))
                    {
                        objRequirement.Reason = cellValue.ToString();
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
