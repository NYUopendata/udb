using IP_Web.DataAccess.IP;
using IP_Web.DataAccess.Repository.DbContextFactory;
using IP_Web.Domain.ReportVerification;
using IP_Web.ReportBase.ExecuteResult;
using IP_Web.Service.Base.BaseModel;
using IP_Web.Service.Common.Email;
using IP_Web.Service.Common.Email.Interface;
using IP_Web.Service.Common.Email.Template;
using IP_Web.Service.ReportVerification.Interface;
using IP_Web.Service.ReportVerification.ViewModel;
using IP_Web.Service.System;
using IP_Web.Service.System.Interface;
using IP_Web.Service.System.ViewModel;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Service.ReportVerification
{
    public class QaOpenDataCurrentStatusService : ServiceBase<QaOpenDataCurrentStatusViewModel, QA_OPENDATA_STAT_FORM_CURRENT_STATUS, QaOpenDataCurrentStatus>, IQaOpenDataCurrentStatusService
    {
        public QaOpenDataCurrentStatusService()
    : this(new QaOpenDataCurrentStatus())
        {
        }

        public QaOpenDataCurrentStatusService(QaOpenDataCurrentStatus obj)
            : base(obj)
        { }

        public override IResult Validation(QaOpenDataCurrentStatusViewModel entity)
        {
            Result result = new Result();
            result.Success = true;
            return result;
        }

        public Result SendUndoReportNotify(string UniversityId)
        {
            Result InfoList = new Result();
            IQaOpenDataStatFormAuditService QaOpenDataStatFormAudit = new QaOpenDataStatFormAuditService();
            string UndoReportList = QaOpenDataStatFormAudit.CreateUndoReportContent(UniversityId);
            int UndoReportCount = QaOpenDataStatFormAudit.UndoReportListCount;
            if (UndoReportCount.Equals(0))
                InfoList.InnerResults.Add(new Result { Success = true, Level = ResultLevel.Info, Messages = "已全部檢核完畢，不需寄信通知" });
            else
            {
                if (string.IsNullOrEmpty(UndoReportList))
                    InfoList.InnerResults.Add(new Result { Success = false, Level = ResultLevel.Warning, Messages = "匯出未檢核表冊清單錯誤，請聯絡系統人員查明" });
                InfoList.InnerResults.Add(new Result { Success = false, Level = ResultLevel.Warning, Messages = $"尚有{UndoReportCount}張未檢核完成" });
                INotificationService notificationService = new EmailService(CreateEmailContactInfo(UniversityId, UndoReportList, UndoReportCount));
                InfoList.InnerResults.AddRange(notificationService.Send().InnerResults);
            }
            return InfoList;
        }

        private OpenDataVerifyUndoNotify CreateEmailContactInfo(string UniversityId, string UndoReportList, int UndoReportCount)
        {
            ISysUserService User = new SysUserService();
            SysUserViewModel objUser = User.GetSingle(x => x.ORGAN_ID.Equals(UniversityId));
            OpenDataVerifyUndoNotify UndoNotify = new OpenDataVerifyUndoNotify(new ContactInfo
            {
                JobTitle = objUser.JOB_TITLE,
                Name = objUser.USER_NAME,
                Subject = "大專校院校務資訊公開數據檢核作業通知",
                Account = objUser.USER_ID,
                Email = "jiayang@yuntech.edu.tw"
            })
            {
                CC = "opendata@yuntech.edu.tw",
                UndoReportList = UndoReportList,
                UndoReportListCount = UndoReportCount
            };
            return UndoNotify;
        }

        public override QaOpenDataCurrentStatusViewModel GetSingle(string pk)
        {
            QaOpenDataCurrentStatusViewModel model = this.GetAll(x => x.STAT_UNIVERSITY_ID.Equals(pk)).FirstOrDefault();
            return model;
        }
    }
}