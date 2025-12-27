using ImportExcel.Kernal;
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
    public partial class FrmWebAddressError : BaseForm, ImportAction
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

        public FrmWebAddressError()
        {
            InitializeComponent();
        }

        public FrmWebAddressError(string strGet)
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

            string[] ErrorReportList = { "學校網址連結無效", "學系網址連結無效", "行政單位及各類中心網址連結無效" };
            var universityList = ulistQueries.GetUniversity();
            foreach (var university in universityList)
            {
                IWorkbook wb = new XSSFWorkbook();
                foreach (var sheetName in ErrorReportList)
                {
                    switch (sheetName)
                    {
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
                if (wb.NumberOfSheets > 0)
                {
                    filePath = $@"d:\e\ulistErrorReport\WebAddress\{university.UniversityType}\{university.UniversityId}-{university.UniversityName}.xlsx";
                    FileStream file = new FileStream(filePath, FileMode.Create);//產生檔案
                    wb.Write(file);
                    file.Close();
                }
                var user = userQueries.GetUniversityEmail(university.UniversityId);
                IEmailNotification notification;
                switch (university.UniversityType)
                {
                    case "Tech":
                        notification = new UlistErrorNotify(new ContactInfo
                        {
                            JobTitle = "",
                            Name = user.Name,
                            Subject = "大專校院一覽表針對校庫數據檢核疑義通知",
                            Account = "",
                            Email = user.Email
                        }, "校務基本資料庫資訊網", @"https://www.tvedb.yuntech.edu.tw/", "114年11月20日")
                        {
                            From = "opendata@yuntech.edu.tw",
                            CC = "opendata@yuntech.edu.tw",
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
                        }, "校務資料庫資訊網", @"https://hedb.moe.edu.tw/", "114年11月20日下午5時止")
                        {
                            From = "opendata@yuntech.edu.tw",
                            CC = "opendata@yuntech.edu.tw",
                            DownloadFile = filePath
                        };
                        break;
                }
                //if (!string.IsNullOrEmpty(notification.DownloadFile))
                //{
                //    INotificationService notificationService = new EmailService(notification);
                //    Result error = notificationService.Send();
                //}
            }
            return true;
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