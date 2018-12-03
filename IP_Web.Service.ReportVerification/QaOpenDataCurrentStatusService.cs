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
            ISysUserService User = new SysUserService();
            SysUserViewModel objUser = User.GetSingle(x => x.ORGAN_ID.Equals(UniversityId));
            ContactInfo InfoView = new ContactInfo
            {
                JobTitle = objUser.JOB_TITLE,
                Name = objUser.USER_NAME,
                Subject = "大專校院校務資訊公開數據檢核作業通知",
                Account = objUser.USER_ID,
                Email = "jiayang@yuntech.edu.tw"
            };
            IQaOpenDataStatFormAuditService QaOpenDataStatFormAudit = new QaOpenDataStatFormAuditService();
            OpenDataVerifyUndoNotify UndoNotify = new OpenDataVerifyUndoNotify(InfoView)
            {
                UndoReportList = QaOpenDataStatFormAudit.CreateUndoReportContent(UniversityId),
                UndoReportListCount = QaOpenDataStatFormAudit.UndoReportListCount
            };
            if (UndoNotify.UndoReportListCount.Equals(0))
            {
                InfoList.InnerResults.Add(new Result { Success = true, Level = ResultLevel.Info, Messages = "已全部檢核完畢，不需寄信通知" });
                return InfoList;
            }
            if (UndoNotify.UndoReportListCount > 0)
            {
                if (string.IsNullOrEmpty(UndoNotify.UndoReportList))
                    InfoList.InnerResults.Add(new Result { Success = false, Level = ResultLevel.Warning, Messages = "匯出未檢核表冊清單錯誤，請聯絡系統人員查明" });
                InfoList.InnerResults.Add(new Result { Success = false, Level = ResultLevel.Warning, Messages = $"尚有{UndoNotify.UndoReportListCount}張未檢核完成" });
            }
            INotificationService notificationService = new EmailService(UndoNotify);
            InfoList.InnerResults.AddRange(notificationService.Send().InnerResults);
            return InfoList;
        }

        public override QaOpenDataCurrentStatusViewModel GetSingle(string pk)
        {
            QaOpenDataCurrentStatusViewModel model = this.GetAll(x => x.STAT_UNIVERSITY_ID.Equals(pk)).FirstOrDefault();
            return model;
        }
    }
}