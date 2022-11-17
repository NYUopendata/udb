using ImportExcel.OpenDataInputModel;
using ImportExcel.Queries;
using ImportExcel.Queries.ErrorExport;
using Infrastructure.Helper.Result;
using IP_Web.Domain.Common.Email;
using IP_Web.Domain.Common.Email.Interface;
using IP_Web.Domain.Common.Email.Template;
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
        public FrmUlistErrorExport()
        {
            InitializeComponent();
        }

        public FrmUlistErrorExport(string strGet)
        {
            InitializeComponent();
            this.strAuto = strGet;
        }

        public DataTable Data()
        {
            throw new NotImplementedException();
        }
        public bool ProcessSummary()
        {
            
            UlistErrorQueries ulistQueries = new UlistErrorQueries();
            UserQueries userQueries = new UserQueries();
            CreateInternalErrorReport(ulistQueries);
            string[] ErrorReportList = { "學術專長錯誤", "學術主管無法匯入","學制無法匯入","教師無法匯入", "學校網址連結無效", "學系無任何主管", "學系資料欄位格式錯誤", "學系網址連結無效", "學制資料欄位格式錯誤", "行政主管資料欄位格式錯誤", "學院無任何學院主管", "學系主管資料欄位格式錯誤", "一級行政單位教師資料欄位格式錯誤", "學系教師資料欄位格式錯誤" , "行政單位及各類中心基本資料表欄位格式錯誤", "行政單位及各類中心網址連結無效" };
            var universityList = ulistQueries.GetUniversity();
            foreach(var university in universityList)
            {
                IWorkbook wb = new XSSFWorkbook();
                foreach (var sheetName in ErrorReportList)
                {
                    switch(sheetName)
                    {
                        case "學術專長錯誤":
                            var errorList = ulistQueries.GetExpertiseError(university.UniversityKey,university.UniversityType);
                            CreateErrorSheet(ref wb, sheetName, errorList);
                            break;
                        case "學系資料欄位格式錯誤":
                            var departmentInfoError = ulistQueries.GetDepartmentInfoError(university.UniversityKey, university.UniversityType);
                            CreateErrorSheet(ref wb, sheetName, departmentInfoError);
                            break;
                        case "學制資料欄位格式錯誤":
                            var eduSystemInfoError = ulistQueries.GetEduSystemInfoError(university.UniversityKey, university.UniversityType);
                            CreateErrorSheet(ref wb, sheetName, eduSystemInfoError);
                            break;
                        case "行政主管資料欄位格式錯誤":
                            var adminManagerInfoError = ulistQueries.GetAdminManagerInfoError(university.UniversityKey, university.UniversityType);
                            CreateErrorSheet(ref wb, sheetName, adminManagerInfoError);
                            break;
                        case "學系主管資料欄位格式錯誤":
                            var departmentManagerInfoError = ulistQueries.GetDepartmentManagerInfoError(university.UniversityKey, university.UniversityType);
                            CreateErrorSheet(ref wb, sheetName, departmentManagerInfoError);
                            break;
                        case "一級行政單位教師資料欄位格式錯誤":
                            var unitTeacherInfoError = ulistQueries.GetUnitTeacherInfoError(university.UniversityKey, university.UniversityType);
                            CreateErrorSheet(ref wb, sheetName, unitTeacherInfoError);
                            break;
                        case "學系教師資料欄位格式錯誤":
                            var departmentTeacherInfoError = ulistQueries.GetDepartmentTeacherInfoError(university.UniversityKey, university.UniversityType);
                            CreateErrorSheet(ref wb, sheetName, departmentTeacherInfoError);
                            break;
                        case "行政單位及各類中心基本資料表欄位格式錯誤":
                            var unitInfoError = ulistQueries.GetUnitInfoError(university.UniversityKey, university.UniversityType);
                            CreateErrorSheet(ref wb, sheetName, unitInfoError);
                            break;
                        case "學校網址連結無效":
                            var universityWebAddressError = ulistQueries.GetUniversityWebAddressError(university.UniversityKey, university.UniversityType);
                            CreateErrorSheet(ref wb, sheetName, universityWebAddressError);
                            break;
                        case "學系網址連結無效":
                            var departmentWebAddress = ulistQueries.GetDepartmentWebAddress(university.UniversityKey, university.UniversityType);
                            CreateErrorSheet(ref wb, sheetName, departmentWebAddress);
                            break;
                        case "行政單位及各類中心網址連結無效":
                            var unitWebAddressError = ulistQueries.GetUnitWebAddressError(university.UniversityKey, university.UniversityType);
                            CreateErrorSheet(ref wb, sheetName, unitWebAddressError);
                            break;
                    }
                }
                string filePath = string.Empty;
                if (wb.NumberOfSheets>0)
                {
                    filePath = $@"e:\ulistErrorReport\{university.UniversityType}\{university.UniversityId}-{university.UniversityName}.xlsx";
                    FileStream file = new FileStream(filePath, FileMode.Create);//產生檔案
                    wb.Write(file);
                    file.Close();
                }
                var user = userQueries.GetUniversityEmail(university.UniversityId);
                IEmailNotification notification;
                switch(university.UniversityType)
                {
                    case "Tech":
                        notification = new TechUlistErrorNotify(new ContactInfo
                        {
                            JobTitle = "",
                            Name = user.Name,
                            Subject = "大專校院一覽表針對校庫數據檢核疑義通知",
                            Account = "",
                            Email = user.Email
                        })
                        {
                            To = "heipuser@yuntech.edu.tw",
                            CC = "heipuser@yuntech.edu.tw",
                            DownloadFile = filePath
                        };
                        break;
                    default:
                        notification  = new HedbUlistErrorNotify(new ContactInfo
                        {
                            JobTitle = "",
                            Name = user.Name,
                            Subject = "大專校院一覽表針對校庫數據檢核疑義通知",
                            Account = "",
                            Email = user.Email
                        })
                        {
                            To = "heipuser@yuntech.edu.tw",
                            CC = "heipuser@yuntech.edu.tw",
                            DownloadFile = filePath
                        };
                        break;
                }
                if(!string.IsNullOrEmpty(notification.DownloadFile))
                {
                    INotificationService notificationService = new EmailService(notification);
                    Result error = notificationService.Send();
                }
            }
            return true;
        }

        public void CreateInternalErrorReport(UlistErrorQueries ulistQueries)
        {
            var universtityType = "'reg','air','rel'";
            var source = "hedb";
            string[] InternalErrorReportList = { "學術主管無法匯入", "學制無法匯入", "教師無法匯入", "學系無任何主管", "學院無任何學院主管" };
            IWorkbook wb = new XSSFWorkbook();
            foreach (var sheetName in InternalErrorReportList)
            {
                switch (sheetName)
                {
                    case "學術主管無法匯入":
                        var canNotImportManager = ulistQueries.GetCanNotImportManager(string.Empty, universtityType) ;
                        CreateErrorSheet(ref wb, sheetName, canNotImportManager);
                        break;
                    case "學制無法匯入":
                        var canNotImportEduSystem = ulistQueries.GetCanNotImportEduSystem(string.Empty, universtityType);
                        CreateErrorSheet(ref wb, sheetName, canNotImportEduSystem);
                        break;
                    case "教師無法匯入":
                        var canNotImportTeacher = ulistQueries.GetCanNotImportTeacher(string.Empty, universtityType);
                        CreateErrorSheet(ref wb, sheetName, canNotImportTeacher);
                        break;
                    case "學系無任何主管":
                        var departmentNotHaveManager = ulistQueries.GetDepartmentNotHaveManager(string.Empty, universtityType);
                        CreateErrorSheet(ref wb, sheetName, departmentNotHaveManager);
                        break;
                    case "學院無任何學院主管":
                        var collegeNotHaveManager = ulistQueries.GetCollegeNotHaveManager(string.Empty, universtityType);
                        CreateErrorSheet(ref wb, sheetName, collegeNotHaveManager);
                        break;
                }
            }
            if (wb.NumberOfSheets > 0)
            {
                var filePath = $@"e:\ulistErrorReport\internal\{source}.xlsx";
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

        public void SqlExecute(DataTable data)
        {
            throw new NotImplementedException();
        }

        public bool StudentImport(ISheet Sheet, ref DataTable dt)
        {
            throw new NotImplementedException();
        }
    }
}
