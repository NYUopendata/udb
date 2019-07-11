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
    public class SystemAuthorityFunctionController : ReadOnlyBaseController<SystemAuthorityFunctionViewModel>
	{
		// GET: SystemLogErrorMessage

		public SystemAuthorityFunctionController()
		   : base(new ReadOnlyAppReportService<SystemAuthorityFunctionViewModel>(new SystemAuthorityFunctionService()))
		{
		}

		// GET: StatStudentStatistics
		public override string ControllerName => "SystemAuthorityFunction";

		public override string DisplayForm => "_PartialSystemAuthorityFunctionList";

		public override string FilterForm => "_PartialSystemAuthorityFunctionFilter";

		public override string RptType => "";

		public override string FormName => "功能資料維護";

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

			var UserList = ReadOnlyAppReportService.GetAll(null).Select(x => x.UP_user)/*.Distinct()*/.ToList();

			ViewBag.UserList = new SelectList(UserList.ToList(), "UserList");

			FormModel.Entity = new SystemAuthorityFunctionViewModel();
			if (InitialResult.InnerResults.Count == 0)
				InitialResult.Success = true;
			return InitialResult;
		}

	}
}
