using ImportExcel.Kernal;
using ImportExcel.OpenDataInputModel;
using ImportExcel.Queries;
using ImportExcel.Queries.ErrorExport;
using Infrastructure.Helper.Result;
using IP_Web.Domain.Common.Email;
using IP_Web.Domain.Common.Email.Interface;
using IP_Web.Domain.Common.Email.Template;
using Microsoft.Office.Interop.Word;
using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ImportExcel.Ulist
{
    public partial class FrmUlistErrorExport : BaseForm, ImportAction
    {
        public string strYear = string.Empty;
        public string strSemester = string.Empty;
        public string strStatus = string.Empty;
        public string UniName = string.Empty;
        public string TempUniName = string.Empty;
        private string universityid, depid, detid;
        public Dictionary<string, string> DynamicArgList;
        private XSSFWorkbook workbook;
        private ISheet ISheet;
        private string _rootErrorPath = @"d:\e\ulistErrorReport\";
        public FrmUlistErrorExport()
        {
            InitializeComponent();
        }

        public FrmUlistErrorExport(string strGet)
        {
            InitializeComponent();
            this.strAuto = strGet;
        }

        public System.Data.DataTable Data()
        {
            throw new NotImplementedException();
        }

        public bool ProcessSummary()
        {
            UlistErrorQueries ulistQueries = new UlistErrorQueries();
            UserQueries userQueries = new UserQueries();
            CreateInternalErrorReport(ulistQueries, "'reg','air','rel'", "hedb");
            CreateInternalErrorReport(ulistQueries, "'Tech'", "tvedb");
            string[] ErrorReportList = { "學術專長錯誤", "學術主管無法匯入", "學制無法匯入", "教師無法匯入", "學校網址連結無效", "學系無任何主管", "學系資料欄位格式錯誤", "學系網址連結無效", "學制資料欄位格式錯誤", "行政主管資料欄位格式錯誤", "學院無任何學院主管", "學系主管資料欄位格式錯誤", "一級行政單位教師資料欄位格式錯誤", "學系教師資料欄位格式錯誤", "行政單位及各類中心基本資料表欄位格式錯誤", "行政單位及各類中心網址連結無效" };
            var universityList = ulistQueries.GetUniversity();
            ExpertiseErrorList expertiseErrorList = new ExpertiseErrorList();
            DepartmentInfoError departmentInfoErrorList = new DepartmentInfoError();
            EduSystemInfoError eduSystemInfoErrorList = new EduSystemInfoError();
            AdminManagerInfoError adminManagerInfoErrorList = new AdminManagerInfoError();
            DepartmentManagerInfoError departmentManagerInfoErrorList = new DepartmentManagerInfoError();
            UnitTeacherInfoError unitTeacherInfoErrorList = new UnitTeacherInfoError();
            DepartmentTeacherInfoError departmentTeacherInfoErrorList = new DepartmentTeacherInfoError();
            UnitInfoError unitInfoErrorList = new UnitInfoError();
            UniversityWebAddressError universityWebAddressErrorList = new UniversityWebAddressError();
            DepartmentWebAddressError departmentWebAddressErrorList = new DepartmentWebAddressError();
            UnitWebAddressError unitWebAddressErrorList = new UnitWebAddressError();
            var selectedUniversity = universityList.Where(x => x.UniversityType != "Tech");
            foreach (var university in selectedUniversity)
            {
                IWorkbook wb = new XSSFWorkbook();
                foreach (var sheetName in ErrorReportList)
                {
                    switch (sheetName)
                    {
                        case "學術專長錯誤":
                            var errorList = ulistQueries.GetExpertiseError(university.UniversityKey, university.UniversityType);
                            expertiseErrorList.AddErrors(errorList.Rows);
                            CreateErrorSheet(ref wb, sheetName, errorList);
                            break;

                        case "學系資料欄位格式錯誤":
                            var departmentInfoError = ulistQueries.GetDepartmentInfoError(university.UniversityKey, university.UniversityType);
                            departmentInfoErrorList.AddErrors(departmentInfoError.Rows);
                            CreateErrorSheet(ref wb, sheetName, departmentInfoError);
                            break;

                        case "學制資料欄位格式錯誤":
                            var eduSystemInfoError = ulistQueries.GetEduSystemInfoError(university.UniversityKey, university.UniversityType);
                            eduSystemInfoErrorList.AddErrors(eduSystemInfoError.Rows);
                            CreateErrorSheet(ref wb, sheetName, eduSystemInfoError);
                            break;

                        case "行政主管資料欄位格式錯誤":
                            var adminManagerInfoError = ulistQueries.GetAdminManagerInfoError(university.UniversityKey, university.UniversityType);
                            adminManagerInfoErrorList.AddErrors(adminManagerInfoError.Rows);
                            CreateErrorSheet(ref wb, sheetName, adminManagerInfoError);
                            break;

                        case "學系主管資料欄位格式錯誤":
                            var departmentManagerInfoError = ulistQueries.GetDepartmentManagerInfoError(university.UniversityKey, university.UniversityType);
                            departmentManagerInfoErrorList.AddErrors(departmentManagerInfoError.Rows);
                            CreateErrorSheet(ref wb, sheetName, departmentManagerInfoError);
                            break;

                        case "一級行政單位教師資料欄位格式錯誤":
                            var unitTeacherInfoError = ulistQueries.GetUnitTeacherInfoError(university.UniversityKey, university.UniversityType);
                            unitTeacherInfoErrorList.AddErrors(unitTeacherInfoError.Rows);
                            CreateErrorSheet(ref wb, sheetName, unitTeacherInfoError);
                            break;

                        case "學系教師資料欄位格式錯誤":
                            var departmentTeacherInfoError = ulistQueries.GetDepartmentTeacherInfoError(university.UniversityKey, university.UniversityType);
                            departmentTeacherInfoErrorList.AddErrors(departmentTeacherInfoError.Rows);
                            CreateErrorSheet(ref wb, sheetName, departmentTeacherInfoError);
                            break;

                        case "行政單位及各類中心基本資料表欄位格式錯誤":
                            var unitInfoError = ulistQueries.GetUnitInfoError(university.UniversityKey, university.UniversityType);
                            unitInfoErrorList.AddErrors(unitInfoError.Rows);
                            CreateErrorSheet(ref wb, sheetName, unitInfoError);
                            break;

                        case "學校網址連結無效":
                            var universityWebAddressError = ulistQueries.GetUniversityWebAddressError(university.UniversityKey, university.UniversityType);
                            universityWebAddressErrorList.AddErrors(universityWebAddressError.Rows);
                            CreateErrorSheet(ref wb, sheetName, universityWebAddressError);
                            break;

                        case "學系網址連結無效":
                            var departmentWebAddress = ulistQueries.GetDepartmentWebAddress(university.UniversityKey, university.UniversityType);
                            departmentWebAddressErrorList.AddErrors(departmentWebAddress.Rows);
                            CreateErrorSheet(ref wb, sheetName, departmentWebAddress);
                            break;

                        case "行政單位及各類中心網址連結無效":
                            var unitWebAddressError = ulistQueries.GetUnitWebAddressError(university.UniversityKey, university.UniversityType);
                            unitWebAddressErrorList.AddErrors(unitWebAddressError.Rows);
                            CreateErrorSheet(ref wb, sheetName, unitWebAddressError);
                            break;
                    }
                }
                string filePath = string.Empty;
                if (wb.NumberOfSheets > 0)
                {
                    filePath = $@"{_rootErrorPath}{university.UniversityType}\{university.UniversityId}-{university.UniversityName}.xlsx";
                    FileStream file = new FileStream(filePath, FileMode.Create);//產生檔案
                    wb.Write(file);
                    file.Close();
                }
                GenerateCompleteReport(
                    ErrorReportList
                    , expertiseErrorList
                    , departmentInfoErrorList
                    , eduSystemInfoErrorList
                    , adminManagerInfoErrorList
                    , departmentManagerInfoErrorList
                    , unitTeacherInfoErrorList
                    , departmentTeacherInfoErrorList
                    , unitInfoErrorList
                    , universityWebAddressErrorList
                    , departmentWebAddressErrorList
                    , unitWebAddressErrorList);
                var user = userQueries.GetUniversityEmail(university.UniversityId);
                SendMail(university.UniversityType, user, filePath,false);
            }

            return true;
        }

        public void GenerateCompleteReport(string[] errorSheets
            , ExpertiseErrorList expertiseErrorList
            , DepartmentInfoError departmentInfoErrorList
            , EduSystemInfoError eduSystemInfoErrorList
            , AdminManagerInfoError adminManagerInfoErrorList
            , DepartmentManagerInfoError departmentManagerInfoErrorList
            , UnitTeacherInfoError unitTeacherInfoErrorList
            , DepartmentTeacherInfoError departmentTeacherInfoErrorList
            , UnitInfoError unitInfoErrorList
            , UniversityWebAddressError universityWebAddressErrorList
            , DepartmentWebAddressError departmentWebAddressErrorList
            , UnitWebAddressError unitWebAddressErrorList
            )
        {
            IWorkbook wb = new XSSFWorkbook();
            foreach (var sheetName in errorSheets)
            {
                switch (sheetName)
                {
                    case "學術專長錯誤":
                        CreateErrorSheet(ref wb, sheetName, expertiseErrorList);
                        break;

                    case "學系資料欄位格式錯誤":
                        CreateErrorSheet(ref wb, sheetName, departmentInfoErrorList);
                        break;

                    case "學制資料欄位格式錯誤":
                        CreateErrorSheet(ref wb, sheetName, eduSystemInfoErrorList);
                        break;

                    case "行政主管資料欄位格式錯誤":
                        CreateErrorSheet(ref wb, sheetName, adminManagerInfoErrorList);
                        break;

                    case "學系主管資料欄位格式錯誤":
                        CreateErrorSheet(ref wb, sheetName, departmentManagerInfoErrorList);
                        break;

                    case "一級行政單位教師資料欄位格式錯誤":
                        CreateErrorSheet(ref wb, sheetName, unitTeacherInfoErrorList);
                        break;

                    case "學系教師資料欄位格式錯誤":
                        CreateErrorSheet(ref wb, sheetName, departmentTeacherInfoErrorList);
                        break;

                    case "行政單位及各類中心基本資料表欄位格式錯誤":
                        CreateErrorSheet(ref wb, sheetName, unitInfoErrorList);
                        break;

                    case "學校網址連結無效":
                        CreateErrorSheet(ref wb, sheetName, universityWebAddressErrorList);
                        break;

                    case "學系網址連結無效":
                        CreateErrorSheet(ref wb, sheetName, departmentWebAddressErrorList);
                        break;

                    case "行政單位及各類中心網址連結無效":
                        CreateErrorSheet(ref wb, sheetName, unitWebAddressErrorList);
                        break;
                }
            }
            string filePath = string.Empty;
            if (wb.NumberOfSheets > 0)
            {
                filePath = $@"{_rootErrorPath}hedb_total.xlsx";
                FileStream file = new FileStream(filePath, FileMode.Create);//產生檔案
                wb.Write(file);
                file.Close();
            }
        }

        public void SendMail(string universityType, UserVIewModel user, string filePath,bool isTest=true)
        {
            IEmailNotification notification;
            if (isTest)
                universityType = "Test";
            switch (universityType)
            {
                case "Tech":
                    notification = new UlistErrorNotify(new ContactInfo
                    {
                        JobTitle = "",
                        Name = user.Name,
                        Subject = "大專校院一覽表針對校庫數據檢核疑義通知",
                        Account = "",
                        Email = user.Email
                    }, "校務基本資料庫資訊網", @"https://www.tvedb.yuntech.edu.tw/", "114年11月19日下午5時止")
                    {
                        From = "opendata@yuntech.edu.tw",
                        DownloadFile = filePath
                    };
                    break;
                case "Test":
                    notification = new UlistErrorNotify(new ContactInfo
                    {
                        JobTitle = "",
                        Name = user.Name,
                        Subject = "大專校院一覽表針對校庫數據檢核疑義通知",
                        Account = "",
                        Email = "eric19850514@hotmail.com"
                    }, "校務基本資料庫資訊網", @"https://udb.moe.edu.tw/", "114年11月19日下午5時止")
                    {
                        From = "opendata@yuntech.edu.tw",
                        DownloadFile = filePath
                    };
                    break;
                default:
                    notification = new UlistErrorNotify(new ContactInfo
                    {
                        JobTitle = "",
                        Name = user.Name,
                        Subject = "大專校院一覽表針對校庫數據檢核疑義通知",
                        Account = "",
                        Email = user.Email
                    }, "校務資料庫資訊網", @"https://hedb.moe.edu.tw/", "114年11月19日下午5時止")
                    {
                        From = "opendata@yuntech.edu.tw",
                        DownloadFile = filePath
                    };
                    break;
            }
            if (!string.IsNullOrEmpty(notification.DownloadFile))
            {
                INotificationService notificationService = new EmailService(notification);
                Result error = notificationService.Send();
                Console.WriteLine(string.Format("學校代碼：{0}；附件路徑：{1}；電子信箱：{2}", user.Name, filePath, user.Email));
            }
        }

        public void CreateInternalErrorReport(UlistErrorQueries ulistQueries, string universityType, string source)
        {
            string[] InternalErrorReportList = { "學術主管無法匯入", "學制無法匯入", "教師無法匯入", "學系無任何主管", "學院無任何學院主管" };
            IWorkbook wb = new XSSFWorkbook();
            foreach (var sheetName in InternalErrorReportList)
            {
                switch (sheetName)
                {
                    case "學術主管無法匯入":
                        var canNotImportManager = ulistQueries.GetCanNotImportManager(string.Empty, universityType);
                        CreateErrorSheet(ref wb, sheetName, canNotImportManager);
                        break;

                    case "學制無法匯入":
                        var canNotImportEduSystem = ulistQueries.GetCanNotImportEduSystem(string.Empty, universityType);
                        CreateErrorSheet(ref wb, sheetName, canNotImportEduSystem);
                        break;

                    case "教師無法匯入":
                        var canNotImportTeacher = ulistQueries.GetCanNotImportTeacher(string.Empty, universityType);
                        CreateErrorSheet(ref wb, sheetName, canNotImportTeacher);
                        break;

                    case "學系無任何主管":
                        var departmentNotHaveManager = ulistQueries.GetDepartmentNotHaveManager(string.Empty, universityType);
                        CreateErrorSheet(ref wb, sheetName, departmentNotHaveManager);
                        break;

                    case "學院無任何學院主管":
                        var collegeNotHaveManager = ulistQueries.GetCollegeNotHaveManager(string.Empty, universityType);
                        CreateErrorSheet(ref wb, sheetName, collegeNotHaveManager);
                        break;
                }
            }
            if (wb.NumberOfSheets > 0)
            {
                var filePath = $@"{_rootErrorPath}internal\{source}.xlsx";
                FileStream file = new FileStream(filePath, FileMode.Create);//產生檔案
                wb.Write(file);
                file.Close();
            }
        }

        public void CreateErrorSheet<TVimodel>(ref IWorkbook wb, string sheetName, IErrorExport<TVimodel> errors)
        {
            if (errors.Rows.Count() == 0)
                return;
            ISheet ws = wb.CreateSheet(sheetName);
            ws.CreateRow(0);
            int headerColumnIndex = 0;
            foreach (var header in errors.Headers)
            {
                ws.GetRow(0).CreateCell(headerColumnIndex).SetCellValue(header);
                headerColumnIndex++;
            }
            int dataRowIndex = 1;

            foreach (var entity in errors.Rows)
            {
                ws.CreateRow(dataRowIndex);
                int dataColumnIndex = 0;
                var values = (entity as ValueObject).GetAtomicValues();
                foreach (var value in values)
                {
                    ws.GetRow(dataRowIndex).CreateCell(dataColumnIndex).SetCellValue(value == null ? " " : value.ToString());
                    dataColumnIndex++;
                }
                dataRowIndex++;
            }
        }

        public void SqlExecute(System.Data.DataTable data)
        {
            throw new NotImplementedException();
        }

        public bool StudentImport(ISheet Sheet, ref System.Data.DataTable dt)
        {
            throw new NotImplementedException();
        }
    }
}