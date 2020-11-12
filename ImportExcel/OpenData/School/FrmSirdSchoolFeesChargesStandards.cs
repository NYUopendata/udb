using ImportExcel.Interface;
using ImportExcel.OpenDataInputModel.School;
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

namespace ImportExcel.OpenData.School
{
    public partial class FrmSirdSchoolFeesChargesStandards : BaseForm, InputDataAction<SirdSchoolFeesChargesStandards>
    {
        public string DataSource = string.Empty;
        public string FileName = string.Empty;
        public string Regular = string.Empty;
        public Dictionary<string, string> DynamicArgList;
        private XSSFWorkbook workbook;
        private ISheet ISheet;

        public FrmSirdSchoolFeesChargesStandards()
        {
            InitializeComponent();
        }

        public FrmSirdSchoolFeesChargesStandards(string strGet)
        {
            InitializeComponent();
            this.strAuto = strGet;
        }

        public bool Check()
        {
            throw new NotImplementedException();
        }

        public bool Initial()
        {
            if (FileName.Contains("高教"))
                DataSource = "HEDB";
            if (FileName.Contains("技專"))
                DataSource = "TVEDB";
            if (FileName.Contains("統計處"))
                DataSource = "STAT";
            if (FileName.Contains("專任"))
                Regular = Public.RegularTeacher.Full.ToString();
            if (FileName.Contains("兼任"))
                Regular = Public.RegularTeacher.Part.ToString();
            return true;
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
            List<SirdSchoolFeesChargesStandards> requirementList = new List<SirdSchoolFeesChargesStandards>();
            while (rows.MoveNext())
            {
                //DataRow dr = dt.NewRow();
                IRow row = (IRow)rows.Current;
                if (row.RowNum.Equals(0))
                    continue;
                if (row.Cells.All(d => d.CellType == CellType.Blank)) break;

                #region Cell填值

                SirdSchoolFeesChargesStandards objRequirement = new SirdSchoolFeesChargesStandards();
                string PromoionType = string.Empty;
                foreach (ICell cell in row.Cells)
                {
                    if (cell.CellType.Equals(CellType.Blank) && cell.ColumnIndex > row.Cells.Count)
                        break;
                    string cellValue = dataFormatter.FormatCellValue(cell).Trim();
                    string HeaderValue = iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim();

                    if (HeaderValue == "學年度")
                    {
                        objRequirement.Year = cellValue.ToString();
                    }
                    if (HeaderValue.Trim() == "學校代碼")
                    {
                        objRequirement.UniversityId = cellValue.ToString().PadLeft(4, '0');
                        objRequirement.UniversityKey = Public.GetUniversityKey(objRequirement.UniversityId.ToString());
                    }
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("學系代碼"))
                        objRequirement.IscedId = cellValue;
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("學系名稱"))
                        objRequirement.DepartmentName = cellValue;
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("學制代碼"))
                        objRequirement.SystemId = Public.GetSchoolSystembyID(cellValue); ;
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("學制名稱"))
                        objRequirement.SystemId = Public.GetSchoolSystembyName(cellValue);
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("學費收費基準"))
                        objRequirement.SchoolFee = cellValue;
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("雜費收費基準"))
                        objRequirement.MiscellaneousFees = cellValue;
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("備註"))
                        objRequirement.Remark = cellValue;
                }

                #endregion Cell填值

                if(objRequirement.SchoolFee =="NULL" || objRequirement.MiscellaneousFees=="NULL")
                {
                    Console.WriteLine($"學校代碼：{ objRequirement.UniversityId},學系代碼：{objRequirement.IscedId},學系名稱：{objRequirement.DepartmentName},學制代碼：{objRequirement.SystemId},學費收費基準：{objRequirement.SchoolFee},雜費收費基準：{objRequirement.MiscellaneousFees},備註：{objRequirement.Remark},錯誤原因：收費基準不可為NULL");
                }

                if (requirementList.Any(x => x.Year.Equals(objRequirement.Year) &&
                 x.UniversityKey.Equals(objRequirement.UniversityKey) && x.IscedId.Equals(objRequirement.IscedId) &&
                 x.DepartmentName.Equals(objRequirement.DepartmentName) && x.SystemId.Equals(objRequirement.SystemId)))
                    Console.WriteLine($"學校代碼：{ objRequirement.UniversityId}；學系代碼：{objRequirement.IscedId}；學系名稱：{objRequirement.DepartmentName}；學制代碼：{objRequirement.SystemId}；學費收費基準：{objRequirement.SchoolFee}；雜費收費基準：{objRequirement.MiscellaneousFees}；備註：{objRequirement.Remark}");
                else
                    requirementList.Add(objRequirement);
            }
            Execute(requirementList);
            return true;
        }

        public void Execute(IEnumerable<SirdSchoolFeesChargesStandards> dataList)
        {
            dataList.ToList().ForEach(x => x.DataSource = DataSource);
            List<string> lstsql = new List<string>();
            string[] key = IPEntities.GetsysKey("SEQ_RPT", dataList.Count());
            int i = 0;
            DataTable insertDataTable = Data();
            insertDataTable.TableName = "SIRD_SCHOOL_FEES_CHARGES_STANDARDS_STATISTICS";
            foreach (var data in dataList)
            {
                DataRow dr = insertDataTable.NewRow();
                dr["CHARGES_STANDARDS_KEY"] = key[i];
                dr["CHARGES_STANDARDS_SERIAL_KEY"] = 1;
                dr["YEAR"] = data.Year;
                dr["DATA_SOURCE"] = data.DataSource;
                dr["UNIVERSITY_KEY"] = data.UniversityKey;
                dr["ISCED_ID"] = data.IscedId;
                dr["DEPARTMENT_NAME"] = data.DepartmentName;
                dr["SYSTEM_ID"] = data.SystemId;
                dr["SCHOOL_FEES"] = data.SchoolFee;
                dr["MISCELLANEOUS_FEES"] = data.MiscellaneousFees;
                dr["REMARK"] = data.Remark;
                dr["HAVE_DATA"] = Public.YN.Y.ToString();
                dr["ACTIVE"] = Public.YN.N.ToString();
                dr["TRX_DATE"] = IPEntities.GetSysDateTime();
                dr["TRX_USER_KEY"] = "Robot";
                dr["TRX_USER_SERIAL_KEY"] = 1;
                insertDataTable.Rows.Add(dr);
                i++;
            }
            Agent_Conn.ActiveucClient.ExecuteSqlBulkInsert(insertDataTable);
        }

        public DataTable Data()
        {
            DataTable obj = new DataTable();
            DataColumn dc = obj.Columns.Add("RPT_SEQ", typeof(int));
            dc.AutoIncrement = true;
            obj.Columns.Add("CHARGES_STANDARDS_KEY");
            obj.Columns.Add("CHARGES_STANDARDS_SERIAL_KEY", typeof(int));
            obj.Columns.Add("YEAR", typeof(int));
            obj.Columns.Add("DATA_SOURCE");
            obj.Columns.Add("UNIVERSITY_KEY");
            obj.Columns.Add("ISCED_ID");
            obj.Columns.Add("DEPARTMENT_NAME");
            obj.Columns.Add("SYSTEM_ID");
            obj.Columns.Add("SCHOOL_FEES");
            obj.Columns.Add("MISCELLANEOUS_FEES");
            obj.Columns.Add("REMARK");
            obj.Columns.Add("HAVE_DATA");
            obj.Columns.Add("ACTIVE");
            obj.Columns.Add("TRX_DATE");
            obj.Columns.Add("TRX_USER_KEY");
            obj.Columns.Add("TRX_USER_SERIAL_KEY", typeof(int));
            return obj;
        }
    }
}