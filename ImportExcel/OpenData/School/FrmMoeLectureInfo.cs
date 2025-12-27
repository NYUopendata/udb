using ImportExcel.Interface;
using ImportExcel.OpenDataInputModel.School;
using ImportExcel.Queries;
using ImportExcel.Specifications;
using IP_Web.DataAccess.IP;
using IP_Web.Service.System;
using IP_Web.Service.System.ViewModel;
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

namespace ImportExcel.OpenData.School
{
    public partial class FrmMoeLectureInfo : BaseForm, InputDataAction<MoeLectureInfo>
    {
        public string strYear = string.Empty;
        public string strSemester = string.Empty;
        public string strStatus = string.Empty;
        public string UniName = string.Empty;
        public string TempUniName = string.Empty;
        public string DataSource = string.Empty;
        public string StudentStatus = string.Empty;
        public string FileName = string.Empty;
        public string YearType = string.Empty;
        public Dictionary<string, string> DynamicArgList;
        private XSSFWorkbook workbook;
        private ISheet ISheet;
        private IUniversityQueryService _universityQueryService;
        public FrmMoeLectureInfo(IUniversityQueryService universityQueryService)
        {
            _universityQueryService = universityQueryService;
            InitializeComponent();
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
            if (FileName.Contains("會計處"))
                DataSource = "ACCOUNTING";
            if (FileName.Contains("教育部"))
                DataSource = "MOE";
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
            List<MoeLectureInfo> requirementList = new List<MoeLectureInfo>();
            UniversityMtlService UniversityMaterial = new UniversityMtlService();
            var inactiveSchoolSpec = new InactiveSchoolSpecification<MoeLectureInfo>(
                _universityQueryService,
                x => x.UniversityId);
            List<UniversityMtlViewModel> UniversityList = UniversityMaterial.GetCurrentUniversityList();
            while (rows.MoveNext())
            {
                IRow row = (IRow)rows.Current;
                if (row.RowNum.Equals(0))
                    continue;
                if (row.Cells.All(d => d.CellType == CellType.Blank)) break;

                #region Cell填值

                MoeLectureInfo objRequirement = new MoeLectureInfo();
                foreach (ICell cell in row.Cells)
                {
                    if (cell.CellType.Equals(CellType.Blank) && cell.ColumnIndex > row.Cells.Count)
                        break;
                    string cellValue = dataFormatter.FormatCellValue(cell).Trim();
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("學年度"))
                        objRequirement.Year = cellValue;
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("學期"))
                        objRequirement.Semester = cellValue;
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("學校統計處代碼"))
                    {
                        objRequirement.UniversityId = cellValue;
                        objRequirement.UniversityKey = Public.GetUniversityKey(objRequirement.UniversityId);
                    }
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("學校名稱"))
                        objRequirement.UniversityName = cellValue;
                    //學制班別 科目類別    必選修 每學期課程開課數    上課人數達100至199人 上課人數達200人以上

                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("學制班別"))
                    {
                        switch (cellValue)
                        {
                            case "二專(日間)":
                                objRequirement.SystemId = "2R";
                                break;

                            case "五專":
                                objRequirement.SystemId = "5";
                                break;

                            case "學士班(日間)":
                                objRequirement.SystemId = "4R";
                                break;

                            case "不分學制":
                                objRequirement.SystemId = "Other";
                                break;

                            default:
                                objRequirement.SystemId = cellValue;
                                break;
                        }
                    }
                    //專業科目：Professional
                    //共同科目：Common
                    //通識科目：GeneralEducation
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("科目類別"))
                    {
                        switch (cellValue)
                        {
                            case "專業科目":
                                objRequirement.SubjectType = "Professional";
                                break;

                            case "共同科目":
                                objRequirement.SubjectType = "Common";
                                break;

                            case "通識科目":
                                objRequirement.SubjectType = "GeneralEducation";
                                break;

                            default:
                                objRequirement.SubjectType = cellValue;
                                break;
                        }
                    }
                    //必修：Required
                    //必選修：Optional
                    //選修：Elective

                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("必選修"))
                    {
                        switch (cellValue)
                        {
                            case "必修":
                                objRequirement.CourseType = "Required";
                                break;

                            case "必選修":
                                objRequirement.CourseType = "Optional";
                                break;

                            case "選修":
                                objRequirement.CourseType = "Elective";
                                break;

                            default:
                                objRequirement.CourseType = cellValue;
                                break;
                        }
                    }
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("每學期課程開課數"))
                        objRequirement.EachSemesterCount = int.Parse(cellValue);
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("上課人數達100至199人"))
                        objRequirement.Between100And199Count = int.Parse(cellValue);
                    if (iheaderRow.GetCell(cell.ColumnIndex).ToString().Trim().Equals("上課人數達200人以上"))
                        objRequirement.Over200Count = int.Parse(cellValue);
                }

                #endregion Cell填值

                if (UniversityList.Any(x => x.STAT_UNIVERSITY_ID.Equals(objRequirement.UniversityId)))
                {
                    if (!UniversityList.Where(x => x.STAT_UNIVERSITY_ID.Equals(objRequirement.UniversityId)).FirstOrDefault().UNIVERSITY_CHT_NAME.Equals(objRequirement.UniversityName))
                        Console.WriteLine($"資料列：{row.RowNum}；學校代碼：{objRequirement.UniversityId }；" +
                            $"學校名稱：{objRequirement.UniversityName}；學制班別：{objRequirement.SystemId}；" +
                            $"科目類別：{objRequirement.SubjectType}；必選修：{objRequirement.CourseType};錯誤原因：學校名稱錯誤");
                }
                if (requirementList.Any(x => x.UniversityKey.Equals(objRequirement.UniversityKey) && x.SystemId.Equals(objRequirement.SystemId) && x.SubjectType.Equals(objRequirement.SubjectType) && x.CourseType.Equals(objRequirement.CourseType)))
                {
                    Console.WriteLine($"資料列：{row.RowNum}；學校代碼：{objRequirement.UniversityId }；學制班別：{objRequirement.SystemId}；科目類別：{objRequirement.SubjectType}；必選修：{objRequirement.CourseType};錯誤原因：重覆資料列");
                }
                else
                {
                    if (inactiveSchoolSpec.IsSatisfiedBy(objRequirement))
                        requirementList.Add(objRequirement);
                }
                    
            }
            Execute(requirementList);
            return true;
        }

        public void Execute(IEnumerable<MoeLectureInfo> dataList)
        {
            string Mstkey = Public.GetRptMstKey(dataList.FirstOrDefault().Year, dataList.FirstOrDefault().Semester);
            dataList.ToList().ForEach(x => x.PeriodKey = Mstkey);
            dataList.ToList().ForEach(x => x.DataSource = DataSource);
            List<string> lstsql = new List<string>();
            string[] key = IPEntities.GetsysKey("SEQ_RPT", dataList.Count());
            int i = 0;
            DataTable insertDataTable = Data();
            foreach (var data in dataList)
            {
                DataRow dr = insertDataTable.NewRow();
                dr["LECTURE_INFO_KEY"] = key[i].Trim();
                dr["LECTURE_INFO_SERIAL_KEY"] = 1;
                dr["RPT_MST_KEY"] = data.PeriodKey;
                dr["DATA_SOURCE"] = data.DataSource;
                dr["UNIVERSITY_KEY"] = data.UniversityKey;
                dr["SYSTEM_ID"] = data.SystemId;
                dr["SUBJECT_TYPE"] = data.SubjectType;
                dr["COURSE_TYPE"] = data.CourseType;
                dr["EACH_SEMESTER_COUNT"] = data.EachSemesterCount;
                dr["BETWEEN_100_AND_199_COUNT"] = data.Between100And199Count;
                dr["OVER_200_COUNT"] = data.Over200Count;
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

        public DataTable Data()
        {
            DataTable obj = new DataTable();
            obj.TableName = "MOE_LECTURE_INFO";
            DataColumn dc = obj.Columns.Add("RPT_SEQ", typeof(int));
            dc.AutoIncrement = true;
            obj.Columns.Add("LECTURE_INFO_KEY");
            obj.Columns.Add("LECTURE_INFO_SERIAL_KEY", typeof(int));
            obj.Columns.Add("RPT_MST_KEY");
            obj.Columns.Add("DATA_SOURCE");
            obj.Columns.Add("UNIVERSITY_KEY");
            obj.Columns.Add("SYSTEM_ID");
            obj.Columns.Add("SUBJECT_TYPE");
            obj.Columns.Add("COURSE_TYPE");
            obj.Columns.Add("EACH_SEMESTER_COUNT", typeof(int));
            obj.Columns.Add("BETWEEN_100_AND_199_COUNT", typeof(int));
            obj.Columns.Add("OVER_200_COUNT", typeof(int));
            obj.Columns.Add("HAVE_DATA");
            obj.Columns.Add("ACTIVE");
            obj.Columns.Add("TRX_DATE");
            obj.Columns.Add("TRX_USER_KEY");
            obj.Columns.Add("TRX_USER_SERIAL_KEY", typeof(int));
            return obj;
        }
    }
}