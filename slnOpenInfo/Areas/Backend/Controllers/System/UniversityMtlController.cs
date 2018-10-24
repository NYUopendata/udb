using IP_Web.DataAccess.IP;
using IP_Web.Domain.System.Interface;
using IP_Web.Service.System;
using IP_Web.Service.System.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using IP_Web.ReportBase.DataRequest;
using OpenData.Controllers.ReportBase;
using IP_Web.ReportBase.ExecuteResult;
using IP_Web.ReportBase;
using IP_Web.ReportBase.ActionFilter;

namespace OpenData.Areas.Backend.Controllers.System
{
    [Authorize]
    public class UniversityMtlController : EditBaseController<UniversityMtlViewModel, SBRD_UNIVERSITY_MTL, IUniversityMtl>
    {
        // GET: UniversityMtl
        public UniversityMtlController()
            : this(new UniversityMtlService())
        {
        }

        public UniversityMtlController(UniversityMtlService service)
            : base(service)
        {
        }

        public override string AddNewForm
        {
            get { return "UniversityMtlAddNew"; }
        }

        public override string ControllerName
        {
            get { return "UniversityMtl"; }
        }

        public override string DeleteForm
        {
            get { return "_UniversityMtlDelete"; }
        }

        public override string DisplayForm
        {
            get { return "_UniversityMtlList"; }
        }

        public override string EditForm
        {
            get { return "_UniversityMtlEdit"; }
        }

        public override string FormName
        {
            get { return "學校基本資料設定"; }
        }

        public override string FilterForm => throw new NotImplementedException();

        public override string RptType => throw new NotImplementedException();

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