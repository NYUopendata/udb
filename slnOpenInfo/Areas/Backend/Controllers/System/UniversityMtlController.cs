using IP_Web.DataAccess.IP;
using IP_Web.Domain.System.Interface;
using IP_Web.Service.System;
using IP_Web.Service.System.ViewModel;
using System;
using System.Web.Mvc;
using IP_Web.ReportBase.DataRequest;
using OpenData.Controllers.ReportBase;
using IP_Web.Domain.Helper.Result;
using IP_Web.ReportBase;
using IP_Web.Service.System.Interface;

namespace OpenData.Areas.Backend.Controllers.System
{
    [Authorize]
    public class UniversityMtlController : EditBaseController<UniversityMtlViewModel, SBRD_UNIVERSITY_MTL, IUniversityMtl>
    {
        // GET: UniversityMtl
        public UniversityMtlController(IUniversityMtlService universityMtlService)
            : base(universityMtlService)
        {
            this.FormName = "學校基本資料設定";
            this.ControllerName = "UniversityMtl";
            this.DisplayForm = "_UniversityMtlList";
            this.FilterForm = "";
            this.RptType = "";
        }

        public override string AddNewForm => "UniversityMtlAddNew";

        public override string DeleteForm => "_UniversityMtlDelete";

        public override string EditForm => "_UniversityMtlEdit";

        public override Result AfterConfirm(UniversityMtlViewModel obj, FormMode mode)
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

        public override Result Initial(FormDataRequest Parameter)
        {
            Result InitialResult = new Result();
            ///Check
            ///
            if (InitialResult.InnerResults.Count == 0)
                InitialResult.Success = true;
            return InitialResult;
        }
    }
}