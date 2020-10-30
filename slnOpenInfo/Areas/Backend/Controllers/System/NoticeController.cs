using IP_Web.DataAccess.IP;
using IP_Web.Domain.System.Interface;
using IP_Web.Service.System.ViewModel;
using System;
using System.Web.Mvc;
using OpenData.Controllers.ReportBase;
using IP_Web.Service.System.Interface;
using Infrastructure.Helper.Result;
using Infrastructure.WebExtension.Form;
using Infrastructure.Helper.Result.Interface;
using System.Collections.Generic;
using Infrastructure.UI.Pagination;
using Infrastructure.Helper.PageParameter;
using IP_Web.Service.System.PageParameter;
using System.Linq;

namespace OpenData.Areas.Backend.Controllers.System
{
    [Authorize]
    public class NoticeController : EditFormBaseController<SysNoticeViewModel, SYS_B_NOTICE, ISysNotice>
    {
        // GET: Notice
        public NoticeController(ISysNoticeService sysNoticeService, ISysSequenceService sysSeqService)
            : base(sysNoticeService, sysSeqService)
        {
            FormModel.FormName = "公告設定";
            FormModel.ControllerName = "Notice";
            FormModel.DisplayForm = "_NoticeList";
            FormModel.FilterForm = "_PartialNoticeFilter";
            FormModel.RptType = "";
            FormModel.AddNewForm = "NoticeAddNew";
            FormModel.EditForm = "_NoticeEdit";
            FormModel.DeleteForm = "_NoticeDelete";
        }

        public override string BaseLayoutPage => "";

        public override Result AfterConfirm(SysNoticeViewModel obj, FormMode mode)
        {
            Result AfterConfirmResult = new Result();
            ///Check
            switch (mode)
            {
                case FormMode.AddNew:

                    break;

                case FormMode.Modify:
                    break;
            }

            if (AfterConfirmResult.InnerResults.Count == 0)
                AfterConfirmResult.Success = true;
            return AfterConfirmResult;
        }

        public override Result BeforeAddorUpdate(FormDataRequest Parameter)
        {
            Result BeforeAddorUpdateResult = new Result();
            ///Check
            ///
            if (BeforeAddorUpdateResult.InnerResults.Count == 0)
                BeforeAddorUpdateResult.Success = true;
            return BeforeAddorUpdateResult;
        }

        public override IEnumerable<SysNoticeViewModel> FilterExecuting(string Parameter)
        {
            NoticeParameterRequest parameter = ParameterTranslate.Deserialize<NoticeParameterRequest>(Parameter);
            IEnumerable<SysNoticeViewModel> noticeTable = Service.GetAll();
            if (!string.IsNullOrEmpty(parameter.WebSite))
                noticeTable = noticeTable.Where(x => x.WEB_SITE == parameter.WebSite);
            return noticeTable;
        }

        public override IResult Initial(FormDataRequest Parameter)
        {
            Result InitialResult = new Result();
            ///Check
            ///
            var websiteList = new SelectList(new List<SelectListItem>()
            {
                new SelectListItem {    Text ="請選擇", Value="" },
                new SelectListItem {    Text ="資訊公開", Value="OPENDATA" },
                new SelectListItem {    Text ="整合平台", Value="HEIP" },
                new SelectListItem {    Text ="一覽表", Value="QUERY" },
            }, "Value", "Text");
            ViewBag.WebsiteList = websiteList;

            if (FormModel.DataList == null)
                FormModel.DataList = Service.GetAll().AsPagination(FormModel.PageNumber);

            if (InitialResult.InnerResults.Count == 0)
                InitialResult.Success = true;
            return InitialResult;
        }
    }
}