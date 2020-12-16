using IP_Web.Domain.Service.Report;
using IP_Web.DataAccess.IP;
using IP_Web.Domain.ReportVerification;
using IP_Web.Domain.Common.Email;
using IP_Web.Domain.Common.Email.Interface;
using IP_Web.Domain.Common.Email.Template;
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
using Infrastructure.Helper.Result.Interface;
using Infrastructure.Helper.Result;
using IP_Web.Domain.ReportVerification.Interface;

namespace IP_Web.Service.ReportVerification
{
    public class QaOpenDataCurrentStatusService : ServiceBase<QaOpenDataCurrentStatusViewModel, QA_OPENDATA_STAT_FORM_CURRENT_STATUS, QaOpenDataCurrentStatus>, IQaOpenDataCurrentStatusService
    {
        private readonly IQaOpenDataStatFormAuditService _qaOpenDataStatFormAuditService;
        private readonly IQaOpenDataCurrentStatus _IQaOpenDataCurrentStatusRepository;

        public QaOpenDataCurrentStatusService(IQaOpenDataCurrentStatus obj, IQaOpenDataStatFormAuditService qaOpenDataStatFormAuditService)
            : base(obj)
        {
            _qaOpenDataStatFormAuditService = qaOpenDataStatFormAuditService;
            _IQaOpenDataCurrentStatusRepository = obj;
        }

        public override IResult Validation(QaOpenDataCurrentStatusViewModel entity)
        {
            Result result = new Result();
            result.Success = true;
            return result;
        }

        public override IEnumerable<QaOpenDataCurrentStatusViewModel> GetAll()
        {
            return base.GetAll().OrderBy(x => x.STAT_UNIVERSITY_ID).ToList();
        }

        public Result SendUndoReportNotify(string UniversityId)
        {
            Result InfoList = new Result();
            string UndoReportList = _qaOpenDataStatFormAuditService.CreateUndoReportContent(UniversityId);
            bool IsUploadSignatureFile = GetAll(x => x.STAT_UNIVERSITY_ID.Equals(UniversityId)).FirstOrDefault().HAVE_FILE == "Y" ? true : false;
            int UndoReportCount = _qaOpenDataStatFormAuditService.UndoReportListCount;
            if (UndoReportCount.Equals(0) && IsUploadSignatureFile)
                InfoList.InnerResults.Add(new Result { Success = true, Level = ResultLevel.Info, Messages = "已全部檢核完畢，不需寄信通知" });
            else
            {
                if (string.IsNullOrEmpty(UndoReportList))
                    InfoList.InnerResults.Add(new Result { Success = false, Level = ResultLevel.Warning, Messages = "匯出未檢核表冊清單錯誤，請聯絡系統人員查明" });
                if (UndoReportCount > 0)
                    InfoList.InnerResults.Add(new Result { Success = false, Level = ResultLevel.Warning, Messages = $"尚有{UndoReportCount}張未檢核完成" });
                InfoList.InnerResults.Add(new Result { Success = false, Level = ResultLevel.Warning, Messages = "尚未上傳資訊公開第一階段表冊核章總表" });
                INotificationService notificationService = new EmailService(CreateEmailContactInfo(UniversityId, UndoReportList, UndoReportCount, IsUploadSignatureFile));
                InfoList.InnerResults.AddRange(notificationService.Send().InnerResults);
            }
            return InfoList;
        }

        private OpenDataVerifyUndoNotify CreateEmailContactInfo(string UniversityId, string UndoReportList, int UndoReportCount, bool IsUndoUploadSignatureFile)
        {
            ISysUserService User = new SysUserService();
            SysUserViewModel objUser = User.GetSingle(x => x.ORGAN_ID.Equals(UniversityId));
            OpenDataVerifyUndoNotify UndoNotify = new OpenDataVerifyUndoNotify(new ContactInfo
            {
                JobTitle = objUser.JOB_TITLE,
                Name = objUser.USER_NAME,
                Subject = "大專校院校務資訊公開數據檢核作業通知",
                Account = objUser.USER_ID,
                Email = objUser.E_MAIL
            })
            {
                CC = "opendata@yuntech.edu.tw",
            };
            if (UndoReportCount.Equals(0))
            {
                if (!IsUndoUploadSignatureFile)
                    UndoNotify.UndoReportListContent = $"有關{_IQaOpenDataCurrentStatusRepository.GetQaStatFormCurrentStatusYear()}學年度資訊公開第一階段公布表冊，{ objUser.USER_NAME}尚未上傳已用印完成之學校檢核表。";
            }
            else
            {
                UndoNotify.UndoReportList = UndoReportList;
                UndoNotify.UndoReportListContent = $@"有關{_IQaOpenDataCurrentStatusRepository.GetQaStatFormCurrentStatusYear()}學年度大專校院校務資訊公開第一階段公布項目
，{ objUser.USER_NAME}仍有{ UndoReportCount}張表冊尚未完成檢核，未完成檢核表冊之清單明細如下：";
            }
            return UndoNotify;
        }

        public override QaOpenDataCurrentStatusViewModel GetSingle(string pk)
        {
            QaOpenDataCurrentStatusViewModel model = this.GetAll(x => x.STAT_UNIVERSITY_ID.Equals(pk)).FirstOrDefault();
            return model;
        }

        public Result GetUniversityAuditCurrentStatus(string UniversityKey)
        {
           
            QaOpenDataCurrentStatusViewModel CurrentStatus = GetAll(x => x.UNIVERSITY_KEY.Equals(UniversityKey)).FirstOrDefault();
            Result result = new Result();
            switch (CurrentStatus.STATUS)
            {
                case "Y":
                    result.Success = true;
                    result.Title = "系統訊息";
                    result.Level = ResultLevel.Success;
                    result.InnerResults.Add(new Result { Level = ResultLevel.Success, Messages = "資訊公開數據檢核作業完成。" });
                    result.InnerResults.Add(new Result { Level = ResultLevel.Info, Messages = "請完成後再點選檢核表預覽。" });
                    result.InnerResults.Add(new Result { Level = ResultLevel.Info, Messages = "列印檔案且核章後上傳系統。" });
                    break;

                case "N":
                    result.Success = false;
                    result.Title = "系統訊息";
                    result.Level = ResultLevel.Warning;
                    result.InnerResults.Add(new Result { Level = ResultLevel.Warning, Messages = "資訊公開數據檢核作業尚未完成。" });
                    result.InnerResults.Add(new Result { Level = ResultLevel.Warning, Messages = string.Format("已完成{0}張，{1}張尚未完成。", CurrentStatus.FINISH_COUNT, CurrentStatus.UNDONE_COUNT) });
                    result.InnerResults.Add(new Result { Level = ResultLevel.Info, Messages = "請完成後再點選檢核表預覽。" });
                    result.InnerResults.Add(new Result { Level = ResultLevel.Info, Messages = "列印檔案且核章後上傳系統。" });
                    break;
            }
            return result;
        }
    }
}