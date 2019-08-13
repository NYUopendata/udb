using IP_Web.Domain.Form;
using IP_Web.Domain.Helper.Result;
using IP_Web.Service.Report;
using Media.Domain.SystemAuthority;
using Media.Domain.SystemAuthority.ServiceLayer.ViewModel;
using MediaLiteracyBackend.Models.BaseController;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace MediaLiteracyBackend.Controllers
{
    public class SystemAuthorityIdentityController : ReadOnlyBaseController<SystemAuthorityIdentityViewModel>
	{
		// GET: SystemLogErrorMessage

		public SystemAuthorityIdentityController()
		   : base(new ReadOnlyAppReportService<SystemAuthorityIdentityViewModel>(new SystemAuthorityIdentityService()))
		{
		}

		// GET: StatStudentStatistics
		public override string ControllerName => "SystemAuthorityIdentity";

		public override string DisplayForm => "_PartialSystemAuthorityIdentityList";

		public override string FilterForm => "_PartialSystemAuthorityIdentityFilter";

		public override string RptType => "";

		public override string FormName => "身份功能維護";


		public override Result Initial(FormDataRequest Parameter)
		{
			Result InitialResult = new Result();
			///Check
			///
			//var PeriodList = ContextManager.GetObjectSet(new SYS_RPT_MST(), "RPT_MST")
			//    .Where(x => x.ACTIVE.Equals("Y") && x.YEAR.Equals("106")).Select(c => new { c.YEAR }).Distinct().AsNoTracking().ToList();

			//ViewBag.PeriodList = new SelectList(PeriodList.ToList(), "DATA_ID", "DATA_NAME");
			//ViewBag.BuildTypeList = SystemComboBoxList.GetBuildTypeList();
			//ViewBag.universityTypeList = SystemComboBoxList.GetUniversityTypeList();
			//ViewBag.universityList = DropDownList.GetCurrentUniversityList();

			var UserList = ReadOnlyAppReportService.GetAll(null).Select(x => x.UK_idno)/*.Distinct()*/.ToList();

			ViewBag.UserList = new SelectList(UserList.ToList(), "UserList");

			FormModel.Entity = new SystemAuthorityIdentityViewModel();
			if (InitialResult.InnerResults.Count == 0)
				InitialResult.Success = true;
			return InitialResult;
		}

	}
}
