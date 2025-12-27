using ImportExcel.Ulist;
using ImportExcel.Ulist.Contracts;
using ImportExcel.UlistInputModel;
using ImportExcel.UlistInputModel.AppService;
using ImportExcel.UlistInputModel.Domain;
using ImportExcel.UlistInputModel.Domain.Entities;
using Infrastructure.Helper.Extension;
using IP_Web.DataAccess.IP;
using IP_Web.Service.System;
using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Net.Sockets;
using System.Text;
using System.Text.RegularExpressions;
using System.Web;
using System.Windows.Forms;

namespace ImportExcel
{
    public partial class FrmRptQueryImport : BaseForm, ImportAction
    {
        public string strYear = string.Empty;
        public string strSemester = string.Empty;
        public string strStatus = string.Empty;
        public string UniName = string.Empty;
        public string TempUniName = string.Empty;
        public Dictionary<string, string> DynamicArgList;

        private XSSFWorkbook workbook;
        private ISheet ISheet;
        private readonly IUlistAppService app;

        private string DATA_SOURCE = string.Empty;
        private string IMPORT_TYPE = string.Empty;
        private SysSequenceService Seq = new SysSequenceService();
        private List<string> lstsql = new List<string>();

        public FrmRptQueryImport()
        {
            app = new UlistAppService();
            InitializeComponent();
        }

        public FrmRptQueryImport(string strGet)
        {
            InitializeComponent();
            this.strAuto = strGet;
        }

        public class ArrayEnumerator<T> : IEnumerator<T>
        {
            public ArrayEnumerator(T[] arr)
            {
                collection = arr;
                length = arr.Length;
            }

            private readonly T[] collection;
            private int index = -1;
            private readonly int length;

            public T Current
            { get { return collection[index]; } }

            object IEnumerator.Current { get { return Current; } }

            public bool MoveNext()
            {
                index++; return index < length;
            }

            public void Reset()
            {
                index = -1;
            }

            public void Dispose()
            {
                /* Nothing to dispose. */
            }
        }

        public bool ProcessSummary()
        {
            Stopwatch s = new Stopwatch();
            //開始計時
            s.Start();

            OpenFileDialog openFileDialog = new OpenFileDialog
            {
                InitialDirectory = "c:\\",
                Filter = "txt files (*.txt)|*.txt|All files (*.*)|*.*",
                FilterIndex = 2,
                RestoreDirectory = true
            };
            //InitialTable();
            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                if (!File.Exists(openFileDialog.FileName))
                {
                    return false;
                }

                FileStream fs = File.OpenRead(openFileDialog.FileName);
                if (openFileDialog.FileName.Contains("高教"))
                    DATA_SOURCE = "HEDB";
                if (openFileDialog.FileName.Contains("技專"))
                    DATA_SOURCE = "TVEDB";
                if (openFileDialog.FileName.Contains("軍校"))
                    DATA_SOURCE = "MIL";
                if (openFileDialog.FileName.Contains("第一次"))
                    IMPORT_TYPE = "FIRST";
                if (openFileDialog.FileName.Contains("第二次"))
                    IMPORT_TYPE = "SECOND";
                if (openFileDialog.FileName.Contains("第三次"))
                    IMPORT_TYPE = "THIRD";
                workbook = new XSSFWorkbook(fs);

                for (int i = 0; i < app.SHEET_NAMES.Count; i++)
                {
                    if (i >= workbook.NumberOfSheets)
                        continue;
                    ISheet = workbook.GetSheetAt(i);

                    DataTable table = new DataTable();
                    if (ISheet == null)
                        continue;
                    //TestMthod(ISheet);
                    StudentImport(ISheet, ref table);
                }
                ImportUniversity(app.UniversityList);

                workbook = null;
                ISheet = null;
            }
            //停止計時
            s.Stop();
            var e = string.Format("ImportUlist It takes {0}", s.Elapsed.ToString());
            Trace.WriteLine(e);
            s.Reset();
            return true;
        }

        public bool StudentImport(ISheet ISheet, ref DataTable dt)
        {
            int startRowCnt = 1;
            string SheetName = ISheet.SheetName;
            IRow headerRow = ISheet.GetRow(0);
            var headers = headerRow.Cells.Select(x => x.ToString()).ToArray();
            UlistAppService ulist = new UlistAppService();
            for (int i = startRowCnt; i < ISheet.LastRowNum + 1; i++)
            {
                DataRow dr = dt.NewRow();
                IRow dataRow = ISheet.GetRow(i);
                var values = dataRow.Cells.Select(x => x.ToString()).ToArray();
                if (dataRow == null)
                    break;
                switch (SheetName)
                {
                    case "學校":
                        //ulist.AddUniversity(headers, values);
                        AddUniversity(dataRow, headerRow);
                        break;

                    case "學校(2)":
                        Details(dataRow, headerRow);
                        break;

                    case "校區":
                        AddArea(dataRow, headerRow);
                        break;

                    case "學系":
                        AddDepartment(dataRow, headerRow);
                        break;

                    case "學制":
                        AddEduSystem(dataRow, headerRow);
                        break;

                    case "系聘教師":
                        AddTeacher(dataRow, headerRow, "Teacher", "Department");
                        break;

                    case "系所主管":
                        AddTeacher(dataRow, headerRow, "Manager", "Department");
                        break;

                    case "院聘教師":
                        AddTeacher(dataRow, headerRow, "Teacher", "College");
                        break;

                    case "院聘主管":
                        AddTeacher(dataRow, headerRow, "Manager", "College");
                        break;

                    case "行政主管":
                        AddTeacher(dataRow, headerRow, "Manager", "University");
                        break;

                    case "行政教師":
                        AddTeacher(dataRow, headerRow, "Teacher", "University");
                        break;

                    case "行政單位":
                        AddUnit(dataRow, headerRow);
                        break;
                }
            }
            return true;
        }

        #region 讀取excel資料

        /// <summary>
        /// 新增學校簡史
        /// </summary>
        /// <param name="datarow"></param>
        /// <param name="headerRow"></param>
        private void AddUniversity(IRow datarow, IRow headerRow)
            => app.AddUniversity(new AddUniversityCommand()
            {
                Year = GetCellValue(datarow, headerRow, "學年度"),
                ExternalId = GetCellValue(datarow, headerRow, "校庫學校唯一識別碼"),
                StatId = GetCellValue(datarow, headerRow, "學校代碼"),
                ChtName = GetCellValue(datarow, headerRow, "學校中文名稱"),
                EngName = GetCellValue(datarow, headerRow, "學校英文名稱"),
                BuildType = GetCellValue(datarow, headerRow, "國私立"),
                UniversityType = GetCellValue(datarow, headerRow, "學校類別"),
                Url = GetCellValue(datarow, headerRow, "學校網址"),
                History = GetCellValue(datarow, headerRow, "學校簡史")
            });

        /// <summary>
        /// 新增沿革
        /// </summary>
        /// <param name="datarow"></param>
        /// <param name="headerRow"></param>
        private void Details(IRow datarow, IRow headerRow)
            => app.AddHistory(
                new AddHistoryCommand()
                {
                    ExternalId = GetCellValue(datarow, headerRow, "校庫學校唯一識別碼"),
                    StatId = GetCellValue(datarow, headerRow, "學校代碼"),
                    MileStone = GetCellValue(datarow, headerRow, "學校沿革"),
                    Date = GetCellValue(datarow, headerRow, "年月"),
                    Comment = GetCellValue(datarow, headerRow, "備註")
                });

        /// <summary>
        /// 新增校區
        /// </summary>
        /// <param name="datarow"></param>
        /// <param name="headerRow"></param>
        private void AddArea(IRow datarow, IRow headerRow)
        => app.AddArea(new AddAreaCommand()
        {
            ExternalId = GetCellValue(datarow, headerRow, "校庫學校唯一識別碼"),
            AreaId = GetCellValue(datarow, headerRow, "校庫校區唯一識別碼"),
            AreaName = GetCellValue(datarow, headerRow, "校區名稱"),
            AreaType = GetCellValue(datarow, headerRow, "校區分類"),
            ThirdDistrict = GetCellValue(datarow, headerRow, "第三級行政區"),
            PostCode = GetCellValue(datarow, headerRow, "郵遞區號"),
            CountyId = DATA_SOURCE == "HEDB" ? Public.GetCountID(GetCellValue(datarow, headerRow, "縣市別名稱")) : GetCellValue(datarow, headerRow, "縣市別代碼"),
            CountyName = GetCellValue(datarow, headerRow, "縣市別名稱"),
            Address = GetCellValue(datarow, headerRow, "地址"),
            AreaPhoneNumber = GetCellValue(datarow, headerRow, "電話區碼").GetNumber().Trim().Replace("'", "''"),
            PhoneNumber = GetCellValue(datarow, headerRow, "電話號碼").TransferPhoneAddDash(),
            PhoneExtension = GetCellValue(datarow, headerRow, "分機號碼"),
            AreaFaxNumber = GetCellValue(datarow, headerRow, "傳真區碼").GetNumber().Trim().Replace("'", "''"),
            FaxNumber = GetCellValue(datarow, headerRow, "傳真號碼").TransferPhoneAddDash(),
            FaxExtension = GetCellValue(datarow, headerRow, "傳真分機"),
            LetterDeliveredTo = GetCellValue(datarow, headerRow, "公函發送地")
        });

        /// <summary>
        /// 行政單位、其他學術單位、各類中心
        /// </summary>
        /// <param name="datarow"></param>
        /// <param name="headerRow"></param>
        private void AddUnit(IRow datarow, IRow headerRow)
            => app.AddUnit(new AddUnitCommand()
            {
                ExternalId = GetCellValue(datarow, headerRow, "校庫學校唯一識別碼"),
                UnitId = GetCellValue(datarow, headerRow, "校庫單位唯一識別碼"),
                Name = GetCellValue(datarow, headerRow, "單位名稱"),
                UnitType = GetCellValue(datarow, headerRow, "單位類型"),
                AreaPhone = GetCellValue(datarow, headerRow, "電話區碼").GetNumber(),
                Phone = GetCellValue(datarow, headerRow, "電話號碼").TransferPhoneAddDash(),
                PhoneExtension = GetCellValue(datarow, headerRow, "分機號碼"),
                AreaFax = GetCellValue(datarow, headerRow, "傳真區碼").GetNumber(),
                Fax = GetCellValue(datarow, headerRow, "傳真號碼").TransferPhoneAddDash(),
                Email = GetCellValue(datarow, headerRow, "電子郵件"),
                Url = GetCellValue(datarow, headerRow, "網址"),
                IsInDependentEngage = GetCellValue(datarow, headerRow, "是否獨立聘任教師"),
                IsIndependentResearch = GetCellValue(datarow, headerRow, "是否有獨立研究成效者")
            });

        /// <summary>
        /// 學系所
        /// </summary>
        /// <param name="datarow"></param>
        /// <param name="headerRow"></param>
        private void AddDepartment(IRow datarow, IRow headerRow)
        {
            var department = new AddDepartmentCommand()
            {
                Year = GetCellValue(datarow, headerRow, "學年度"),
                ExternalId = GetCellValue(datarow, headerRow, "校庫學校唯一識別碼"),
                CollegeId = GetCellValue(datarow, headerRow, "校庫學院唯一識別碼"),
                CollegeName = GetCellValue(datarow, headerRow, "學院名稱"),
                ExternalDepartmentId = GetCellValue(datarow, headerRow, "校庫學系唯一識別碼"),
                ISCEDId = GetCellValue(datarow, headerRow, "學系代碼"),
                DepartmentName = GetCellValue(datarow, headerRow, "學系名稱"),
                Email = GetCellValue(datarow, headerRow, "電子郵件"),
                Url = GetCellValue(datarow, headerRow, "學系網址"),
                AreaPhoneNumber = GetCellValue(datarow, headerRow, "電話區碼").GetNumber(),
                PhoneNumber = GetCellValue(datarow, headerRow, "電話號碼"),
                PhoneExtension = GetCellValue(datarow, headerRow, "分機號碼"),
                AreFax = GetCellValue(datarow, headerRow, "傳真區碼").GetNumber(),
                Fax = GetCellValue(datarow, headerRow, "傳真號碼"),
                FaxExtension = GetCellValue(datarow, headerRow, "傳真分機")
            };
            var newCol = new AddCollegeCommand()
            {
                ExternalId = department.ExternalId,
                CollegeId = department.CollegeId,
                CollegeName = department.CollegeName
            };
            if (!app.AddCollege(newCol))
            {
                AddErrorCollegeRow(newCol);
                AddErrorDepartmentRow(department);
            }
            var isAdded = app.AddDepartment(department);
            if (!isAdded)
                AddErrorDepartmentRow(department);
        }

        /// <summary>
        /// 新增學制
        /// </summary>
        /// <param name="datarow"></param>
        /// <param name="headerRow"></param>
        private void AddEduSystem(IRow datarow, IRow headerRow)
        {
            var newEduSystem = new AddEduSystemCommand()
            {
                ExternalId = GetCellValue(datarow, headerRow, "校庫學校唯一識別碼"),
                UniversityName = GetCellValue(datarow, headerRow, "學校名稱"),
                CollegeId = GetCellValue(datarow, headerRow, "校庫學院唯一識別碼"),
                CollegeName = GetCellValue(datarow, headerRow, "學院名稱"),
                ExternalDepartmentId = GetCellValue(datarow, headerRow, "校庫學系唯一識別碼"),
                DepartmentName = GetCellValue(datarow, headerRow, "學系名稱"),
                EduSystemId = DATA_SOURCE == "HEDB" ? Public.GetSchoolSystembyID(GetCellValue(datarow, headerRow, "學制代碼")) : Public.GetSchoolSystembyDataBaseCode(GetCellValue(datarow, headerRow, "學制代碼")),
                EduSystemName = GetCellValue(datarow, headerRow, "學制名稱"),
                ClassName = GetCellValue(datarow, headerRow, "班別名稱"),
                RequiredCredit = GetCellValue(datarow, headerRow, "畢業學分"),
                RequiredYear = GetCellValue(datarow, headerRow, "一般修業年限"),
                MaxRequiredYear = GetCellValue(datarow, headerRow, "最高修業年限"),
                Status = GetCellValue(datarow, headerRow, "學制狀態"),
                Comment = GetCellValue(datarow, headerRow, "備註"),
                Additional = GetCellValue(datarow, headerRow, "系統補充"),
                SchoolSystemType = GetCellValue(datarow, headerRow, "單位類別")
            };
            bool isAdded = app.AddEduSystem(newEduSystem);
            if (!isAdded)
            {
                newEduSystem.Comment = "無法匯入資料列";
                AddErrorSchoolSystemRow(newEduSystem);
            }
        }

        public AddAdminManagerCommand CreateAddAdminManagerCommand(IRow datarow, IRow headerRow)
            => new AddAdminManagerCommand()
            {
                Year = GetCellValue(datarow, headerRow, "學年度"),
                ExternalId = GetCellValue(datarow, headerRow, "校庫學校唯一識別碼"),
                UnitId = GetCellValue(datarow, headerRow, "校庫單位唯一識別碼"),
                UnitName = GetCellValue(datarow, headerRow, "單位名稱"),
                TeacherId = GetCellValue(datarow, headerRow, "校庫行政主管唯一識別碼"),
                Name = GetCellValue(datarow, headerRow, "教師姓名"),
                Gender = GetCellValue(datarow, headerRow, "性別"),
                JobTitle = GetCellValue(datarow, headerRow, "職稱"),
                ContractRank = GetCellValue(datarow, headerRow, "聘書職級"),
                AreaPhone = GetCellValue(datarow, headerRow, "電話區碼").GetNumber(),
                Phone = GetCellValue(datarow, headerRow, "電話號碼").TransferPhoneAddDash(),
                PhoneExtension = GetCellValue(datarow, headerRow, "分機號碼"),
                AreaFax = GetCellValue(datarow, headerRow, "傳真區碼"),
                Fax = GetCellValue(datarow, headerRow, "傳真號碼").TransferPhoneAddDash(),
                FaxExtension = GetCellValue(datarow, headerRow, "傳真分機"),
                Email = GetCellValue(datarow, headerRow, "電子郵件信箱"),
                IsAgency = GetCellValue(datarow, headerRow, "是否代理"),
                Agent = GetCellValue(datarow, headerRow, "代理人姓名")
            };

        public AddAdminTeacherCommand CreateAddAdminTeacherCommand(IRow datarow, IRow headerRow)
            => new AddAdminTeacherCommand()
            {
                Year = GetCellValue(datarow, headerRow, "學年度"),
                ExternalId = GetCellValue(datarow, headerRow, "校庫學校唯一識別碼"),
                UniversityName = GetCellValue(datarow, headerRow, "學校名稱"),
                UnitId = GetCellValue(datarow, headerRow, "校庫單位唯一識別碼"),
                UnitName = GetCellValue(datarow, headerRow, "單位名稱"),
                TeacherId = GetCellValue(datarow, headerRow, "校庫教師唯一識別碼"),
                Name = GetCellValue(datarow, headerRow, "教師姓名"),
                Gender = GetCellValue(datarow, headerRow, "性別"),
                ContractRank = GetCellValue(datarow, headerRow, "聘書職級"),
                EmploymentType = GetCellValue(datarow, headerRow, "專兼任"),
                Secondment = GetCellValue(datarow, headerRow, "借調"),
                Status = GetCellValue(datarow, headerRow, "任職狀態"),
                HighestEducationOrganization = GetCellValue(datarow, headerRow, "最高學歷學校"),
                HighestEducationDepartment = GetCellValue(datarow, headerRow, "最高學歷學系"),
                HighestEducationLevel = GetCellValue(datarow, headerRow, "最高學歷學位"),
                Expertise = GetCellValue(datarow, headerRow, "學術專長及研究")
            };

        public AddCollegeManagerCommand CreateAddCollegeManagerCommand(IRow datarow, IRow headerRow)
            => new AddCollegeManagerCommand()
            {
                Year = GetCellValue(datarow, headerRow, "學年度"),
                ExternalId = GetCellValue(datarow, headerRow, "校庫學校唯一識別碼"),
                CollegeId = GetCellValue(datarow, headerRow, "校庫學院唯一識別碼"),
                CollegeName = GetCellValue(datarow, headerRow, "單位名稱"),
                TeacherId = GetCellValue(datarow, headerRow, "校庫學術主管唯一識別碼"),
                Name = GetCellValue(datarow, headerRow, "教師姓名"),
                Gender = GetCellValue(datarow, headerRow, "性別"),
                JobTitle = GetCellValue(datarow, headerRow, "職稱"),
                ContractRank = GetCellValue(datarow, headerRow, "聘書職級"),
                AreaPhone = GetCellValue(datarow, headerRow, "電話區碼").GetNumber(),
                Phone = GetCellValue(datarow, headerRow, "電話號碼").TransferPhoneAddDash(),
                PhoneExtension = GetCellValue(datarow, headerRow, "分機號碼"),
                AreaFax = GetCellValue(datarow, headerRow, "傳真區碼"),
                Fax = GetCellValue(datarow, headerRow, "傳真號碼").TransferPhoneAddDash(),
                FaxExtension = GetCellValue(datarow, headerRow, "傳真分機"),
                Email = GetCellValue(datarow, headerRow, "電子郵件信箱"),
                IsAgency = GetCellValue(datarow, headerRow, "是否代理"),
                Agent = GetCellValue(datarow, headerRow, "代理人姓名")
            };

        public AddCollegeTeacherCommand CreateAddCollegeTeacherCommand(IRow datarow, IRow headerRow)
            => new AddCollegeTeacherCommand()
            {
                Year = GetCellValue(datarow, headerRow, "學年度"),
                ExternalId = GetCellValue(datarow, headerRow, "校庫學校唯一識別碼"),
                UniversityName = GetCellValue(datarow, headerRow, "學校名稱"),
                CollegeId = GetCellValue(datarow, headerRow, "校庫學院唯一識別碼"),
                CollegeName = GetCellValue(datarow, headerRow, "單位名稱"),
                TeacherId = GetCellValue(datarow, headerRow, "校庫教師唯一識別碼"),
                Name = GetCellValue(datarow, headerRow, "教師姓名"),
                Gender = GetCellValue(datarow, headerRow, "性別"),
                ContractRank = GetCellValue(datarow, headerRow, "聘書職級"),
                EmploymentType = GetCellValue(datarow, headerRow, "專兼任"),
                Secondment = GetCellValue(datarow, headerRow, "借調"),
                Status = GetCellValue(datarow, headerRow, "任職狀態"),
                HighestEducationOrganization = GetCellValue(datarow, headerRow, "最高學歷學校"),
                HighestEducationDepartment = GetCellValue(datarow, headerRow, "最高學歷學系"),
                HighestEducationLevel = GetCellValue(datarow, headerRow, "最高學歷學位"),
                Expertise = GetCellValue(datarow, headerRow, "學術專長及研究")
            };

        public AddDepartmentManagerCommand CreateAddDepartmentManagerCommand(IRow datarow, IRow headerRow)
            => new AddDepartmentManagerCommand()
            {
                Year = GetCellValue(datarow, headerRow, "學年度"),
                ExternalId = GetCellValue(datarow, headerRow, "校庫學校唯一識別碼"),
                CollegeId = GetCellValue(datarow, headerRow, "校庫學院唯一識別碼"),
                CollegeName = GetCellValue(datarow, headerRow, "單位名稱"),
                ExternalDepartmentId = GetCellValue(datarow, headerRow, "校庫學系唯一識別碼"),
                DepartmentName = GetCellValue(datarow, headerRow, "學系名稱"),
                TeacherId = GetCellValue(datarow, headerRow, "校庫學術主管唯一識別碼"),
                Name = GetCellValue(datarow, headerRow, "教師姓名"),
                Gender = GetCellValue(datarow, headerRow, "性別"),
                JobTitle = GetCellValue(datarow, headerRow, "職稱"),
                ContractRank = GetCellValue(datarow, headerRow, "聘書職級"),
                AreaPhone = GetCellValue(datarow, headerRow, "電話區碼").GetNumber(),
                Phone = GetCellValue(datarow, headerRow, "電話號碼").TransferPhoneAddDash(),
                PhoneExtension = GetCellValue(datarow, headerRow, "分機號碼"),
                AreaFax = GetCellValue(datarow, headerRow, "傳真區碼"),
                Fax = GetCellValue(datarow, headerRow, "傳真號碼").TransferPhoneAddDash(),
                FaxExtension = GetCellValue(datarow, headerRow, "傳真分機"),
                Email = GetCellValue(datarow, headerRow, "電子郵件信箱"),
                IsAgency = GetCellValue(datarow, headerRow, "是否代理"),
                Agent = GetCellValue(datarow, headerRow, "代理人姓名")
            };

        public AddDepartmentTeacherCommand CreateAddDepartmentTeacherCommand(IRow datarow, IRow headerRow)
            => new AddDepartmentTeacherCommand()
            {
                Year = GetCellValue(datarow, headerRow, "學年度"),
                ExternalId = GetCellValue(datarow, headerRow, "校庫學校唯一識別碼"),
                UniversityName = GetCellValue(datarow, headerRow, "學校名稱"),
                CollegeId = GetCellValue(datarow, headerRow, "校庫學院唯一識別碼"),
                CollegeName = GetCellValue(datarow, headerRow, "單位名稱"),
                ExternalDepartmentId = GetCellValue(datarow, headerRow, "校庫學系唯一識別碼"),
                DepartmentName = GetCellValue(datarow, headerRow, "學系名稱"),
                TeacherId = GetCellValue(datarow, headerRow, "校庫教師唯一識別碼"),
                Name = GetCellValue(datarow, headerRow, "教師姓名"),
                Gender = GetCellValue(datarow, headerRow, "性別"),
                ContractRank = GetCellValue(datarow, headerRow, "聘書職級"),
                EmploymentType = GetCellValue(datarow, headerRow, "專兼任"),
                Secondment = GetCellValue(datarow, headerRow, "借調"),
                Status = GetCellValue(datarow, headerRow, "任職狀態"),
                HighestEducationOrganization = GetCellValue(datarow, headerRow, "最高學歷學校"),
                HighestEducationDepartment = GetCellValue(datarow, headerRow, "最高學歷學系"),
                HighestEducationLevel = GetCellValue(datarow, headerRow, "最高學歷學位"),
                Expertise = GetCellValue(datarow, headerRow, "學術專長及研究")
            };

        /// <summary>
        ///教師
        /// </summary>
        /// <param name="datarow"></param>
        /// <param name="headerRow"></param>
        /// <param name="teacherType"></param>
        private void AddTeacher(IRow datarow, IRow headerRow, string teacherType, string unit)
        {
            if (unit.Equals("Department"))
            {
                switch (teacherType)
                {
                    case "Teacher":
                        var errorTeacher = app.AddTeacher(
                        CreateAddDepartmentTeacherCommand(datarow, headerRow));
                        if (!errorTeacher.Success)
                            AddErrorTeacherRow(errorTeacher.Data, GetPeriod(errorTeacher.Data.Year));
                        break;

                    case "Manager":
                        var errorManager = app.AddManager(
                         CreateAddDepartmentManagerCommand(datarow, headerRow));
                        if (!errorManager.Success)
                            AddErrorTeacherRow(errorManager.Data, GetPeriod(errorManager.Data.Year));
                        break;
                }
            }
            if (unit.Equals("College"))
            {
                switch (teacherType)
                {
                    case "Teacher":
                        var errorTeacher = app.AddTeacher(
                        CreateAddCollegeTeacherCommand(datarow, headerRow));
                        if (!errorTeacher.Success)
                            AddErrorTeacherRow(errorTeacher.Data, GetPeriod(errorTeacher.Data.Year));
                        break;

                    case "Manager":
                        var errorManager = app.AddManager(
                        CreateAddCollegeManagerCommand(datarow, headerRow));
                        if (!errorManager.Success)
                            AddErrorTeacherRow(errorManager.Data, GetPeriod(errorManager.Data.Year));
                        break;
                }
            }
            if (unit.Equals("University"))
            {
                switch (teacherType)
                {
                    case "Teacher":
                        var errorTeacher = app.AddTeacher(
                        CreateAddAdminTeacherCommand(datarow, headerRow));
                        if (!errorTeacher.Success)
                            AddErrorTeacherRow(errorTeacher.Data, GetPeriod(errorTeacher.Data.Year));
                        break;

                    case "Manager":
                        var errorManager = app.AddManager(
                        CreateAddAdminManagerCommand(datarow, headerRow));
                        if (!errorManager.Success)
                            AddErrorTeacherRow(errorManager.Data, GetPeriod(errorManager.Data.Year));
                        break;
                }
            }
        }

        private string GetCellValue(IRow datarow, IRow headerRow, string HeaderColumnName)
        {
            string Value = string.Empty;
            try
            {
                if (headerRow.Cells.Any(x => x.RichStringCellValue.String.Trim().Equals(HeaderColumnName)))
                {
                    int ColumnIndex = headerRow.Cells.Where(x => x.RichStringCellValue.String.Trim().Equals(HeaderColumnName)).FirstOrDefault().ColumnIndex;
                    if (ColumnIndex < datarow.Cells.Count)
                        Value = datarow.GetCell(ColumnIndex)?.ToString().Trim().Replace("'", "''");
                }
            }
            catch (Exception ex)
            {
            }
            return Value;
        }

        #endregion 讀取excel資料

        public bool IsValid(string emailaddress)
        {
            if (string.IsNullOrEmpty(emailaddress))
                return false;
            if (emailaddress.Contains("無"))
                return true;
            try
            {
                MailAddress m = new MailAddress(emailaddress);

                return true;
            }
            catch (FormatException)
            {
                return false;
            }
        }

        public bool IsValidEmail(string Email)
        {
            bool IsValid = false;
            if (String.IsNullOrEmpty(Email))
                return false;
            string pattern = @"[a-z0-9!#$%&'*+/=?^_`{|}~-]+(?:\.[a-z0-9!#$%&'*+/=?^_`{|}~-]+)*@(?:[a-z0-9](?:[a-z0-9-]*[a-z0-9])?\.)+[a-z0-9](?:[a-z0-9-]*[a-z0-9])?";
            Regex reg = new Regex(pattern, RegexOptions.Compiled | RegexOptions.IgnoreCase);
            if (!reg.IsMatch(Email))
                return IsValid = false;
            return IsValid;
        }

        private bool WebSiteIsValid(string website)
        {
            if (!string.IsNullOrEmpty(website))
                if (website.Contains("無")) return true;
                else
                    return Uri.TryCreate(website, UriKind.Absolute, out Uri result);
            else
                return false;
        }

        private int KeyIndex = 0;

        private string GetKey(string[] KeyList)
        {
            string Key = string.Empty;
            try
            {
                Key = KeyList[KeyIndex];
            }
            catch (Exception ex)
            {
            }

            KeyIndex++;
            return Key;
        }

        public DataTable InsertUniversityDataTable { get; set; }

        public void AddUniversityRow(Organization objuniversity, string UniversityKey, string PeriodKey)
        {
            if (InsertUniversityDataTable is null)
                InsertUniversityDataTable = UlistDataTable.University();
            DataRow drnew = InsertUniversityDataTable.NewRow();
            drnew["UNIVERSITY_KEY"] = UniversityKey;
            drnew["UNIVERSITY_SERIAL_KEY"] = 1;
            drnew["RPT_MST_KEY"] = PeriodKey;
            drnew["CUSTOMIEZ_UNIVERSITY_ID"] = objuniversity.CUSTOMIEZ_UNIVERSITY_ID;
            drnew["UNIVERSITY_ID"] = objuniversity.Univerty_ID;
            switch (objuniversity.Uuniverty_Type)
            {
                case "科技大學":
                    objuniversity.Uuniverty_Type = "Tech";
                    break;

                case "技術學院":
                    objuniversity.Uuniverty_Type = "Tech";
                    break;

                case "專科學校":
                    objuniversity.Uuniverty_Type = "Tech";
                    break;

                case "一般大學":
                    objuniversity.Uuniverty_Type = "Reg";
                    break;
            }
            if (objuniversity.Univerty_ID.Contains("R"))
                objuniversity.Uuniverty_Type = "Rel";
            if (objuniversity.Univerty_Name.Contains("空中"))
                objuniversity.Uuniverty_Type = "Air";
            drnew["UNIVERSITY_TYPE"] = objuniversity.Uuniverty_Type;
            drnew["UNIVERSITY_KIND"] = objuniversity.BuildType.Id;
            string Sort = string.Empty;
            if (objuniversity.Univerty_Name.Contains("大學"))
                Sort = "Uni";
            if (objuniversity.Univerty_Name.Contains("學院"))
                Sort = "Col";
            if (objuniversity.Univerty_Name.Contains("專科"))
                Sort = "Tra";
            drnew["UNIVERSITY_SORT"] = Sort;
            drnew["IMPORT_TYPE"] = IMPORT_TYPE;
            drnew["UNIVERSITY_NAME"] = objuniversity.Univerty_Name;
            drnew["SHORT_NAME"] = string.Empty;
            drnew["ENGLISH_NAME"] = objuniversity.Eng_Univerty_Name;
            drnew["WEB_ADDRESS"] = objuniversity.WebAddress;
            drnew["COMMENT"] = objuniversity.Comment;
            drnew["ACTIVE"] = Public.YN.N.ToString();
            drnew["TRX_DATE"] = IPEntities.GetSysDateTime();
            drnew["TRX_USER_KEY"] = "Robot";
            drnew["TRX_USER_SERIAL_KEY"] = 1;
            InsertUniversityDataTable.Rows.Add(drnew);
        }

        public DataTable InsertUniversityDetailDataTable { get; set; }

        public void AddUniversityDetailRow(History objDetail, string UniversityKey, string DetailKey)
        {
            if (InsertUniversityDetailDataTable is null)
                InsertUniversityDetailDataTable = UlistDataTable.UniversityDetial();
            DataRow drnew = InsertUniversityDetailDataTable.NewRow();
            drnew["DETAIL_KEY"] = DetailKey;
            drnew["DETAIL_SERIAL_KEY"] = 1;
            drnew["UNIVERSITY_KEY"] = UniversityKey;
            drnew["MODFIY_TYPE"] = objDetail.MileStone.Id;
            drnew["DATE"] = objDetail.Date;
            drnew["COMMENT"] = objDetail.Comment;
            drnew["ACTIVE"] = Public.YN.N.ToString();
            drnew["TRX_DATE"] = IPEntities.GetSysDateTime();
            drnew["TRX_USER_KEY"] = "Robot";
            drnew["TRX_USER_SERIAL_KEY"] = 1;
            InsertUniversityDetailDataTable.Rows.Add(drnew);
        }

        public DataTable InsertUniversityAreaDataTable { get; set; }

        public void AddUniversityAreaRow(Location Area, string UniversityKey)
        {
            if (InsertUniversityAreaDataTable is null)
                InsertUniversityAreaDataTable = UlistDataTable.UniversityArea();
            DataRow drnew = InsertUniversityAreaDataTable.NewRow();
            drnew["UNIVERSITY_AREA_KEY"] = Area.Id;
            drnew["UNIVERSITY_AREA_SERIAL_KEY"] = 1;
            drnew["UNIVERSITY_KEY"] = UniversityKey;
            drnew["AREA_NAME"] = Area.Name;
            drnew["UNIVERSITY_TYPE"] = Area.Category.Id;
            drnew["ADDRESS_NUMBER"] = Area.Address.PostCode;
            drnew["ADDRESS"] = Area.Address.Detail;
            drnew["AREA_PHONE_NUMBER"] = Area.Phone.AreaNumber;
            drnew["PHONE"] = Area.Phone.Number;
            drnew["WEB_ADDRESS"] = "";
            drnew["AREA_FAX_NUMBER"] = Area.Fax.AreaNumber;
            drnew["FAX"] = Area.Fax.Number;
            drnew["EXTENSION"] = Area.Phone.Extension;
            drnew["COUNTY_ID"] = Area.Address.City;
            drnew["COL_OF_LEETER"] = Area.IsDelivered.Value;
            drnew["ACTIVE"] = Public.YN.N.ToString();
            drnew["TRX_DATE"] = IPEntities.GetSysDateTime();
            drnew["TRX_USER_KEY"] = "Robot";
            drnew["TRX_USER_SERIAL_KEY"] = 1;
            drnew["THIRD_DISTRICT"] = Area.Address.Distinct;
            InsertUniversityAreaDataTable.Rows.Add(drnew);
        }

        public DataTable InsertUniversityTeacherDataTable { get; set; }

        public void AddUniversityTeacherRow(Teacher objTeacher, string UniversityKey, string UniversityTeacherKey)
        {
            if (InsertUniversityTeacherDataTable is null)
                InsertUniversityTeacherDataTable = UlistDataTable.UniversityTeacher();
            DataRow drnew = InsertUniversityTeacherDataTable.NewRow();
            drnew["UNI_TEA_KEY"] = UniversityTeacherKey;
            drnew["UNI_TEA_SERIAL_KEY"] = 1;
            drnew["UNIVERSITY_KEY"] = UniversityKey;
            drnew["TEACHER_KEY"] = objTeacher.Id;
            drnew["REGULAR"] = objTeacher.EmploymentType == null ? "-" : objTeacher.EmploymentType.Id;
            drnew["ACTIVE"] = Public.YN.N.ToString();
            drnew["TRX_DATE"] = IPEntities.GetSysDateTime();
            drnew["TRX_USER_KEY"] = "Robot";
            drnew["TRX_USER_SERIAL_KEY"] = 1;
            InsertUniversityTeacherDataTable.Rows.Add(drnew);
        }

        public DataTable InsertUnitDataTable { get; set; }

        public void AddUnitRow(Unit objUnit, string UniversityKey)
        {
            if (InsertUnitDataTable is null)
                InsertUnitDataTable = UlistDataTable.Unit();
            DataRow drnew = InsertUnitDataTable.NewRow();
            drnew["UNIT_KEY"] = objUnit.UnitKey;
            drnew["UNIT_SERIAL_KEY"] = 1;
            drnew["UNIVERSITY_KEY"] = UniversityKey;
            drnew["CUSTOMIEZ_UNIT_ID"] = objUnit.CUSTOMIEZ_UNIT_ID;
            drnew["UNIT_NAME"] = objUnit.Name;
            drnew["UNIT_TYPE"] = objUnit.TYPE.Id;
            drnew["E_MAIL"] = objUnit.E_MAIL;
            drnew["AREA_FAX_NUMBER"] = objUnit.AREA_FAX;
            drnew["FAX"] = objUnit.FAX;
            drnew["AREA_PHONE_NUMBER"] = objUnit.AREA_PHONE;
            drnew["PHONE"] = objUnit.PHONE;
            drnew["EXTENSION"] = objUnit.EXTENSION;
            drnew["WEB_ADDRESS"] = objUnit.WEB_ADDRESS;
            drnew["INDEPENDENT_ENGAGE"] = objUnit.INDEPENDENT_ENGAGE.Value;
            drnew["INDEPENDENT_RESEARCH"] = objUnit.INDEPENDENT_RESEARCH.Value;
            drnew["ACTIVE"] = Public.YN.N.ToString();
            drnew["TRX_DATE"] = IPEntities.GetSysDateTime();
            drnew["TRX_USER_KEY"] = "Robot";
            drnew["TRX_USER_SERIAL_KEY"] = 1;
            InsertUnitDataTable.Rows.Add(drnew);
        }

        public DataTable InsertErrrorCollegeDataTable { get; set; }

        public void AddErrorCollegeRow(AddCollegeCommand objCollege)
        {
            if (InsertErrrorCollegeDataTable is null)
                InsertErrrorCollegeDataTable = UlistDataTable.ErrorCollege();
            DataRow drnew = InsertErrrorCollegeDataTable.NewRow();
            //drnew["COLLEGE_KEY"] = objCollege.CollegeKey;
            drnew["COLLEGE_SERIAL_KEY"] = 1;
            drnew["DATA_SOURCE"] = DATA_SOURCE;
            drnew["CUSTOMIEZ_UNIVERSITY_ID"] = objCollege.ExternalId;
            drnew["CUSTOMIEZ_COLLEGE_ID"] = objCollege.CollegeId;
            drnew["COLLEGE_NAME"] = objCollege.CollegeName;
            drnew["ACTIVE"] = Public.YN.N.ToString();
            drnew["TRX_DATE"] = IPEntities.GetSysDateTime();
            drnew["TRX_USER_KEY"] = "Robot";
            drnew["TRX_USER_SERIAL_KEY"] = 1;
            InsertErrrorCollegeDataTable.Rows.Add(drnew);
        }

        public DataTable InsertCollegeDataTable { get; set; }

        public void AddCollegeRow(College objCollege, string UniversityKey)
        {
            if (InsertCollegeDataTable is null)
                InsertCollegeDataTable = UlistDataTable.College();
            DataRow drnew = InsertCollegeDataTable.NewRow();
            drnew["COLLEGE_KEY"] = objCollege.CollegeKey;
            drnew["COLLEGE_SERIAL_KEY"] = 1;
            drnew["UNIVERSITY_KEY"] = UniversityKey;
            drnew["CUSTOMIEZ_COLLEGE_ID"] = objCollege.CUSTOMIEZ_COLLEGE_ID;
            drnew["COLLEGE_NAME"] = objCollege.Name;
            drnew["ACTIVE"] = Public.YN.N.ToString();
            drnew["TRX_DATE"] = IPEntities.GetSysDateTime();
            drnew["TRX_USER_KEY"] = "Robot";
            drnew["TRX_USER_SERIAL_KEY"] = 1;
            InsertCollegeDataTable.Rows.Add(drnew);
        }

        public DataTable InsertCollegeTeacherDataTable { get; set; }

        public void AddCollegeTeacherRow(College objCollege, Teacher objTeacher, string CollegeTeacherKey)
        {
            if (InsertCollegeTeacherDataTable is null)
                InsertCollegeTeacherDataTable = UlistDataTable.CollegeTeacher();
            DataRow drnew = InsertCollegeTeacherDataTable.NewRow();
            drnew["COL_TEA_KEY"] = CollegeTeacherKey;
            drnew["COL_TEA_SERIAL_KEY"] = 1;
            drnew["COLLEGE_KEY"] = objCollege.CollegeKey;
            drnew["TEACHER_KEY"] = objTeacher.Id;
            drnew["REGULAR"] = objTeacher.EmploymentType == null ? "-" : objTeacher.EmploymentType.Id;
            drnew["ACTIVE"] = Public.YN.N.ToString();
            drnew["TRX_DATE"] = IPEntities.GetSysDateTime();
            drnew["TRX_USER_KEY"] = "Robot";
            drnew["TRX_USER_SERIAL_KEY"] = 1;
            InsertCollegeTeacherDataTable.Rows.Add(drnew);
        }

        public DataTable InsertCollegeGroupDataTable { get; set; }

        public void AddCollegeGroupRow(College objCollege, Department objDepartment, string CollegeGroupKey)
        {
            if (InsertCollegeGroupDataTable is null)
                InsertCollegeGroupDataTable = UlistDataTable.CollegeGroup();
            DataRow drnew = InsertCollegeGroupDataTable.NewRow();
            drnew["COLLEGE_GROUP_KEY"] = CollegeGroupKey;
            drnew["COLLEGE_GROUP_SERIAL_KEY"] = 1;
            drnew["COLLEGE_KEY"] = objCollege.CollegeKey;
            drnew["DEPARTMENT_KEY"] = objDepartment.DepartmentKey;
            drnew["ACTIVE"] = Public.YN.N.ToString();
            drnew["TRX_DATE"] = IPEntities.GetSysDateTime();
            drnew["TRX_USER_KEY"] = "Robot";
            drnew["TRX_USER_SERIAL_KEY"] = 1;
            InsertCollegeGroupDataTable.Rows.Add(drnew);
        }

        public DataTable InsertErrorDepartmentDataTable { get; set; }

        public DataTable InsertDepartmentDataTable { get; set; }

        public void AddErrorDepartmentRow(AddDepartmentCommand objDepartment)
        {
            if (InsertErrorDepartmentDataTable is null)
                InsertErrorDepartmentDataTable = UlistDataTable.ErrorDepartment();
            DataRow drnew = InsertErrorDepartmentDataTable.NewRow();
            drnew["DEPARTMENT_KEY"] = string.Empty;
            drnew["DEPARTMENT_SERIAL_KEY"] = 1;
            drnew["DATA_SOURCE"] = DATA_SOURCE;
            drnew["CUSTOMIEZ_UNIVERSITY_ID"] = objDepartment.ExternalId;
            drnew["CUSTOMIEZ_COLLEGE_ID"] = objDepartment.CollegeId;
            drnew["CUSTOMIEZ_DEPARTMENT_ID"] = objDepartment.ExternalDepartmentId;
            drnew["DEPARTMENT_ID"] = objDepartment.ISCEDId;
            drnew["DEPARTMENT_NAME"] = objDepartment.DepartmentName;
            drnew["E_MAIL"] = objDepartment.Email;
            drnew["AREA_FAX_NUMBER"] = objDepartment.AreFax;
            drnew["FAX"] = objDepartment.Fax;
            drnew["AREA_PHONE_NUMBER"] = objDepartment.AreaPhoneNumber;
            drnew["PHONE"] = objDepartment.PhoneNumber;
            drnew["EXTENSION"] = objDepartment.PhoneExtension;
            drnew["WEB_ADDRESS"] = objDepartment.Url;
            drnew["ACTIVE"] = Public.YN.N.ToString();
            drnew["TRX_DATE"] = IPEntities.GetSysDateTime();
            drnew["TRX_USER_KEY"] = "Robot";
            drnew["TRX_USER_SERIAL_KEY"] = 1;
            InsertErrorDepartmentDataTable.Rows.Add(drnew);
        }

        public void AddDepartmentRow(Department objDepartment, string PeriodKey)
        {
            if (InsertDepartmentDataTable is null)
                InsertDepartmentDataTable = UlistDataTable.Department();
            DataRow drnew = InsertDepartmentDataTable.NewRow();
            drnew["DEPARTMENT_KEY"] = objDepartment.DepartmentKey;
            drnew["DEPARTMENT_SERIAL_KEY"] = 1;
            drnew["RPT_MST_KEY"] = PeriodKey;
            drnew["CUSTOMIEZ_DEPARTMENT_ID"] = objDepartment.CUSTOMIEZ_DEPARTMENT_ID;
            drnew["DEPARTMENT_ID"] = objDepartment.Department_id;
            drnew["ISCED_ID"] = objDepartment.Department_id;
            drnew["DEPARTMENT_NAME"] = objDepartment.Department_Name;
            drnew["E_MAIL"] = objDepartment.Email;
            drnew["AREA_FAX_NUMBER"] = objDepartment.Area_Fax;
            drnew["FAX"] = objDepartment.Fax;
            drnew["AREA_PHONE_NUMBER"] = objDepartment.Area_Phone;
            drnew["PHONE"] = objDepartment.Phone;
            drnew["EXTENSION"] = objDepartment.EXTENSION;
            drnew["WEB_ADDRESS"] = objDepartment.Web_Address;
            drnew["IMPORT_TYPE"] = IMPORT_TYPE;
            drnew["ACTIVE"] = Public.YN.N.ToString();
            drnew["TRX_DATE"] = IPEntities.GetSysDateTime();
            drnew["TRX_USER_KEY"] = "Robot";
            drnew["TRX_USER_SERIAL_KEY"] = 1;
            InsertDepartmentDataTable.Rows.Add(drnew);
        }

        public DataTable InsertErrorSchoolSystemDataTable { get; set; }

        public DataTable InsertSchoolSystemDataTable { get; set; }

        public void AddErrorSchoolSystemRow(AddEduSystemCommand System)
        {
            if (InsertErrorSchoolSystemDataTable is null)
                InsertErrorSchoolSystemDataTable = UlistDataTable.ErrorSchoolSystem();
            DataRow drnew = InsertErrorSchoolSystemDataTable.NewRow();
            drnew["DET_WRONG_KEY"] = string.Empty;
            drnew["DET_WRONG_SERIAL_KEY"] = 1;
            drnew["DATA_SOURCE"] = DATA_SOURCE;
            drnew["CUSTOMIEZ_UNIVERSITY_ID"] = System.ExternalId;
            drnew["UniversityName"] = System.UniversityName;
            drnew["CUSTOMIEZ_COLLEGE_ID"] = System.CollegeId;
            drnew["CollegeName"] = System.CollegeName;
            drnew["CUSTOMIEZ_DEPARTMENT_ID"] = System.ExternalDepartmentId;
            drnew["DepartmentName"] = System.DepartmentName;
            drnew["DEP_DET_ID"] = System.EduSystemId;
            drnew["DEP_CLASS_NAME"] = System.ClassName;
            drnew["DEP_DET_NAME"] = System.EduSystemName;
            drnew["STATUS"] = System.Status;
            drnew["REQUIRED_CREDIT"] = System.RequiredCredit;
            drnew["MAX_REQUIRED_YEAR"] = System.MaxRequiredYear;
            drnew["REQUIRED_YEAR"] = System.RequiredYear;
            drnew["COMMENT"] = System.Comment;
            drnew["ACTIVE"] = Public.YN.N.ToString();
            drnew["TRX_DATE"] = IPEntities.GetSysDateTime();
            drnew["TRX_USER_KEY"] = "Robot";
            drnew["TRX_USER_SERIAL_KEY"] = 1;
            InsertErrorSchoolSystemDataTable.Rows.Add(drnew);
        }

        public void AddSchoolSystemRow(Department objDepartment, SchoolSystem System)
        {
            if (InsertSchoolSystemDataTable is null)
                InsertSchoolSystemDataTable = UlistDataTable.SchoolSystem();
            DataRow drnew = InsertSchoolSystemDataTable.NewRow();
            drnew["DEP_DET_KEY"] = System.SchoolSystemKey;
            drnew["DEP_DET_SERIAL_KEY"] = 1;
            drnew["CUSTOMIEZ_SYSTEM_ID"] = System.CUSTOMIEZ_SYSTEM_ID == null ? "-" : System.CUSTOMIEZ_SYSTEM_ID;
            drnew["DEPARTMENT_KEY"] = objDepartment.DepartmentKey;
            drnew["DEP_DET_ID"] = System.System_id;
            drnew["DEP_CLASS_NAME"] = System.Class_Name;
            drnew["DEP_DET_NAME"] = System.System_Name;
            drnew["STATUS"] = System.Stop;
            drnew["REQUIRED_CREDIT"] = System.Required_Credit;
            drnew["MAX_REQUIRED_YEAR"] = System.Max_Required_Year;
            drnew["REQUIRED_YEAR"] = System.Required_Year;
            drnew["COMMENT"] = System.Comment;
            drnew["Additional"] = System.Additional;
            drnew["SchoolSystemType"] = System.SchoolSystemType;
            drnew["ACTIVE"] = Public.YN.N.ToString();
            drnew["TRX_DATE"] = IPEntities.GetSysDateTime();
            drnew["TRX_USER_KEY"] = "Robot";
            drnew["TRX_USER_SERIAL_KEY"] = 1;
            InsertSchoolSystemDataTable.Rows.Add(drnew);
        }

        public DataTable InsertDepartmentTeacherDataTable { get; set; }

        public void AddDepartmentTeacherRow(Department objDepartment, Teacher objTeacher, string DepartmentTeacherKey)
        {
            if (InsertDepartmentTeacherDataTable is null)
                InsertDepartmentTeacherDataTable = UlistDataTable.DepartmentTeacher();
            DataRow drnew = InsertDepartmentTeacherDataTable.NewRow();
            drnew["DEP_TEA_KEY"] = DepartmentTeacherKey;
            drnew["DEP_TEA_SERIAL_KEY"] = 1;
            drnew["DEPARTMENT_KEY"] = objDepartment.DepartmentKey;
            drnew["TEACHER_KEY"] = objTeacher.Id;
            drnew["REGULAR"] = objTeacher.EmploymentType == null ? "-" : objTeacher.EmploymentType.Id;
            drnew["ACTIVE"] = Public.YN.N.ToString();
            drnew["TRX_DATE"] = IPEntities.GetSysDateTime();
            drnew["TRX_USER_KEY"] = "Robot";
            drnew["TRX_USER_SERIAL_KEY"] = 1;
            InsertDepartmentTeacherDataTable.Rows.Add(drnew);
        }

        public DataTable InsertErrorTeacherDataTable { get; set; }

        public void AddErrorTeacherRow(Teacher objTeacher, string PeriodKey)
        {
            if (InsertErrorTeacherDataTable is null)
                InsertErrorTeacherDataTable = UlistDataTable.ErrorTeacher();
            DataRow drnew = InsertErrorTeacherDataTable.NewRow();
            drnew["TEACHER_WRONG_KEY"] = objTeacher.Id;
            drnew["TEACHER_WRONG_SERIAL_KEY"] = 1;
            drnew["RPT_MST_KEY"] = PeriodKey;
            drnew["DATA_SOURCE"] = DATA_SOURCE;
            drnew["CUSTOMIEZ_UNIVERSITY_ID"] = objTeacher.ExternalId;
            drnew["CUSTOMIEZ_COLLEGE_ID"] = objTeacher.CollegeId == null ? "-" : objTeacher.CollegeId;
            drnew["CUSTOMIEZ_COLLEGE_NAME"] = objTeacher.CollegeName == null ? "-" : objTeacher.CollegeName;
            drnew["CUSTOMIEZ_DEPARTMENT_ID"] = objTeacher.ExternalDepartmentId == null ? "-" : objTeacher.ExternalDepartmentId;
            drnew["CUSTOMIEZ_DEPARTMENT_NAME"] = objTeacher.DepartmentName;
            drnew["CUSTOMIEZ_UNIT_ID"] = objTeacher.UnitId;
            drnew["CUSTOMIEZ_UNIT_NAME"] = objTeacher.UnitName;
            drnew["CUSTOMIEZ_TEACHER_ID"] = objTeacher.Information.TeacherId;
            drnew["TEACHER_TYPE"] = objTeacher.Type;
            drnew["TEACHER_NAME"] = objTeacher.Information.Name;
            drnew["JOB_TITLE"] = objTeacher.Information.JobTitle;
            drnew["RANK"] = objTeacher.ContractRank.Id;
            drnew["ORGAN"] = objTeacher.UnitName;
            drnew["EXPERTISE"] = objTeacher.Information.Expertise == null ? "-" : objTeacher.Information.Expertise.Value;
            drnew["EDUCATION_SCHOOL"] = objTeacher.HighestEducation == null ? "-" : objTeacher.HighestEducation.Organization;
            drnew["EDUCATION_DEPARTMENT"] = objTeacher.HighestEducation == null ? "-" : objTeacher.HighestEducation.Department;
            drnew["EDUCATION_RANK"] = objTeacher.HighestEducation == null ? "-" : objTeacher.HighestEducation.Level;
            drnew["OFFICE"] = objTeacher.Office;
            drnew["PHONE"] = objTeacher.Contact == null ? "-" : objTeacher.Contact.Phone.Number;
            drnew["EXTENSION"] = objTeacher.Contact == null ? "-" : objTeacher.Contact.Phone.Extension;
            drnew["FAX"] = objTeacher.Contact == null ? "-" : objTeacher.Contact.Fax.Number;
            drnew["EMAIL"] = objTeacher.Contact == null ? "-" : objTeacher.Contact.Email;
            drnew["TRANSFER"] = objTeacher.Secondment;
            drnew["AREA_PHONE_NUMBER"] = objTeacher.Contact == null ? "-" : objTeacher.Contact.Phone.AreaNumber;
            drnew["AREA_FAX_NUMBER"] = objTeacher.Contact == null ? "-" : objTeacher.Contact.Fax.AreaNumber;
            drnew["GENDER"] = objTeacher.Information.Gender.Id;
            drnew["EMPLOYED_STATE"] = objTeacher.EmployedState;
            drnew["ACTIVE"] = Public.YN.N.ToString();
            drnew["TRX_DATE"] = IPEntities.GetSysDateTime();
            drnew["TRX_USER_KEY"] = "Robot";
            drnew["TRX_USER_SERIAL_KEY"] = 1;
            InsertErrorTeacherDataTable.Rows.Add(drnew);
        }

        public DataTable InsertTeacherDataTable { get; set; }

        public void AddTeacherRow(Teacher objTeacher, string PeriodKey)
        {
            if (InsertTeacherDataTable is null)
                InsertTeacherDataTable = UlistDataTable.Teacher();
            DataRow drnew = InsertTeacherDataTable.NewRow();
            if (objTeacher.Information.JobTitle.Contains("校長"))
                objTeacher.Type = "President";
            if (objTeacher.Information.JobTitle.Contains("副校長"))
                objTeacher.Type = "V_President";

            drnew["TEACHER_KEY"] = objTeacher.Id;
            drnew["TEACHER_SERIAL_KEY"] = 1;
            drnew["RPT_MST_KEY"] = PeriodKey;
            drnew["CUSTOMIEZ_TEACHER_ID"] = objTeacher.Information.TeacherId;
            drnew["TEACHER_TYPE"] = objTeacher.Type;
            drnew["TEACHER_NAME"] = objTeacher.Information.Name;
            drnew["JOB_TITLE"] = objTeacher.Information.JobTitle;
            drnew["RANK"] = objTeacher.ContractRank.Id;
            drnew["ORGAN"] = objTeacher.UnitName;
            drnew["EXPERTISE"] = objTeacher.Information.Expertise == null ? "-" : objTeacher.Information.Expertise.Value;
            drnew["EDUCATION_SCHOOL"] = objTeacher.HighestEducation == null ? "-" : objTeacher.HighestEducation.Organization;
            drnew["EDUCATION_DEPARTMENT"] = objTeacher.HighestEducation == null ? "-" : objTeacher.HighestEducation.Department;
            drnew["EDUCATION_RANK"] = objTeacher.HighestEducation == null ? "-" : objTeacher.HighestEducation.Level;
            drnew["OFFICE"] = objTeacher.Office == null ? "-" : objTeacher.Office;

            drnew["PHONE"] = objTeacher.Contact == null ? "-" : objTeacher.Contact.Phone.Number;
            drnew["EXTENSION"] = objTeacher.Contact == null ? "-" : objTeacher.Contact.Phone.Extension;
            drnew["FAX"] = objTeacher.Contact == null ? "-" : objTeacher.Contact.Fax.Number;
            drnew["EMAIL"] = objTeacher.Contact == null ? "-" : objTeacher.Contact.Email;
            drnew["TRANSFER"] = objTeacher.Secondment;
            drnew["AREA_PHONE_NUMBER"] = objTeacher.Contact == null ? "-" : objTeacher.Contact.Phone.AreaNumber;
            drnew["AREA_FAX_NUMBER"] = objTeacher.Contact == null ? "-" : objTeacher.Contact.Fax.AreaNumber;
            drnew["IMPORT_TYPE"] = IMPORT_TYPE;
            drnew["GENDER"] = objTeacher.Information.Gender.Id;
            drnew["EMPLOYED_STATE"] = objTeacher.EmployedState;
            drnew["IS_AGENT"] = objTeacher.Agent?.IsAgency.Value;
            drnew["AGENT_NAME"] = objTeacher.Agent?.Name;
            drnew["ACTIVE"] = Public.YN.N.ToString();
            drnew["TRX_DATE"] = IPEntities.GetSysDateTime();
            drnew["TRX_USER_KEY"] = "Robot";
            drnew["TRX_USER_SERIAL_KEY"] = 1;
            try
            {
                InsertTeacherDataTable.Rows.Add(drnew);
            }
            catch (Exception ex)
            {
            }
        }

        public DataTable InsertErrorMessageDataTable { get; set; }

        public void AddErrorMessageRow(string UniversityKey, string DataKey, string TableName, string ErrorDataForm, string ErrorDataKind, string Comment)
        {
            if (InsertErrorMessageDataTable is null)
                InsertErrorMessageDataTable = UlistDataTable.ErrorMessage();
            DataRow drnew = InsertErrorMessageDataTable.NewRow();
            drnew["IMPORT_ERROR_KEY"] = string.Empty;
            drnew["IMPORT_ERROR_SERIAL_KEY"] = 1;
            drnew["UNIVERSITY_KEY"] = UniversityKey;
            drnew["TABLE_NAME"] = TableName;
            drnew["DATA_KEY"] = DataKey;
            drnew["ERROR_DATA_FORM"] = ErrorDataForm;
            drnew["ERROR_DATA_KIND"] = ErrorDataKind;
            drnew["COMMENT"] = Comment;
            drnew["ACTIVE"] = Public.YN.N.ToString();
            drnew["TRX_DATE"] = IPEntities.GetSysDateTime();
            drnew["TRX_USER_KEY"] = "Robot";
            drnew["TRX_USER_SERIAL_KEY"] = 1;
            InsertErrorMessageDataTable.Rows.Add(drnew);
        }

        private bool ImportUniversity(IReadOnlyDictionary<string, Organization> objList)
        {
            try
            {
                #region

                string Error = string.Empty;

                #region 匯入檢查
                int UniversityCount = objList.Count;
                int DetailCount = objList.Values.Sum(x => x.Histories.Count());
                int AreaCount = objList.Values.Sum(x => x.Locations.Count());
                int UnitCount = objList.Values.Sum(x => x.UnitList.Count());
                int UniversityTeacherCount = objList.Values.Sum(x => x.EmployeeList.Count()) * 2;
                int CollegeCount = objList.Values.Sum(x => x.Colleges.Count());

                int CollegeTeacherCount = objList.Values.Sum(x => x.Colleges.Sum(c => c.Employees.Count())) * 2;
                int DepartmentCount = objList.Values.Sum(x => x.Colleges.Sum(c => c.Departments.Count()));
                int CollegeDepartmentRelation = CollegeCount * DepartmentCount;
                int DepartmentTeacherCount = objList.Values.Sum(x => x.Colleges.Sum(c => c.Departments.Sum(d => d.Employees.Count))) * 2;
                int SchoolSystemCount = objList.Values.Sum(x => x.Colleges.Sum(c => c.Departments.Sum(d => d.SystemList.Count())));

                int TotalDataCount = UniversityCount + DetailCount + AreaCount + UnitCount + UniversityTeacherCount + CollegeCount + CollegeTeacherCount + DepartmentCount + DepartmentTeacherCount + SchoolSystemCount + CollegeDepartmentRelation;

                string[] DatakeyList = IPEntities.GetsysKey("SEQ_RPT", TotalDataCount);

                foreach (Organization objuni in objList.Values)
                {
                    lstsql.Clear();
                    string PeriodKey = GetPeriod(objuni.Year);
                    string UniversityKey = GetKey(DatakeyList);
                    ///新增學校

                    AddUniversityRow(objuni, UniversityKey, PeriodKey);
                    //IResult Result = InsertUniversity(objuni, UniversityKey, PeriodKey);
                    //if (!Result.Success)
                    //    break;
                    CheckUniversityComment(objuni, UniversityKey);
                    ///網址格式錯誤
                    //if (!WebSiteIsValid(objuni.WebAddress))
                    //    lstsql.Add(InsertImportError(UniKey, "", "SYS_B_UNIVERSITY", "U_DATA", "ERROR_WEBSITE", "網址格式錯誤"));
                    bool NonDate = false;

                    #region 創校沿革
                    foreach (var uniDet in objuni.Histories)
                    {
                        AddUniversityDetailRow(uniDet, UniversityKey, GetKey(DatakeyList));
                        if (uniDet.MileStone.Id == "Build")
                            NonDate = true;
                    }

                    #endregion 創校沿革

                    #region 行政主管

                    bool UniNonmanager = false;
                    foreach (Teacher uniTea in objuni.EmployeeList)
                    {
                        uniTea.Id = GetKey(DatakeyList);
                        string uniTeakey = string.Empty;
                        AddTeacherRow(uniTea, PeriodKey);
                        AddUniversityTeacherRow(uniTea, UniversityKey, GetKey(DatakeyList));
                        if (uniTea.Type == "Manager")
                        {
                            UniNonmanager = true;
                            ///行政主管電話格式
                            if (!uniTea.Contact.CheckPhone())
                            {
                                AddErrorMessageRow(UniversityKey, uniTea.Id, "SYS_B_UNI_TEA", "U_MANAGER", "ERROR_PHONE", "行政主管電話格式");
                            }

                            ///行政主管傳真格式
                            if (!uniTea.Contact.CheckFax())
                            {
                                AddErrorMessageRow(UniversityKey, uniTea.Id, "SYS_B_UNI_TEA", "U_MANAGER", "ERROR_FAX", "行政主管傳真格式");
                            }

                            ///行政主管電子郵件格式
                            if (!IsValid(uniTea.Contact.Email))
                            {
                                AddErrorMessageRow(UniversityKey, uniTea.Id, "SYS_B_UNI_TEA", "U_MANAGER", "ERROR_MAIL", "行政主管電子郵件格式");
                            }

                            ///行政主管姓名亂碼
                            if (uniTea.Information.ErrorName())
                            {
                                AddErrorMessageRow(UniversityKey, uniTea.Id, "SYS_B_UNI_TEA", "U_MANAGER", "ERROR_STRING", "行政主管姓名亂碼");
                            }
                        }
                        if (uniTea.Type == "Teacher")
                        {
                            ///校聘教師姓名亂碼
                            if (uniTea.Information.ErrorName())
                            {
                                AddErrorMessageRow(UniversityKey, uniTea.Id, "SYS_B_UNI_TEA", "U_TEACHER", "ERROR_STRING", "校聘教師姓名亂碼");
                            }

                            ///校聘教師學術專長亂碼
                            if (uniTea.Information.Expertise.Validate())
                            {
                                AddErrorMessageRow(UniversityKey, uniTea.Id, "SYS_B_UNI_TEA", "U_TEACHER", "ERROR_STRING", "校聘教師學術專長亂碼");
                            }
                            ///校聘教師學術專長長度
                            if (uniTea.Information.Expertise.Validate())
                            {
                                AddErrorMessageRow(UniversityKey, uniTea.Id, "SYS_B_UNI_TEA", "U_TEACHER", "ERROR_STRING", "校聘教師學術專長字數超過");
                            }
                        }
                    }
                    ///學校無任何行政主管
                    if (!UniNonmanager)
                        AddErrorMessageRow(UniversityKey, string.Empty, "SYS_B_UNI_TEA", "U_MANAGER", "ERROR_UNI_M", "學校無任何行政主管");

                    #endregion 行政主管

                    #region 校區

                    ///學校無任何校區
                    if (objuni.Locations.Count() == 0)
                        AddErrorMessageRow(UniversityKey, string.Empty, "SYS_B_UNIVERSITY_AREA", "U_AREA", "ERROR_ADDRESS", "學校無任何校區");

                    foreach (Location objArea in objuni.Locations)
                    {
                        objArea.Id = GetKey(DatakeyList);
                        string AreaKey = string.Empty;

                        AddUniversityAreaRow(objArea, UniversityKey);
                        ///郵遞區號錯誤
                        if (string.IsNullOrEmpty(objArea.Address.PostCode) || objArea.Address.PostCode == "NULL")
                            AddErrorMessageRow(UniversityKey, objArea.Id, "SYS_B_UNIVERSITY_AREA", "U_AREA", "ERROR_AREA_ID", "郵遞區號錯誤");

                        ///校區電話格式錯誤
                        if (!Contact.CheckNumber(objArea.Phone.AreaNumber, objArea.Phone.Number))
                            AddErrorMessageRow(UniversityKey, objArea.Id, "SYS_B_UNIVERSITY_AREA", "U_AREA", "ERROR_PHONE", "校區電話格式錯誤");

                        ///校區傳真格式錯誤
                        if (Contact.CheckNumber(objArea.Fax.AreaNumber, objArea.Fax.Number) == false)
                            AddErrorMessageRow(UniversityKey, objArea.Id, "SYS_B_UNIVERSITY_AREA", "U_AREA", "ERROR_FAX", "校區傳真格式錯誤");

                        ///校區地址亂碼
                        if (objArea.Address.Detail.Contains("?") || objArea.Name.Contains("&#"))
                            AddErrorMessageRow(UniversityKey, objArea.Id, "SYS_B_UNIVERSITY_AREA", "U_AREA", "ERROR_STRING", "校區地址亂碼");
                    }

                    #endregion 校區

                    #region 一級行政單位、一級學術單位及各類中心

                    foreach (Unit objunit in objuni.UnitList)
                    {
                        objunit.UnitKey = GetKey(DatakeyList);
                        string UnitKey = string.Empty;

                        AddUnitRow(objunit, UniversityKey);
                        ///單位電話格式
                        if (!Contact.CheckNumber(objunit.AREA_PHONE, objunit.PHONE))
                            AddErrorMessageRow(UniversityKey, objunit.UnitKey, "SYS_B_UNIT", "U_UNIT", "ERROR_PHONE", "單位電話格式");

                        ///單位傳真格式
                        if (!Contact.CheckNumber(objunit.AREA_FAX, objunit.FAX.Contains("#") == true ? objunit.FAX.Split('#')[0] : objunit.FAX))
                            AddErrorMessageRow(UniversityKey, objunit.UnitKey, "SYS_B_UNIT", "U_UNIT", "ERROR_FAX", "單位傳真格式");

                        ///單位電子郵件格式
                        if (!IsValid(objunit.E_MAIL))
                            AddErrorMessageRow(UniversityKey, objunit.UnitKey, "SYS_B_UNIT", "U_UNIT", "ERROR_MAIL", "單位電子郵件格式");

                        ///網址格式
                        if (!WebSiteIsValid(objunit.WEB_ADDRESS))
                            AddErrorMessageRow(UniversityKey, objunit.UnitKey, "SYS_B_UNIT", "U_UNIT", "ERROR_WEBSITE", "網址格式錯誤");
                    }

                    #endregion 一級行政單位、一級學術單位及各類中心

                    #region 學院與學系單位

                    ///學校無任何學院
                    if (objuni.Colleges.Count() == 0)
                    {
                        AddErrorMessageRow(UniversityKey, string.Empty, "SYS_B_COLLEGE", "U_COLLEGE", "ERROR_COL", "學校無任何學院");
                    }
                    foreach (College objcol in objuni.Colleges)
                    {
                        objcol.CollegeKey = GetKey(DatakeyList);
                        string colkey = string.Empty;
                        AddCollegeRow(objcol, UniversityKey);
                        bool ColNonmanager = false;
                        #region 學院主管與學院聘任教師

                        foreach (Teacher colTea in objcol.Employees)
                        {
                            colTea.Id = GetKey(DatakeyList);
                            string colTeakey = string.Empty;

                            AddTeacherRow(colTea, PeriodKey);
                            AddCollegeTeacherRow(objcol, colTea, GetKey(DatakeyList));

                            if (colTea.Type == "Manager")
                            {
                                ColNonmanager = true;
                                ///學院主管電話格式
                                if (!colTea.Contact.CheckPhone())
                                    AddErrorMessageRow(UniversityKey, colTea.Id, "SYS_B_COL_TEA", "C_MANAGER", "ERROR_PHONE", "學院主管電話格式");

                                ///學院主管傳真格式
                                if (!colTea.Contact.CheckFax())
                                    AddErrorMessageRow(UniversityKey, colTea.Id, "SYS_B_COL_TEA", "C_MANAGER", "ERROR_FAX", "學院主管傳真格式");

                                ///學院主管電子郵件格式
                                if (!IsValid(colTea.Contact.Email))
                                    AddErrorMessageRow(UniversityKey, colTea.Id, "SYS_B_COL_TEA", "C_MANAGER", "ERROR_MAIL", "學院主管電子郵件格式");

                                ///學院主管姓名亂碼
                                if (colTea.Information.ErrorName())
                                {
                                    AddErrorMessageRow(UniversityKey, colTea.Id, "SYS_B_COL_TEA", "C_MANAGER", "ERROR_STRING", "學院主管姓名亂碼");
                                    try
                                    {
                                        ///學院主管姓名亂碼
                                        if (colTea.Information.ErrorName())
                                            AddErrorMessageRow(UniversityKey, colTea.Id, "SYS_B_COL_TEA", "C_MANAGER", "ERROR_STRING", "學院主管姓名亂碼");
                                    }
                                    catch (Exception ex1)
                                    {
                                    }
                                }
                                if (colTea.Type == "Teacher")
                                {
                                    ///學院聘教師姓名亂碼
                                    if (colTea.Information.ErrorName())
                                        AddErrorMessageRow(UniversityKey, colTea.Id, "SYS_B_COL_TEA", "C_TEACHER", "ERROR_STRING", "學院聘教師姓名亂碼");

                                    //學院聘教師學術專長亂碼
                                    if (colTea.Information.Expertise.Validate())
                                        AddErrorMessageRow(UniversityKey, colTea.Id, "SYS_B_COL_TEA", "C_TEACHER", "ERROR_STRING", "學院聘教師學術專長亂碼");

                                    ///校聘教師學術專長長度
                                    if (colTea.Information.Expertise.Validate())
                                        AddErrorMessageRow(UniversityKey, colTea.Id, "SYS_B_UNI_TEA", "U_TEACHER", "ERROR_STRING", "學院聘教師學術專長字數超過");
                                }
                            }

                            #endregion 學院主管與學院聘任教師
                        }

                        ///學院無任何學系
                        if (objcol.Departments.Count() == 0)
                            AddErrorMessageRow(UniversityKey, objcol.CollegeKey, "SYS_B_COLLEGE_GROUP", "U_DEPARTMENT", "ERROR_COL_D", "學院無任何學系");
                        #region 學系
                        bool totalDepartmentIsNotRecruit = false;
                        foreach (Department dep in objcol.Departments)
                        {
                            #region 學系基本資料
                            dep.DepartmentKey = GetKey(DatakeyList);

                            string depkey = string.Empty;

                            AddDepartmentRow(dep, PeriodKey);
                            AddCollegeGroupRow(objcol, dep, GetKey(DatakeyList));

                            ///網址格式錯誤
                            if (!WebSiteIsValid(dep.Web_Address))
                                AddErrorMessageRow(UniversityKey, dep.DepartmentKey, "SYS_B_DEPARTMENT", "U_DEPARTMENT", "ERROR_WEBSITE", "網址格式錯誤");

                            ///學系電話格式
                            if (!Contact.CheckNumber(dep.Area_Phone, dep.Phone))
                                AddErrorMessageRow(UniversityKey, dep.DepartmentKey, "SYS_B_DEPARTMENT", "U_DEPARTMENT", "ERROR_PHONE", "學系電話格式");

                            ///學系傳真格式
                            if (!Contact.CheckNumber(dep.Area_Fax, dep.Fax.Contains("#") == true ? dep.Fax.Split('#')[0] : dep.Fax))
                                AddErrorMessageRow(UniversityKey, dep.DepartmentKey, "SYS_B_DEPARTMENT", "U_DEPARTMENT", "ERROR_FAX", "學系傳真格式");

                            ///學系電子郵件格式
                            if (!IsValid(dep.Email))
                                AddErrorMessageRow(UniversityKey, dep.DepartmentKey, "SYS_B_DEPARTMENT", "U_DEPARTMENT", "ERROR_MAIL", "學系電子郵件格式");
                            #endregion 學系基本資料

                            #region 學系主管及教師

                            bool DepNonManager = true;
                            foreach (Teacher tea in dep.Employees)
                            {
                                tea.Id = GetKey(DatakeyList);
                                string TeaKey = string.Empty;

                                AddTeacherRow(tea, PeriodKey);
                                AddDepartmentTeacherRow(dep, tea, GetKey(DatakeyList));
                                if (tea.Type == "Manager")
                                {
                                    DepNonManager = false;
                                    ///學系主管電話格式
                                    if (!tea.Contact.CheckPhone())
                                        AddErrorMessageRow(UniversityKey, tea.Id, "SYS_B_DEP_TEA", "D_MANAGER", "ERROR_PHONE", "學系主管電話格式");

                                    ///學系主管傳真格式
                                    if (!tea.Contact.CheckFax())
                                        AddErrorMessageRow(UniversityKey, tea.Id, "SYS_B_DEP_TEA", "D_MANAGER", "ERROR_FAX", "學系主管傳真格式");

                                    ///學系主管電子郵件格式
                                    if (!IsValid(tea.Contact.Email))
                                        AddErrorMessageRow(UniversityKey, tea.Id, "SYS_B_DEP_TEA", "D_MANAGER", "ERROR_MAIL", "學系主管電子郵件格式");

                                    ///學系主管姓名亂碼
                                    if (tea.Information.ErrorName())
                                        AddErrorMessageRow(UniversityKey, tea.Id, "SYS_B_DEP_TEA", "D_MANAGER", "ERROR_STRING", "學系主管姓名亂碼");
                                }
                                if (tea.Type == "Teacher")
                                {
                                    ///學系聘教師姓名亂碼
                                    if (tea.Information.ErrorName())
                                        AddErrorMessageRow(UniversityKey, tea.Id, "SYS_B_DEP_TEA", "D_TEACHER", "ERROR_STRING", "學系聘教師姓名亂碼");

                                    ///學系聘教師學術專長亂碼
                                    if (tea.Information.Expertise.Validate())
                                        AddErrorMessageRow(UniversityKey, tea.Id, "SYS_B_DEP_TEA", "D_TEACHER", "ERROR_STRING", "學系聘教師學術專長亂碼");
                                }
                            }
                            ///學系無任何主管
                            if (DepNonManager)
                            {
                                string[] schoolSystemTypes = new string[] { "一般系所", "院設班別/學位學程" };
                                if (dep.SystemList.Any(x => x.Stop.Equals("Y") && schoolSystemTypes.Contains(x.SchoolSystemType)))
                                {
                                    AddErrorMessageRow(UniversityKey, dep.DepartmentKey, "SYS_B_DEP_TEA", "D_MANAGER", "ERROR_DEP_M", "學系無任何主管");
                                    totalDepartmentIsNotRecruit = true;
                                }
                            }

                            #endregion 學系主管及教師
                            #region 學制

                            foreach (SchoolSystem edu in dep.SystemList)
                            {
                                edu.SchoolSystemKey = GetKey(DatakeyList);
                                AddSchoolSystemRow(dep, edu);
                                if (edu.Stop == "Y")
                                {
                                    ///畢業學分或修業年限為0
                                    if (edu.Required_Year.Equals(decimal.Zero))
                                        AddErrorMessageRow(UniversityKey, edu.SchoolSystemKey, "SYS_B_DEP_DET", "U_DEP_DET", "ERROR_DEP_DET", "畢業學分或修業年限為0");

                                    if (edu.Max_Required_Year.Equals(decimal.Zero))
                                        AddErrorMessageRow(UniversityKey, edu.SchoolSystemKey, "SYS_B_DEP_DET", "U_DEP_DET", "ERROR_DEP_DET", "畢業學分或修業年限為0");

                                    if (edu.Required_Year == 0)
                                        AddErrorMessageRow(UniversityKey, edu.SchoolSystemKey, "SYS_B_DEP_DET", "U_DEP_DET", "ERROR_DEP_DET", "畢業學分或修業年限為0");

                                    if (edu.Max_Required_Year == 0)
                                        AddErrorMessageRow(UniversityKey, edu.SchoolSystemKey, "SYS_B_DEP_DET", "U_DEP_DET", "ERROR_DEP_DET", "畢業學分或修業年限為0");

                                    if (edu.Required_Credit == 0)
                                        AddErrorMessageRow(UniversityKey, edu.SchoolSystemKey, "SYS_B_DEP_DET", "U_DEP_DET", "ERROR_DEP_DET", "畢業學分或修業年限為0");

                                    var isEmptyComment = edu.Comment.Contains("不分");
                                    if ((edu.Required_Credit == 0 || edu.Required_Credit.Equals(decimal.Zero)) && isEmptyComment is false)
                                        AddErrorMessageRow(UniversityKey, edu.SchoolSystemKey, "SYS_B_DEP_DET", "U_DEP_DET", "ERROR_DEP_DET", "畢業學分或修業年限為0");
                                }
                            }
                            ///學系無任何學制
                            if (dep.SystemList.Count() == 0)
                                AddErrorMessageRow(UniversityKey, dep.DepartmentKey, "SYS_B_DEP_DET", "U_DEP_DET", "ERROR_DEP", "學系無任何學制");

                            #endregion 學制
                        }
                        ///學院無任何學院主管
                        if (!ColNonmanager && totalDepartmentIsNotRecruit && objcol.Name.Contains("不分院") == false)
                        {
                            AddErrorMessageRow(UniversityKey, objcol.CollegeKey, "SYS_B_COL_TEA", "C_MANAGER", "ERROR_COL_M", "學院無任何學院主管");
                        }
                        #endregion 學系
                        #endregion 學院與學系單位

                        //Agent_Conn.ActiveucClient.SQLExec(lstsql.ToArray(), out Error);

                        //if (string.IsNullOrEmpty(Error))
                        //    return true;
                        //else
                        //    return false;
                    }
                }
                #endregion 匯入檢查
                Console.WriteLine(KeyIndex.ToString());
                Agent_Conn.ActiveucClient.ExecuteSqlBulkInsert(InsertUniversityDataTable);
                Agent_Conn.ActiveucClient.ExecuteSqlBulkInsert(InsertUniversityDetailDataTable);
                Agent_Conn.ActiveucClient.ExecuteSqlBulkInsert(InsertUniversityAreaDataTable);
                Agent_Conn.ActiveucClient.ExecuteSqlBulkInsert(InsertUnitDataTable);
                Agent_Conn.ActiveucClient.ExecuteSqlBulkInsert(InsertUniversityTeacherDataTable);
                Agent_Conn.ActiveucClient.ExecuteSqlBulkInsert(InsertCollegeDataTable);
                Agent_Conn.ActiveucClient.ExecuteSqlBulkInsert(InsertCollegeTeacherDataTable);
                Agent_Conn.ActiveucClient.ExecuteSqlBulkInsert(InsertCollegeGroupDataTable);
                Agent_Conn.ActiveucClient.ExecuteSqlBulkInsert(InsertDepartmentDataTable);
                Agent_Conn.ActiveucClient.ExecuteSqlBulkInsert(InsertDepartmentTeacherDataTable);
                Agent_Conn.ActiveucClient.ExecuteSqlBulkInsert(InsertSchoolSystemDataTable);
                Agent_Conn.ActiveucClient.ExecuteSqlBulkInsert(InsertTeacherDataTable);

                string[] ErrorMessageKey, ErrorCollegeKey, ErrorDepartmentKey, ErrorSchoolSystemKey, ErrorTeacherKey;
                if (InsertErrorMessageDataTable != null)
                {
                    ErrorMessageKey = IPEntities.GetsysKey("SEQ_RPT", InsertErrorMessageDataTable.Rows.Count);
                    InertKeytoDataTable(InsertErrorMessageDataTable, ErrorMessageKey, "IMPORT_ERROR_KEY");
                    Agent_Conn.ActiveucClient.ExecuteSqlBulkInsert(InsertErrorMessageDataTable);
                }
                if (InsertErrrorCollegeDataTable != null)
                {
                    ErrorCollegeKey = IPEntities.GetsysKey("SEQ_RPT", InsertErrrorCollegeDataTable.Rows.Count);
                    InertKeytoDataTable(InsertErrrorCollegeDataTable, ErrorCollegeKey, "COLLEGE_KEY");
                    Agent_Conn.ActiveucClient.ExecuteSqlBulkInsert(InsertErrrorCollegeDataTable);
                }

                if (InsertErrorDepartmentDataTable != null)
                {
                    ErrorDepartmentKey = IPEntities.GetsysKey("SEQ_RPT", InsertErrorDepartmentDataTable.Rows.Count);
                    InertKeytoDataTable(InsertErrorDepartmentDataTable, ErrorDepartmentKey, "DEPARTMENT_KEY");
                    Agent_Conn.ActiveucClient.ExecuteSqlBulkInsert(InsertErrorDepartmentDataTable);
                }

                if (InsertErrorSchoolSystemDataTable != null)
                {
                    ErrorSchoolSystemKey = IPEntities.GetsysKey("SEQ_RPT", InsertErrorSchoolSystemDataTable.Rows.Count);
                    InertKeytoDataTable(InsertErrorSchoolSystemDataTable, ErrorSchoolSystemKey, "DET_WRONG_KEY");
                    Agent_Conn.ActiveucClient.ExecuteSqlBulkInsert(InsertErrorSchoolSystemDataTable);
                }

                if (InsertErrorTeacherDataTable != null)
                {
                    ErrorTeacherKey = IPEntities.GetsysKey("SEQ_RPT", InsertErrorTeacherDataTable.Rows.Count);
                    InertKeytoDataTable(InsertErrorTeacherDataTable, ErrorTeacherKey, "TEACHER_WRONG_KEY");
                    Agent_Conn.ActiveucClient.ExecuteSqlBulkInsert(InsertErrorTeacherDataTable);
                }
                #endregion
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.StackTrace);
            }

            return true;
        }

        public void InertKeytoDataTable(DataTable TargetTable, string[] KeyList, string PrimaryKey)
        {
            int RowIndex = 0;
            foreach (string Key in KeyList)
            {
                TargetTable.Rows[RowIndex][PrimaryKey] = Key;
                RowIndex++;
            }
        }

        #region 匯入資料庫

        public static string GetLocalIPAddress()
        {
            var host = Dns.GetHostEntry(Dns.GetHostName());
            foreach (var ip in host.AddressList)
            {
                if (ip.AddressFamily == AddressFamily.InterNetwork)
                {
                    return ip.ToString();
                }
            }
            throw new Exception("No network adapters with an IPv4 address in the system!");
        }

        private string GetPeriod(string Year)
        {
            return Agent_Conn.ActiveucClient.GetDataReader(string.Format(@"    SELECT PERIOD_KEY FROM SYS_B_PERIOD WHERE YEAR='{0}' AND SEMESTER=1", Year), "").Rows[0]["PERIOD_KEY"].ToString();
        }

        private void CheckUniversityComment(Organization UNI, string UniversityKey)
        {
            if (UNI.Comment.Contains("#") || UNI.Comment.Contains("&") || UNI.Comment.Contains("?"))
            {
                AddErrorMessageRow(UniversityKey, string.Empty, "SYS_B_UNIVERSITY", "U_DATA", "ERROR_STRING", "含有不知名字元");
            }

            if (UNI.Comment.Contains("<br>"))
            {
                AddErrorMessageRow(UniversityKey, string.Empty, "SYS_B_UNIVERSITY", "U_DATA", "ERROR_WEBSITE", "網址錯誤");
            }

            if (UNI.Histories.Count() == 0)
            {
                AddErrorMessageRow(UniversityKey, string.Empty, "SYS_B_UNIVERSITY_DETAIL", "U_DATE", "ERROR_DATE", "無任何沿革");
            }

            if (!UNI.Histories.Any(x => x.MileStone.Id == "Build"))
            {
                AddErrorMessageRow(UniversityKey, string.Empty, "SYS_B_UNIVERSITY_DETAIL", "U_DATE", "ERROR_DATE", "無創校沿革");
            }

            if (UNI.Locations.Count() == 0)
            {
                AddErrorMessageRow(UniversityKey, string.Empty, "SYS_B_UNIVERSITY_AREA", "U_AREA", "ERROR_ADDRESS", "無校區資料");
            }

            var Area = UNI.Locations.Where(x => x.Category.Id == 0);
            if (Area == null)
            {
                AddErrorMessageRow(UniversityKey, string.Empty, "SYS_B_UNIVERSITY_AREA", "U_AREA", "ERROR_ADDRESS", "無校本部");
            }
        }

        #endregion 匯入資料庫

        public void SqlExecute(DataTable data)
        {
            throw new NotImplementedException();
        }

        public DataTable Data()
        {
            throw new NotImplementedException();
        }
    }
}