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
    public class SystemAuthorityIdentityFunctionController : ReadOnlyBaseController<SystemAuthorityIdentityFunctionViewModel>
	{
		// GET: SystemLogErrorMessage

		public SystemAuthorityIdentityFunctionController()
		   : base(new ReadOnlyAppReportService<SystemAuthorityIdentityFunctionViewModel>(new SystemAuthorityIdentityFunctionService()))
		{
		}

		// GET: StatStudentStatistics
		public override string ControllerName => "SystemAuthorityIdentityFunction";

		public override string DisplayForm => "_PartialSystemAuthorityIdentityFunctionList";

		public override string FilterForm => "_PartialSystemAuthorityIdentityFunctionFilter";

		public override string RptType => "";

		public override string FormName => "權限對應功能";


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

			FormModel.Entity = new SystemAuthorityIdentityFunctionViewModel();
			if (InitialResult.InnerResults.Count == 0)
				InitialResult.Success = true;
			return InitialResult;
		}

	}
}
